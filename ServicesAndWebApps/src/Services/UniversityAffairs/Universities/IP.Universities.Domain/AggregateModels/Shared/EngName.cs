using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using IP.Infrastructure.Domain.Kernal;

namespace IP.Universities.Domain.AggregateModels.UniversityAggregate.DomainPrimitives
{
    public class EngName : ValueObject
    {
        public string Value { get; private set; }
        
        protected EngName(){}

        internal EngName(string name)
        {
            Value = name;
        }

        public static EngName FromString(string name)
        {
            if(string.IsNullOrEmpty(name))
                throw new ArgumentNullException("English name cannot be null", nameof(name));
            Validate(name);
            return new EngName(name);
        }

        public static EngName NoName() => EngName.FromString("-");

        private static void Validate(string value)
        {
            string pattern = @"^[a-zA-Z0-9_\s&()（）,，’'\-.;\/、]+$";
            if(!Regex.IsMatch(value,pattern))
                throw new ArgumentException("English Name cannot be have another characters");
        }

        public static implicit operator string(EngName eng) => eng.Value;

        protected override IEnumerable<object> GetAtomicValues()
        {
            yield return Value;
        }
    }
}