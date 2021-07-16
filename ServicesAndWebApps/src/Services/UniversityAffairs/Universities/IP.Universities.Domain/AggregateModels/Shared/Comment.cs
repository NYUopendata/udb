using System.Text.RegularExpressions;
using System;
using System.Collections.Generic;
using IP.Infrastructure.Domain.Kernal;

namespace IP.Universities.Domain.AggregateModels.Shared
{
    public class Comment : ValueObject
    {
        public string Value { get; private set; }

        public int Limit { get; private set; }

        private const int _limit = 35;
        protected Comment(){}

        internal Comment(string value,int limit=_limit)
        {
            Value = value;
            Limit = limit;
        }

        public static Comment FromString(string value,int limlit=_limit)=>
             new Comment(value,limlit);

        public void Validate()
        {
            if(string.IsNullOrEmpty(Value))
                throw new ArgumentNullException("Comment cannot be null");
            if(Limit<0)
                throw new ArgumentOutOfRangeException("Limit cannot be less then 0");
            if(Value.Length>Limit)
                throw new ArgumentOutOfRangeException("Comment cannot be over limit length");
            string pattern = "[?]";
            if(Regex.IsMatch(Value,pattern))
                throw new ArgumentException("Comment contain invalid charaters");
        }

        public static implicit operator string(Comment content) => content.Value;

        public static Comment NoComment() => Comment.FromString("無");

        protected override IEnumerable<object> GetAtomicValues()
        {
            yield return Value;
        }
    }
}