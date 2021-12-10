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
    public class Organization:ValueObject
    {
        public string Value { get; set; }
        public SystemType Type { get; private set; }

        protected Organization(){}

        internal Organization(string value,SystemType type)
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

        public static Organization FromValue(string value) => new Organization(value, TransferToType(value));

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

        public IEnumerable<ValidationResult> Validate()
        {
            var result = new List<ValidationResult>();
            if (string.IsNullOrEmpty(Value))
                result.Add(ValidationResult.CreateNew(nameof(Organization), "編制內外不可為空"));
            if(!Regex.IsMatch(Value,OrganizationPattern))
                result.Add(ValidationResult.CreateNew(nameof(Organization), "編制內無法轉換為正確代碼"));
            return result;
        }

        public static implicit operator SystemType(Organization organ)=>organ.Type;

        public override IEnumerable<object> GetAtomicValues()
        {
            yield return Value;
            yield return Type;
        }
    }
}
