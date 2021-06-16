using System.Text.RegularExpressions;
using System;
using System.Collections.Generic;
using IP.Infrastructure.Domain.Kernal;
using IP.Universities.Domain.Exceptions;

namespace IP.Universities.Domain.AggregateModels.UniversityAggregate.DomainPrimitives
{
    public enum StatType
    {
        University,Department
    }
    public class StatId : ValueObject
    {
        public string Value { get; private set; }

        protected StatId(){}
        internal StatId(string statId)
        {
            Value = statId;
        }

        public static StatId University(string id)
        {
            string pattern = @"(^[0-9][AR][0-9]{2}$)|(^[0-9]{4}$)";
            Validate(id,pattern);
            return new StatId(id);
        }

        public static StatId Department(string id)
        {
            string pattern = @"^\d{6,8}$";
            Validate(id,pattern);
            return new StatId(id);
        }

        private static void Validate(string id,string pattern)
        {
            if(string.IsNullOrEmpty(id))
                throw new ArgumentNullException("Stat id must be has value", nameof(id));
            if(string.IsNullOrEmpty(pattern))
                throw new ArgumentNullException("pattern cannot be null", nameof(id));
            if(!Regex.IsMatch(id,pattern))
                throw new ArgumentException("StatId has wrong format");
        }

        public static implicit operator string(StatId statId) => statId.Value;

        protected override IEnumerable<object> GetAtomicValues()
        {
            yield return Value;
        }
    }
}