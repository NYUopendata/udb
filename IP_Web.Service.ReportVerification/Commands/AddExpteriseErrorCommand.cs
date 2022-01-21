using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Service.ReportVerification.Commands
{
    public class AddExpteriseErrorCommand
    {
        public string Seq { get; private set; }
        public string TeacherId { get; private set; }
        public string ApprovedUser { get; private set; }
        public string TrxDate { get; private set; }
        public string ClientIP { get; private set; }
        public string ClientHostName { get; private set; }

        public AddExpteriseErrorCommand(string seq,string teacherId, string approvedUser,string date, string ip, string host)
        {
            Seq = seq;
            TeacherId = teacherId;
            ApprovedUser = approvedUser;
            TrxDate = date;
            ClientIP = ip;
            ClientHostName = host;
        }
    }
}
