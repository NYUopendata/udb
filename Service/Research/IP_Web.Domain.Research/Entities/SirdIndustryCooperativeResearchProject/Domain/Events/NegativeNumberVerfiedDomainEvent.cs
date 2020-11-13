using IP_Web.Domain.Research.Kernal;
using IP_Web.Domain.Research.Kernal.Event;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Research.Entities.SirdIndustryCooperativeResearchProject.Domain.Events
{
    public class NegativeNumberVerfiedDomainEvent: INotification
    {
        public string DataSource { get; private set; }
        public List<IndustryCooperativeResearchProject> ResearchProjects { get; private set; }
        public NegativeNumberVerfiedDomainEvent(string dataSource, List<IndustryCooperativeResearchProject> researchProjects)
        {
            DataSource = dataSource;
            ResearchProjects = researchProjects;
        }
    }
}
