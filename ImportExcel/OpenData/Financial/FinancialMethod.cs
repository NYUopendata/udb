using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ImportExcel.OpenData.Financial
{
    public static class FinancialMethod
    {
        public static string GetDataSource(string fileName)
        {
            string accounting = @"^財.*(會計處).*";
            string datasource = string.Empty;
            if (Regex.IsMatch(fileName, accounting))
                datasource = "ACCOUNTING";
            return datasource;
        }

        public static string GetYearType(string fileName)
        {
            string publicUniversityPattern = @"^財.*(公{1}).*([校]{1}).*";
            string privateUniversityPattern = @"^財.*(私{1}).*([校]{1}).*";
            string universityType = string.Empty;
            if (Regex.IsMatch(fileName, privateUniversityPattern))
                universityType = "SY";
            if (Regex.IsMatch(fileName, publicUniversityPattern))
                universityType = "FY";
            return universityType;
        }

        public static decimal CalculateIncomePercent(decimal number)
        {
            string havetoTime100 = @"^0[.]\d+";
            string doNotTimes100 = @"^(?!^0)\d{1,3}?\.\d+";
            decimal result = 0;
            if (Regex.IsMatch(number.ToString(), havetoTime100))
                result = TransferToPercent(number, true);
            if (Regex.IsMatch(number.ToString(), doNotTimes100))
                result = TransferToPercent(number);
            return result;
        }

        private static decimal TransferToPercent(decimal number, bool haveTimes = false)
        {
            return Math.Round(haveTimes ? number * 100 : number, 2, MidpointRounding.AwayFromZero);
        }
    }
}
