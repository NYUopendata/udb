using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.UI.MenuList
{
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