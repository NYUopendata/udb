using IP_Web.Domain.Research.Entities.SridIntellectualProperty.API.Model;
using IP_Web.Domain.Research.Kernal.Event;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Research.Entities.SridIntellectualProperty.API.Commands
{
    [DataContract]
    public class CreateIntellectualPropertyCommand : IRequest<bool>
    {
        [DataMember]
        public string Year { get; private set; }
        [DataMember]
        public string DataSource { get; private set; }
        [DataMember]
        public string UniversityId { get; private set; }
        [DataMember]
        public string UniversityName { get; private set; }
        [DataMember]
        public string Kind { get; private set; }
        [DataMember]
        public IReadOnlyCollection<OrganizeItemDto> OrganizeList => _organizeItems.AsReadOnly();
        private List<OrganizeItemDto> _organizeItems { get; set; }

        public CreateIntellectualPropertyCommand(string year,string dataSource, string universityId,string universityName,string kind,List<OrganizeItemDto> organizeItems)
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
