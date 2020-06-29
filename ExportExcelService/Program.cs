using ExportExcel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceProcess;
using System.Text;
using System.Threading.Tasks;

namespace ExportExcelService
{
    static class Program
    {      
        /// <summary>
        /// 應用程式的主要進入點。
        /// </summary>
        static void Main()
        {
            ServiceBase[] ServicesToRun;
            ServicesToRun = new ServiceBase[]
            {
                new Service1(),
            };
            new ExportReport().ExportAll();
            ServiceBase.Run(ServicesToRun);
        }
    }
}
