using System.Runtime.Serialization;

namespace IP_Web.Models
{
    [DataContract]
    public class NamedEntity : INamedEntity
    {
        [DataMember]
        public string Name { get; set; }

        public string DisplayName { get; set; }
    }
}