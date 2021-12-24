using ImportExcel.OpenDataInputModel;
using ImportExcel.UlistInputModel.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.UlistInputModel
{
    public class Contact:ValueObject
    {
        public Telecom Phone { get; private set; }
        public Telecom Fax { get; private set; }
        public string  Email { get; private  set; }

        protected Contact()
        {

        }

        internal Contact(string areaPhone, string phone, string phoneExtension, string areaFax, string fax, string faxExtension, string email)
        {
            Phone = Telecom.FromString(areaPhone, phone,phoneExtension);
            Fax = Telecom.FromString(areaFax,fax,faxExtension);
            Email = email;
        }

        public static Contact FromString(string areaPhone, string phone, string phoneExtension, string areaFax, string fax, string faxExtension, string email)
            => new Contact(areaPhone, phone, phoneExtension, areaFax, fax, faxExtension, email);

        public bool CheckPhone() => CheckNumber(Phone.AreaNumber, Phone.Number);

        public bool CheckFax() => CheckNumber(Fax.AreaNumber, Fax.Number);

        public static bool CheckNumber(string AreaNumber, string Number)
        {
            bool Format = false;
            if (string.IsNullOrEmpty(AreaNumber) && string.IsNullOrEmpty(Number))
                return Format;
            if (!string.IsNullOrEmpty(AreaNumber))
            {
                if (AreaNumber.Contains("無") || Number.Contains("無"))
                    return true;
            }
            if (!string.IsNullOrEmpty(Number))
            {
                if (Number.Contains("無"))
                    return true;
            }
            if (Number.Contains("轉"))
                Number = Number.Substring(0, Number.IndexOf("轉"));
            switch (AreaNumber)
            {
                case "02":
                    if (Number.Replace("-", "").Length == 8) Format = true;
                    break;

                case "03":
                    if (Number.Replace("-", "").Length == 7) Format = true;
                    break;

                case "037":
                    if (Number.Replace("-", "").Length == 6) Format = true;
                    break;

                case "04":
                    if (Number.StartsWith("2") || Number.StartsWith("3"))
                        if (Number.Replace("-", "").Length == 8) Format = true;
                    if (Number.StartsWith("7") || Number.StartsWith("8"))
                        if (Number.Replace("-", "").Length == 7) Format = true;
                    break;

                case "049":
                    if (Number.Replace("-", "").Length == 7) Format = true;
                    break;

                case "05":
                    if (Number.Replace("-", "").Length == 7) Format = true;
                    break;

                case "06":
                    if (Number.Replace("-", "").Length == 7) Format = true;
                    break;

                case "07":
                    if (Number.Replace("-", "").Length == 7) Format = true;
                    break;

                case "089":
                    if (Number.Replace("-", "").Length == 6) Format = true;
                    break;

                case "08":
                    if (Number.Replace("-", "").Length == 7) Format = true;
                    break;

                case "082":
                    if (Number.Replace("-", "").Length == 6) Format = true;
                    break;

                case "083":
                    if (Number.Replace("-", "").Length == 6) Format = true;
                    break;
            }
            return Format;
        }

        public override IEnumerable<object> GetAtomicValues()
        {
            yield return Phone.AreaNumber;
            yield return Phone.Number;
            yield return Phone.Extension;
            yield return Fax.AreaNumber;
            yield return Fax.Number;
            yield return Fax.Extension ;
            yield return Email;
        }
    }
}
