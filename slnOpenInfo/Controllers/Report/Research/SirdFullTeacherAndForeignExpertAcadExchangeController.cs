using IP_Web.DataAccess.Heip;
using IP_Web.DataAccess.Repository.DbContextFactory;
using IP_Web.Domain.Research.OpenData.Interface;
using IP_Web.Extension.Pagination;
using IP_Web.ReportBase.DataRequest;
using IP_Web.ReportBase.MemoryCache;
using IP_Web.Service.Research.OpenData;
using IP_Web.Service.Research.OpenData.ViewModel;
using Newtonsoft.Json;
using OpenData.Controllers.ReportBase;
using OpenData.Models.ComBoBoxList;
using OpenData.Models.CardModel.Research;
using OpenData.Models.PageParameter;
using OpenData.Models.PageParameter.Research;
using OpenData.Models.ViewModel;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Json;
using System.Text;
using System.Web.Mvc;
using IP_Web.ReportBase.ExecuteResult;

namespace OpenData.Controllers.Report.Research
{
    public class SirdFullTeacherAndForeignExpertAcadExchangeController : ReportBaseController<SirdFullTeacherAndForeignExpertAcadExchangeViewModel, OPENDATA_R_SIRD_FULL_TEACHER_AND_FOREIGN_EXPERT_ACAD_EXCHANGE_REPORT_VIEW, ISirdFullTeacherAndForeignExpertAcadExchange>
    {
        // GET: StatUniversityRegistrationRateStatistics
        public SirdFullTeacherAndForeignExpertAcadExchangeController()
            : this(new SirdFullTeacherAndForeignExpertAcadExchangeService())
        {
        }

        public SirdFullTeacherAndForeignExpertAcadExchangeController(SirdFullTeacherAndForeignExpertAcadExchangeService service)
            : base(service)
        {
        }

        // GET: StatStudentStatistics
        public override string ControllerName
        {
            get { return "SirdFullTeacherAndForeignExpertAcadExchange"; }
        }

        public override string DisplayForm
        {
            get { return "_PartialSirdFullTeacherAndForeignExpertAcadExchangeList"; }
        }

        public override string FilterForm
        {
            get { return "_PartialSirdFullTeacherAndForeignExpertAcadExchangeFilter"; }
        }

        public override string RptType
        {
            get { return "研究類"; }
        }

        public override string FormName
        {
            //get { return "研6-1. 學校及專任教師學術交流活動情形表-以「系、所」統計"; }
            get { return Service.ExportSheetFormName(Convert.ToBoolean(ViewData["IsAuthenticated"])); }
        }

        public override string[] SheetHeader
        {
            get
            {
                //            string[] sheet_header =  {this.FormName,"學年度", "設立別", "學校類別","學校統計處代碼", "學校名稱","系所名稱"
                //		,"國家/地區別"
                //		,"境外學者來訪人次","專任教師參與人次"
                //	//, "境外學者來訪人次-國際學術研討會發表論文", "境外學者來訪人次-國際學術合作", "境外學者來訪人次-演講","境外學者來訪人次-研習活動","境外學者來訪人次-講學"
                //	//, "專任教師參與人次-國際學術研討會發表論文", "專任教師參與人次-國際學術合作", "專任教師參與人次-演講","專任教師參與人次-研習活動","專任教師參與人次-講學"

                //};
                //            return sheet_header;
                return Service.ExportSheetHeader(User.Identity.IsAuthenticated);
            }
        }

        public override string[] SheetColumn
        {
            get
            {
                //          string[] columnList = { "YEAR", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME","ISCED_NAME"
                //,"AREA"
                //,"D_3_COUNT","D_4_COUNT"
                ////, "D_5_COUNT", "D_6_COUNT", "D_7_COUNT", "D_8_COUNT", "D_9_COUNT"
                ////, "D_10_COUNT", "D_11_COUNT", "D_12_COUNT", "D_13_COUNT", "D_14_COUNT"
                //};
                //          return columnList;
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

            var allowedUniversityType = new[] { "Reg", "Tech", "Rel" };
            var universityTypeList = ContextManager.GetObjectSet(new SSYS_COMBOBOX_LIST(), "UNIVERSITY_TYPE")
                .Where(x => x.ACTIVE.Equals("Y") && x.DATA_TYPE.Equals("UNIVERSITY_TYPE") && allowedUniversityType.Contains(x.DATA_ID)).OrderBy(x => x.SORTING_CODE).Select(c => new { c.DATA_ID, c.DATA_NAME }).AsNoTracking().ToList();

    

            //ViewBag.PeriodList = new SelectList(PeriodList.ToList(), "DATA_ID", "DATA_NAME");
            ViewBag.BuildTypeList = new SelectList(BuildTypeList.ToList(), "DATA_ID", "DATA_NAME");
            ViewBag.universityTypeList = new SelectList(universityTypeList.ToList(), "DATA_ID", "DATA_NAME");
            ViewBag.universityList = DropDownList.GetUniversityList();

            FormModel.Entity = new SirdFullTeacherAndForeignExpertAcadExchangeViewModel();
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }
    }
}