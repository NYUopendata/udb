using System;
using System.Security.Cryptography.X509Certificates;
using System.Collections.Generic;
using IP.Infrastructure.Domain.Kernal;
using System.Text.RegularExpressions;

namespace IP.Universities.Domain.AggregateModels.UniversityAggregate.DomainPrimitives
{
    public class ChtName : ValueObject
    {
        public string Value { get; private set; }

        protected ChtName() { }
        internal ChtName(string value)
        {
            Value = value;
        }

        public static ChtName FromString(string name)
        {
            if(string.IsNullOrEmpty(name))
                throw new ArgumentNullException("chinese name cannot be null",nameof(name));
            Validate(name);
            return new ChtName(name);
        }

        private static void Validate(string value)
        {
            string pattern = @"^[\p{Lo}{Han}]+$";
            if(!Regex.IsMatch(value,pattern))
                throw new ArgumentException("Chinese Name cannot be have another characters");
        }

        public static implicit operator string(ChtName cht) => cht.Value;

        protected override IEnumerable<object> GetAtomicValues()
        {
            yield return Value;
        }
    }
}