using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Research.Entities.SridIntellectualProperty.API.Model
{
    public class IntellectualPropertyDto
    {
        public string Year { get; private set; }
        public string DataSource { get; private set; }
        public string UniversityId { get; private set; }
        public string UniversityName { get; private set; }
        public string Kind { get; private set; }

        public string RepresentativeUnit { get; private set; }
        public IReadOnlyCollection<OrganizeItemDto> OrganizeList => _organizeItems.AsReadOnly();
        private List<OrganizeItemDto> _organizeItems { get;  set; }

        public IntellectualPropertyDto(string year,string dataSource, string universityId,string universityName,string kind, string unit,List<OrganizeItemDto> organizeItems)
        {
            Year = year;
            DataSource = dataSource;
            UniversityId = universityId;
            UniversityName = universityName;
            Kind = kind;
            RepresentativeUnit = unit;
            _organizeItems = organizeItems;
        }
    }
}
