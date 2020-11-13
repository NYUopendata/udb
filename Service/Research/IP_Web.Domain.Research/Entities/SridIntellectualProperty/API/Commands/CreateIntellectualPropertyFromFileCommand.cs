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
    public class CreateIntellectualPropertyFromFileCommand : IRequest<bool>
    {
        [DataMember]
        public string DataSource { get; set; }
        [DataMember]
        public List<IntellectualPropertyDto> IntellectualPropertys => _intellectualPropertys;
        private List<IntellectualPropertyDto> _intellectualPropertys { get; set; }
        public CreateIntellectualPropertyFromFileCommand(string dataSource,List<IntellectualPropertyDto> intellectualPropertys)
        {
            DataSource = dataSource;
            _intellectualPropertys = intellectualPropertys;
        }
    }
}
