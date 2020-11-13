using System.Collections.Generic;
using System.Runtime.Serialization;
using IntellectualProperty.API.Application.Model;
using IntellectualProperty.Domain.SeedWork.Event;

namespace IntellectualProperty.API.Application.Commands
{
    [DataContract]
    public class CreateIntellectualPropertyCommand : IRequest<bool>
    {
        [DataMember]
        public string DataSource { get; set; }

        [DataMember]
        public List<IntellectualPropertyDto> IntellectualProperties => _intellectualProperties;

        private List<IntellectualPropertyDto> _intellectualProperties { get; set; }
        public CreateIntellectualPropertyCommand(string dataSource,List<IntellectualPropertyDto> intellectualProperties)
        {
            DataSource = dataSource;
            _intellectualProperties = intellectualProperties;
        }
    }
}