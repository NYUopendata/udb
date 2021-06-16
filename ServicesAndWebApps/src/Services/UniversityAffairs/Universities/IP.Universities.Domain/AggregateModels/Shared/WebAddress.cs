using System;
using System.Collections.Generic;
using IP.Infrastructure.Domain.Kernal;

namespace IP.Universities.Domain.AggregateModels.Shared
{
    public class WebAddress : ValueObject
    {
        public string Value{ get; private set; }

        internal WebAddress(string value)
        {
            Value = value;
        }

        public static WebAddress FromString(string value)
        {
            if(string.IsNullOrEmpty(value))
                throw new ArgumentNullException("WebAddress cannot be null");
            return new WebAddress(value);
        }

        protected override IEnumerable<object> GetAtomicValues()
        {
            yield return Value;
        }
    }
}