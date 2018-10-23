using System.Runtime.Serialization;

namespace IP_Web.Models
{
    [DataContract]
    public class UserBase : NamedEntity
    {
        [DataMember]
        public string Email { get; set; }

        public string HashedEmail { get; set; }

        [DataMember]
        public string Url { get; set; }
    }
}