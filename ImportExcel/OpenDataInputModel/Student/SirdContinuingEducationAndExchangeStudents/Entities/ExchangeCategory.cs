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

        public static ExchangeCategory FromString(string value)=> Transfer(value);
        //{
        //    string id = Transfer(value);
        //    return new ExchangeCategory(id, value);
        //}

        private static ExchangeCategory Transfer(string value)
        {
            switch (value)
            {
                case "就讀一學期(含)以上未滿一學年(修讀學分者)":
                    return new ExchangeCategory("003", "就讀一學期(含)以上未滿一學年(修讀學分者)");
                case "就讀一學期(含)以上未滿一學年(未修讀學分者)":
                    return new ExchangeCategory("004", "就讀一學期(含)以上未滿一學年(未修讀學分者)");
                case "就讀一學年(含)以上(修讀學分者)":
                    return new ExchangeCategory("001", "就讀一學年(含)以上(修讀學分者)");
                case "就讀一學年(含)以上(未修讀學分者)":
                    return new ExchangeCategory("002", "就讀一學年(含)以上(未修讀學分者)");
                case "校方正式簽訂協議之短期研習或遊學團(修讀學分者)(包括寒暑假)":
                    return new ExchangeCategory("007", "校方正式簽訂協議之短期研習或遊學團(修讀學分者)(包括寒暑假)");
                case "校方正式簽訂協議之短期研習或遊學團(未修讀學分者)(包括寒暑假)":
                    return new ExchangeCategory("008", "校方正式簽訂協議之短期研習或遊學團(未修讀學分者)(包括寒暑假)");
                case "交流期間超過2個月(含)以上，但未滿一學期(修讀學分者)":
                    return new ExchangeCategory("005", "交流期間超過2個月(含)以上，但未滿一學期(修讀學分者)");
                case "交流期間超過2個月(含)以上，但未滿一學期(未修讀學分者)":
                    return new ExchangeCategory("006", "交流期間超過2個月(含)以上，但未滿一學期(未修讀學分者)");
                case "其他":
                    return new ExchangeCategory("010", "其他");
                case "個人身份選讀生":
                    return new ExchangeCategory("009", "個人身份選讀生");
                case "001":
                    return new ExchangeCategory("001", "就讀一學年(含)以上(修讀學分者)");
                case "002":
                    return new ExchangeCategory("002", "就讀一學年(含)以上(未修讀學分者)");
                case "003":
                    return new ExchangeCategory("003", "就讀一學期(含)以上未滿一學年(修讀學分者)");
                case "004":
                    return new ExchangeCategory("004", "就讀一學期(含)以上未滿一學年(未修讀學分者)");
                case "005":
                    return new ExchangeCategory("005", "交流期間超過2個月(含)以上，但未滿一學期(修讀學分者)");
                case "006":
                    return new ExchangeCategory("006", "交流期間超過2個月(含)以上，但未滿一學期(未修讀學分者)");
                case "007":
                    return new ExchangeCategory("007", "校方正式簽訂協議之短期研習或遊學團(修讀學分者)(包括寒暑假)");
                case "008":
                    return new ExchangeCategory("008", "校方正式簽訂協議之短期研習或遊學團(未修讀學分者)(包括寒暑假)");
                case "009":
                    return new ExchangeCategory("009", "個人身份選讀生");
                case "010":
                    return new ExchangeCategory("010", "其他");
                default:
                    return NoCategory();
            }
        }

        public ExchangeCategory UpdateId(string id) => Transfer(id);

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
