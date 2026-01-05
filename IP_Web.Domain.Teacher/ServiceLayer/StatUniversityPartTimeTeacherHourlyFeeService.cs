using IP_Web.DataAccess.Heip;
using IP_Web.Domain.Teacher.ServiceLayer.Interface;
using IP_Web.Domain.Teacher.ServiceLayer.ViewModel;
using System.Collections.Generic;
using System.Linq;
using IP_Web.Domain.Teacher.ServiceLayer.PageParameter;
using IP_Web.Domain.Service.Report;
using IP_Web.Domain.Teacher.OpenData.Interface;
using IP_Web.Domain.Teacher.ServiceLayer.StatDefinition;
using Infrastructure.Helper.PageParameter;
using IP_Web.Service.ReportBase.Interface;
using IP_Web.Domain.Entities.StatCard;
using IP_Web.Domain.Entities.StatCard.Sample;
using IP_Web.Domain.Teacher.ServiceLayer.ToruCard;
using IP_Web.Service.ReportBase.Specifications;

namespace IP_Web.Domain.Teacher.ServiceLayer
{
    public class StatUniversityPartTimeTeacherHourlyFeeService : ReadOnlyReportService<StatUniversityPartTimeTeacherHourlyFeeViewModel, OPENDATA_T_STAT_UNIVERSITY_PART_TIME_TEACHER_HOURLY_FEE_REPORT_VIEW>, IStatUniversityPartTimeTeacherHourlyFeeService
    {
        private readonly IReportDisplayFormService _reportDisplayFormService;
        protected List<string> reportDisplayFormList = new List<string>();
        private bool isNextVersionField;
        private readonly CurrentStateSpecification<StatUniversityPartTimeTeacherHourlyFeeViewModel> _currentStateSpecification;
        public StatUniversityPartTimeTeacherHourlyFeeService(
            IStatUniversityPartTimeTeacherHourlyFee statUniversityPartTimeTeacherHourlyFee
             , IReportDisplayFormService reportDisplayFormService
            , StatUniversityPartTimeTeacherHourlyFeeDefinitionCollection DefinitionCollection
            ) : base(statUniversityPartTimeTeacherHourlyFee, DefinitionCollection)
        {
            _reportDisplayFormService = reportDisplayFormService;
            isNextVersionField = _reportDisplayFormService.GetAll(x => x.REPORT_ID.Equals(ServiceName)).Any(x => x.STATUS.Contains("NOW"));
            _currentStateSpecification = new CurrentStateSpecification<StatUniversityPartTimeTeacherHourlyFeeViewModel>();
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

        public override string MoneyUnit => "(單位：元)";

        public override IEnumerable<StatUniversityPartTimeTeacherHourlyFeeViewModel> FilterExecuting(string Parameter, bool IsAudit)
        {
            if (IsAudit)
                AddCondition(x => x.ACTIVE.Equals("N"));
            else
                AddCondition(x => x.ACTIVE.Equals("Y"));
            if (!string.IsNullOrEmpty(Parameter))
            {
                StatUniversityPartTimeTeacherHourlyFeeParameterRequest parameters = ParameterTranslate.Deserialize<StatUniversityPartTimeTeacherHourlyFeeParameterRequest>(Parameter);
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
                if (parameters.TimeType != null && parameters.TimeType.Length > 0)
                    AddCondition(x => parameters.TimeType.Contains(x.TEACH_TYPE));
            }
            _FilterResult = _FilterResult.OrderBy(x => x.YEAR).ThenBy(x => x.UNIVERSITY_ID);
            return _FilterResult;
        }

        public StatCardModel BuildSampleData(IEnumerable<StatUniversityPartTimeTeacherHourlyFeeViewModel> source, string objectId)
        {
            var sumList = source
                .Where(_currentStateSpecification.IsSatisfiedBy)
                .GroupBy(x => new { x.YEAR, x.UNIVERSITY_KEY,x.TEACH_TYPE })
                .SelectMany(m => new List<OpenDataSampleData>()
                {
                    new OpenDataSampleData{ Year = m.Key.YEAR, ObjectId = m.Key.UNIVERSITY_KEY, ItemType = "Professor",Total=m.Sum(x => x.PROFESSOR) },
                    new OpenDataSampleData{ Year = m.Key.YEAR, ObjectId = m.Key.UNIVERSITY_KEY, ItemType = "Associate_Professor",Total=m.Sum(x => x.ASSOCIATE_PROFESSOR) },
                    new OpenDataSampleData{ Year = m.Key.YEAR, ObjectId = m.Key.UNIVERSITY_KEY, ItemType = "Assistant_Professor",Total=m.Sum(x => x.ASSISTANT_PROFESSOR) },
                    new OpenDataSampleData{ Year = m.Key.YEAR, ObjectId = m.Key.UNIVERSITY_KEY, ItemType = "Lecturer",Total=m.Sum(x => x.LECTURER) },
                }).ToList();
            StatUniversityPartTimeTeacherHourlyFeeCardModel card = new StatUniversityPartTimeTeacherHourlyFeeCardModel(sumList, objectId);
            card.ReportName = "私立學校兼任教師鐘點費";
            return card;
        }
    }
}