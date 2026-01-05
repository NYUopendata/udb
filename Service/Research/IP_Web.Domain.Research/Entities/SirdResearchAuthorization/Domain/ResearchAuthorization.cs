using System.Collections.Generic;
using System.Linq;

namespace IP_Web.Domain.Research.Entities.SirdResearchAuthorization.Domain
{
    /// <summary>
    /// 專利、新品種、授權件數表
    /// </summary>
    public class ResearchAuthorization
    {
        public string Year { get; private set; }
        public string ResearchAuthKey { get; set; }
        public int ResearchAuthSerialKey { get; set; }
        public string DataSource { get; set; }
        public string UniversityKey { get; set; }

        public string UniversityId { get; private set; }

        public string UniversityName { get; private set; }

        public string RepresentativeUnit{ get; private set; }

        public IReadOnlyCollection<AuthorizationItem> AuthorizationItems=> authorizationItems.AsReadOnly();
        private List<AuthorizationItem> authorizationItems { get; set; }

        public ResearchAuthorization()
        {
            authorizationItems = new List<AuthorizationItem>();
        }

        public ResearchAuthorization(string year,string universityId,string univsersityName,string representativeUnit, @AuthorizationItem item=null):this()
        {
            Year = year;
            UniversityId = universityId;
            UniversityName = univsersityName;
            RepresentativeUnit = representativeUnit;
            if (item != null)
                AddAuthorizationItem(item);
        }

        public static AuthorizationItem CreateAuthorizationItem(string investigate, string count)
        {
            int.TryParse(count, out int parseCount);
            return new AuthorizationItem(investigate, parseCount);
        }

        public void AddAuthorizationItem(string investigate,string count)
        {
            AddAuthorizationItem(CreateAuthorizationItem(investigate,count));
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
