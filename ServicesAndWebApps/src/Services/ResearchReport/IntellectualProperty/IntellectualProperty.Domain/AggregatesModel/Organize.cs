using System.Collections.Generic;
using IntellectualProperty.Domain.SeedWork;

namespace IntellectualProperty.Domain.AggregatesModel
{
    public class Organize:ValueObject
    {
        public string Id { get; }
        public string Name { get;}
        public decimal Dollar { get; set; }
        public string Comment { get; set; }

        public Organize()
        {
            
        }

        public Organize(string id,string name, decimal dollar) => (Id,Name, Dollar) = (id,name, dollar);

        public Organize(string id,string name, string comment) => (Id,Name, Comment) = (id,name, comment);

        protected override IEnumerable<object> GetAtomicValues()
        {
            yield return Id;
            yield return Name;
            yield return Dollar;
            yield return Comment;
        }
    }
}