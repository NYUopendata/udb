using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.Ulist.Contracts
{
    public class AddAreaCommand
    {
        public string ExternalId { get; set; }
        public string StatId { get; set; }
        public string UniversityName { get; set; }
        public string AreaId { get; set; }
        public string AreaName { get; set; }
        public string  AreaType { get; set; }
        public string ThirdDistrict { get; set; }
        public string PostCode { get; set; }
        public string CountyId { get; set; }
        public string  CountyName { get; set; }
        public string Address { get; set; }
        public string Url { get; set; }
        public string AreaPhoneNumber { get; set; }
        public string PhoneNumber { get; set; }
        public string PhoneExtension { get; set; }
        public string AreaFax { get; set; }
        public string AreaFaxNumber { get; set; }
        public string FaxNumber { get; set; }
        public string FaxExtension { get; set; }

        public string LetterDeliveredTo { get; set; }
    }
}
