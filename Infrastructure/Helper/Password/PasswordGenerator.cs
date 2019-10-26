using Infrastructure.Helper.Password.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Helper.Password
{
    public class PasswordGenerator : IPasswordGenerator
    {
        private RNGCryptoServiceProvider rngp = new RNGCryptoServiceProvider();
        private readonly byte[] rb = new byte[4];

        /// <summary>
        /// 產生一個非負數的亂數
        /// </summary>
        private int Next()
        {
            rngp.GetBytes(rb);
            int value = BitConverter.ToInt32(rb, 0);
            if (value < 0) value = -value;
            return value;
        }

        /// <summary>
        /// 產生一個非負數且最大值 max 以下的亂數
        /// </summary>
        /// <param name="max">最大值</param>
        private int Next(int max)
        {
            rngp.GetBytes(rb);
            int value = BitConverter.ToInt32(rb, 0);
            value = value % (max + 1);
            if (value < 0) value = -value;
            return value;
        }

        /// <summary>
        /// 產生一個非負數且最小值在 min 以上最大值在 max 以下的亂數
        /// </summary>
        /// <param name="min">最小值</param>
        /// <param name="max">最大值</param>
        private int Next(int min, int max)
        {
            int value = Next(max - min) + min;
            return value;
        }

        public string GetRandomPassword(int length)
        {
            StringBuilder sb = new StringBuilder();
            char[] chars = "0123456789abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ".ToCharArray();
            for (int i = 0; i < length; i++)
            {
                sb.Append(chars[this.Next(chars.Length - 1)]);
            }
            string Password = sb.ToString();
            return Password;
        }

        public string AutoCreatePassword()
        {
            PasswordGenerator password = new PasswordGenerator();
            return password.GetRandomPassword(8);
        }

        public string EncryptPassWordSha256(string PassWord)
        {
            SHA256 sha256 = new SHA256CryptoServiceProvider();
            string Sha256Password = Convert.ToBase64String(sha256.ComputeHash(Encoding.Default.GetBytes(PassWord)));
            return Sha256Password;
        }
    }
}