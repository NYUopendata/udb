using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Service.ReportVerification.Commands
{
    public class ValidateFinishedCommand
    {
        public string EntityKey { get; private set; }
        public string ApprovedUser { get; private set; }
        public string ClientIP { get;private  set; }
        public string ClientHostName { get; private set; }
        public ValidateFinishedCommand(string entityKey,string user,string ip,string name)
        {
            EntityKey = entityKey;
            ApprovedUser = user;
            ClientIP = ip;
            ClientHostName = name;
        }
    }
}
