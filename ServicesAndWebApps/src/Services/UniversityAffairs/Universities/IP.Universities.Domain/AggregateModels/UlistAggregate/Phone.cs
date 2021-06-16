using System;
using IP.Universities.Domain.AggregateModels.Shared;

namespace IP.Universities.Domain.AggregateModels.UlistAggregate
{
    public class Phone : TelephoneNumber
    {
        public static Phone Create(string area, string number, string extension)
            => new Phone(area, number, extension);

        public static Phone NoPhone() => new Phone("無", "無", "無");
        protected Phone(){}

        protected Phone(string area,string number,string extension):base(area,number,extension)
        {
            if(string.IsNullOrEmpty(area))
                throw new ArgumentNullException("Area number cannot be null");
            if(string.IsNullOrEmpty(number))
                throw new ArgumentNullException("Phone number cannot be null");
            if(string.IsNullOrEmpty(extension))
                throw new ArgumentNullException("Extension number cannot be null");
        }
    }
}