using ImportExcel.OpenDataInputModel.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Teacher.StatTeacherReportStatistics
{
    public class ContractRank : ValueObject
    {
        public string Id { get; private set; }

        public string Value { get;private set; }

        protected ContractRank() { }

        internal ContractRank(string id,string value)
        {
            Id = id;
            Value = value;
        }

        public static ContractRank FromValue(string value) => new ContractRank(TransferToId(value),value);

        private static string TransferToId(string value)
        {
            //教授：PROF
            //副教授：AP
            //助理教授：ASST_PROF
            //講師：INSTRUCTOR

            switch (value)
            {
                case "教授":
                    return "C";
                case "副教授":
                    return "AP";
                case "助理教授":
                    return "Asst Prof";
                case "講師":
                    return "Instructor";
                case "教官":
                    return "Military Instructor";
                case "護理教師":
                    return "Nursing Teacher";
                case "護理臨床指導教師":
                    return "Clinical Preceptors";
                case "運動教練":
                    return "Coach";
                case "助教":
                    return "Teaching Assistant";
                default:
                    return string.Empty;
            }
        }

        public IEnumerable<ValidationResult> Validate()
        {
            var result = new List<ValidationResult>();
            if (string.IsNullOrEmpty(Value))
                result.Add(ValidationResult.CreateNew(nameof(ContractRank), "聘書職級不可為空"));
            if (!string.IsNullOrEmpty(Value) && string.IsNullOrEmpty(Id))
                result.Add(ValidationResult.CreateNew(nameof(ContractRank), "聘書職級無法轉換為正確代碼"));
            return result;
        }

        public override IEnumerable<object> GetAtomicValues()
        {
            yield return Id;
            yield return Value;
        }
    }
}
