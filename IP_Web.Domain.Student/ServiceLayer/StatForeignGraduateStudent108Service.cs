using Infrastructure.Helper.PageParameter;
using IP_Web.DataAccess.Heip;
using IP_Web.Domain.Entities.StatCard;
using IP_Web.Domain.Entities.StatCard.Sample;
using IP_Web.Domain.Service.Report;
using IP_Web.Domain.Student.OpenData.Interface;
using IP_Web.Domain.Student.ServiceLayer.Interface;
using IP_Web.Domain.Student.ServiceLayer.PageParameter;
using IP_Web.Domain.Student.ServiceLayer.StatDefinition;
using IP_Web.Domain.Student.ServiceLayer.ToruCard;
using IP_Web.Domain.Student.ServiceLayer.ViewModel;
using IP_Web.Service.ReportBase;
using IP_Web.Service.ReportBase.Interface;
using System.Collections.Generic;
using System.Linq;
using IP_Web.Service.ReportBase.Specifications;

namespace IP_Web.Domain.Student.ServiceLayer
{
    public class StatForeignGraduateStudent108Service : ReadOnlyReportService<StatForeignGraduateStudentViewModel, OPENDATA_S_STAT_FOREIGN_GRADUATE_STUDENT_108_STATISTICS_REPORT_VIEW>, IStatForeignGraduateStudent108Service
    {
        private readonly IReportDisplayFormService _reportDisplayFormService;
        protected List<string> reportDisplayFormList = new List<string>();
        private bool isNextVersionField;
        private readonly CurrentStateSpecification<StatForeignGraduateStudentViewModel> _currentStateSpecification;
        public StatForeignGraduateStudent108Service(
            IStatForeignGraduateStudent108 statForeignGraduateStudent
             , IReportDisplayFormService reportDisplayFormService
        , StatForeignGraduateStudent108DefinitionCollection statForeignGraduateStudentDefinitionCollection
            ) : base(statForeignGraduateStudent, statForeignGraduateStudentDefinitionCollection)
        {
            _reportDisplayFormService = reportDisplayFormService;
            isNextVersionField = _reportDisplayFormService.GetAll(x => x.REPORT_ID.Equals(ServiceName)).Any(x => x.STATUS.Contains("NEXT"));
            _currentStateSpecification = new CurrentStateSpecification<StatForeignGraduateStudentViewModel>();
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

        public override IEnumerable<StatForeignGraduateStudentViewModel> FilterExecuting(string Parameter, bool IsAudit)
        {
            if (IsAudit)
                AddCondition(x => x.ACTIVE.Equals("N"));
            else
                AddCondition(x => x.ACTIVE.Equals("Y"));
            if (!string.IsNullOrEmpty(Parameter))
            {
                StatForeignGraduateStudentParameterRequest parameters = ParameterTranslate.Deserialize<StatForeignGraduateStudentParameterRequest>(Parameter);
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
                if (parameters.IscedId != null && parameters.IscedId.Length > 0 && parameters.IscedId != "N")
                    AddCondition(x => x.ISCED_ID.StartsWith(parameters.IscedId));
                if (parameters.EduSystemId != null && parameters.EduSystemId.Length > 0 && parameters.EduSystemId != "N")
                    AddCondition(x => x.HEIP_SYSTEM_ID.Equals(parameters.EduSystemId));
                if (!string.IsNullOrEmpty(parameters.DepartmentName))
                {
                    AddCondition(x => x.ISCED_NAME.Contains(parameters.DepartmentName));
                }
                if (parameters.EduSystem != null && parameters.EduSystem.Length > 0)
                    AddCondition(x => parameters.EduSystem.Contains(x.HEIP_SYSTEM_ID));
                if (parameters.AreaNation != null && parameters.AreaNation.Length > 0)
                    AddCondition(x => parameters.AreaNation.Contains(x.AREA_ID));
            }
            _FilterResult = _FilterResult.OrderBy(x => x.YEAR).ThenBy(x => x.UNIVERSITY_ID)
                    .ThenBy(x => x.ISCED_ID).ThenBy(x => x.ISCED_NAME).ThenBy(x => x.SORTING_CODE);
            return _FilterResult;
        }

        public StatCardModel BuildSampleData(IEnumerable<StatForeignGraduateStudentViewModel> source, string objectId)
        {
            var sumList = source
                .Where(_currentStateSpecification.IsSatisfiedBy)
                .GroupBy(x => new { x.YEAR, x.UNIVERSITY_KEY })
                .SelectMany(m => new List<OpenDataSampleData>()
                {
                    new OpenDataSampleData{ Year = m.Key.YEAR, ObjectId = m.Key.UNIVERSITY_KEY, ItemType = "Outland",Total=m.Sum(x => x.D_5_COUNT) },
                    new OpenDataSampleData{ Year = m.Key.YEAR, ObjectId = m.Key.UNIVERSITY_KEY, ItemType = "Foreign",Total=m.Sum(x => double.Parse(x.D_8_COUNT.ToString())) },
                    new OpenDataSampleData{ Year = m.Key.YEAR, ObjectId = m.Key.UNIVERSITY_KEY, ItemType = "China",Total=m.Sum(x => double.Parse(x.D_17_COUNT.ToString())) },
                    new OpenDataSampleData{ Year = m.Key.YEAR, ObjectId = m.Key.UNIVERSITY_KEY, ItemType = "Overseas",Total=m.Sum(x =>double.Parse( x.D_11_COUNT.ToString())) },
                    new OpenDataSampleData{ Year = m.Key.YEAR, ObjectId = m.Key.UNIVERSITY_KEY, ItemType = "HK",Total=m.Sum(x => double.Parse(x.D_14_COUNT.ToString())) },
                }).ToList();
            StatForeignGraduateStudentCardModel card = new StatForeignGraduateStudentCardModel(sumList, objectId);
            card.ReportName = "畢業境外生數";
            card.UnitOfMeasurement = "人";
            card.AddSampleData(sumList.Where(x => x.ItemType.Equals("Outland")), objectId, "畢業境外生", "人");
            return card;
        }
    }
}