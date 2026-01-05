using ImportExcel.Kernal;
using ImportExcel.Kernal.Error;
using ImportExcel.OpenDataInputModel.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Shared
{
    public class TeacherType:ValueObject
    {
        public string  Value { get; private set; }
        public string Id { get; private set; }

        protected TeacherType() { }

        internal TeacherType(string value,string id)
        {
            Value = value;
            Id = id;
        }

        public static TeacherType FromValue(string value) => new TeacherType(value,TransferToId(value));

        public  const string TeacherTypePattern= "(?i)normal|(?i)Technical|(?i)Project|(?i)TechnicalTeacher|(?i)Other|一般教師|專業技術人員|專案教學人員|專業技術教師|其他教師";

        private static string TransferToId(string value)
        {
            //一般教師：Normal
            //專業技術人員：Technical
            //專案教學人員：Project
            //專業技術教師：TechnicalTeacher
            //其他教師：Other

            switch (value)
            {
                case "一般教師":
                    return "Normal";
                case "專業技術人員":
                    return "Technical";
                case "專業技術教師":
                    return "TechnicalTeacher";
                case "專案教學人員":
                    return "Project";
                case "其他教師":
                    return "Other";
                default:
                    return string.Empty;
            }

        }

        public IEnumerable<IErrorResult> Validate()
        {
            var result = new List<IErrorResult>();
            if (string.IsNullOrEmpty(Value))
                result.Add(ErrorResult.Validation(nameof(TeacherType), "教師類別不可為空"));
            if(!Regex.IsMatch(Value,TeacherTypePattern))
                result.Add(ErrorResult.Validation(nameof(TeacherType), "教師類別無法轉換為正確代碼"));
            return result;
        }

        public static implicit operator string(TeacherType type) => type.Value;
        public override IEnumerable<object> GetAtomicValues()
        {
            yield return Id;
            yield return Value;
        }
    }
}
