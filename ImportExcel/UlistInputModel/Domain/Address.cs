using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.UlistInputModel.Domain
{
    public class Address
    {
        public string City { get; private set; }

        public string PostCode { get; private set; }

        public string Distinct { get; private set; }

        public string Detail { get; private set; }
    }
}
