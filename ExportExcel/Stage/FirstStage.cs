using ExportExcel.ExcelObject;
using ExportExcel.Report;
using Infrastructure.Helper.Log;
using Infrastructure.UI.Pagination;
using IP_Web.DataAccess.Heip;
using IP_Web.DataAccess.IP;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ExportExcel.Stage
{
    public class FirstStage
    {
        private IPEntities IPContext = new IPEntities();
        private WriteLog writeLog = new WriteLog();
        private string folder;
        private string unit;
        private string path { get; set; }
        private string outPath { get; set; }
        private string unitKey;
        private string check { get; set; }
        private List<string> Universitys { get; set; }
        public FirstStage()
        {
            path = ConfigurationSettings.AppSettings["ExportPath"];
            outPath = path + $@"\Zip\";
            check = ConfigurationSettings.AppSettings["Check"];
            Universitys = SingleCheck.UniversityList();
        }
       
       public async void ReportService(bool isAll)
        {
            var FirstStageReportList = StageList.FirstStageReportList();
            new Student(isAll).ListExport(FirstStageReportList, isAll);
            new Teacher(isAll).ListExport(FirstStageReportList, isAll);
            new Research(isAll).ListExport(FirstStageReportList, isAll);
            new School(isAll).ListExport(FirstStageReportList, isAll);
            new Finance(isAll).ListExport(FirstStageReportList, isAll);
        }
           
       public async void ExportAll()
        {
            var exportAll = true;
            Task FirstStageReportExportTask = Task.Run(() => ReportService(exportAll));          
            var taskWhenAll = Task.WhenAll(FirstStageReportExportTask);

            taskWhenAll.Wait();

            Config.ZipFormDirectory(path);
        }
   

        public async void ExportUniversity()
        {            
            var Universitylist = IPContext.SBRD_UNIVERSITY_MTL.Where(x => x.UNIVERSITY_STATE.Equals("Current")&& !x.UNIVERSITY_TYPE.Equals("air")).ToList();
            if (check=="Y" & Universitys != null)
                Universitylist = Universitylist.Where(c => Universitys.Contains(c.STAT_UNIVERSITY_ID)).ToList();
        
            foreach (var university in Universitylist)
            {
                unit = university.STAT_UNIVERSITY_ID;
                unitKey = university.UNIVERSITY_KEY;
                folder = university.STAT_UNIVERSITY_ID + "-" + university.UNIVERSITY_CHT_NAME;

                writeLog.Log("第一階段表冊匯出...", path);
                //FirstStageReportExport(university.BUILD_TYPE);
                Task FirstStageReportExportTask = Task.Run(() => FirstStageReportExport(university.BUILD_TYPE));

                var taskWhenAll= Task.WhenAll(FirstStageReportExportTask);

                taskWhenAll.Wait();
                //Thread.Sleep(15000);

              
                // var zipPath = $@"{path}\{folder}";
                // writeLog.Log($"壓縮打包…{ university.UNIVERSITY_CHT_NAME}",path);
                // writeLog.Log($"壓縮路徑：{zipPath}", path);

                //Task CreateZip = Task.Run(() => Config.CreateZipFile(zipPath, outPath, university.UNIVERSITY_CHT_NAME));

                // await CreateZip;
            }
            Config.ZipFormDirectory(path);
            writeLog.Log("=========================================================", path);
            writeLog.Log("壓縮完成,完成匯出",path);
        }


        public async Task ExportUniversityAsync()
        {
            var Universitylist = IPContext.SBRD_UNIVERSITY_MTL
                .Where(x => x.UNIVERSITY_STATE.Equals("Current") && !x.UNIVERSITY_TYPE.Equals("air"))
                .ToList();

            if (check == "Y" && Universitys != null)
            {
                Universitylist = Universitylist
                    .Where(c => Universitys.Contains(c.STAT_UNIVERSITY_ID))
                    .ToList();
            }

            foreach (var university in Universitylist)
            {
                unit = university.STAT_UNIVERSITY_ID;
                unitKey = university.UNIVERSITY_KEY;
                folder = university.STAT_UNIVERSITY_ID + "-" + university.UNIVERSITY_CHT_NAME;

                writeLog.Log("第一階段表冊匯出...", path);

                // 非同步呼叫，等待完成
                await Task.Run(() => FirstStageReportExport(university.BUILD_TYPE));
            }

            // 等待所有匯出完成後進行壓縮
            await Task.Run(() => Config.ZipFormDirectory(path));

            writeLog.Log("=========================================================", path);
            writeLog.Log("壓縮完成,完成匯出", path);
        }


        public void FirstStageReportExport(string BuildType)
        {
            var student = new Student(false);
            var teacher = new Teacher(false);
            var research = new Research(false);
            var school = new School(false);
            var finance = new Finance(false);

            var FirstStageReportList = StageList.FirstStagePublicReport;
            if (BuildType.Equals("Private"))
                FirstStageReportList = StageList.FirstStagePrivateReport; 

            writeLog.Log("第一階段表冊匯出...", path);
            writeLog.Log("學生類...",path);
            student.unit = unit;
            student.unitkey = unitKey;
            student.folder = folder;           
            student.ListExport(FirstStageReportList, false);

            writeLog.Log("教職類...", path);
            teacher.unit = unit;
            teacher.unitkey = unitKey;
            teacher.folder = folder;
            teacher.ListExport(FirstStageReportList, false);

            writeLog.Log("校務類...", path);
            school.unit = unit;
            school.unitkey = unitKey;
            school.folder = folder;
            school.ListExport(FirstStageReportList, false);

            writeLog.Log("研究類...", path);
            research.unit = unit;
            research.unitkey = unitKey;
            research.folder = folder;
            research.ListExport(FirstStageReportList, false);

            writeLog.Log("財務類...", path);
            finance.unit = unit;
            finance.unitkey = unitKey;
            finance.folder = folder;
            finance.ListExport(FirstStageReportList, false);

            writeLog.Log("=========================================================================================================================FirstStageReportExport結束", path);
        
        }

       

     
    }
}
