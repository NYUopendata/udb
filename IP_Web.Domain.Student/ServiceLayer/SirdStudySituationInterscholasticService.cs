using IP_Web.DataAccess.Heip;
using IP_Web.Domain.Service.Report;
using IP_Web.Domain.Student.ServiceLayer.Interface;
using IP_Web.Domain.Student.ServiceLayer.ViewModel;
using System.Collections.Generic;
using System.Linq;
using IP_Web.Domain.Student.ServiceLayer.PageParameter;
using IP_Web.Domain.Student.ServiceLayer.ToruCard;
using System.Web;
using IP_Web.Domain.Entities.StatCard;
using IP_Web.Domain.Entities.StatCard.Sample;
using IP_Web.Domain.Student.OpenData.Interface;
using IP_Web.Domain.Student.ServiceLayer.StatDefinition;
using Infrastructure.Helper.PageParameter;

namespace IP_Web.Domain.Student.ServiceLayer
{
    public class SirdStudySituationInterscholasticService : ReadOnlyReportService<SirdStudySituationInterscholasticViewModel, OPENDATA_SIRD_S_STUDY_SITUATION_INTERSCHOLASTIC_STATISTICS_REPORT_VIEW>, ISirdStudySituationInterscholasticService
    {
        public SirdStudySituationInterscholasticService(
            ISirdStudySituationInterscholastic sirdStudySituationInterscholastic
        , SirdStudySituationInterscholasticDefinitionCollection sirdStudySituationInterscholasticDefinitionCollection
            ) : base(sirdStudySituationInterscholastic, sirdStudySituationInterscholasticDefinitionCollection)
        {
        }

        public override string[] ExportSheetHeader(string FormName, bool IsAuthenticated)
        {
            return new string[] {FormName
            ,"學年度","學期", "設立別", "學校類別","學校統計處代碼", "學校名稱","系所代碼", "系所名稱"
            , "學制班別(日間)", "修讀校際選課人次小計", "修讀校際選課人次男", "修讀校際選課人次女" };
        }

        public override string[] ExportSheetColumn(bool IsAuthenticated)
        {
            string[] columnList = { "YEAR","SEMESTER", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME","ISCED_ID", "ISCED_NAME", "HEIP_SYSTEM_NAME"
                        , "D_6_COUNT", "D_7_COUNT", "D_8_COUNT"};
            return columnList;
        }

        public override string ExportSheetFormName => string.Empty;

        public override bool IsReportAuditOperator => true;

        public override IEnumerable<SirdStudySituationInterscholasticViewModel> FilterExecuting(string Parameter, bool IsAudit)
        {
            if (IsAudit)
                AddCondition(x => x.ACTIVE.Equals("N"));
            else
                AddCondition(x => x.ACTIVE.Equals("Y"));
            if (!string.IsNullOrEmpty(Parameter))
            {
                SirdStudySituationInterscholasticParameterRequest parameters = ParameterTranslate.Deserialize<SirdStudySituationInterscholasticParameterRequest>(Parameter);
                if (parameters.Year != null && parameters.Year.Length > 0)
                    AddCondition(x => parameters.Year.Contains(x.YEAR.ToString()));
                if (parameters.BuildType != null && parameters.BuildType.Length > 0)
                    AddCondition(x => parameters.BuildType.Contains(x.BUILD_TYPE_ID.ToUpper().ToString()));
                if (parameters.Semester != null && parameters.Semester.Length > 0)
                    AddCondition(x => parameters.Semester.Contains(x.SEMESTER.ToString()));
                if (parameters.UniversityType != null && parameters.UniversityType.Length > 0)
                    AddCondition(x => parameters.UniversityType.Contains(x.UNIVERSITY_TYPE_ID));
                if (parameters.UniversityList != null && parameters.UniversityList.Length > 0)
                    AddCondition(x => parameters.UniversityList.Contains(x.UNIVERSITY_KEY));
                if (parameters.UniversityKey != null && parameters.UniversityKey.Length > 0)
                    AddCondition(x => parameters.UniversityKey.Equals(x.UNIVERSITY_KEY));
                if (parameters.IscedId != null && parameters.IscedId.Length > 0 && parameters.IscedId != "N")
                    AddCondition(x => x.ISCED_ID.StartsWith(parameters.IscedId));
                if (parameters.EduSystemId != null && parameters.EduSystemId.Length > 0 && parameters.EduSystemId != "N")
                    AddCondition(x => x.HEIP_SYSTEM_ID.StartsWith(parameters.EduSystemId));
                if (!string.IsNullOrEmpty(parameters.DepartmentName))
                    AddCondition(x => x.ISCED_NAME.Contains(parameters.DepartmentName));
                if (parameters.EduSystem != null && parameters.EduSystem.Length > 0)
                    AddCondition(x => parameters.EduSystem.Contains(x.HEIP_SYSTEM_ID));
            }
            _FilterResult = _FilterResult.OrderBy(x => x.YEAR).ThenBy(x => x.SEMESTER).ThenBy(x => x.UNIVERSITY_ID)
                    .ThenBy(x => x.ISCED_ID).ThenBy(x => x.ISCED_NAME).ThenBy(x => x.SORTING_CODE);
            return _FilterResult;
        }

        public StatCardModel BuildSampleData(IEnumerable<SirdStudySituationInterscholasticViewModel> source, string objectId)
        {
            var sumList = source
                .GroupBy(x => new { x.YEAR, x.UNIVERSITY_KEY, x.SEMESTER })
                .Select(m => new OpenDataSampleData
                {
                    Year = m.Key.YEAR,
                    Semester = m.Key.SEMESTER == 1 ? "上" : "下",
                    ObjectId = m.Key.UNIVERSITY_KEY,
                    Total = m.Sum(x => x.D_6_COUNT)
                }).ToList();
            SirdStudySituationInterscholasticCardModel card = new SirdStudySituationInterscholasticCardModel(sumList, objectId);
            card.ReportName = "修讀校際選課人次";
            card.UnitOfMeasurement = "人";
            card.AddSampleData(sumList.Where(x => x.Semester.Equals("上")), objectId, "上學期", "人次");
            card.AddSampleData(sumList.Where(x => x.Semester.Equals("下")), objectId, "下學期", "人次");
            return card;
        }
    }
}