using System;
using System.Collections.Generic;
using IP.Infrastructure.Domain.Kernal;

namespace IP.Universities.Domain.AggregateModels.UlistAggregate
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
            if(string.IsNullOrEmpty(value))
                throw new ArgumentNullException("ExternalId cannot be null");
            return new ExternalId(value);
        }
        protected override IEnumerable<object> GetAtomicValues()
        {
            yield return Value;
        }
    }
}