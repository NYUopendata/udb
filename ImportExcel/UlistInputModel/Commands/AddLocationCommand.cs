using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.UlistInputModel.Commands
{
    public class AddLocationCommand
    {
        public string Year { get; private set; }
        public string ExternalId { get; private set; }

        public string Name { get; private set; }

        public string AreaId { get; private set; }

        public string Category { get; private set; }

        public string AreaName { get; private set; }

        public string CityId { get; private set; }

        public string CityName { get; private set; }

        public string PostCode { get; private set; }

        public string Distinct { get; private set; }

        public string Address { get; private set; }

        public string AreaPhoneNumber { get; private set; }

        public string PhoneNumber { get; private set; }

        public string Extension { get; private set; }

        public string AreaFaxNumber { get; private set; }

        public string FaxNumber { get; private set; }

        public string FaxExtension { get;private set; }

        public AddLocationCommand()
        {

        }

    }
}
