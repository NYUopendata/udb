using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using IP.Infrastructure.Domain.Kernal;

namespace IP.Universities.Domain.AggregateModels.UlistAggregate
{
    public class AcademicYear : ValueObject
    {
        public int Value { get; private set; }

        internal AcademicYear(int value)
        {
            Value = value;
        }

        public static AcademicYear FromString(string value)
        {
            string pattern = @"^\d{2,3}$";
            if(string.IsNullOrEmpty(value))
                throw new ArgumentNullException("Academic year cannot be null");
            if(!Regex.IsMatch(value,pattern))
                throw new ArgumentException("Academic year must be 2~3 digits integer");
            return new AcademicYear(int.Parse(value));
        }

        public static implicit operator int(AcademicYear year) => year.Value;

        public static implicit operator string(AcademicYear year) => year.Value.ToString();

        protected override IEnumerable<object> GetAtomicValues()
        {
            yield return Value;
        }
    }
}