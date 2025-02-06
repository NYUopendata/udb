using IP_Web.DataAccess.Heip;
using IP_Web.Domain.Service.Report;
using IP_Web.Domain.School.ServiceLayer.Interface;
using IP_Web.Domain.School.ServiceLayer.ToruCard;
using IP_Web.Domain.School.ServiceLayer.ViewModel;
using IP_Web.Domain.School.ServiceLayer.PageParameter;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using IP_Web.Domain.Entities.StatCard;
using IP_Web.Domain.Entities.StatCard.Sample;
using IP_Web.Domain.School.OpenData.Interface;
using IP_Web.Domain.School.ServiceLayer.StatDefinition;
using Infrastructure.Helper.PageParameter;
using IP_Web.Service.ReportBase.Interface;
using IP_Web.Service.ReportBase.Specifications;

namespace IP_Web.Domain.School.ServiceLayer
{
    public class StatAccommodationStatusService : ReadOnlyReportService<StatAccommodationStatusViewModel, OPENDATA_U_STAT_ACCOMMODATION_STATUS_REPORT_VIEW>, IStatAccommodationStatusService
    {
        private readonly IReportDisplayFormService _reportDisplayFormService;
        protected List<string> reportDisplayFormList = new List<string>();
        private bool isNextVersionField;
        private readonly CurrentStateSpecification<StatAccommodationStatusViewModel> _currentStateSpecification;
        public StatAccommodationStatusService(
            IStatAccommodationStatus statAccommodationStatus
              , IReportDisplayFormService reportDisplayFormService
        , StatAccommodationStatusDefinitionCollection statAccommodationStatusDefinitionCollection
            ) : base(statAccommodationStatus, statAccommodationStatusDefinitionCollection)
        {
            _reportDisplayFormService = reportDisplayFormService;
            isNextVersionField = _reportDisplayFormService.GetAll(x => x.REPORT_ID.Equals(ServiceName)).Any(x => x.STATUS.Contains("NEXT"));
            _currentStateSpecification = new CurrentStateSpecification<StatAccommodationStatusViewModel>();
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

        public override IEnumerable<StatAccommodationStatusViewModel> FilterExecuting(string Parameter, bool IsAudit)
        {
            if (IsAudit)
                AddCondition(x => x.ACTIVE.Equals("N"));
            else
                AddCondition(x => x.ACTIVE.Equals("Y"));
            if (!string.IsNullOrEmpty(Parameter))
            {
                StatAccommodationStatusParameterRequest parameters = ParameterTranslate.Deserialize<StatAccommodationStatusParameterRequest>(Parameter);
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
                    AddCondition(x => parameters.County.Contains(x.COUNTY_ID));
            }
            _FilterResult = _FilterResult.OrderBy(x => x.YEAR).ThenBy(x => x.UNIVERSITY_ID);
            return _FilterResult;
        }

        public StatCardModel BuildSampleData(IEnumerable<StatAccommodationStatusViewModel> source, string objectId)
        {
            var sumList = source
                .Where(_currentStateSpecification.IsSatisfiedBy)
                .GroupBy(x => new { x.YEAR, x.UNIVERSITY_KEY, x.COUNTY_NAME })
                .Select(m => new OpenDataSampleData
                {
                    Year = m.Key.YEAR,
                    ObjectId = m.Key.UNIVERSITY_KEY,
                    ItemType = m.Key.COUNTY_NAME,
                    Total = m.Sum(x => double.Parse(x.RESIDENCE_PERCENT.ToString()))
                }).ToList();
            string[] cityList = sumList.Where(x => x.ObjectId.Equals(objectId)).Select(x => x.ItemType).Distinct().ToArray();
            StatAccommodationStatusCardModel card = new StatAccommodationStatusCardModel(sumList, objectId);
            card.ReportName = "學校提供一年級學生住宿之比率";
            card.UnitOfMeasurement = "%";
            foreach (var city in cityList)
                card.AddSampleData(sumList.Where(x => x.ItemType.Equals(city)), objectId, city, "%");
            return card;
        }
    }
}