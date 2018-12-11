using IP_Web.DataAccess.Heip;
using IP_Web.DataAccess.Repository.DbContextFactory;
using IP_Web.Domain.Teacher.OpenData.Interface;
using IP_Web.Extension.Pagination;
using IP_Web.ReportBase.DataRequest;
using IP_Web.ReportBase.MemoryCache;
using IP_Web.ReportBase.ExecuteResult;
using IP_Web.Service.Teacher.OpenData;
using IP_Web.Service.Teacher.OpenData.ViewModel;
using Newtonsoft.Json;
using OpenData.Controllers.ReportBase;
using OpenData.Models.ComBoBoxList;
using OpenData.Models.CardModel.Teacher;
using OpenData.Models.PageParameter;
using OpenData.Models.PageParameter.Teacher;
using OpenData.Models.ViewModel;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Json;
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace OpenData.Controllers.Report.Teahcer
{
    public class StatForeignTeacherController : ReportBaseController<StatForeignTeacherViewModel, OPENDATA_STAT_T_FOREIGN_TEACHER_STATISTICS_REPORT_VIEW, IStatForeignTeacher>
    {

        public StatForeignTeacherController()
            : this(new StatForeignTeacherService())
        {

        }
        public StatForeignTeacherController(StatForeignTeacherService service)
            : base(service)
        {

        }

        // GET: StatStudentStatistics
        public override string ControllerName
        {
            get { return "StatForeignTeacher"; }
        }

        public override string DisplayForm
        {
            get { return "_PartialStatForeignTeacherList"; }
        }

        public override string FilterForm
        {
            get { return "_PartialStatForeignTeacherFilter"; }
        }

        public override string RptType
        {
            get { return "教職類"; }
        }
        public override string FormName
        {
			//get { return "教3-1.外籍專任教師數-以「系(所)」統計"; }
			get { return Service.ExportSheetFormName(Convert.ToBoolean(ViewData["IsAuthenticated"])); }
		}
        public override string[] SheetHeader
        {
            get
            {
                //string[] sheet_header =  {this.FormName,"學年度", "設立別", "學校類別","學校統計處代碼", "學校名稱","單位代碼", "單位名稱", "外籍專任教師-教師總數", "外籍專任教師-教師總數男"
                //    , "外籍專任教師-教師總數女", "外籍專任教師-教授男","外籍專任教師-教授女","外籍專任教師-副教授男","外籍專任教師-副教授女","外籍專任教師-助理教授男","外籍專任教師-助理教授女","外籍專任教師-講師男","外籍專任教師-講師女"
                //    ,"外籍專任教師-其他教師男","外籍專任教師-其他教師女"
                //    //,"專任助理教授以上總人數","專任助理教授以上總人數男","專任助理教授以上總人數女"
                //    //,"專任講師以上總人數","專任講師以上總人數男","專任講師以上總人數女"
                //};
                //return sheet_header;
				return Service.ExportSheetHeader(User.Identity.IsAuthenticated);
			}
        }
        public override string[] SheetColumn
        {
            get
            {
                //string[] columnList = { "YEAR","BUILD_TYPE_NAME","UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME","ISCED_ID", "ISCED_NAME"
                //        ,"D_5_COUNT","D_6_COUNT","D_7_COUNT","D_8_COUNT","D_9_COUNT","D_10_COUNT","D_11_COUNT","D_12_COUNT","D_13_COUNT"
                //                          ,"D_14_COUNT","D_15_COUNT","D_16_COUNT","D_17_COUNT"
                //                          //,"D_18_COUNT","D_19_COUNT","D_20_COUNT","D_21_COUNT","D_22_COUNT"
                //                          //,"D_23_COUNT"
                //                       };
                //return columnList;
				return Service.ExportSheetColumn(User.Identity.IsAuthenticated);
			}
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

            var allowedUniversityType = new[] { "Reg", "Tech","Rel" };
            var universityTypeList = ContextManager.GetObjectSet(new SSYS_COMBOBOX_LIST(), "UNIVERSITY_TYPE")
                .Where(x => x.ACTIVE.Equals("Y") && x.DATA_TYPE.Equals("UNIVERSITY_TYPE") && allowedUniversityType.Contains(x.DATA_ID)).OrderBy(x => x.SORTING_CODE).Select(c => new { c.DATA_ID, c.DATA_NAME }).AsNoTracking().ToList();


            var universityList = DropDownList.GetUniversityList().Select(c => new { c.UNIVERSITY_KEY, c.UNIVERSITY_NAME }).ToList();

            //ViewBag.PeriodList = new SelectList(PeriodList.ToList(), "DATA_ID", "DATA_NAME");
            ViewBag.BuildTypeList = new SelectList(BuildTypeList.ToList(), "DATA_ID", "DATA_NAME");
            ViewBag.universityTypeList = new SelectList(universityTypeList.ToList(), "DATA_ID", "DATA_NAME");
            ViewBag.universityList = new SelectList(universityList.ToList(), "UNIVERSITY_KEY", "UNIVERSITY_NAME");

            FormModel.Entity = new StatForeignTeacherViewModel();
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }

    }
}