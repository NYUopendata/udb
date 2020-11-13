using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Research.Entities.SridIntellectualProperty.Domain
{
    public class Organize
    {
        public string Id { get; }

        public string Name { get;}
        public decimal Dollar { get; set; }
        public string Comment { get; set; }

        public Organize(string id,string name, decimal dollar) => (Id,Name, Dollar) = (id,name, dollar);

        public Organize(string id,string name, string comment) => (Id,Name, Comment) = (id,name, comment);
    }
}
