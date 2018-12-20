using IP_Web.DataAccess.Heip;
using IP_Web.Domain.Research.OpenData.Interface;
using IP_Web.ReportBase.DataRequest;
using IP_Web.ReportBase.ExecuteResult;
using IP_Web.Service.Research.OpenData;
using IP_Web.Service.Research.OpenData.ViewModel;
using OpenData.Controllers.ReportBase;
using OpenData.Models.ComBoBoxList;
using System;

namespace OpenData.Controllers.Report.Research
{
    public class SirdIntellectualPropertyUseController : ReportBaseController<SirdIntellectualPropertyUseViewModel, OPENDATA_SIRD_R_INTELLECTUAL_PROPERTY_USE_REPORT_VIEW, ISirdIntellectualPropertyUse>
    {
        // GET: StatUniversityRegistrationRateStatistics
        public SirdIntellectualPropertyUseController()
            : this(new SirdIntellectualPropertyUseService())
        {
        }

        public SirdIntellectualPropertyUseController(SirdIntellectualPropertyUseService service)
            : base(service)
        {
        }

        // GET: StatStudentStatistics
        public override string ControllerName
        {
            get { return "SirdIntellectualPropertyUse"; }
        }

        public override string DisplayForm
        {
            get { return "_PartialSirdIntellectualPropertyUseList"; }
        }

        public override string FilterForm
        {
            get { return "_PartialSirdIntellectualPropertyUseFilter"; }
        }

        public override string RptType
        {
            get { return "研究類"; }
        }

        public override string FormName
        {
            //get { return "研4.學校各種智慧財產權衍生運用總金額-以「校」統計"; }
            get { return Service.ExportSheetFormName(Convert.ToBoolean(ViewData["IsAuthenticated"])); }
        }

        public override string[] SheetHeader
        {
            get
            {
                //須繳交科發基金之金額	不須繳交科發基金之金額
                //科技部 經濟部 中研院 其他部會

                //string[] sheet_header =  {this.FormName,"年度", "設立別", "學校類別","學校統計處代碼", "學校名稱", "須繳交科發基金之金額(單位：元)-科技部", "須繳交科發基金之金額(單位：元)-經濟部", "須繳交科發基金之金額(單位：元)-中研院","須繳交科發基金之金額(單位：元)-其他部會"
                //    , "不須繳交科發基金之金額(單位：元)" };
                //return sheet_header;
                return Service.ExportSheetHeader(User.Identity.IsAuthenticated);
            }
        }

        public override string[] SheetColumn
        {
            get
            {
                //string[] columnList = { "YEAR", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE", "UNIVERSITY_ID", "UNIVERSITY_NAME", "Tech_Dollar", "Economic_Dollar", "Research_Total", "Other_Total", "Non_Total" };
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

            FormModel.Entity = new SirdIntellectualPropertyUseViewModel();
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }
    }
}