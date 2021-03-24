using IP_Web.DataAccess.Heip;
using IP_Web.Domain.Teacher.ServiceLayer.Interface;
using IP_Web.Domain.Teacher.ServiceLayer.ViewModel;
using System.Collections.Generic;
using System.Linq;
using IP_Web.Domain.Teacher.ServiceLayer.PageParameter;
using IP_Web.Domain.Teacher.ServiceLayer.ToruCard;
using System.Web;
using IP_Web.Domain.Service.Report;
using IP_Web.Domain.Entities.StatCard;
using System;
using System.Linq.Expressions;
using IP_Web.Domain.Entities.StatCard.Sample;
using IP_Web.Domain.Teacher.OpenData.Interface;
using IP_Web.Domain.Teacher.ServiceLayer.StatDefinition;
using Infrastructure.Helper.PageParameter;
using IP_Web.Service.ReportBase.Interface;

namespace IP_Web.Domain.Teacher.ServiceLayer
{
 
    public class SirdUniversityRegularTeacherClassHourService : ReadOnlyReportService<SirdUniversityRegularTeacherClassHourViewModel, OPENDATA_SIRD_UNIVERSITY_TEACHER_STATISTICS_CLASS_HOUR_REPORT_VIEW>
        , ISirdUniversityRegularTeacherClassHourService
    {
        private readonly IReportDisplayFormService _reportDisplayFormService;
        protected List<string> reportDisplayFormList = new List<string>();
        private bool isNextVersionField;
        public SirdUniversityRegularTeacherClassHourService(
            ISirdUniversityRegularTeacherClassHour sirdUniversityRegularTeacherClassHour
             , IReportDisplayFormService reportDisplayFormService
            , SirdUniversityRegularTeacherClassHourDefinitionCollection sirdUniversityRegularTeacherClassHourDefinitionCollection
            ) : base(sirdUniversityRegularTeacherClassHour, sirdUniversityRegularTeacherClassHourDefinitionCollection)
        {
            _reportDisplayFormService = reportDisplayFormService;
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

        public override string MoneyUnit => throw new NotImplementedException();

        public override IEnumerable<SirdUniversityRegularTeacherClassHourViewModel> FilterExecuting(string Parameter, bool IsAudit)
        {
            if (IsAudit)
                AddCondition(x => x.ACTIVE.Equals("N"));
            else
                AddCondition(x => x.ACTIVE.Equals("Y"));
            if (!string.IsNullOrEmpty(Parameter))
            {
                SirdRegularTeacherClassHourParameterRequest parameters = ParameterTranslate.Deserialize<SirdRegularTeacherClassHourParameterRequest>(Parameter);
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

        public StatCardModel BuildSampleData(IEnumerable<SirdUniversityRegularTeacherClassHourViewModel> source, string objectId)
        {
            var sumList = source
                .GroupBy(x => new { x.YEAR, x.UNIVERSITY_KEY })
                .SelectMany(m => new List<OpenDataSampleData>()
                {
                    new OpenDataSampleData{ Year = m.Key.YEAR, ObjectId = m.Key.UNIVERSITY_KEY, ItemType = "Professor",Total=m.Sum(x => double.Parse(x.D_5_COUNT.ToString())) },
                    new OpenDataSampleData{ Year = m.Key.YEAR, ObjectId = m.Key.UNIVERSITY_KEY, ItemType = "AssociateProfessor",Total=m.Sum(x => double.Parse(x.D_6_COUNT.ToString())) },
                    new OpenDataSampleData{ Year = m.Key.YEAR, ObjectId = m.Key.UNIVERSITY_KEY, ItemType = "AssistantProfessor",Total=m.Sum(x => double.Parse(x.D_7_COUNT.ToString())) },
                    new OpenDataSampleData{ Year = m.Key.YEAR, ObjectId = m.Key.UNIVERSITY_KEY, ItemType = "Lecturer",Total=m.Sum(x => double.Parse(x.D_8_COUNT.ToString())) },
                    new OpenDataSampleData{ Year = m.Key.YEAR, ObjectId = m.Key.UNIVERSITY_KEY, ItemType = "Other",Total=m.Sum(x => double.Parse(x.D_9_COUNT.ToString())) },
                }).ToList();

            UniversityRegularTeacherClassHourCardModel card = new UniversityRegularTeacherClassHourCardModel(sumList, objectId);
            card.ReportName = "專任教師平均每週授課時數";
            card.UnitOfMeasurement = "小時";
            card.AddSampleData(sumList.Where(x => x.ItemType.Equals("Professor")), objectId, "教授", "小時");
            card.AddSampleData(sumList.Where(x => x.ItemType.Equals("AssociateProfessor")), objectId, "副教授", "小時");
            card.AddSampleData(sumList.Where(x => x.ItemType.Equals("AssistantProfessor")), objectId, "助理教授", "小時");
            card.AddSampleData(sumList.Where(x => x.ItemType.Equals("Lecturer")), objectId, "講師", "小時");
            card.AddSampleData(sumList.Where(x => x.ItemType.Equals("Other")), objectId, "其他教師", "小時");
            return card;
        }
    }
}