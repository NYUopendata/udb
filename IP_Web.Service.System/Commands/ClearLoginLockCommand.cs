using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Service.System.Commands
{
    public struct ClearLoginLockCommand
    {
        public string UserId { get; set; }
        public string IP { get; set; }
        public string HostName { get; set; }

        public ClearLoginLockCommand(string userId, string ip, string host)
        {
            UserId = userId;
            IP = ip;
            HostName = host;
        }
    }
}
