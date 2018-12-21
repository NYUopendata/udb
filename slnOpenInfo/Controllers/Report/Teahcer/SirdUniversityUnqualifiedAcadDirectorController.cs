using IP_Web.DataAccess.Heip;
using IP_Web.Domain.Teacher.OpenData.Interface;
using IP_Web.ReportBase.DataRequest;
using IP_Web.ReportBase.ExecuteResult;
using IP_Web.Service.Teacher.OpenData;
using IP_Web.Service.Teacher.OpenData.ViewModel;
using OpenData.Controllers.ReportBase;
using OpenData.Models.ComBoBoxList;
using System;

namespace OpenData.Controllers.Report.Teahcer
{
    public class SirdUniversityUnqualifiedAcadDirectorController : ReportBaseController<SirdUniversityUnqualifiedAcadDirectorViewModel, OPENDATA_T_SIRD_UNIVERSITY_UNQUALIFIED_ACAD_DIRECTOR_REPORT_VIEW, ISirdUniversityUnqualifiedAcadDirector>
    {
        public SirdUniversityUnqualifiedAcadDirectorController()
            : this(new SirdUniversityUnqualifiedAcadDirectorService())
        {
        }

        public SirdUniversityUnqualifiedAcadDirectorController(SirdUniversityUnqualifiedAcadDirectorService service)
            : base(service)
        {
        }

        // GET: StatStudentStatistics
        public override string ControllerName
        {
            get { return "SirdUniversityUnqualifiedAcadDirector"; }
        }

        public override string DisplayForm
        {
            get { return "_PartialSirdUniversityUnqualifiedAcadDirectorList"; }
        }

        public override string FilterForm
        {
            get { return "_PartialSirdUniversityUnqualifiedAcadDirectorFilter"; }
        }

        public override string RptType
        {
            get { return "教職類"; }
        }

        public override string FormName
        {
            //get { return "教13. 學校學術主管不符合聘任資格統計表-以「校」統計"; }
            get { return Service.ExportSheetFormName(Convert.ToBoolean(ViewData["IsAuthenticated"])); }
        }

        public override string[] SheetHeader
        {
            get
            {
                //            string[] sheet_header =  {this.FormName,"學年度", "設立別", "學校類別","學校統計處代碼", "學校名稱"
                //                ,"身分類別","學術主管不符合聘任資格之單位名稱"
                //};
                //            return sheet_header;
                return Service.ExportSheetHeader(User.Identity.IsAuthenticated);
            }
        }

        public override string[] SheetColumn
        {
            get
            {
                //string[] columnList = { "YEAR","BUILD_TYPE_NAME","UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID","UNIVERSITY_NAME"
                //                          ,"D_5_COUNT","D_6_COUNT"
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

            //ViewBag.PeriodList = new SelectList(PeriodList.ToList(), "DATA_ID", "DATA_NAME");
            ViewBag.BuildTypeList = SystemComboBoxList.GetBuildTypeList();
            ViewBag.universityTypeList = SystemComboBoxList.GetUniversityTypeList();
            ViewBag.universityList = DropDownList.GetUniversityList();

            FormModel.Entity = new SirdUniversityUnqualifiedAcadDirectorViewModel();
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }
    }
}