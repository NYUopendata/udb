using IP_Web.DataAccess.Heip;
using IP_Web.Domain.Service.Report;
using IP_Web.Domain.School.ServiceLayer.Interface;
using IP_Web.Domain.School.ServiceLayer.ViewModel;
using IP_Web.Domain.School.ServiceLayer.PageParameter;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using IP_Web.Domain.Entities.StatCard;
using IP_Web.Domain.Entities.StatCard.Sample;
using IP_Web.Domain.School.ServiceLayer.ToruCard;
using IP_Web.Domain.School.OpenData.Interface;
using IP_Web.Domain.School.ServiceLayer.StatDefinition;
using Infrastructure.Helper.PageParameter;
using IP_Web.Service.ReportBase.Interface;
using IP_Web.Service.ReportBase.Specifications;

namespace IP_Web.Domain.School.ServiceLayer
{
    public class StatStudentDormitoryService : ReadOnlyReportService<StatStudentDormitoryViewModel, OPENDATA_STAT_U_STUDENT_DORMITORY_REPORT_VIEW>, IStatStudentDormitoryService
    {
        private readonly IReportDisplayFormService _reportDisplayFormService;
        protected List<string> reportDisplayFormList = new List<string>();
        private bool isNextVersionField;
        private readonly CurrentStateSpecification<StatStudentDormitoryViewModel> _currentStateSpecification;
        public StatStudentDormitoryService(
            IStatStudentDormitory statStudentDormitory
              , IReportDisplayFormService reportDisplayFormService
        , StatStudentDormitoryDefinitionCollection statStudentDormitoryDefinitionCollection
            ) : base(statStudentDormitory, statStudentDormitoryDefinitionCollection)
        {
            _reportDisplayFormService = reportDisplayFormService;
            _currentStateSpecification = new CurrentStateSpecification<StatStudentDormitoryViewModel>();
            isNextVersionField = _reportDisplayFormService.GetAll(x => x.REPORT_ID.Equals(ServiceName)).Any(x => x.STATUS.Contains("NEXT"));
        }

        public override string[] ExportSheetHeader(string FormName, bool IsAuthenticated)
        {
            if (IsAuthenticated & isNextVersionField)
                reportDisplayFormList = _reportDisplayFormService.GetAll(x => x.REPORT_ID.Equals(ServiceName) && x.STATUS.Equals("NEXT")).Select(x => x.SHEET_HEADER).ToList();
            else
                reportDisplayFormList = _reportDisplayFormService.GetAll(x => x.REPORT_ID.Equals(ServiceName) && x.STATUS.Equals("NOW")).Select(x => x.SHEET_HEADER).ToList();

            reportDisplayFormList.Insert(0, FormName);
            return reportDisplayFormList.ToArray();
        }
        public override string[] ExportSheetColumn(bool IsAuthenticated)
        {
            if (IsAuthenticated & isNextVersionField)
                reportDisplayFormList = _reportDisplayFormService.GetAll(x => x.REPORT_ID.Equals(ServiceName) && x.STATUS.Equals("NEXT")).Select(x => x.SHEET_COLUMN).ToList();
            else
                reportDisplayFormList = _reportDisplayFormService.GetAll(x => x.REPORT_ID.Equals(ServiceName) && x.STATUS.Equals("NOW")).Select(x => x.SHEET_COLUMN).ToList();

            return reportDisplayFormList.ToArray();
        }
        public override string ExportSheetFormName => string.Empty;

        public override bool IsReportAuditOperator => true;

        public override string MoneyUnit => string.Empty;

        public override IEnumerable<StatStudentDormitoryViewModel> FilterExecuting(string Parameter, bool IsAudit)
        {
            if (IsAudit)
                AddCondition(x => x.ACTIVE.Equals("N"));
            else
                AddCondition(x => x.ACTIVE.Equals("Y"));
            if (!string.IsNullOrEmpty(Parameter))
            {
                StatStudentDormitoryParameterRequest parameters = ParameterTranslate.Deserialize<StatStudentDormitoryParameterRequest>(Parameter);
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
                if (parameters.County != null && parameters.County.Length > 0)
                    AddCondition(x => parameters.County.Contains(x.CITY_ID));
            }
            _FilterResult = _FilterResult.OrderBy(x => x.YEAR).ThenBy(x => x.UNIVERSITY_ID);
            return _FilterResult;
        }

        public StatCardModel BuildSampleData(IEnumerable<StatStudentDormitoryViewModel> source, string objectId)
        {
            var sumList = source
                .Where(_currentStateSpecification.IsSatisfiedBy)
                .Where(x => !string.IsNullOrEmpty(x.CITY) && !string.IsNullOrEmpty(x.UNIVERSITY_KEY))
                // RESIDENCE_PERCENT 在資料庫是 nullable，必須過濾 null 值和 0 值
                .Where(x => x.RESIDENCE_PERCENT > 0)
                .GroupBy(x => new { x.YEAR, x.UNIVERSITY_KEY, x.CITY })
                .Select(m => new OpenDataSampleData
                {
                    Year = m.Key.YEAR,
                    ObjectId = m.Key.UNIVERSITY_KEY,
                    ItemType = m.Key.CITY,
                    Total = m.Sum(x => (double)x.RESIDENCE_PERCENT)
                }).ToList();


            string[] cityList = sumList
                .Where(x => x.ObjectId != null && x.ObjectId.Equals(objectId))
                .Select(x => x.ItemType)
                .Where(x => x != null) // 確保 ItemType 不為 null
                .Distinct()
                .ToArray();
            StatStudentDormitoryCardModel card = new StatStudentDormitoryCardModel(sumList, objectId);
            card.ReportName = "提供學生住宿比率";
            card.UnitOfMeasurement = "%";
            foreach (var city in cityList)
            {
                if (city != null) // 額外的安全檢查
                {
                    card.AddSampleData(sumList.Where(x => x.ItemType != null && x.ItemType.Equals(city)), objectId, city, "%");
                }
            }
            return card;
        }
    }
}