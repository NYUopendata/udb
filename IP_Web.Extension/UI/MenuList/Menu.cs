using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;
using System.Web.Routing;

namespace IP_Web.Extension.UI.MenuList
{
    public class MvcMenuItem
    {
        public string Text { get; set; }
        public string ActionName { get; set; }
        public string ControllerName { get; set; }
        public string ClientCallbackMethod { get; set; }
        public string Role { get; set; }
        public List<MvcMenuItem> ChildList { get; set; }

        public MvcMenuItem(string text, string actionName, string controllerName, string clientCallbackMethod, string role, MvcMenuItem menuitem)
            : this()
        {
            Text = text;
            ActionName = actionName;
            ControllerName = controllerName;
            ClientCallbackMethod = clientCallbackMethod;
            Role = role;
            ChildList.Add(menuitem);
        }

        public MvcMenuItem(string text, string actionName, string controllerName, string clientCallbackMethod, string role)
            : this()
        {
            Text = text;
            ActionName = actionName;
            ControllerName = controllerName;
            ClientCallbackMethod = clientCallbackMethod;
            Role = role;
        }

        public MvcMenuItem(string text, string actionName, string controllerName, string clientCallbackMethod)
            : this()
        {
            Text = text;
            ActionName = actionName;
            ControllerName = controllerName;
            ClientCallbackMethod = clientCallbackMethod;
        }

        public MvcMenuItem(string text, string actionName, string controllerName)
            : this()
        {
            Text = text;
            ActionName = actionName;
            ControllerName = controllerName;
        }

        public MvcMenuItem(string text, string clientCallbackMethod)
            : this()
        {
            Text = text;
            ClientCallbackMethod = clientCallbackMethod;
        }

        public MvcMenuItem(string text)
            : this()
        {
            Text = text;
        }

        public MvcMenuItem()
        {
            Text = string.Empty;
            ActionName = string.Empty;
            ControllerName = string.Empty;
            ClientCallbackMethod = string.Empty;
            Role = string.Empty;
            ChildList = new List<MvcMenuItem>();
        }
    }

    public class MenuList
    {
        public MvcMenuItem MenuItem;
        public List<MvcMenuItem> ChildList { get; set; }

        public MenuList(string text, string actionName, string controllerName, string clientCallbackMethod, List<MvcMenuItem> Child)
            : this()
        {
            MenuItem.Text = text;
            MenuItem.ActionName = actionName;
            MenuItem.ControllerName = controllerName;
            MenuItem.ClientCallbackMethod = clientCallbackMethod;
            ChildList = Child;
        }

        public MenuList()
        {
            MenuItem = new MvcMenuItem();
            ChildList = new List<MvcMenuItem>();
            MenuItem.Text = string.Empty;
            MenuItem.ActionName = string.Empty;
            MenuItem.ControllerName = string.Empty;
            MenuItem.ClientCallbackMethod = string.Empty;
        }
    }


}
