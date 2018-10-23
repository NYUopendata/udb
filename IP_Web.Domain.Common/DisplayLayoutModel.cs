using IP_Web.Domain.Common.Interface;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Common
{
    public class DisplayLayoutModel
    {
        private Dictionary<string, object> _ViewList;
        public Dictionary<string, object> ViewList { get { return _ViewList; } set { value = _ViewList; } }

        public DisplayLayoutModel()
        {
            _ViewList = new Dictionary<string, object>();
        }

        public void AddViewList(IViewFactory Service, string Parameter)
        {

            MethodInfo method = typeof(IViewFactory).GetMethod("CreateView");
            MethodInfo generic = method.MakeGenericMethod(Service.GetViewType());
            ParameterInfo[] parameters = generic.GetParameters();
            object[] parametersArray = new object[] { Parameter };
            var returnValue = generic.Invoke(Service, null);
            if (!this._ViewList.ContainsKey(Service.GetServiceName()))
                this._ViewList.Add(Service.GetServiceName(), returnValue);
        }
    }
}