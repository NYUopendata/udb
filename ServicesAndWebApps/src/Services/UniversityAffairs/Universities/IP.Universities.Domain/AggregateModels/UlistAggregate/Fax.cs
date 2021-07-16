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

        protected Fax(string area,string number,string extension)
            :base(area, number, extension)
            {
                
            }
    }
}