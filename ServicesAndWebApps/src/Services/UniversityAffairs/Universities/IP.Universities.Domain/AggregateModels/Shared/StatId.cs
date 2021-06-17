using System.Text.RegularExpressions;
using System;
using System.Collections.Generic;
using IP.Infrastructure.Domain.Kernal;
using IP.Universities.Domain.Exceptions;

namespace IP.Universities.Domain.AggregateModels.Shared
{
    internal enum StatIdType
    {
        University,Department
    }
    public class StatId : ValueObject
    {
        public string Value { get; private set; }

        private StatIdType _idType;

        protected StatId(){}
        internal StatId(string statId,StatIdType type)
        {
            Value = statId;
            _idType = type;
        }

        public static StatId University(string id)
            => new StatId(id,StatIdType.University);

        public static StatId Department(string id)
            =>new StatId(id,StatIdType.Department);

        public void Validate()
        {
            if(string.IsNullOrEmpty(Value))
                throw new ArgumentNullException("Stat id must be has value", nameof(StatId));
            string pattern = _idType switch
            {
                StatIdType.University => @"(^[0-9][AR][0-9]{2}$)|(^[0-9]{4}$)",
                StatIdType.Department => @"^\d{6,8}$",
                _ => "",
            };
            if(string.IsNullOrEmpty(pattern))
                throw new ArgumentNullException("Pattern cannot be null", nameof(pattern));

            if(!Regex.IsMatch(Value,pattern))
                throw new ArgumentException("StatId has wrong format");
        }

        public static implicit operator string(StatId statId) => statId.Value;

        protected override IEnumerable<object> GetAtomicValues()
        {
            yield return Value;
        }
    }
}