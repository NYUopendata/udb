using ImportExcel.Infrastructure;
using ImportExcel.Interface;
using ImportExcel.OpenData;
using ImportExcel.OpenDataInputModel;
using ImportExcel.Queries;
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
            Container.RegisterType<InputDataAction<STAT_STUDENT_STATISTICS>, FrmStatStudentStatistics>();
            Container.RegisterType<ILogger, Logger<UlistContext>>();
            Container.RegisterType<UlistContext>();
            Container.RegisterType<OpendataContext>();
            // ... register other services and interfaces
        }
    }
}
