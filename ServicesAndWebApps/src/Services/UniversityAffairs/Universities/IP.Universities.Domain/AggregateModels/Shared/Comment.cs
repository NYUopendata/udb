using System;
using System.Collections.Generic;
using IP.Infrastructure.Domain.Kernal;

namespace IP.Universities.Domain.AggregateModels.Shared
{
    public class Comment : ValueObject
    {
        public string Value { get; private set; }
        protected Comment(){}

        internal Comment(string value)
        {
            Value = value;
        }

        public static Comment FromString(string value)
        {
            if(string.IsNullOrEmpty(value))
                throw new ArgumentNullException("Comment cannot be null");
            return new Comment(value);
        }

        protected override IEnumerable<object> GetAtomicValues()
        {
            yield return Value;
        }
    }
}