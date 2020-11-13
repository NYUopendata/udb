using IP_Web.Domain.Research.Kernal.Event;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Research.Entities.SirdIndustryCooperativeResearchProject.Events
{
    public class IndustryCooperativeResearchProjectPublishingDomainEvent:INotification
    {
        public string Year { get; private set; }
        public string DataSource { get; private set; }
        public string Status { get; private set; }
        public IndustryCooperativeResearchProjectPublishingDomainEvent(string year,string dataSource,string status)
        {
            Year = year;
            DataSource = dataSource;
            Status = status;
        }
    }
}
