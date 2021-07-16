using ImportExcel.OpenDataInputModel.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.UlistInputModel.Domain.Entities
{
    public class Location
    {
        public string Id { get; private set; }

        public string Name { get; private set; }

        public LocationCategory Category {get;private set;}

        public Address Address { get; private set; }

        public Phone Phone { get; private set; }

        public Fax Fax { get; private set; }

        public YesOrNo IsDelivered { get; private set; }
    }
}
