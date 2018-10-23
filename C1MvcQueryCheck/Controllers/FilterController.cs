using IP_Web.Domain.Common;
using IP_Web.Domain.Common.Interface;
using IP_Web.Service.Common;
using Microsoft.Practices.Unity;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.Serialization.Json;
using System.Text;
using System.Web;
using System.Web.Mvc;
using Unity;

namespace C1MvcQueryCheck.Controllers
{
    public class FilterController : Controller
    {
        private readonly DisplayLayoutModel _DisplayLayoutModel;
        private Dictionary<string, object> _ViewList;
        private IViewFactory _IViewFactory;

        //public FilterController(IViewFactory _DepartmentCodeService
        //    , [Dependency("Impl1")] IViewFactory _DepartmentCodeService,
        //       [Dependency("Impl2")] IViewFactory _AreaService)
        //{
        //    _DisplayLayoutModel = new DisplayLayoutModel();
        //    _DisplayLayoutModel.AddViewList(_DepartmentCodeService);
        //}

        //public FilterController(
        //    [Dependency("DepartmentCode")] IViewFactory _DepartmentCodeService,
        //       [Dependency("Area")] IViewFactory _AreaService)
        //{
        //    _DisplayLayoutModel = new DisplayLayoutModel();
        //    _DisplayLayoutModel.AddViewList(_DepartmentCodeService);
        //    _IViewFactory = DependencyResolver.Current.GetService<DepartmentCodeService>();
        //}

        public static T Deserialize<T>(string json)
        {
            T obj = Activator.CreateInstance<T>();
            MemoryStream ms = new MemoryStream(Encoding.Unicode.GetBytes(json));
            DataContractJsonSerializer serializer = new DataContractJsonSerializer(obj.GetType());
            obj = (T)serializer.ReadObject(ms);
            ms.Close();
            return obj;
        }

        public FilterController()
        {
            _DisplayLayoutModel = new DisplayLayoutModel();
            _ViewList = new Dictionary<string, object>();
            //_IViewFactory = DependencyResolver.Current.GetService<DepartmentCodeService>();
            //DependencyResolver.Current.GetService<IViewFactory>();
        }

        public void AddViewList(IViewFactory Service, string Parameter)
        {
            MethodInfo method = typeof(IViewFactory).GetMethod("CreateView");
            MethodInfo generic = method.MakeGenericMethod(Service.GetViewType());
            var returnValue = generic.Invoke(Service, null);
            if (!this._ViewList.ContainsKey(Service.GetServiceName()))
                this._ViewList.Add(Service.GetServiceName(), returnValue);
        }

        // GET: Filter
        public ActionResult Index(string ViewName, string Model, string Parameter)
        {
            _IViewFactory = UnityConfig.GetConfiguredContainer().Resolve<IViewFactory>(Model);
            _DisplayLayoutModel.AddViewList(_IViewFactory, Parameter);
            return View(ViewName, _DisplayLayoutModel);
        }

        public ActionResult Filter()
        {
            return View();
        }
    }
}