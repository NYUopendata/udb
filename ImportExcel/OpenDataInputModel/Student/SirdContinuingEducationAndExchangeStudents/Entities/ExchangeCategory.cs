using ImportExcel.OpenDataInputModel.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Student.SirdContinuingEducationAndExchangeStudents.Entities
{
    public class ExchangeCategory : ValueObject
    {
        public string Id { get; private set; }
        public string Name { get; private set; }
        protected ExchangeCategory() { }
        internal ExchangeCategory(string id,string name)
        {
            Id = id;
            Name = name;
        }

        public static ExchangeCategory NoCategory() => new ExchangeCategory();

        public static ExchangeCategory FromString(string value)
        {
            string id = Transfer(value);
            return new ExchangeCategory(id, value);
        }

        private static string Transfer(string value)
        {
            string id;
            switch (value)
            {
                case "就讀一學期(含)以上未滿一學年(修讀學分者)":
                    id = "003";
                    break;
                case "就讀一學期(含)以上未滿一學年(未修讀學分者)":
                    id = "004";
                    break;
                case "就讀一學年(含)以上(修讀學分者)":
                    id = "001";
                    break;
                case "就讀一學年(含)以上(未修讀學分者)":
                    id = "002";
                    break;
                case "校方正式簽訂協議之短期研習或遊學團(修讀學分者)(包括寒暑假)":
                    id = "007";
                    break;
                case "校方正式簽訂協議之短期研習或遊學團(未修讀學分者)(包括寒暑假)":
                    id = "008";
                    break;
                case "交流期間超過2個月(含)以上，但未滿一學期(修讀學分者)":
                    id = "005";
                    break;
                case "交流期間超過2個月(含)以上，但未滿一學期(未修讀學分者)":
                    id = "006";
                    break;
                case "其他":
                    id = "010";
                    break;
                case "個人身份選讀生":
                    id = "009";
                    break;
                case "1":
                    id = "001";
                    break;
                case "2":
                    id = "002";
                    break;
                case "3":
                    id = "003";
                    break;
                case "4":
                    id = "004";
                    break;
                case "5":
                    id = "005";
                    break;
                case "6":
                    id = "006";
                    break;
                case "7":
                    id = "007";
                    break;
                case "8":
                    id = "008";
                    break;
                case "9":
                    id = "009";
                    break;
                case "10":
                    id = "010";
                    break;
                default:
                    id = value;
                    break;
            }
            return id;
        }

        public void UpdateId(string id)
        {
            Id = Transfer(id);
        }

        public IEnumerable<ValidationResult> Validate()
        {
            var errors = new List<ValidationResult>();
            if (string.IsNullOrEmpty(Id))
                errors.Add(ValidationResult.CreateNew(nameof(Id), "進修、交流期間為必填欄位"));
            return errors;
        }
        public override IEnumerable<object> GetAtomicValues()
        {
            yield return Id;
            yield return Name;
        }
    }
}
