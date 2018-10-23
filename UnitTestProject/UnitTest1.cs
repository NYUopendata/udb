using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using IP_Web.Service.Common;
using C1MvcQueryCheck.Controllers;
using Microsoft.Practices.Unity;
using C1MvcQueryCheck;
using IP_Web.DataAccess.Repository.Interface;
using IP_Web.DataAccess.Repository.Repository;
using IP_Web.DataAccess.Repository.DbContextFactory;
using IP_Web.DataAccess.IP;
using IP_Web.Domain.Common.Interface;
using IP_Web.Domain.Common.ViewModel;
using System.Configuration;

namespace UnitTestProject
{
    [TestClass]
    public class UnitTest1
    {
        [TestMethod]
        public void VerifyAppDomainHasConfigurationSettings()
        {
            string value = ConfigurationManager.AppSettings["DefaultConnectionStringName"];
            Assert.IsFalse(string.IsNullOrEmpty(value), "No App.Config found.");
        }

        //[TestMethod]
        //public void VerifyAreaServiceInjection()
        //{
        //    var container = new UnityContainer();
        //    string connectionString = ConfigurationManager.AppSettings["DefaultConnectionStringName"];
        //    container.RegisterType<IDbContextFactory, DbContextFactory>(
        //       new HierarchicalLifetimeManager(),
        //       new InjectionConstructor(connectionString));
        //    container.RegisterType<IBaseRepository<SSYS_COMBOBOX_LIST>, BaseRepository<SSYS_COMBOBOX_LIST>>();
        //    container.RegisterType<IViewFactory, CityService>("City");
        //    IViewFactory City = container.Resolve<IViewFactory>("City");

        //    Assert.IsNotNull(City);
        //}
    }
}