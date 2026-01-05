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
    public class AgeGroup : ValueObject
    {
        public int Id { get; private set; }
        public string  Value { get; private set; }
        protected AgeGroup() { }

        internal AgeGroup(string value,int id)
        {
            Id = id;
            Value = value;
        }

        public static AgeGroup FromValue(string value) => new AgeGroup(value, TransferToId(value));

        private static int TransferToId(string value)
        {
            switch (value)
            {
                case "未滿25歲":
                   return  2500;
                case "25歲至未滿30歲":
                    return 2530;
                case "30歲至未滿35歲":
                    return 3035;
                case "35歲至未滿40歲":
                    return 3540;
                case "40歲至未滿45歲":
                    return 4045;
                case "45歲至未滿50歲":
                    return 4550;
                case "50歲至未滿55歲":
                    return 5055;
                case "55歲至未滿60歲":
                    return 5560;
                case "60歲至未滿65歲":
                    return 6065;
                case "65歲以上":
                    return 6500;
                default:
                    return 0;
            }
        }

        public IEnumerable<IErrorResult> Validate()
        {
            var result = new List<IErrorResult>();
            if (string.IsNullOrEmpty(Value))
                result.Add(ErrorResult.Validation(nameof(AgeGroup), "年齡組不可為空"));
            if(!string.IsNullOrEmpty(Value) && Id ==0)
                result.Add(ErrorResult.Validation(nameof(AgeGroup), "年齡組無法轉換為正確代碼"));
            return result;
        }

        public override IEnumerable<object> GetAtomicValues()
        {
            yield return Id;
            yield return Value;
        }
    }
}
