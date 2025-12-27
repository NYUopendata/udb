using ImportExcel.Kernal;
using ImportExcel.Kernal.Error;
using ImportExcel.OpenDataInputModel;
using ImportExcel.OpenDataInputModel.Shared;
using ImportExcel.Queries;
using ImportExcel.Tool;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.UlistInputModel.Domain
{
    public class BriefHistory:ValueObject
    {
        public string Value { get;private  set; }

        protected BriefHistory() { }

        internal BriefHistory(string value)
        {
            Value = value;
        }

        public static BriefHistory NoHistory() => new BriefHistory();

        public static BriefHistory FromString(string value)
            =>new BriefHistory(value); 

        public IEnumerable<IErrorResult> Validate()
        {
            var errors = new List<IErrorResult>();
            if(string.IsNullOrEmpty(Value))
                errors.Add(ErrorResult.Validation(nameof(BriefHistory), "簡史不可空白"));
            if (!new ValidateTool(Value)
                .HaveChinese()
                .HaveEnglish()
                .HaveSpace()
                .HaveNumber()
                .HaveBracket()
                .HaveSymbol()
                .HaveLatin()
                .Validate())
            {
                errors.Add(ErrorResult.Validation(nameof(BriefHistory),"簡史含有其他不知名符號"));
            }
            return errors;
        }

        public override IEnumerable<object> GetAtomicValues()
        {
            yield return Value;
        }
    }
}
