using ImportExcel.Infrastructure;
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
            // ... register other services and interfaces
        }
    }
}
