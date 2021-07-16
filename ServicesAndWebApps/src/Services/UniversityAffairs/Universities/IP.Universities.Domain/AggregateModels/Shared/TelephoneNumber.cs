using System.Linq;
using System.Collections.Generic;
using IP.Infrastructure.Domain.Kernal;
using System.Text.RegularExpressions;
using System;

namespace IP.Universities.Domain.AggregateModels.Shared
{
    public class TelephoneNumber : ValueObject
    {
        public string Area { get; private set; }

        public string Number { get; private set; }
        public string Extension { get; private set; }

        protected TelephoneNumber(){}

        public TelephoneNumber(string area,string number,string extension)
        {
            Area = area;
            Number = number;
            Extension = extension;
        }

        public static TelephoneNumber FromString(string area,string number,string extension)
        {
            if(string.IsNullOrEmpty(area))
                throw new ArgumentNullException("Area number cannot be null");
            if(string.IsNullOrEmpty(number))
                throw new ArgumentNullException("Phone number cannot be null");
            if(string.IsNullOrEmpty(extension))
                throw new ArgumentNullException("Extension number cannot be null");
                
            string value = $"{area}{number}";
            string pattern = @"(^((02[235-8]|04[23])\d{7}|(03[2-689]|04[78]|05[2-7]|06[235-79]|(049|07)[2-9]|08[478])\d{6}|(082[2-57-9]|(037|089)[2-9])\d{5}|(0826[6]|0836[2-9])\d{4})$)|無無";
            if(!Regex.IsMatch(value,pattern))
                throw new ArgumentException("Phone number cannot match NCC number format");
            return new TelephoneNumber(area, number, extension);
        }
        
        private static string GenerateContact(string area,string number, string extension)
        {
            if(area.Contains("無")|| number.Contains("無")) return "無";
            string numbers = string.Empty;
            if(number.Length == 7)numbers = $"{number.Substring(0, 3)}-{number.Substring(3, 4)}";
            if(number.Length == 8)numbers = $"{number.Substring(0, 4)}-{number.Substring(4, 4)}";
            if(string.IsNullOrEmpty(extension)||extension.Contains("無"))return $"({area})-{numbers}";
            return $"({area})-{numbers}#{extension}";
        }

        public static implicit operator string(TelephoneNumber phone) => 
            GenerateContact(phone.Area,phone.Number, phone.Extension);

        protected override IEnumerable<object> GetAtomicValues()
        {
            yield return Area;
            yield return Number;
            yield return Extension;
        }
    }
}