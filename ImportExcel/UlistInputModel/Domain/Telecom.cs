using ImportExcel.OpenDataInputModel.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.UlistInputModel.Domain
{
    public class Telecom
    {
        public string AreaNumber { get; private set; }

        public string Number { get; private set; }

        public string Extension { get; private set; }

        public Telecom()
        {

        }

        internal Telecom(string areaNumber,string number,string extension)
        {
            AreaNumber = areaNumber;
            Number = number;
            Extension = extension;
        }

        public static Telecom FromString(string areaNumber, string number, string extension)
            => new Telecom(areaNumber, number, extension);

        public IEnumerable<ValidationResult> Validate()
        {
            var errors = new List<ValidationResult>();
            if (string.IsNullOrEmpty(AreaNumber))
                errors.Add(ValidationResult.CreateNew(nameof(AreaNumber), "區域號碼不可為空"));
            if (string.IsNullOrEmpty(Number))
                errors.Add(ValidationResult.CreateNew(nameof(Number), "電話號碼不可為空"));
            if (string.IsNullOrEmpty(Extension))
                errors.Add(ValidationResult.CreateNew(nameof(Extension), "分機不可為空"));
            return errors;
        }

    }
}
