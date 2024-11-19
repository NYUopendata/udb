using ImportExcel.Kernal;
using ImportExcel.Kernal.Error;
using ImportExcel.OpenDataInputModel.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Teacher.StatTeacherReportStatistics
{
    public class Education : ValueObject
    {
        public string Value { get; private set; }

        public string Id { get; private set; }

        protected Education() { }

        internal Education(string value,string id)
        {
            Value = value;
            Id = id;
        }

        public static Education FromValue(string value) => new Education(value, TransferToId(value));

        private static string TransferToId(string value)
        {
            //博士
            //碩士
            //學士
            //副學士
            //其他

            switch (value)
            {
                case "博士":
                    return "D";
                case "碩士":
                    return "M";
                case "學士":
                    return "B";
                case "副學士":
                    return "B1";
                case "其他":
                    return "O";
                default:
                    return string.Empty;
            }
        }

        public IEnumerable<IErrorResult> Validate()
        {
            var result = new List<IErrorResult>();
            if (string.IsNullOrEmpty(Value))
                result.Add(ErrorResult.Validation(nameof(Education), "學歷別不可為空"));
            if (!string.IsNullOrEmpty(Value) && string.IsNullOrEmpty(Id))
                result.Add(ErrorResult.Validation(nameof(Education), "學歷別無法轉換為正確代碼"));
            return result;
        }

        public static implicit operator string (Education edu) =>edu.Value;

        public override IEnumerable<object> GetAtomicValues()
        {
            yield return Id;
            yield return Value;
        }
    }
}
