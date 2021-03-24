using IP_Web.DataAccess.Heip;
using IP_Web.Domain.Service.Report;
using IP_Web.Domain.School.ServiceLayer.Interface;
using IP_Web.Domain.School.ServiceLayer.ViewModel;
using IP_Web.Domain.School.ServiceLayer.PageParameter;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using IP_Web.Domain.School.OpenData.Interface;
using IP_Web.Domain.School.ServiceLayer.StatDefinition;
using Infrastructure.Helper.PageParameter;
using IP_Web.Service.ReportBase.Interface;

namespace IP_Web.Domain.School.ServiceLayer
{
    public class StatLibaryBookInforMationFundingService : ReadOnlyReportService<StatLibaryBookInforMationFundingViewModel, OPENDATA_STAT_U_LIBARY_BOOK_INFORMATION_FUNDING_REPORT_VIEW>, IStatLibaryBookInforMationFundingService
    {
        private readonly IReportDisplayFormService _reportDisplayFormService;
        protected List<string> reportDisplayFormList = new List<string>();
        public StatLibaryBookInforMationFundingService(
            IStatLibaryBookInforMationFunding statLibaryBookInforMationFunding
              , IReportDisplayFormService reportDisplayFormService
            , StatLibaryBookInforMationFundingDefinitionCollection statLibaryBookInforMationFundingDefinitionCollection
            ) : base(statLibaryBookInforMationFunding, statLibaryBookInforMationFundingDefinitionCollection)
        {
        }

        public override string[] ExportSheetHeader(string FormName, bool IsAuthenticated)
        {
            int Year = base.GetAllbyMemory(string.Format("{0}-{1}", "Audit", FormName), x => x.ACTIVE.Equals("Y")).Select(x => x.YEAR).Distinct().Max();
            if (IsReportAuditOperator)
            {
                var query = base.GetAllbyMemory(typeof(StatLibaryBookInforMationFundingService).ToString(), x => x.ACTIVE.Equals("N"));
                if (query.Count() > 0)
                    Year = query.Select(x => x.YEAR).Distinct().Max();
            }
            else
                Year = GetAllbyMemory(FormName, (x => x.ACTIVE.Equals("Y"))).Select(x => x.YEAR).Distinct().Max();
            string[] sheet_header =  {FormName,"學年度", "設立別", "學校類別","學校統計處代碼", "學校名稱"
                        ,string.Format("{0}學年度購買圖書經費",Year-2)
                        ,string.Format("{0}學年度學生數",Year-2)
                        ,string.Format("{0}學年度每生平均圖書經費",Year-2)
                        ,string.Format("{0}學年度購買圖書經費",Year-3)
                        ,string.Format("{0}學年度學生數",Year-3)
                        ,string.Format("{0}學年度每生平均圖書經費",Year-3)
                        ,string.Format("{0}學年度購買圖書經費",Year-4)
                        ,string.Format("{0}學年度學生數",Year-4)
                        ,string.Format("{0}學年度每生平均圖書經費",Year-4)
                        ,"近3學年度購買圖書經費之平均"};
            return sheet_header;
        }

        public override string[] ExportSheetColumn(bool IsAuthenticated)
        {
            string[] columnList = { "YEAR","BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME"
                        , "D_5_COUNT", "D_6_COUNT", "D_7_COUNT"
                        , "D_8_COUNT", "D_9_COUNT", "D_10_COUNT"
                        , "D_11_COUNT", "D_12_COUNT", "D_13_COUNT"
                        , "D_14_COUNT"
                };
            return columnList;
        }

        public override string ExportSheetFormName => string.Empty;

        private bool _IsReportAuditOperator;
        public override bool IsReportAuditOperator => _IsReportAuditOperator;

        public override string MoneyUnit => string.Empty;

        public override IEnumerable<StatLibaryBookInforMationFundingViewModel> FilterExecuting(string Parameter, bool IsAudit)
        {
            _IsReportAuditOperator = IsAudit;
            string CurrentYear = GetAll().Where(x => x.ACTIVE.Equals("Y")).Select(x => x.YEAR).Distinct().Max().ToString();
            if (IsAudit)
                AddCondition(x => x.ACTIVE.Equals("N"));
            else
                AddCondition(x => x.ACTIVE.Equals("Y") && x.YEAR.ToString().Contains(CurrentYear));
            if (!string.IsNullOrEmpty(Parameter))
            {
                StatLibaryBookInforMationFundingParameterRequest parameters = ParameterTranslate.Deserialize<StatLibaryBookInforMationFundingParameterRequest>(Parameter);
                if (parameters.Year != null && parameters.Year.Length > 0)
                    AddCondition(x => parameters.Year.Contains(x.YEAR.ToString()));
                if (parameters.BuildType != null && parameters.BuildType.Length > 0)
                    AddCondition(x => parameters.BuildType.Contains(x.BUILD_TYPE_ID.ToUpper()));
                if (parameters.UniversityType != null && parameters.UniversityType.Length > 0)
                    AddCondition(x => parameters.UniversityType.Contains(x.UNIVERSITY_TYPE_ID));
                if (parameters.UniversityList != null && parameters.UniversityList.Length > 0)
                    AddCondition(x => parameters.UniversityList.Contains(x.UNIVERSITY_KEY));
                if (parameters.UniversityKey != null && parameters.UniversityKey.Length > 0)
                    AddCondition(x => x.UNIVERSITY_KEY.Equals(parameters.UniversityKey));
            }
            _FilterResult = _FilterResult.OrderBy(x => x.YEAR).ThenBy(x => x.UNIVERSITY_ID);
            return _FilterResult;
        }
    }
}