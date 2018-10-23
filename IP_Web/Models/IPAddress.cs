using System;
using System.Text.RegularExpressions;

namespace IP_Web.Models
{
    public class IPAddress
    {
        public static bool ValidateIPAddress(string strIP)
        {
            if (null == strIP || "" == strIP.Trim() || Convert.IsDBNull(strIP))
                return false;

            return Regex.IsMatch(strIP, @"^(([0-9]|[1-9][0-9]|1[0-9]{2}|2[0-4][0-9]|25[0-5])\.){3}([0-9]|[1-9][0-9]|1[0-9]{2}|2[0-4][0-9]|25[0-5])$");
        }

        public static uint TransNum(string IPAddr)
        {
            if (!ValidateIPAddress(IPAddr))
                throw new Exception(" IP Address不是正確格式");
            string[] IPStrArray = new string[4];
            IPStrArray = IPAddr.Split('.');
            return MAKELONG(MAKEWORD(byte.Parse(IPStrArray[3]), byte.Parse(IPStrArray[2])), MAKEWORD(byte.Parse(IPStrArray[1]), byte.Parse(IPStrArray[0])));
        }

        public static int Compare(string IP1, string IP2)
        {
            if (!(ValidateIPAddress(IP1) && ValidateIPAddress(IP2)))
                throw new Exception(" IP Address不是正確格式");

            uint IPNum1 = TransNum(IP1);
            uint IPNum2 = TransNum(IP2);

            if (IPNum1 == IPNum2)
                return 0;

            return IPNum1 > IPNum2 ? 1 : -1;
        }

        public static bool IsInclude(string[] IPRegion, string IP)
        {
            // 驗證
            if (null == IPRegion || null == IP || 0 == IPRegion.Length)
                return false;

            if (!ValidateIPAddress(IP))
                return false;

            if (1 == IPRegion.Length)
            {
                if (!ValidateIPAddress(IPRegion[0]))
                    return false;

                if (0 == Compare(IPRegion[0], IP))
                    return true;
            }

            if (!(ValidateIPAddress(IPRegion[0]) && ValidateIPAddress(IPRegion[1])))
                return false;

            uint IPNum = TransNum(IP);
            uint IPNum1 = TransNum(IPRegion[0]);
            uint IPNum2 = TransNum(IPRegion[1]);

            // 比較
            if (Math.Min(IPNum1, IPNum2) <= IPNum && Math.Max(IPNum1, IPNum2) >= IPNum)
                return true;
            return false;
        }

        private static ushort MAKEWORD(byte bLow, byte bHigh)
        {
            return ((ushort)(((byte)(bLow)) | ((ushort)((byte)(bHigh))) << 8));
        }

        ///  <summary>
        /// 移位轉換_16
        ///  </summary>
        ///  <param name="bLow"></param>
        ///  <param name="bHigh"></param >
        ///  <returns></returns>
        private static uint MAKELONG(ushort bLow, ushort bHigh)
        {
            return ((uint)(((ushort)(bLow)) | ((uint)((ushort)(bHigh))) << 16));
        }
    }
}