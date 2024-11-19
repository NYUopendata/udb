using ImportExcel.Kernal.Error;
using ImportExcel.OpenDataInputModel.Shared;
using ImportExcel.Report;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Research.SirdSpinOutAndCooperative.Entity
{
    public sealed class SirdSpinOutAndCooperativeInfo : ReportRow
    {
        public string Id => $"{Year.Value}-MOE-r6-{University.Id}-{Category}";
        public int SerialNumber { get; }
        public AcademicYear Year { get; }
        public UniversityInfo University { get; }
        public int Category { get; }
        public Count Count { get; }
        public Currency Investment { get; set; }
        public Currency FeedbackFund { get; set; }
        public IEnumerable<SirdSpinOutAndCooperativeEmployee> Employees => _employees.AsReadOnly();
        private readonly List<SirdSpinOutAndCooperativeEmployee> _employees;

        internal SirdSpinOutAndCooperativeInfo()
        {
        }

        internal SirdSpinOutAndCooperativeInfo(int index, AcademicYear year, UniversityInfo university, int category, Count count, decimal investment, decimal feedbackFund) : base(index)
        {
            SerialNumber = 1;
            Year = year;
            University = university;
            Category = category;
            Count = count;
            Investment = investment;
            FeedbackFund = feedbackFund;
            _employees = new List<SirdSpinOutAndCooperativeEmployee>();
        }

        public static SirdSpinOutAndCooperativeInfo CreateNew(int index, AcademicYear year, UniversityInfo university, int category, Count count, Currency investment, Currency feedbackFund)
                => new SirdSpinOutAndCooperativeInfo(index, year, university, category, count, investment, feedbackFund);

        public void AddEmployee(string employees, string value)
        {
            var employee = SirdSpinOutAndCooperativeEmployee.CreateNew(employees, value);
            _employees.Add(employee);
        }

        public override void Validate()
        {
            if (Count < 0)
                AddError(ErrorResult.Validation(nameof(Count), "企業數小於0"));
            if (Investment < 0)
                AddError(ErrorResult.Validation(nameof(Investment), "學校資源投入總金額小於0"));
            if (FeedbackFund < 0)
                AddError(ErrorResult.Validation(nameof(Investment), "回饋金額小於0"));
            foreach (var employee in _employees)
            {
                if (string.IsNullOrEmpty(employee.Employees))
                    AddError(ErrorResult.Validation(nameof(Employees), $"第{RowIndex}資料列，組成人員錯誤格式"));
                if (employee.Count < 0)
                    AddError(ErrorResult.Validation(nameof(employee.Count), $"{RowIndex}資料列,人數需大於0"));
            }
        }

        public override IEnumerable<object> GetAtomicValues()
        {
            yield return Id;
            yield return SerialNumber;
            yield return Year;
            yield return University;
            yield return Category;
            yield return Count;
            yield return Investment;
            yield return FeedbackFund;
            yield return Employees;
        }
    }
}