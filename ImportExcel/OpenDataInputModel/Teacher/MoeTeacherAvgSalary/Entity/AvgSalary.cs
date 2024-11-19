using ImportExcel.Kernal;
using ImportExcel.OpenDataInputModel.Shared;
using ImportExcel.OpenDataInputModel.Teacher.StatTeacherReportStatistics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Teacher.MoeTeacherAvgSalary.Entity
{
    public class AvgSalary : ValueObject
    {
        public ContractRank Rank { get; private set; }
        public string AverageSalary => _averageSalary;
        private string _averageSalary;
        public string AverageRatio => _averageRatio;
        private string _averageRatio;
        public const string SalaryPattern = @"(?<Salary>^\d*(\.\d*)?$)|(?<None>無)";
        public const string RatioPattern = @"(?<NeedCalculate>^0\.\d*$|1\.\d*$)|(?<None>無)|(?<Percent>^[1-9]+\d*(\.\d*)?$)";
        internal AvgSalary(ContractRank rank, string salary, string ratio)
        {
            Rank = rank;
            _averageSalary = salary;
            _averageRatio = ratio;
            if (Validate())
            {
                ConvertSalary();
                ConvertRatio();
            }
        }

        public static AvgSalary CreateNew(ContractRank contractRank, string salary, string ratio)
            => new AvgSalary(contractRank, salary, ratio);

        public bool Validate()
        {
            if (!Regex.IsMatch(AverageSalary, SalaryPattern))
                throw new ArgumentException(nameof(AverageSalary), "支給數額格式錯誤");
            if (!Regex.IsMatch(AverageRatio, RatioPattern))
                throw new ArgumentException(nameof(AverageRatio), "數額相較之比率格式錯誤");
            return true;
        }

        private void ConvertSalary()
        {
            MatchCollection matches = Regex.Matches(_averageSalary, SalaryPattern);
            foreach (Match match in matches)
            {
                var percent = match.Groups["Salary"].ToString();
                if (!string.IsNullOrEmpty(percent))
                    _averageSalary = Math.Round(decimal.Parse(_averageSalary), 0, MidpointRounding.AwayFromZero).ToString("#,0");
            }
        }

        private void ConvertRatio()
        {
            MatchCollection matches = Regex.Matches(_averageRatio, RatioPattern);
            foreach (Match match in matches)
            {
                var percent = match.Groups["NeedCalculate"].ToString();
                if (!string.IsNullOrEmpty(percent))
                    _averageRatio = Math.Round(decimal.Parse(percent) * 100, 2, MidpointRounding.AwayFromZero).ToString();
            }
        }

        public override IEnumerable<object> GetAtomicValues()
        {
            yield return Rank;
            yield return AverageSalary;
            yield return AverageRatio;
        }
    }
}
