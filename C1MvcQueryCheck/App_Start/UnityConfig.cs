using C1MvcQueryCheck.Controllers;
using IP_Web.DataAccess.IP;
using IP_Web.DataAccess.Repository.DbContextFactory;
using IP_Web.DataAccess.Repository.Interface;
using IP_Web.DataAccess.Repository.Repository;
using IP_Web.Domain.Common.Interface;
using IP_Web.Service.Common;
using Microsoft.Practices.Unity;
using Microsoft.Practices.Unity.Mvc;
using System;
using System.Data.Entity.Infrastructure;
using System.Web.Configuration;
using System.Web.Mvc;

namespace C1MvcQueryCheck
{
    /// <summary>
    /// Specifies the Unity configuration for the main container.
    /// </summary>
    //public static class UnityConfig
    //{
    //    #region Unity Container
    //    private static Lazy<IUnityContainer> container =
    //      new Lazy<IUnityContainer>(() =>
    //      {
    //          var container = new UnityContainer();
    //          RegisterTypes(container);
    //          return container;
    //      });

    //    /// <summary>
    //    /// Configured Unity Container.
    //    /// </summary>
    //    public static IUnityContainer Container => container.Value;
    //    #endregion

    //    /// <summary>
    //    /// Registers the type mappings with the Unity container.
    //    /// </summary>
    //    /// <param name="container">The unity container to configure.</param>
    //    /// <remarks>
    //    /// There is no need to register concrete types such as controllers or
    //    /// API controllers (unless you want to change the defaults), as Unity
    //    /// allows resolving a concrete type even if it was not previously
    //    /// registered.
    //    /// </remarks>
    //    public static void RegisterTypes(IUnityContainer container)
    //    {
    //        // NOTE: To load from web.config uncomment the line below.
    //        // Make sure to add a Unity.Configuration to the using statements.
    //        // container.LoadConfiguration();

    //        // TODO: Register your type's mappings here.
    //        // container.RegisterType<IProductRepository, ProductRepository>();
    //    }
    //}

    public static class UnityConfig
    {
        public static string ConnectionStrings { get { return WebConfigurationManager.ConnectionStrings["IPEntities"].ConnectionString; } }

        public static void RegisterComponents(UnityContainer container)
        {
            //var container = new UnityContainer();
            string connectionString =
               WebConfigurationManager.ConnectionStrings["IPEntities"].ConnectionString;
            container.RegisterType<IDbContextFactory, DbContextFactory>(
                new HierarchicalLifetimeManager(),
                new InjectionConstructor(connectionString));

            // register all your components with the container her
            // it is NOT necessary to register your controllers
            //container.RegisterType<IRepository<SBR_REPORT_GROUP, string>, GenericRepository<SBR_REPORT_GROUP>>();
            //container.RegisterType<IRptGroupService, RptGeoupService>();
            //container.RegisterType<IRepository<SYS_B_NOTICE, string>, GenericRepository<SYS_B_NOTICE>>();
            //container.RegisterType<IService<SYS_B_NOTICE>, Service<SYS_B_NOTICE>>();
            //container.RegisterType<IFormService, NoticeService>();
            container.RegisterType<IBaseRepository<SYS_B_NOTICE>, BaseRepository<SYS_B_NOTICE>>();
            //container.RegisterType<IService<SYS_B_NOTICE, Notice>, NoticeService>();
            container.RegisterType<IViewFactory, NoticeService>();

            container.RegisterType<IBaseRepository<SYS_DEP_CODE>, BaseRepository<SYS_DEP_CODE>>();
            container.RegisterType<IViewFactory, DepartmentCodeService>("DepartmentCode");
            IViewFactory DepartmentCode = container.Resolve<IViewFactory>("DepartmentCode");

            container.RegisterType<IBaseRepository<SSYS_COMBOBOX_LIST>, BaseRepository<SSYS_COMBOBOX_LIST>>();
            container.RegisterType<IViewFactory, CityService>("City");
            IViewFactory City = container.Resolve<IViewFactory>("City");

            //container.RegisterType<IBaseRepository<SSYS_COMBOBOX_LIST>, BaseRepository<SSYS_COMBOBOX_LIST>>();
            //container.RegisterType<IViewFactory, CityService>("ComboBox");
            //IViewFactory ComboBox = container.Resolve<IViewFactory>("ComboBox");

            container.RegisterType<IBaseRepository<SSYS_COMBOBOX_LIST>, BaseRepository<SSYS_COMBOBOX_LIST>>();
            container.RegisterType<IViewFactory, AreaService>("Area");
            //container.RegisterType<DepartmentCodeService>(new InjectionConstructor(new ResolvedParameter<IViewFactory>("DepartmentCode")));
            //container.RegisterType<AreaService>(new InjectionConstructor(new ResolvedParameter<IViewFactory>("Area")));
            //container.RegisterType<BaseViewModel, Notice>();
            //container.RegisterType<NoticeRetailBusiness, NoticeTest>();
            //container.RegisterType<IFormAction<Notice>, NoticeService>();
            //var class1 = container.Resolve<DepartmentCodeService>();
            //Assert.IsInstanceOfType(class1., typeof(MyFirstClass));
            //var class2 = container.Resolve<Class2>();
            //Assert.IsInstanceOfType(class2.MyClass, typeof(MySecondClass));

            container.RegisterType<AccountController>(new InjectionConstructor());
            // e.g. container.RegisterType<ITestService, TestService>();
            DependencyResolver.SetResolver(new UnityDependencyResolver(container));
        }

        private static Lazy<IUnityContainer> container = new Lazy<IUnityContainer>(() =>
        {
            var container = new UnityContainer();
            RegisterComponents(container);
            return container;
        });

        public static IUnityContainer GetConfiguredContainer()
        {
            return container.Value;
        }
    }
}

