using System.Collections.Generic;

namespace IntellectualProperty.API.Application.Model
{
    public class IntellectualPropertyDto
    {
        public string Year { get; private set; }
        public string DataSource { get; private set; }
        public string UniversityId { get; private set; }
        public string UniversityName { get; private set; }
        public string Kind { get; private set; }
        public IReadOnlyCollection<OrganizeItemDto> OrganizeList => _organizeItems.AsReadOnly();
        private List<OrganizeItemDto> _organizeItems { get;  set; }

        public IntellectualPropertyDto(string year,string dataSource, string universityId,string universityName,string kind, List<OrganizeItemDto> organizeItems)
        {
            Year = year;
            DataSource = dataSource;
            UniversityId = universityId;
            UniversityName = universityName;
            Kind = kind;
            _organizeItems = organizeItems;
        }
    }
}