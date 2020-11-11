using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Research.Entity.SirdResearchAuthorization.Domain
{
    public class SirdResearchAuthorization
    {
        public string Year { get; private set; }
        public string ResearchAuthKey { get; set; }
        public int ResearchAuthSerialKey { get; set; }
        public string DataSource { get; set; }

        public string UniversityId { get; private set; }

        public string UniversityName { get; private set; }

        public string UniversityKey { get; set; }

        public IReadOnlyCollection<AuthorizationItem> AuthorizationItems=> authorizationItems.AsReadOnly();
        private List<AuthorizationItem> authorizationItems { get; set; }

        public SirdResearchAuthorization()
        {
            authorizationItems = new List<AuthorizationItem>();
        }

        public SirdResearchAuthorization(string year,string universityId,string univsersityName, @AuthorizationItem item=null):this()
        {
            Year = year;
            UniversityId = universityId;
            UniversityName = univsersityName;
            if (item != null)
                AddAuthorizationItem(item);
        }

        public void AddAuthorizationItem(string investigate,int count)
        {
            AddAuthorizationItem(new AuthorizationItem(investigate,count));
        }

        public void AddAuthorizationItem(AuthorizationItem data)
        {
            if(!authorizationItems.Any(x =>x.Investigate== data.Investigate&&x.Item== data.Item))
            {
                authorizationItems.Add(data);
            }
        }
    }
}
