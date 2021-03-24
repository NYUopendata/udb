using IP_Web.DataAccess.Heip;
using IP_Web.Domain.Teacher.ServiceLayer.Interface;
using IP_Web.Domain.Teacher.ServiceLayer.ViewModel;
using System.Collections.Generic;
using System.Linq;
using IP_Web.Domain.Teacher.ServiceLayer.PageParameter;
using System.Web;
using IP_Web.Domain.Service.Report;
using IP_Web.Domain.Teacher.OpenData.Interface;
using IP_Web.Domain.Teacher.ServiceLayer.StatDefinition;
using Infrastructure.Helper.PageParameter;
using IP_Web.Service.ReportBase.Interface;

namespace IP_Web.Domain.Teacher.ServiceLayer
{
    public class StatUniversityRegularTeacherYearRatioService : ReadOnlyReportService<StatUniversityRegularTeacherYearRatioViewModel, OPENDATA_STAT_T_UNIVERSITY_REGULAR_TEACHER_YEAR_RATIO_REPORT_VIEW>
        , IStatUniversityRegularTeacherYearRatioService
    {
        private readonly IReportDisplayFormService _reportDisplayFormService;
        protected List<string> reportDisplayFormList = new List<string>();
        public StatUniversityRegularTeacherYearRatioService(
            IStatUniversityRegularTeacherYearRatio statUniversityRegularTeacherYearRatio
             , IReportDisplayFormService reportDisplayFormService
            , StatUniversityRegularTeacherYearRatioDefinitionCollection statUniversityRegularTeacherYearRatioDefinitionCollection
            ) : base(statUniversityRegularTeacherYearRatio, statUniversityRegularTeacherYearRatioDefinitionCollection)
        {
        }

        public override string[] ExportSheetHeader(string FormName, bool IsAuthenticated)
        {
            int Year = GetAllbyMemory(FormName, (x => x.ACTIVE.Equals("Y"))).Select(x => x.YEAR).Distinct().Max();
            if (IsReportAuditOperator)
            {
                var query = base.GetAllbyMemory(typeof(StatUniversityRegularTeacherYearRatioService).ToString(), x => x.ACTIVE.Equals("N"));
                if (query.Count() > 0)
                    Year = query.Select(x => x.YEAR).Distinct().Max();
            }
            string[] sheet_header =  {FormName,"學年度", "設立別", "學校類別","學校統計處代碼", "學校名稱"
                        ,string.Format("專任教師數{0}學年度",Year)
                        ,string.Format("專任教師數{0}學年度",Year-1)
                        ,string.Format("專任教師數{0}學年度",Year-2)
                        ,string.Format("專任教師數{0}學年度",Year-3)
                        ,string.Format("專任教師增減比率(%) {0}學年度",Year)
                        ,string.Format("專任教師增減比率(%) {0}學年度",Year-1)
                        ,string.Format("專任教師增減比率(%) {0}學年度",Year-2)
                };
            return sheet_header;
        }

        public override string[] ExportSheetColumn(bool IsAuthenticated)
        {
            string[] columnList = { "YEAR","BUILD_TYPE_NAME","UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID","UNIVERSITY_NAME"
                                          ,"CURRENT_TEACHER_COUNT","NEARLY_1_TEACHER_COUNT","NEARLY_2_TEACHER_COUNT","NEARLY_3_TEACHER_COUNT"
                                          ,"CURRENT_GROWTH_RATE","NEARLY_1_GROWTH_RATE","NEARLY_2_GROWTH_RATE"
                                       };
            return columnList;
        }

        public override string ExportSheetFormName => string.Empty;

        private bool _IsReportAuditOperator;
        public override bool IsReportAuditOperator => _IsReportAuditOperator;

        public override string MoneyUnit => string.Empty;

        public override IEnumerable<StatUniversityRegularTeacherYearRatioViewModel> FilterExecuting(string Parameter, bool IsAudit)
        {
            _IsReportAuditOperator = IsAudit;
            string CurrentYear = GetAll().Where(x => x.ACTIVE.Equals("Y")).Select(x => x.YEAR).Distinct().Max().ToString();
            if (IsAudit)
                AddCondition(x => x.ACTIVE.Equals("N"));
            else
                AddCondition(x => x.ACTIVE.Equals("Y") && x.YEAR.ToString().Contains(CurrentYear));

            if (!string.IsNullOrEmpty(Parameter))
            {
                StatUniversityRegularTeacherYearRatioParameterRequest parameters = ParameterTranslate.Deserialize<StatUniversityRegularTeacherYearRatioParameterRequest>(Parameter);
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