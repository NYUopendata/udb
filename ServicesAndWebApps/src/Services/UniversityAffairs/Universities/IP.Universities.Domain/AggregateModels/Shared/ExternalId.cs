using System;
using System.Collections.Generic;
using IP.Infrastructure.Domain.Kernal;

namespace IP.Universities.Domain.AggregateModels.Shared
{
    public class ExternalId : ValueObject
    {
        public string Value { get; private set;}

        protected ExternalId(){}

        internal ExternalId(string value)
        {
            Value=value;
        }

        public static ExternalId FromString(string value)
        {
            if(string.IsNullOrEmpty(value))return ExternalId.NoId();
            return new ExternalId(value);
        }

        public static ExternalId NoId() => ExternalId.FromString("-");

        public void Validate()
        {
            if(string.IsNullOrEmpty(Value))
                throw new ArgumentNullException("ExternalId cannot be null");
        }

        public static implicit operator string(ExternalId id) => id.Value;
        protected override IEnumerable<object> GetAtomicValues()
        {
            yield return Value;
        }
    }
}