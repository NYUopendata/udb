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
using Infrastructure.Service.Interface;
using System.Net;
using IP_Web.DataAccess.Heip;
using System.Web;
using IP_Web.DataAccess.Repository.DbContextFactory;
using IP_Web.Domain.Student.ServiceLayer.ViewModel;
using System.Security.Cryptography;
using IP_Web.Service.Report;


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
        private string tableName { get; set; }

        public ExportReportALL()
        {
            FileType = "xlsx";

            new Initial().VirtualContext();

        }
                

        public void SetExport()
        {
            //folder = item.STAT_UNIVERSITY_ID + "-" + item.UNIVERSITY_CHT_NAME;
            //tableName = item.STAT_UNIVERSITY_ID + "-" + item.UNIVERSITY_CHT_NAME;

            var Universitylist=IPContext.SBRD_UNIVERSITY_MTL.Where(x => x.UNIVERSITY_STATE.Equals("Current")).ToList();

            foreach (var university in Universitylist)
            {
                unit = university.STAT_UNIVERSITY_ID;
                folder = university.STAT_UNIVERSITY_ID + "-" + university.UNIVERSITY_CHT_NAME;
               
               
                ExportToFile(unit, folder);
            }        
        }

        public void ReportList()
        {
           
        }


        public void ExportToFile(string unit, string folder)
        {
            //ISirdCollegeGrandPeople sirdCollegeGrand = new SirdCollegeGrandPeople();
            //SirdCollegeGrandPeopleDefinitionCollection sirdCollegeGrandPeopleDefinitionCollection = new SirdCollegeGrandPeopleDefinitionCollection();
            //var DataService = new SirdCollegeGrandPeopleService(sirdCollegeGrand, sirdCollegeGrandPeopleDefinitionCollection);

        

            IStatStudent statStudent = new StatStudent();        
            StatStudentDefinitionCollection statStudentDefinitionCollection = new StatStudentDefinitionCollection();         

            var DataService = new StatStudentService(statStudent, statStudentDefinitionCollection);

           

            string ReportName = IPContext.SBR_REPORT_DISPLAY.Where(x => x.REPORT_ID.Equals("StatStudent")).Select(x=>x.REPORT_NAME).FirstOrDefault();

            StatisticalDefinition = DataService.ExportStatisticalDefinition(true);
            SheetHeader = DataService.ExportSheetHeader(ReportName);
            SheetColumn = DataService.ExportSheetColumn(true);

            HttpContext.Current = FakeHttpContextManager.CreateHttpContext().SetIdentity("geust");

            var FilterData = DataService.FilterExecuting("",false).Where(x=>x.UNIVERSITY_ID.Equals(unit));

            ExcelFile ExportFile = GenerateExcel.EntityToExcel(FilterData, SheetHeader, SheetColumn, ReportName, StatisticalDefinition, folder);

            

        }
    }
}
