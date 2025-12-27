using ImportExcel.Kernal;
using ImportExcel.OpenDataInputModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.UlistInputModel.Domain
{
    public class UniversityType : ValueObject
    {
        public string Id { get; private  set; }
        public string Type { get; private set; }
        public string Value { get;private set; }

        protected UniversityType()
        {

        }

        internal UniversityType(string value)
        {
            switch (value)
            {
                case "一般大學":
                    (Id, Type) = ("HE", "Regular");
                    break;
                case "宗教研修學院":
                    (Id, Type) = ("HE", "Religion");
                    break;
                case "空中大學":
                    (Id, Type) = ("HE", "Open");
                    break;
                case "科技大學":
                    (Id, Type) = ("TVE", "University");
                    break;
                case "技術學院":
                    (Id, Type) = ("TVE", "TechnicalCollege");
                    break;
                case "專科學校":
                    (Id, Type) = ("TVE", "JuniorCollege");
                    break;
            }
            Value = value;
        }

        public static UniversityType FromString(string value)
            => new UniversityType(value);

        public const string PATTERN = @"(?<regular>一般大學)|(?<religion>宗教研修學院)|(?<open>空中大學)|(?<university>科技大學)|(?<college>技術學院)|(?<junior>專科學校)";

        public override IEnumerable<object> GetAtomicValues()
        {
            yield return Id;
            yield return Value;
        }
    }
}
