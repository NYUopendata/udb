using IP_Web.DataAccess.Heip;
using IP_Web.Domain.Student.ServiceLayer.Interface;
using IP_Web.Domain.Student.ServiceLayer.ViewModel;
using System.Collections.Generic;
using System.Linq;
using IP_Web.Domain.Student.ServiceLayer.PageParameter;
using IP_Web.Domain.Student.ServiceLayer.ToruCard;
using System.Web;
using IP_Web.Domain.Service.Report;
using IP_Web.Domain.Entities.StatCard;
using IP_Web.Domain.Entities.StatCard.Sample;
using IP_Web.Domain.Student.OpenData.Interface;
using IP_Web.Domain.Student.ServiceLayer.StatDefinition;
using Infrastructure.Helper.PageParameter;
using IP_Web.Service.ReportBase;
using IP_Web.Service.ReportBase.Interface;
using IP_Web.Service.ReportBase.Specifications;

namespace IP_Web.Domain.Student.ServiceLayer
{
    public class SirdContinuingEducationAndExchangeStudent108Service : ReadOnlyReportService<SirdContinuingEducationAndExchangeStudentViewModel, OPENDATA_S_SIRD_CONTINUING_EDUCATION_AND_EXCHANGE_STUDENTS_108_STATISTICS_REPORT_VIEW>, ISirdContinuingEducationAndExchangeStudent108Service
    {
        private readonly IReportDisplayFormService _reportDisplayFormService;
        protected List<string> reportDisplayFormList = new List<string>();
        private bool isNextVersionField;
        private readonly CurrentStateSpecification<SirdContinuingEducationAndExchangeStudentViewModel> _currentStateSpecification;
        public SirdContinuingEducationAndExchangeStudent108Service(
            ISirdContinuingEducationAndExchangeStudent108 sirdContinuingEducationAndExchangeStudent
              , IReportDisplayFormService reportDisplayFormService
        , SirdContinuingEducationAndExchangeStudent108DefinitionCollection sirdContinuingEducationAndExchangeStudentDefinitionCollection
            ) : base(sirdContinuingEducationAndExchangeStudent, sirdContinuingEducationAndExchangeStudentDefinitionCollection)
        {
            _reportDisplayFormService = reportDisplayFormService;
            isNextVersionField = _reportDisplayFormService.GetAll(x => x.REPORT_ID.Equals(ServiceName)).Any(x => x.STATUS.Contains("NEXT"));
            _currentStateSpecification = new CurrentStateSpecification<SirdContinuingEducationAndExchangeStudentViewModel>();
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

        //public override bool IsNextVersionField => throw new System.NotImplementedException();

        public override IEnumerable<SirdContinuingEducationAndExchangeStudentViewModel> FilterExecuting(string Parameter, bool IsAudit)
        {
            if (IsAudit)
                AddCondition(x => x.ACTIVE.Equals("N"));
            else
                AddCondition(x => x.ACTIVE.Equals("Y"));
            if (!string.IsNullOrEmpty(Parameter))
            {
                SirdContinuingEducationAndExchangeStudentParameterRequest parameters = ParameterTranslate.Deserialize<SirdContinuingEducationAndExchangeStudentParameterRequest>(Parameter);
                if (parameters.Year != null && parameters.Year.Length > 0)
                    AddCondition(x => parameters.Year.Contains(x.YEAR.ToString()));
                if (parameters.Semester != null && parameters.Semester.Length > 0)
                    AddCondition(x => parameters.Semester.Contains(x.SEMESTER.ToString()));
                if (parameters.BuildType != null && parameters.BuildType.Length > 0)
                    AddCondition(x => parameters.BuildType.Contains(x.BUILD_TYPE_ID.ToUpper()));
                if (parameters.UniversityType != null && parameters.UniversityType.Length > 0)
                    AddCondition(x => parameters.UniversityType.Contains(x.UNIVERSITY_TYPE_ID));
                if (parameters.UniversityList != null && parameters.UniversityList.Length > 0)
                    AddCondition(x => parameters.UniversityList.Contains(x.UNIVERSITY_KEY));
                if (parameters.UniversityKey != null && parameters.UniversityKey.Length > 0)
                    AddCondition(x => x.UNIVERSITY_KEY.Equals(parameters.UniversityKey));
                if (parameters.IscedId != null && parameters.IscedId.Length > 0 && parameters.IscedId != "N")
                    AddCondition(x => x.ISCED_ID.StartsWith(parameters.IscedId));
                if (parameters.EduSystemId != null && parameters.EduSystemId.Length > 0 && parameters.EduSystemId != "N")
                    AddCondition(x => x.HEIP_SYSTEM_ID.Equals(parameters.EduSystemId));
                if (!string.IsNullOrEmpty(parameters.DepartmentName))
                    AddCondition(x => x.ISCED_NAME.Contains(parameters.DepartmentName));
                if (parameters.EduSystem != null && parameters.EduSystem.Length > 0)
                    AddCondition(x => parameters.EduSystem.Contains(x.HEIP_SYSTEM_ID));
                if (parameters.AreaNation != null && parameters.AreaNation.Length > 0)
                    AddCondition(x => parameters.AreaNation.Contains(x.AREA_ID));
            }
            _FilterResult = _FilterResult.OrderBy(x => x.YEAR).ThenBy(x => x.SEMESTER).ThenBy(x => x.UNIVERSITY_ID)
                    .ThenBy(x => x.ISCED_ID).ThenBy(x => x.ISCED_NAME).ThenBy(x => x.AREA_ID).ThenBy(x => x.SORTING_CODE);
            return _FilterResult;
        }

        public StatCardModel BuildSampleData(IEnumerable<SirdContinuingEducationAndExchangeStudentViewModel> source, string objectId)
        {
            var sumList = source
                .Where(_currentStateSpecification.IsSatisfiedBy)
                .GroupBy(x => new { x.YEAR, x.UNIVERSITY_KEY, x.SEMESTER })
                .SelectMany(m => new List<OpenDataSampleData>()
                {
                    new OpenDataSampleData{ Year = m.Key.YEAR,Semester= m.Key.SEMESTER== 1 ? "上" : "下", ObjectId = m.Key.UNIVERSITY_KEY, ItemType = "ExpiredTerm",Total=m.Sum(x => x.D_7_COUNT) },
                    new OpenDataSampleData{ Year = m.Key.YEAR,Semester= m.Key.SEMESTER== 1 ? "上" : "下", ObjectId = m.Key.UNIVERSITY_KEY, ItemType = "UnexpiredTerm",Total=m.Sum(x => x.D_10_COUNT) },
                }).ToList();

            SirdContinuingEducationAndExchangeStudentCardModel card = new SirdContinuingEducationAndExchangeStudentCardModel(sumList, objectId)
            {
                ReportName = "日間學制本國學生出國進修交流人數",
                UnitOfMeasurement = "人"
            };
            card.AddSampleData(sumList.Where(x => x.Semester.Equals("上") && x.ItemType.Equals("ExpiredTerm")), objectId, "上學期至少1學期(修讀學分)以上", "人");
            card.AddSampleData(sumList.Where(x => x.Semester.Equals("上") && x.ItemType.Equals("UnexpiredTerm")), objectId, "上學期未滿1學期(修讀學分)", "人");
            card.AddSampleData(sumList.Where(x => x.Semester.Equals("下") && x.ItemType.Equals("ExpiredTerm")), objectId, "下學期至少1學期(修讀學分)以上", "人");
            card.AddSampleData(sumList.Where(x => x.Semester.Equals("下") && x.ItemType.Equals("UnexpiredTerm")), objectId, "下學期未滿1學期(修讀學分)", "人");
            return card;
        }
    }
}