using IP_Web.DataAccess.Heip;
using IP_Web.Domain.Student.OpenData;
using IP_Web.Domain.Service.Report;
using IP_Web.Domain.Student.ServiceLayer.Interface;
using IP_Web.Domain.Student.ServiceLayer.ViewModel;
using System.Collections.Generic;
using System.Linq;
using IP_Web.Domain.Helper.PageParameter;
using IP_Web.Domain.Student.ServiceLayer.PageParameter;
using IP_Web.Domain.Student.ServiceLayer.ToruCard;
using IP_Web.Domain.Entities.StatCard.Sample;
using IP_Web.Domain.Entities.StatCard;
using IP_Web.Domain.Student.OpenData.Interface;
using IP_Web.Domain.Student.ServiceLayer.StatDefinition;

namespace IP_Web.Domain.Student.ServiceLayer
{
    public class StatUniversityRegistrationRateService : ReadOnlyReportService<StatUniversityRegistrationRateViewModel, OPENDATA_STAT_UNIVERSITY_REGISTRATION_RATE_STATISTICS_REPORT_VIEW>, IStatUniversityRegistrationRateService
    {
        public StatUniversityRegistrationRateService(
            IStatUniversityRegistrationRate statUniversityRegistrationRate
        , StatUniversityRegistrationRateDefinitionCollection statUniversityRegistrationRateDefinitionCollection
            ) : base(statUniversityRegistrationRate, statUniversityRegistrationRateDefinitionCollection)
        {
        }

        public override string[] ExportSheetHeader(string FormName)
        {
            return new string[] {FormName,"學年度", "設立別", "學校類別","學校統計處代碼", "學校名稱", "當學年度全校總量內核定新生招生名額(A)"
                    , "當學年度全校新生保留入學資格人數(B)", "當學年度全校總量內新生招生核定名額之實際註冊人數(C)","當學年度全校境外(新生)學生實際註冊人數（D）全校境外(新生)學生實際註冊人數(D)(107學年度新增)","當學年度全校新生註冊率(％)E=〔(C+D)/(A-B+D)〕*100％","全校招生特色說明" };
        }

        public override string[] ExportSheetColumn(bool IsAuthenticated)
        {
            string[] columnList = {"YEAR", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME"
                        , "D_5_COUNT", "D_6_COUNT", "D_7_COUNT", "D_10_COUNT", "D_8_COUNT", "D_9_COUNT" };
            return columnList;
        }

        public override string ExportSheetFormName => string.Empty;

        public override bool IsReportAuditOperator => true;

        public override IEnumerable<StatUniversityRegistrationRateViewModel> FilterExecuting(string Parameter, bool IsAudit)
        {
            if (IsAudit)
                AddCondition(x => x.ACTIVE.Equals("N"));
            else
                AddCondition(x => x.ACTIVE.Equals("Y"));
            if (!string.IsNullOrEmpty(Parameter))
            {
                StatUniversityRegistrationRateParameterRequest parameters = ParameterTranslate.Deserialize<StatUniversityRegistrationRateParameterRequest>(Parameter);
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
            _FilterResult = _FilterResult.OrderBy(x => x.YEAR).ThenBy(x => x.SEMESTER).ThenBy(x => x.UNIVERSITY_ID);
            return _FilterResult;
        }

        public List<StatUniversityRegistrationRateViewModel> GetRegistationRate()
        {
            var RegistationRateList = GetAllbyMemory(ExportSheetFormName, x => x.ACTIVE.Equals("Y"));
            var CurrentRegistationRate = RegistationRateList.Where(x => x.YEAR.Equals(RegistationRateList.Max(y => y.YEAR))).OrderBy(x => x.UNIVERSITY_ID).ToList();
            return CurrentRegistationRate;
        }

        public StatCardModel BuildSampleData(IEnumerable<StatUniversityRegistrationRateViewModel> source, string objectId)
        {
            var sumList = source.GroupBy(x => new { x.YEAR, x.UNIVERSITY_KEY }).Select(m => new OpenDataSampleData
            {
                Year = m.Key.YEAR,
                ObjectId = m.Key.UNIVERSITY_KEY,
                Total = m.Sum(x => double.Parse(x.D_8_COUNT.ToString()))
            }).ToList().OrderBy(p => p.Total);
            StatUniversityRegistrationRateCardModel card = new StatUniversityRegistrationRateCardModel(sumList, objectId);
            card.ReportName = "全校新生註冊率";
            card.UnitOfMeasurement = "%";
            card.AddSampleData(sumList, objectId, "註冊率", "%");
            card.WithdrawalMechanismSpec();
            return card;
        }
    }
}