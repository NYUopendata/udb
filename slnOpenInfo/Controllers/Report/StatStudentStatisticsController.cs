using IP_Web.DataAccess.Heip;
using IP_Web.Domain.Student.OpenData.Interface;
using IP_Web.Service.Student.OpenData.ViewModel;
using OpenData.Controllers.ReportBase;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using IP_Web.ReportBase.DataRequest;
using IP_Web.Service.BaseModel;
using IP_Web.Service.Student.OpenData;
using IP_Web.DataAccess.Repository.DbContextFactory;
using System.Data.Entity;
using IP_Web.ReportBase.MemoryCache;
using IP_Web.Extension.Pagination;

namespace OpenData.Controllers.Report
{
    public class StatStudentStatisticsController : FilterBaseController<StatStudentStatisticsReportViewModel, OPENDATA_STAT_STUDENT_STATISTICS_REPORT_VIEW, IStatStudentStatisticsReportView>
    {

        public StatStudentStatisticsController()
            : this(new StatStudentStatisticsReportViewService())
        {

        }
        public StatStudentStatisticsController(StatStudentStatisticsReportViewService service)
            : base(service)
        {

        }

        // GET: StatStudentStatistics
        public override string ControllerName
        {
            get { return "StatStudentStatistics"; }
        }

        public override string DisplayForm
        {
            get { return "_PartialStatStudentStatisticsList"; }
        }

        public override string FilterForm
        {
            get { return "_PartialStatStudentStatisticsFilter"; }
        }

        public override string FormName
        {
            get { return "統計處大專校院學生人數資料"; }
        }

        public override Result AfterFilter(FormDataRequest Parameter)
        {
            Result AfterFilterResult = new Result();
            ///Check
            ///
            if (AfterFilterResult.InnerResults.Count == 0)
                AfterFilterResult.Success = true;
            return AfterFilterResult;
        }

        public override Result BeforeFilter(FormDataRequest Parameter)
        {
            Result BeforeFilterResult = new Result();
            ///Check
            ///
            if (BeforeFilterResult.InnerResults.Count == 0)
                BeforeFilterResult.Success = true;
            return BeforeFilterResult;
        }

        public ActionResult Filter(string[] Year,string[] BuildType,string[] universityType,string[] universityList, int PageSize)
        {
            IEnumerable<StatStudentStatisticsReportViewModel> FilterDate = MemoryCache.Cache.Get(this.FormName, () => Service.GetAll());

            if (Year!=null&&Year.Length > 0)
                FilterDate = FilterDate.Where(x => Year.Contains(x.YEAR.ToString()));
            if (BuildType!=null&&BuildType.Length>0)
                FilterDate = FilterDate.Where(x => BuildType.Contains(x.UKIND.ToUpper()));
            if (universityType!=null&&universityType.Length > 0)
                FilterDate = FilterDate.Where(x => universityType.Contains(x.UTYPE));
            if (universityList != null&& universityList.Length > 0)
                FilterDate = FilterDate.Where(x => universityList.Contains(x.UNIVERSITY_ID));
            //if (BuildType.Length > 0)
            //    FilterDate = FilterDate.Where(x => BuildType.Contains(x.UKIND));
            FormModel.DataList = FilterDate.AsPagination(1, PageSize);
            ViewData["PageNumber"] = 1;
            ViewData["PageSize"] = FormModel.DataList.PageSize;
            return PartialView(FormModel.DisplayForm, FormModel);
        }

        public override Result Initial(FormDataRequest Parameter)
        {
            Result InitialResult = new Result();
            ///Check
            ///
            //var PeriodList = ContextManager.GetObjectSet(new SYS_RPT_MST(), "RPT_MST")
            //    .Where(x => x.ACTIVE.Equals("Y") && x.YEAR.Equals("106")).Select(c => new { c.YEAR }).Distinct().AsNoTracking().ToList();

            var BuildTypeList = ContextManager.GetObjectSet(new SSYS_COMBOBOX_LIST(), "BUILD_TYPE")
                .Where(x => x.ACTIVE.Equals("Y") && x.DATA_TYPE.Equals("BUILD_TYPE")).OrderBy(x => x.SORTING_CODE).Select(c => new { c.DATA_ID, c.DATA_NAME }).AsNoTracking().ToList();

            var allowedUniversityType = new[] { "Reg", "Rel", "Tech" };
            var universityTypeList = ContextManager.GetObjectSet(new SSYS_COMBOBOX_LIST(), "UNIVERSITY_TYPE")
                .Where(x => x.ACTIVE.Equals("Y") && x.DATA_TYPE.Equals("UNIVERSITY_TYPE") && allowedUniversityType.Contains(x.DATA_ID)).OrderBy(x=>x.SORTING_CODE).Select(c => new { c.DATA_ID, c.DATA_NAME }).AsNoTracking().ToList();

           
            var universityList = ContextManager.GetObjectSet(new SYS_B_UNIVERSITY(), "SYS_B_UNIVERSITY")
               .Where(x => x.ACTIVE.Equals("Y") && x.IS_OLD.Equals("N") && allowedUniversityType.Contains(x.UNIVERSITY_TYPE)).OrderBy(x => x.UNIVERSITY_ID).Select(c => new { c.UNIVERSITY_ID, c.UNIVERSITY_NAME }).AsNoTracking().ToList();


            //ViewBag.PeriodList = new SelectList(PeriodList.ToList(), "DATA_ID", "DATA_NAME");
            ViewBag.BuildTypeList = new SelectList(BuildTypeList.ToList(), "DATA_ID", "DATA_NAME");
            ViewBag.universityTypeList = new SelectList(universityTypeList.ToList(), "DATA_ID", "DATA_NAME");
            ViewBag.universityList = new SelectList(universityList.ToList(), "UNIVERSITY_ID", "UNIVERSITY_NAME");

            if (FormModel.ValueList.ContainsKey("UniversityType"))
                FormModel.ValueList.Add("UniversityType", "");
            FormModel.Entity = new StatStudentStatisticsReportViewModel();
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }
    }
}