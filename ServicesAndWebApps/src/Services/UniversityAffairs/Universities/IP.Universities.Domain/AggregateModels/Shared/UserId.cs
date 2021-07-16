using System.Collections.Generic;
using IP.Infrastructure.Domain.Kernal;

namespace IP.Universities.Domain.AggregateModels.Shared
{
    public class UserId : ValueObject
    {
        public string Value { get; internal set; }

        protected UserId(){}
        public UserId(string value)
        {
            Value = value;
        }

        public static UserId NoUser() => new UserId();
        public static implicit operator string(UserId user) => user.Value;

        protected override IEnumerable<object> GetAtomicValues()
        {
            yield return Value;
        }
    }
}