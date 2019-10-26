using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Infrastructure.Helper.Validation.Common
{
    public class CommonValidation
    {
        /// <summary>
        /// 學年度格式是否正確
        /// </summary>
        /// <param name="Year">學年度</param>
        /// <param name="Semester">學期</param>
        /// <returns>布林值</returns>
        public static bool IsValidYear(string Year, string Semester)
        {
            bool IsValid = false;
            return IsValid;
        }

        /// <summary>
        /// 學校統計處代碼格式是否正確
        /// </summary>
        /// <param name="ID">學校統計處代碼</param>
        /// <returns></returns>
        public static bool IsValidUniversityId(string ID)
        {
            bool IsValid = false;
            if (string.IsNullOrEmpty(ID))
                return false;

            if (!(ID.Length == 4))
                return IsValid = false;
            return IsValid;
        }

        /// <summary>
        /// 學系統計處代碼是否正確
        /// </summary>
        /// <param name="ID">學系統計處代碼</param>
        /// <returns>布林值</returns>
        public static bool IsValidDepartmentId(string ID)
        {
            bool IsValid = false;
            return IsValid;
        }

        /// <summary>
        /// 電子郵件格式是否正確
        /// </summary>
        /// <param name="Email">電子郵件</param>
        /// <returns>布林值</returns>
        public static bool IsValidEmail(string Email)
        {
            bool IsValid = false;
            if (string.IsNullOrEmpty(Email))
                return false;
            string pattern = @"[a-z0-9!#$%&'*+/=?^_`{|}~-]+(?:\.[a-z0-9!#$%&'*+/=?^_`{|}~-]+)*@(?:[a-z0-9](?:[a-z0-9-]*[a-z0-9])?\.)+[a-z0-9](?:[a-z0-9-]*[a-z0-9])?";
            Regex reg = new Regex(pattern, RegexOptions.Compiled | RegexOptions.IgnoreCase);
            if (!reg.IsMatch(Email))
                return IsValid = false;
            return IsValid;
        }

        /// <summary>
        /// 網址格式是否正確
        /// </summary>
        /// <param name="Website">網址</param>
        /// <returns>布林值</returns>
        public static bool IsValidWebSite(string Website)
        {
            bool IsValid = true;
            string pattern = @"^(http|https|ftp|)\://|[a-zA-Z0-9\-\.]+\.[a-zA-Z](:[a-zA-Z0-9]*)?/?([a-zA-Z0-9\-\._\?\,\'/\\\+&amp;%\$#\=~])*[^\.\,\)\(\s]$";
            Regex reg = new Regex(pattern, RegexOptions.Compiled | RegexOptions.IgnoreCase);
            if (!reg.IsMatch(Website))
                return IsValid = false;
            return IsValid;
        }

        /// <summary>
        /// 電話格式是否符合國家電信編碼計劃
        /// </summary>
        /// <param name="AreaNumber">電話區碼</param>
        /// <param name="Number">電話號碼</param>
        /// <returns>布林值</returns>
        private static bool IsValidPhoneNumber(string AreaNumber, string Number)
        {
            bool IsValid = false;
            if (string.IsNullOrEmpty(AreaNumber) && string.IsNullOrEmpty(Number))
                return IsValid;
            if (!string.IsNullOrEmpty(AreaNumber))
            {
                if (AreaNumber.Contains("無") || Number.Contains("無"))
                    return true;
            }
            if (!string.IsNullOrEmpty(Number))
            {
                if (Number.Contains("無"))
                    return true;
            }
            if (Number.Contains("轉"))
                Number = Number.Substring(0, Number.IndexOf("轉"));
            switch (AreaNumber)
            {
                case "02":
                    if (Number.Replace("-", "").Length == 8) IsValid = true;
                    break;

                case "03":
                    if (Number.Replace("-", "").Length == 7) IsValid = true;
                    break;

                case "037":
                    if (Number.Replace("-", "").Length == 6) IsValid = true;
                    break;

                case "04":
                    if (Number.StartsWith("2") || Number.StartsWith("3"))
                        if (Number.Replace("-", "").Length == 8) IsValid = true;
                    if (Number.StartsWith("7") || Number.StartsWith("8"))
                        if (Number.Replace("-", "").Length == 7) IsValid = true;
                    break;

                case "049":
                    if (Number.Replace("-", "").Length == 7) IsValid = true;
                    break;

                case "05":
                    if (Number.Replace("-", "").Length == 7) IsValid = true;
                    break;

                case "06":
                    if (Number.Replace("-", "").Length == 7) IsValid = true;
                    break;

                case "07":
                    if (Number.Replace("-", "").Length == 7) IsValid = true;
                    break;

                case "089":
                    if (Number.Replace("-", "").Length == 6) IsValid = true;
                    break;

                case "08":
                    if (Number.Replace("-", "").Length == 7) IsValid = true;
                    break;

                case "082":
                    if (Number.Replace("-", "").Length == 6) IsValid = true;
                    break;
            }
            return IsValid;
        }

        /// <summary>
        /// 電話格式是否符合格式；例2-8碼：02-1234-1234、2-7碼：05-111-2345、3-6碼：037-xxx-xxx
        /// 電話格式是否符合國家電信編碼計劃
        /// </summary>
        /// <param name="AreaNumber">電話區碼</param>
        /// <param name="Number">電話號碼</param>
        /// <returns>布林值</returns>
        public static bool IsValidPhoneNumber(string Number)
        {
            bool IsValid = true;
            string pattern = @"0\d{1,2}-\d{3,4}-\d{3,4}";
            if (Number.Contains("轉"))
                Number = Number.Substring(0, Number.IndexOf("轉"));
            Regex reg = new Regex(pattern, RegexOptions.Compiled | RegexOptions.IgnoreCase);
            if (!reg.IsMatch(Number))
                return IsValid = false;
            string[] Numbers = Number.Split('-');
            if (!IsValidPhoneNumber(Numbers[0], string.Format("{0}-{1}", Numbers[1], Numbers[2])))
                return IsValid = false;
            return IsValid;
        }

        /// <summary>
        /// 日期格式是否符合 yyyy/MM/dd
        /// </summary>
        /// <param name="Date">日期</param>
        /// <returns>布林值</returns>
        public static bool IsValidDate(string Date)
        {
            bool IsValid = true;
            DateTime date;
            IsValid = DateTime.TryParseExact(Date, "yyyy/MM/dd", null, DateTimeStyles.None, out date);
            return IsValid;
        }
    }
}