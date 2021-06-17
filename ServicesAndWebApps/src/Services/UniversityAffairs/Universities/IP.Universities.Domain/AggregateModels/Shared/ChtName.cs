using System;
using System.Collections.Generic;
using IP.Infrastructure.Domain.Kernal;
using System.Text.RegularExpressions;

namespace IP.Universities.Domain.AggregateModels.Shared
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
            // if(string.IsNullOrEmpty(name))
            //     throw new ArgumentNullException("chinese name cannot be null",nameof(name));
            // Validate(name);
            if(string.IsNullOrEmpty(name))return ChtName.NoChineseName();
            return new ChtName(name);
        }

        public void Validate()
        {
            if(string.IsNullOrEmpty(Value))
                throw new ArgumentNullException("chinese name cannot be null",nameof(ChtName));
            string pattern = @"^[\p{Lo}{Han}]+$";
            if(!Regex.IsMatch(Value,pattern))
                throw new ArgumentException("Chinese Name cannot be have another characters");
        }

        public static ChtName NoChineseName() => new ChtName();

        public static implicit operator string(ChtName cht) => cht.Value;

        protected override IEnumerable<object> GetAtomicValues()
        {
            yield return Value;
        }
    }
}