using IP_Web.DataAccess;
using IP_Web.DataAccess.DbContextFactory;
using IP_Web.DataAccess.Interface;
using IP_Web.DataAccess.Repository;
using Microsoft.Practices.Unity;
using Microsoft.Practices.Unity.Mvc;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Web.Configuration;
using System.Web.Mvc;

namespace IP_Web.Models
{
    public static class Bootstrapper
    {
        public static IUnityContainer Initialise()
        {
            var container = BuildUnityContainer();

            DependencyResolver.SetResolver(new UnityDependencyResolver(container));

            return container;
        }

        private static IUnityContainer BuildUnityContainer()
        {
            var container = new UnityContainer();

            // register all your components with the container here
            // it is NOT necessary to register your controllers

            // e.g. container.RegisterType<ITestService, TestService>();
            RegisterTypes(container);

            return container;
        }

        public static void RegisterTypes(IUnityContainer container)
        {
            string connectionString =
                WebConfigurationManager.ConnectionStrings["IPEntities"].ConnectionString;

            container.RegisterType<IDbContextFactory, DbContextFactory>(
                new HierarchicalLifetimeManager(),
                new InjectionConstructor(connectionString));

            container.RegisterType<IRepository<SYS_RPT_USER>, GenericRepository<SYS_RPT_USER>>();

            //Service
            //自動註冊Interface及實作Interface
            Dictionary<string, Type> dictInterface = new Dictionary<string, Type>();
            Dictionary<string, Type> dictService = new Dictionary<string, Type>();
            Assembly currentAssembly = Assembly.Load("IP_Web.Service");
            string serviceSuffix = ".Service";
            string interfaceSuffix = ".Interface";

            ////比對IP_Web.Service裡的介面和實作介面，把它們分別放到不同的字典集合裡
            foreach (Type objType in currentAssembly.GetTypes())
            {
                string defaultNamespace = objType.Namespace;
                if (defaultNamespace == null)
                {
                    continue;
                }
                if (objType.IsInterface && defaultNamespace.EndsWith(interfaceSuffix))
                {
                    if (!dictInterface.ContainsKey(objType.FullName))
                    {
                        dictInterface.Add(objType.FullName, objType);
                    }
                }
                else if (defaultNamespace.EndsWith(serviceSuffix))
                {
                    if (!dictService.ContainsKey(objType.FullName))
                    {
                        dictService.Add(objType.FullName, objType);
                    }
                }
            }

            //根據註冊的介面和實作介面，使用IOC容器進行註冊
            foreach (string key in dictInterface.Keys)
            {
                Type interfaceType = dictInterface[key];
                foreach (string serviceKey in dictService.Keys)
                {
                    Type serviceType = dictService[serviceKey];
                    if (interfaceType.IsAssignableFrom(serviceType)) //判斷Service是否實作了某介面
                    {
                        container.RegisterType(interfaceType, serviceType);
                    }
                }
            }
        }
    }
}