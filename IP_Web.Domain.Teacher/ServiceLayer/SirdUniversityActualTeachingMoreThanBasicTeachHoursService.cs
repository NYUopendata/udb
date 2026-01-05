using IP_Web.DataAccess.Heip;
using IP_Web.Domain.Service.Report;
using System.Collections.Generic;
using System.Linq;
using IP_Web.Domain.Teacher.ServiceLayer.ViewModel;
using IP_Web.Domain.Teacher.ServiceLayer.Interface;
using IP_Web.Domain.Teacher.ServiceLayer.PageParameter;
using IP_Web.Domain.Entities.StatCard;
using IP_Web.Domain.Teacher.ServiceLayer.ToruCard;
using IP_Web.Domain.Entities.StatCard.Sample;
using IP_Web.Domain.Teacher.OpenData.Interface;
using IP_Web.Domain.Teacher.ServiceLayer.StatDefinition;
using Infrastructure.Helper.PageParameter;
using IP_Web.Service.ReportBase.Interface;
using IP_Web.Service.ReportBase.Specifications;

namespace IP_Web.Domain.Teacher.ServiceLayer
{
    public class SirdUniversityActualTeachingMoreThanBasicTeachHoursService : ReadOnlyReportService<SirdUniversityActualTeachingMoreThanBasicTeachHoursViewModel, OPENDATA_T_SIRD_UNIVERSITY_ACTUAL_TEACHING_MORE_THAN_BASIC_TEACH_HOURS_REPORT_VIEW>, ISirdUniversityActualTeachingMoreThanBasicTeachHoursService
    {
        private readonly IReportDisplayFormService _reportDisplayFormService;
        protected List<string> reportDisplayFormList = new List<string>();
        private bool isNextVersionField;
        private readonly CurrentStateSpecification<SirdUniversityActualTeachingMoreThanBasicTeachHoursViewModel> _currentStateSpecification;
        public SirdUniversityActualTeachingMoreThanBasicTeachHoursService(
            ISirdUniversityActualTeachingMoreThanBasicTeachHours sirdUniversityActualTeachingMoreThanBasicTeachHours
             , IReportDisplayFormService reportDisplayFormService
            , SirdUniversityActualTeachingMoreThanBasicTeachHoursDefinitionCollection sirdUniversityActualTeachingMoreThanBasicTeachHoursDefinitionCollection
            ) : base(sirdUniversityActualTeachingMoreThanBasicTeachHours, sirdUniversityActualTeachingMoreThanBasicTeachHoursDefinitionCollection)
        {
            _reportDisplayFormService = reportDisplayFormService;
            isNextVersionField = _reportDisplayFormService.GetAll(x => x.REPORT_ID.Equals(ServiceName)).Any(x => x.STATUS.Contains("NEXT"));
            _currentStateSpecification = new CurrentStateSpecification<SirdUniversityActualTeachingMoreThanBasicTeachHoursViewModel>();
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

        public override IEnumerable<SirdUniversityActualTeachingMoreThanBasicTeachHoursViewModel> FilterExecuting(string Parameter, bool IsAudit)
        {
            if (IsAudit)
                AddCondition(x => x.ACTIVE.Equals("N"));
            else
                AddCondition(x => x.ACTIVE.Equals("Y"));
            if (!string.IsNullOrEmpty(Parameter))
            {
                SirdUniversityActualTeachingMoreThanBasicTeachHoursParameterRequest parameters
                    = ParameterTranslate.Deserialize<SirdUniversityActualTeachingMoreThanBasicTeachHoursParameterRequest>(Parameter);
                if (parameters.Year != null && parameters.Year.Length > 0)
                    AddCondition(x => parameters.Year.Contains(x.YEAR.ToString()));
                if (parameters.SEMESTER != null && parameters.SEMESTER.Length > 0)
                    AddCondition(x => parameters.SEMESTER.Contains(x.SEMESTER.ToString()));
                if (parameters.BuildType != null && parameters.BuildType.Length > 0)
                    AddCondition(x => parameters.BuildType.Contains(x.BUILD_TYPE_ID.ToUpper()));
                if (parameters.UniversityType != null && parameters.UniversityType.Length > 0)
                    AddCondition(x => parameters.UniversityType.Contains(x.UNIVERSITY_TYPE_ID));
                if (parameters.UniversityList != null && parameters.UniversityList.Length > 0)
                    AddCondition(x => parameters.UniversityList.Contains(x.UNIVERSITY_KEY));
                if (parameters.UniversityKey != null && parameters.UniversityKey.Length > 0)
                    AddCondition(x => x.UNIVERSITY_KEY.Equals(parameters.UniversityKey));

                if (parameters.Class != null && parameters.Class.Length > 0)
                    AddCondition(x => parameters.Class.Contains(x.Class.ToString()));
            }
            _FilterResult = _FilterResult.OrderBy(x => x.YEAR).ThenBy(x => x.UNIVERSITY_ID);
            return _FilterResult;
        }

        public StatCardModel BuildSampleData(IEnumerable<SirdUniversityActualTeachingMoreThanBasicTeachHoursViewModel> source, string objectId)
        {
            var sumList = source
                .Where(_currentStateSpecification.IsSatisfiedBy)
                .GroupBy(x => new { x.YEAR, x.UNIVERSITY_KEY })
                .Select(m => new OpenDataSampleData
                {
                    Year = m.Key.YEAR,
                    ObjectId = m.Key.UNIVERSITY_KEY,
                    Total = 0
                }).ToList().OrderBy(p => p.Total);
            SirdUniversityActualTeachingMoreThanBasicTeachHoursCardModel card = new SirdUniversityActualTeachingMoreThanBasicTeachHoursCardModel(sumList, objectId);
            card.ReportName = " 私立學校編制內專任教師平均支給數額與公立學校支給數額比較表";
            return card;
        }
    }
}