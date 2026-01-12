using ImportExcel.Infrastructure;
using ImportExcel.Infrastructure.Abstractions;
using ImportExcel.Infrastructure.Data.SqlServer;
using ImportExcel.Interface;
using ImportExcel.OpenData;
using ImportExcel.OpenDataInputModel;
using ImportExcel.OpenDataInputModel.Financial.BalanceOfPayments.Commands;
using ImportExcel.OpenDataInputModel.Financial.BalanceOfPayments.Entity;
using ImportExcel.OpenDataInputModel.Financial.BalanceOfPayments.Services;
using ImportExcel.OpenDataInputModel.Shared.Command;
using ImportExcel.Queries;
using IP_Web.Service.System;
using IP_Web.Service.System.Interface;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Unity;

namespace ImportExcel.Registry
{
    public static class UnityConfig
    {
        public static UnityContainer Container;

        public static void RegisterComponents()
        {
            Container = new UnityContainer();
            var connectionString = ResolveDefaultConnectionString();

            // Register your types here
            // with your actual logger
            Container.RegisterSingleton<IPeriodQueryService, PeriodQueryService>();
            Container.RegisterSingleton<IUniversityQueryService, UniversityQueryService>();
            Container.RegisterSingleton<ISysSequenceService, SysSequenceService>();
            Container.RegisterType<InputDataAction<STAT_STUDENT_STATISTICS>, FrmStatStudentStatistics>();
            Container.RegisterType<ILogger, Logger<UlistContext>>();
            Container.RegisterType<UlistContext>();
            Container.RegisterType<OpendataContext>();
            Container.RegisterType <IEventHandler<ImportAccountBalanceOfPaymentCommand>, ImportAccountingBalanceOfPaymentsHandler>();
            Container.RegisterFactory<IUnitOfWork>(_ => new SqlUnitOfWork(connectionString));
            Container.RegisterFactory<IReportRepository>(_ => new SqlReportRepository(connectionString));
            Container.RegisterFactory(typeof(IBulkRepository<>), null, (c, type, name) =>
            {
                var entityType = type.GetGenericArguments()[0];
                var repositoryType = typeof(SqlBulkRepository<>).MakeGenericType(entityType);
                return Activator.CreateInstance(repositoryType, connectionString, entityType.Name);
            });
            // ... register other services and interfaces
        }

        private static string ResolveDefaultConnectionString()
        {
            var name = ConfigurationManager.AppSettings["DefaultConnectionStringName"];
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new InvalidOperationException(
                    "AppSettings key 'DefaultConnectionStringName' is missing or empty.");
            }

            var connectionStringSettings = ConfigurationManager.ConnectionStrings[name];
            var connectionString = connectionStringSettings?.ConnectionString;
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new InvalidOperationException(
                    $"Connection string '{name}' is not configured or is empty.");
            }
            return connectionString;
        }
    }
}
