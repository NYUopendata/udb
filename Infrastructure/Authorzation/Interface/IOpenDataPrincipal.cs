using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Authorzation.Interface
{
    public interface IOpenDataPrincipal : IPrincipal
    {
        string UserKey { get; set; }
        string UserID { get; set; }
        string UserName { get; set; }
        string Email { get; set; }

        string IpAddress { get; set; }

        string HostName { get; set; }
        string GroupId { get; set; }
        string GroupName { get; set; }
        //List<MenuList> FunctionList { get; set; }
    }
}