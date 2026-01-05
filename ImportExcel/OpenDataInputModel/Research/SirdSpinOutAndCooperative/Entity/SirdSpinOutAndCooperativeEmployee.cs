using ImportExcel.Kernal.Error;
using ImportExcel.OpenDataInputModel.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Research.SirdSpinOutAndCooperative.Entity
{
    public struct SirdSpinOutAndCooperativeEmployee
    {
        public int SerialNumber { get; }
        public string Employees { get; }
        public Count Count { get; }

        internal SirdSpinOutAndCooperativeEmployee(int serialNumber, string empoyees, Count count)
        {
            SerialNumber = serialNumber;
            Employees = empoyees;
            Count = count;
        }

        public static SirdSpinOutAndCooperativeEmployee CreateNew(string employees, string value)
        {
            string type = string.Empty;
            if (employees.Contains("專任教師兼職"))
                type = "part-time";
            if (employees.Contains("專任教師借調"))
                type = "secondment";
            if (employees.Contains("在學學生"))
                type = "undergraduate";
            if (employees.Contains("近5年畢業學生"))
                type = "graduate";
            return new SirdSpinOutAndCooperativeEmployee(1, type, Count.FromString(value));
        }

        public bool IsValid()
        {
            var errors = new List<IErrorResult>();
            if (string.IsNullOrEmpty(Employees))
                errors.Add(ErrorResult.Validation(nameof(Employees), "組成人員錯誤格式"));
            if (Count < 0)
                errors.Add(ErrorResult.Validation(nameof(Count), "人數需大於0"));
            return errors.Count > 0 ? false : true;
        }
    }
}