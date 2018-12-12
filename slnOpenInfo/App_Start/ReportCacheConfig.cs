using IP_Web.Service.Student.OpenData;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace OpenData.App_Start
{
    public class ReportCacheConfig
    {
        public static void RegisterReportCache()
        {
            StatSuspendStudentService SuspendStudent = new StatSuspendStudentService();
            SuspendStudent.FilterExecuting(string.Empty);
        }
    }
}