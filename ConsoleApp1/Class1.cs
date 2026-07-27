using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Class1
    {
        [DllImport("Ni845x", CallingConvention = CallingConvention.StdCall)]
        public static extern int ni845xI2cWriteRead(IntPtr DeviceHandle, IntPtr ConfigurationHandle, UInt32 WriteSize, [MarshalAs(UnmanagedType.LPArray)][In] Byte[] pWriteData, UInt32 NumBytesToRead, ref UInt32 ReadSize, [MarshalAs(UnmanagedType.LPArray)][Out] Byte[] pReadData);



        public static bool Connect()
        {
            I2CAdapter = "NI-8451";

            StringBuilder devname = new StringBuilder("", 256);
            IntPtr sDeviceHandle = (IntPtr)0;
            uint numDeviceFound = (uint)0;

            err = ni845xFindDevice(devname, ref sDeviceHandle, ref numDeviceFound);
            if (err == 0)
            {
                DevName = devname.ToString();
                DevHandle = sDeviceHandle;
                DevFound = numDeviceFound;
                if (ni845xOpen(DevName, ref DevHandle) == 0)
                {
                    if (ni845xSetIoVoltageLevel(DevHandle, kNi845x33Volts) == 0)
                    {
                        if (ni845xI2cSetPullupEnable(DevHandle, 0) == 0)
                        {
                            if (ni845xI2cConfigurationOpen(ref I2CDevHandle) == 0)
                            {
                                if (ni845xI2cConfigurationSetAddressSize(I2CDevHandle, sSize) == 0)
                                {
                                    if (ni845xI2cConfigurationSetClockRate(I2CDevHandle, 100) == 0)
                                    {
                                        IsI2CConnected = true;
                                        return true;
                                    }
                                }
                            }
                        }
                    }
                }
                return false;
            }
            else
            {
                IsI2CConnected = false;
                return false;
            }
        }
    }
}
