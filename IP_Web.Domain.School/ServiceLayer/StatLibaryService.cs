using IP_Web.DataAccess.Heip;
using IP_Web.Domain.Service.Report;
using IP_Web.Domain.School.ServiceLayer.Interface;
using IP_Web.Domain.School.ServiceLayer.ViewModel;
using IP_Web.Domain.School.ServiceLayer.PageParameter;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using IP_Web.Domain.School.ServiceLayer.ToruCard;
using IP_Web.Domain.Entities.StatCard;
using IP_Web.Domain.Entities.StatCard.Sample;
using IP_Web.Domain.School.OpenData.Interface;
using IP_Web.Domain.School.ServiceLayer.StatDefinition;
using Infrastructure.Helper.PageParameter;
using IP_Web.Service.ReportBase.Interface;
using IP_Web.Service.ReportBase.Specifications;

namespace IP_Web.Domain.School.ServiceLayer
{
    public class StatLibaryService : ReadOnlyReportService<StatLibaryViewModel, OPENDATA_STAT_U_LIBARY_STATISTICS_REPORT_VIEW>
        , IStatLibaryService
    {
        private readonly IReportDisplayFormService _reportDisplayFormService;
        protected List<string> reportDisplayFormList = new List<string>();
        private bool isNextVersionField;
        private readonly CurrentStateSpecification<StatLibaryViewModel> _currentStateSpecification;
        public StatLibaryService(
            IStatLibary statLibary
              , IReportDisplayFormService reportDisplayFormService
            , StatLibaryDefinitionCollection statLibaryDefinitionCollection
            ) : base(statLibary, statLibaryDefinitionCollection)
        {
            _reportDisplayFormService = reportDisplayFormService;
            isNextVersionField = _reportDisplayFormService.GetAll(x => x.REPORT_ID.Equals(ServiceName)).Any(x => x.STATUS.Contains("NEXT"));
            _currentStateSpecification = new CurrentStateSpecification<StatLibaryViewModel>();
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

        public override IEnumerable<StatLibaryViewModel> FilterExecuting(string Parameter, bool IsAudit)
        {
            if (IsAudit)
                AddCondition(x => x.ACTIVE.Equals("N"));
            else
                AddCondition(x => x.ACTIVE.Equals("Y"));
            if (!string.IsNullOrEmpty(Parameter))
            {
                StatLibaryParameterRequest parameters = ParameterTranslate.Deserialize<StatLibaryParameterRequest>(Parameter);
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

        public StatCardModel BuildSampleData(IEnumerable<StatLibaryViewModel> source, string objectId)
        {
            var sumList = source
                .Where(_currentStateSpecification.IsSatisfiedBy)
                .GroupBy(x => new { x.YEAR, x.UNIVERSITY_KEY })
                .SelectMany(m => new List<OpenDataSampleData>()
                {
                    new OpenDataSampleData{ Year = m.Key.YEAR, ObjectId = m.Key.UNIVERSITY_KEY, ItemType = "Chinese",Total=m.Sum(x => x.D_5_COUNT+x.D_6_COUNT+x.D_7_COUNT+x.D_8_COUNT+x.D_9_COUNT+x.D_10_COUNT+ x.D_11_COUNT+x.D_12_COUNT+x.D_13_COUNT) },
                    //new OpenDataSampleData{ Year = m.Key.YEAR, ObjectId = m.Key.UNIVERSITY_KEY, ItemType = "Philosophy",Total=m.Sum(x => x.D_6_COUNT) },
                    //new OpenDataSampleData{ Year = m.Key.YEAR, ObjectId = m.Key.UNIVERSITY_KEY, ItemType = "Religion",Total=m.Sum(x => x.D_7_COUNT) },
                    //new OpenDataSampleData{ Year = m.Key.YEAR, ObjectId = m.Key.UNIVERSITY_KEY, ItemType = "NaturalScience",Total=m.Sum(x => x.D_8_COUNT) },
                    //new OpenDataSampleData{ Year = m.Key.YEAR, ObjectId = m.Key.UNIVERSITY_KEY, ItemType = "AppliedScience",Total=m.Sum(x => x.D_9_COUNT) },
                    //new OpenDataSampleData{ Year = m.Key.YEAR, ObjectId = m.Key.UNIVERSITY_KEY, ItemType = "SocialScience",Total=m.Sum(x => x.D_10_COUNT) },
                    //new OpenDataSampleData{ Year = m.Key.YEAR, ObjectId = m.Key.UNIVERSITY_KEY, ItemType = "GeographyAndHistory",Total=m.Sum(x => x.D_11_COUNT) },
                    //new OpenDataSampleData{ Year = m.Key.YEAR, ObjectId = m.Key.UNIVERSITY_KEY, ItemType = "LanguageLiterature",Total=m.Sum(x => x.D_12_COUNT) },
                    //new OpenDataSampleData{ Year = m.Key.YEAR, ObjectId = m.Key.UNIVERSITY_KEY, ItemType = "Art",Total=m.Sum(x => x.D_13_COUNT) },
                    new OpenDataSampleData{ Year = m.Key.YEAR, ObjectId = m.Key.UNIVERSITY_KEY, ItemType = "ForeignLanguage",Total=m.Sum(x => x.D_14_COUNT) },
                    new OpenDataSampleData{ Year = m.Key.YEAR, ObjectId = m.Key.UNIVERSITY_KEY, ItemType = "Person-time",Total=m.Sum(x => x.D_25_COUNT) },
                    new OpenDataSampleData{ Year = m.Key.YEAR, ObjectId = m.Key.UNIVERSITY_KEY, ItemType = "Book-time",Total=m.Sum(x => x.D_26_COUNT) },
                }).ToList();

            StatLibaryCardModel card = new StatLibaryCardModel(sumList, objectId);
            card.ReportName = "圖書館統計";
            card.UnitOfMeasurement = "冊";
            //card.AddSampleData(sumList.Where(x => x.ItemType.Equals("Total")), objectId, "總類", "冊");
            //card.AddSampleData(sumList.Where(x => x.ItemType.Equals("Philosophy")), objectId, "哲學類", "冊");
            //card.AddSampleData(sumList.Where(x => x.ItemType.Equals("Religion")), objectId, "宗教類", "冊");
            //card.AddSampleData(sumList.Where(x => x.ItemType.Equals("NaturalScience")), objectId, "自然科學類", "冊");
            //card.AddSampleData(sumList.Where(x => x.ItemType.Equals("AppliedScience")), objectId, "應用科學類", "冊");
            //card.AddSampleData(sumList.Where(x => x.ItemType.Equals("SocialScience")), objectId, "社會科學類", "冊");
            //card.AddSampleData(sumList.Where(x => x.ItemType.Equals("GeographyAndHistory")), objectId, "史地類", "冊");
            //card.AddSampleData(sumList.Where(x => x.ItemType.Equals("LanguageLiterature")), objectId, "語言文學類", "冊");
            //card.AddSampleData(sumList.Where(x => x.ItemType.Equals("Art")), objectId, "藝術類", "冊");
            card.AddSampleData(sumList.Where(x => x.ItemType.Equals("Chinese")), objectId, "中文紙本圖書", "冊");
            card.AddSampleData(sumList.Where(x => x.ItemType.Equals("ForeignLanguage")), objectId, "外文紙本圖書", "冊");
            card.AddSampleData(sumList.Where(x => x.ItemType.Equals("Person-time")), objectId, "借閱人次", "人次");
            card.AddSampleData(sumList.Where(x => x.ItemType.Equals("Book-time")), objectId, "借閱冊次", "冊次");
            return card;
        }
    }
}