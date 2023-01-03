using IP_Web.DataAccess.IP;
using IP_Web.Domain.Student.ServiceLayer.StatDefinition;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IP_Web.Domain.Student.OpenData;
using IP_Web.Domain.Student.OpenData.Interface;
using IP_Web.Domain.Student.ServiceLayer;
using System.IO;
using GemBox.Spreadsheet;
//using Infrastructure.Service.Interface;
using System.Net;
using IP_Web.DataAccess.Heip;
using System.Web;
using IP_Web.DataAccess.Repository.DbContextFactory;
using IP_Web.Domain.Student.ServiceLayer.ViewModel;
using System.Security.Cryptography;
using IP_Web.Service.Report;
using Infrastructure.Helper.Log;
using System.Collections.ObjectModel;
using IP_Web.Domain.Service.Interface;
using IP_Web.Domain.Student.ServiceLayer.PageParameter;
using IP_Web.Domain.Repository.Interface;
using ExportExcel.Report;
using System.Configuration;
using System.IO.Compression;
using System.Threading;
using ExportExcel.ExcelObject;
using ExportExcel.Stage;
using System.Windows;

namespace ExportExcel
{
    public class ExportReport
    {    
        private IPEntities IPContext = new IPEntities();
        private WriteLog writeLog = new WriteLog();
        private string folder;
        private string unit;
        private string unitKey;
        private string path { get; set; }
        private string outPath { get; set; }

        private bool isAll { get; set; }


        public ExportReport()
        {          
            new Initial().VirtualContext();
            var ConifgPath = ConfigurationSettings.AppSettings["ExportPath"];
            //path = $@"{ConifgPath}\全表冊匯出\2020";
            outPath = path + $@"\Zip\";
        }
               
        public void ExportAll()
        {
            isAll = true;
            AllReport(isAll);
            writeLog.Log("全部表冊匯出完成",path);

            MessageBox.Show("匯出完畢");
        }

        public async void ExportToUniversity()
        {
            var Universitylist = IPContext.SBRD_UNIVERSITY_MTL.Where(x => x.UNIVERSITY_STATE.Equals("Current")).ToList();
            foreach (var university in Universitylist)
            {
                unit = university.STAT_UNIVERSITY_ID;
                unitKey = university.UNIVERSITY_KEY;
                folder = university.STAT_UNIVERSITY_ID + "-" + university.UNIVERSITY_CHT_NAME;


                Task StudentReportTask = Task.Run(() => StudentReport(isAll));
                Task TeacherReportTask = Task.Run(() => TeacherReport(isAll));
                Task SchoolReportTask = Task.Run(() => SchoolReport(isAll));
                Task ResearchReportTask = Task.Run(() => Research(isAll));
                Task FinanceTask = Task.Run(() => Finance(isAll));

                var ReportBagTask = new List<Task>{ StudentReportTask, TeacherReportTask,SchoolReportTask,
                    ResearchReportTask,ResearchReportTask };

                await Task.WhenAll(ReportBagTask);

                //AllReport(false);

              
                //var zipPath = $@"{path}\{folder}";
                //writeLog.Log($"壓縮打包…{ university.UNIVERSITY_CHT_NAME}",path);
                //Config.CreateZipFile(zipPath,outPath, university.UNIVERSITY_CHT_NAME);               
            }
            //writeLog.Log($"壓縮完成",path);
        }
       
        public async void AllReport(bool isAll)
        {
            Task StudentReportTask = Task.Run(() => StudentReport(isAll));
            Task TeacherReportTask = Task.Run(() => TeacherReport(isAll));
            Task SchoolReportTask = Task.Run(() => SchoolReport(isAll));
            Task ResearchReportTask = Task.Run(() => Research(isAll));
            Task FinanceTask = Task.Run(() => Finance(isAll));

            var taskBag=new List<Task>{ StudentReportTask,TeacherReportTask,SchoolReportTask,ResearchReportTask,FinanceTask};


            Console.WriteLine("StudentReportTask.IsCompleted:{0}", StudentReportTask.IsCompleted);
            Console.WriteLine("TeacherReportTask.IsCompleted:{0}", TeacherReportTask.IsCompleted);
            Console.WriteLine("SchoolReportTask.IsCompleted:{0}", SchoolReportTask.IsCompleted);
            Console.WriteLine("ResearchReportTask.IsCompleted:{0}", ResearchReportTask.IsCompleted);
            Console.WriteLine("FinanceTask.IsCompleted:{0}", FinanceTask.IsCompleted);

            var taskWhenAll = Task.WhenAll(taskBag);

            taskWhenAll.Wait();          
            //StudentReport(isAll);
            //TeacherReport(isAll);
            //SchoolReport(isAll);
            //Research(isAll);
            //Finance(isAll);
        }          
             
        public void StudentReport(bool isAll)
        {      
            var student = new Student(isAll);
            student.unit = unit;
            student.folder = folder;
            writeLog.Log($"StudentReport ,{folder} Start Export...", path);
                        
                        
            if(isAll)
                student.ListExport(StageList.All, isAll);
            else
                student.ListExport(StageList.FirstStage, isAll);
        }
       
        public void TeacherReport(bool isAll)
        {
            var teacher = new Teacher(isAll);
            teacher.unit = unit;
            teacher.folder = folder;
            writeLog.Log($"TeacherReport ,{folder} Start Export...", path);

            if(isAll)
                teacher.ListExport(StageList.All, isAll);
            else
                teacher.ListExport(StageList.FirstStage, isAll);            
        }
  
        public void SchoolReport(bool isAll)
        {
            var school = new School(isAll);
            school.unit = unit;
            school.folder = folder;
            writeLog.Log($"SchoolReport ,{folder} Start Export...", path);

            if(isAll)
                school.ListExport(StageList.All, isAll);
            else
                school.ListExport(StageList.FirstStage, isAll);           
        }

        public void Research(bool isAll)
        {
            var research = new Research(isAll);
            research.unit = unit;
            research.folder = folder;
            writeLog.Log($"SchoolReport ,{folder} Start Export...", path);

            if(isAll)
                research.ListExport(StageList.All, isAll);
            else
                research.ListExport(StageList.FirstStage, isAll);        
        }

        public void Finance(bool isAll)
        {
            var finance = new Finance(isAll);
            finance.unit = unit;
            finance.folder = folder;
            writeLog.Log($"SchoolReport ,{folder} Start Export...", path);

            if(isAll)
                finance.ListExport(StageList.All, isAll);
            else
                finance.ListExport(StageList.FirstStage, isAll);           
        }
    }

    public class DynamicReportExport<TViewModel>
        where TViewModel:class
    {
        private string[] SheetHeader { get; set; }
        private string[] SheetColumn { get; set; }

        private string[] StatisticalDefinition { get; set; }

        private string ReportName { get; }

        public DynamicReportExport(string reportName)
        {
            ReportName = reportName;
        }

        public void Export(IReadOnlyAppService<TViewModel> _reportService)
        {
            IReportExport export = _reportService as IReportExport;
            StatisticalDefinition = export.ExportStatisticalDefinition(true);
            SheetHeader = export.ExportSheetHeader(ReportName,true);
            SheetColumn = export.ExportSheetColumn(true);
        }
    }
}
