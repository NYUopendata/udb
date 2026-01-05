using ImportExcel.Kernal;
using ImportExcel.Kernal.Error;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Shared
{
    public enum SystemType
    {
        None,In,Out
    }
    public class Appointment:ValueObject
    {
        public string Value { get; set; }
        public SystemType Type { get; private set; }

        protected Appointment(){}

        internal Appointment(string value,SystemType type)
        {
            Value = value;
            Type = type;
            switch (value)
            {
                case "編制內":
                    Type = SystemType.In;
                    break ;
                case "編制外":
                    Type = SystemType.Out;
                    break;
            }
        }

        public static Appointment FromValue(string value) => new Appointment(value, TransferToType(value));

        public const string OrganizationPattern = "編制外|編制內|(?i)in|(?i)out";

        private static SystemType TransferToType(string value)
        {
            switch (value.ToLower())
            {
                case "編制內":
                    return  SystemType.In;
                case "編制外":
                    return  SystemType.Out;
                case "in":
                    return SystemType.In;
                case "out":
                    return SystemType.Out;
                default:
                    return SystemType.None;
            }
        }

        public IEnumerable<IErrorResult> Validate()
        {
            var result = new List<IErrorResult>();
            if (string.IsNullOrEmpty(Value))
                result.Add(ErrorResult.Validation(nameof(Appointment), "編制內外不可為空"));
            if(!Regex.IsMatch(Value,OrganizationPattern))
                result.Add(ErrorResult.Validation(nameof(Appointment), "編制內無法轉換為正確代碼"));
            return result;
        }

        public static implicit operator SystemType(Appointment organ)=>organ.Type;

        public override IEnumerable<object> GetAtomicValues()
        {
            yield return Value;
            yield return Type;
        }
    }
}
