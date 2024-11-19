using ImportExcel.Kernal;
using ImportExcel.OpenDataInputModel;
using ImportExcel.UlistInputModel.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.UlistInputModel
{
    public class Contact : ValueObject
    {
        public Telecom Phone { get; private set; }
        public Telecom Fax { get; private set; }
        public string Email { get; private set; }

        protected Contact()
        {
        }

        internal Contact(string areaPhone, string phone, string phoneExtension, string areaFax, string fax, string faxExtension, string email)
        {
            Phone = Telecom.FromString(areaPhone, phone, phoneExtension);
            Fax = Telecom.FromString(areaFax, fax, faxExtension);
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
            if (AreaNumber.Contains("無") || Number.Contains("無"))
                return true;
            if (Number.Contains("轉"))
                Number = Number.Substring(0, Number.IndexOf("轉"));
            return Telecom.IsCorrectFormat(AreaNumber, Number);
        }

        public override IEnumerable<object> GetAtomicValues()
        {
            yield return Phone.AreaNumber;
            yield return Phone.Number;
            yield return Phone.Extension;
            yield return Fax.AreaNumber;
            yield return Fax.Number;
            yield return Fax.Extension;
            yield return Email;
        }
    }
}