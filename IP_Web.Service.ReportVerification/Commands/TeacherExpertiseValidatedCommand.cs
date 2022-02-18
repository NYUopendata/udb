using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Service.ReportVerification.Commands
{
    public class TeacherExpertiseValidatedCommand
    {
        public string TeacherId { get; private set; }
        public string ApprovedUser { get; private set; }
        public string  ClientIP { get; private set; }
        public string ClientHostName { get; private set; }

        public TeacherExpertiseValidatedCommand(string teacherId, string approvedUser, string ip, string host)
        {
            TeacherId = teacherId;
            ApprovedUser = approvedUser;
            ClientIP = ip;
            ClientHostName = host;
        }
    }
}
