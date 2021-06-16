using System;
using IP.Universities.Domain.AggregateModels.Shared;

namespace IP.Universities.Domain.AggregateModels.UlistAggregate
{
    public class Fax:TelephoneNumber
    {
        public static Fax Create(string area, string number, string extension)
            => new Fax(area, number, extension);

        public static Fax NoFax() => new Fax("無", "無", "無");
        protected Fax(){}

        protected Fax(string area,string number,string extension):base(area,number,extension)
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