using IP_Web.Extension.UI.MenuList;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.ReportBase.IAuthorzation
{
    public interface IIPPrincipal : IPrincipal
    {
        string UserKey { get; set; }
        string UserID { get; set; }
        string UserName { get; set; }
        string Email { get; set; }

        string IpAddress { get; set; }

        string HostName { get; set; }
        string GroupId { get; set; }
        string GroupName { get; set; }
        List<MenuList> FunctionList { get; set; }
    }

    public class IPPrincipal : IIPPrincipal
    {
        public IIdentity Identity { get; private set; }
        public bool IsInRole(string role) { return false; }

        public IPPrincipal(string email)
        {
            this.Identity = new GenericIdentity(email);
        }

        private string _UserKey;
        private string _UserID;
        private string _UserName;
        private string _Email;
        private string _IpAddress;
        private string _HostName;
        private string _GroupId;
        private string _GroupName;
        private List<MenuList> _FunctionList;
        public string UserKey
        {
            get { return _UserKey; }
            set { _UserKey = value; }
        }

        public string UserID
        {
            get { return _UserID; }
            set { _UserID = value; }
        }

        public string UserName
        {
            get { return _UserName; }
            set { _UserName = value; }
        }
        public string Email
        {
            get { return _Email; }
            set { _Email = value; }
        }
        public string IpAddress
        {
            get { return _IpAddress; }
            set { _IpAddress = value; }
        }
        public string HostName
        {
            get { return _HostName; }
            set { _HostName = value; }
        }
        public string GroupId
        {
            get { return _GroupId; }
            set { _GroupId = value; }
        }

        public string GroupName
        {
            get { return _GroupName; }
            set { _GroupName = value; }
        }

        public List<MenuList> FunctionList
        {
            get { return _FunctionList; }
            set { _FunctionList = value; }
        }
    }

    public class IPPrincipalSerializeModel
    {
        public string UserKey { get; set; }
        public string UserID { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
        public string IpAddress { get; set; }
        public string HostName { get; set; }
        public string GroupId { get; set; }
        public string GroupName { get; set; }
        public List<MenuList> FunctionList { get; set; }
    }
}
