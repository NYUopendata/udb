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

namespace ExportExcel
{
    public class ExportReportALL
    {
        private HEIPEntities HeipDb = new HEIPEntities();
        protected IReportExport ReportExport;


        private readonly HEIPEntities _context;
        private IPEntities IPContext = new IPEntities();

        private string FileType { get; set; }
        private string[] SheetHeader { get; set; }
        private string[] SheetColumn { get; set; }

        private string[] StatisticalDefinition { get; set; }

        private string folder { get; set; }
        private string unit { get; set; }
        private string unitKey;
        private string tableName { get; set; }

        private string ReportName { get; set; }
        private string ReportID { get; set; }


        public ExportReportALL()
        {
            FileType = "xlsx";

            new Initial().VirtualContext();

            List<IReportExport> exportList = new List<IReportExport>();
            exportList.Add(new StatStudentService(new StatStudent(), new StatStudentDefinitionCollection()));
        }

        public void Export(IReportExport _reportService)
        {
            IReportExport export = _reportService as IReportExport;
            StatisticalDefinition = export.ExportStatisticalDefinition(true);
            SheetHeader = export.ExportSheetHeader(ReportName);
            SheetColumn = export.ExportSheetColumn(true);
            HttpContext.Current = FakeHttpContextManager.CreateHttpContext().SetIdentity("geust");
        }


        public void SetExport()
        {
            //folder = item.STAT_UNIVERSITY_ID + "-" + item.UNIVERSITY_CHT_NAME;
            //tableName = item.STAT_UNIVERSITY_ID + "-" + item.UNIVERSITY_CHT_NAME;

            var Universitylist=IPContext.SBRD_UNIVERSITY_MTL.Where(x => x.UNIVERSITY_STATE.Equals("Current")).ToList();

            foreach (var university in Universitylist)
            {
                unit = university.STAT_UNIVERSITY_ID;
                unitKey = university.UNIVERSITY_KEY;
                folder = university.STAT_UNIVERSITY_ID + "-" + university.UNIVERSITY_CHT_NAME;


                ExportStatStudent();
                ExportStatUniversityStudent();
                ExportStatGraduateStudent();                
            }        
        }

        //public void ExportReportList()
        //{
        //    var ReportList = IPContext.SBR_REPORT_DISPLAY.ToList();

        //    foreach (var report in ReportList)
        //    {                
        //        ReportID = report.REPORT_ID;
        //        ReportName = report.REPORT_NAME;
        //    }
        //}

        /// <summary>
        /// 學1-1.正式學籍在學學生人數-以「系(所)」統計
        ///  ReportID = "StatStudent"
        /// </summary>
        public void ExportStatStudent( )
        {
            ReportID = "StatStudent";
            IStatStudent statStudent = new StatStudent();
            StatStudentDefinitionCollection statStudentDefinitionCollection = new StatStudentDefinitionCollection();

            var DataService = new StatStudentService(statStudent, statStudentDefinitionCollection);

            ReportName = IPContext.SBR_REPORT_DISPLAY.Where(x => x.REPORT_ID.Equals(ReportID)).Select(x => x.REPORT_NAME).FirstOrDefault();

            StatisticalDefinition = DataService.ExportStatisticalDefinition(true);
            SheetHeader = DataService.ExportSheetHeader(ReportName);
            SheetColumn = DataService.ExportSheetColumn(true);

            //HttpContext.Current = FakeHttpContextManager.CreateHttpContext().SetIdentity("geust");

            var FilterData = DataService.FilterExecuting("",false).Where(x=>x.UNIVERSITY_ID.Equals(unit));
            
            ExcelFile ExportFile = GenerateExcel.EntityToExcel(FilterData, SheetHeader, SheetColumn, ReportName, StatisticalDefinition, folder);
           
            FilterData = DataService.FilterExecuting("", false);
            ExportFile = GenerateExcel.EntityToExcel(FilterData, SheetHeader, SheetColumn, ReportName, StatisticalDefinition, "ALL");
        }


        
        /// <summary>
        /// 學1-2.正式學籍在學學生人數-以「校(含學制班別)」統計
        ///   ReportID = "StatUniversityStudent";
        /// </summary>
        public void ExportStatUniversityStudent( )
        {
            ReportID = "StatUniversityStudent";
            IStatUniversityStudent statUniversityStudent = new StatUniversityStudent();
            StatUniversityStudentDefinitionCollection DefinitionCollection = new StatUniversityStudentDefinitionCollection();

            var DataService = new StatUniversityStudentService(statUniversityStudent, DefinitionCollection);

            ReportName = IPContext.SBR_REPORT_DISPLAY.Where(x => x.REPORT_ID.Equals(ReportID)).Select(x => x.REPORT_NAME).FirstOrDefault();

            StatisticalDefinition = DataService.ExportStatisticalDefinition(true);
            SheetHeader = DataService.ExportSheetHeader(ReportName);
            SheetColumn = DataService.ExportSheetColumn(true);

            HttpContext.Current = FakeHttpContextManager.CreateHttpContext().SetIdentity("geust");
            
            var FilterData = DataService.FilterExecuting("",false).Where(x=>x.UNIVERSITY_ID.Equals(unit));
            ExcelFile ExportFile = GenerateExcel.EntityToExcel(FilterData, SheetHeader, SheetColumn, ReportName, StatisticalDefinition, folder);
           
            FilterData = DataService.FilterExecuting("", false);
            ExportFile = GenerateExcel.EntityToExcel(FilterData, SheetHeader, SheetColumn, ReportName, StatisticalDefinition, "ALL");


        }



        public void ExportStatGraduateStudent()
        {
            ReportID = "StatGraduateStudent";
            IStatGraduateStudent IServcie = new StatGraduateStudent();
            StatGraduateStudentDefinitionCollection DefinitionCollection = new StatGraduateStudentDefinitionCollection();

            var DataService = new StatGraduateStudentService(IServcie, DefinitionCollection);

            ReportName = IPContext.SBR_REPORT_DISPLAY.Where(x => x.REPORT_ID.Equals(ReportID)).Select(x => x.REPORT_NAME).FirstOrDefault();

            Export(DataService);
            //StatisticalDefinition = DataService.ExportStatisticalDefinition(true);
            //SheetHeader = DataService.ExportSheetHeader(ReportName);
            //SheetColumn = DataService.ExportSheetColumn(true);

            //HttpContext.Current = FakeHttpContextManager.CreateHttpContext().SetIdentity("geust");
            //DataService.GetAll(x => x.UNIVERSITY_ID.Equals("") && x.ACTIVE.Equals("Y") && x.YEAR.Equals("max"));
            var FilterData = DataService.GetAll().Where(x=>x.ACTIVE.Equals("Y"));
            ExcelFile ExportFile = GenerateExcel.EntityToExcel(FilterData, SheetHeader, SheetColumn, ReportName, StatisticalDefinition, "ALL");

            FilterData = FilterData.Where(x => x.UNIVERSITY_ID.Equals(unit));
            ExportFile = GenerateExcel.EntityToExcel(FilterData, SheetHeader, SheetColumn, ReportName, StatisticalDefinition, folder);

            FilterData = DataService.FilterExecuting("", false);
            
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
            SheetHeader = export.ExportSheetHeader(ReportName);
            SheetColumn = export.ExportSheetColumn(true);
        }
    }
}
