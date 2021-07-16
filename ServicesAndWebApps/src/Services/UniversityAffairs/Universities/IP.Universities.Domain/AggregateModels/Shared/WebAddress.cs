using System.Text.RegularExpressions;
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
            return new WebAddress(value);
        }

        public static WebAddress NoUrl() => WebAddress.FromString("無");

        public void Validate()
        {
            if(string.IsNullOrEmpty(Value))
                throw new ArgumentNullException("WebAddress cannot be null");
            string pattern = @"(^https?:\/\/(www\.)?[\w]+([\.-]\w+)+([\/\?]\S*)*$)|^無$";
            if(!Regex.IsMatch(Value,pattern))
                throw new ArgumentException("WebAddress cannot match https or http url format");
        }

        public static implicit operator string(WebAddress url) => url.Value;

        protected override IEnumerable<object> GetAtomicValues()
        {
            yield return Value;
        }
    }
}