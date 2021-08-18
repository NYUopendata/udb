using ImportExcel.OpenDataInputModel.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.UlistInputModel.Domain
{
    public class Address
    {
        public string City { get; private set; }

        public string PostCode { get; private set; }

        public string Distinct { get; private set; }

        public string Detail { get; private set; }

        public Address()
        {

        }

        internal Address(string city, string postCode, string distinct, string detail)
        {
            City = city;
            PostCode = postCode;
            Distinct = distinct;
            Detail = detail;
        }

        public static Address FromString(string city, string postCode, string distinct, string detail)
            => new Address(city, postCode, distinct, detail);

        public  IEnumerable<ValidationResult> Validate()
        {
            var errors = new List<ValidationResult>();
            if (string.IsNullOrEmpty(City))
                errors.Add(ValidationResult.CreateNew(nameof(City), "縣市別代碼不可為空"));
            if (string.IsNullOrEmpty(PostCode))
                errors.Add(ValidationResult.CreateNew(nameof(PostCode), "郵遞區號不可為空"));
            if (string.IsNullOrEmpty(Distinct))
                errors.Add(ValidationResult.CreateNew(nameof(Distinct), "鄉、鎮、市、區"));
            if (string.IsNullOrEmpty(Detail))
                errors.Add(ValidationResult.CreateNew(nameof(Detail), "地址不可為空"));
            return errors;
        }
    }
}
