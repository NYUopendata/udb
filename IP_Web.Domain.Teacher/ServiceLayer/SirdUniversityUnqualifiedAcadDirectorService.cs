using IP_Web.DataAccess.Heip;
using IP_Web.Domain.Teacher.ServiceLayer.Interface;
using IP_Web.Domain.Teacher.ServiceLayer.ViewModel;
using System.Collections.Generic;
using System.Linq;
using IP_Web.Domain.Teacher.ServiceLayer.PageParameter;
using System.Web;
using IP_Web.Domain.Service.Report;
using IP_Web.Domain.Teacher.ServiceLayer.ToruCard;
using IP_Web.Domain.Entities.StatCard;
using IP_Web.Domain.Entities.StatCard.Sample;
using IP_Web.Domain.Teacher.OpenData.Interface;
using IP_Web.Domain.Teacher.ServiceLayer.StatDefinition;
using Infrastructure.Helper.PageParameter;

namespace IP_Web.Domain.Teacher.ServiceLayer
{
    public class SirdUniversityUnqualifiedAcadDirectorService : ReadOnlyReportService<SirdUniversityUnqualifiedAcadDirectorViewModel, OPENDATA_T_SIRD_UNIVERSITY_UNQUALIFIED_ACAD_DIRECTOR_REPORT_VIEW>
        , ISirdUniversityUnqualifiedAcadDirectorService
    {
        public SirdUniversityUnqualifiedAcadDirectorService(
            ISirdUniversityUnqualifiedAcadDirector sirdUniversityUnqualifiedAcadDirector
            , SirdUniversityUnqualifiedAcadDirectorDefinitionCollection sirdUniversityUnqualifiedAcadDirectorDefinitionCollection
            ) : base(sirdUniversityUnqualifiedAcadDirector, sirdUniversityUnqualifiedAcadDirectorDefinitionCollection)
        {
        }

        public override string[] ExportSheetHeader(string FormName, bool IsAuthenticated)
        {
            return new string[] {FormName,"學年度", "設立別", "學校類別","學校統計處代碼", "學校名稱"
                    ,"身分類別","學術主管不符合聘任資格且未改善之單位名稱","備註"};
        }

        public override string[] ExportSheetColumn(bool IsAuthenticated)
        {
            string[] columnList = { "YEAR","BUILD_TYPE_NAME","UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID","UNIVERSITY_NAME"
                                          ,"D_5_COUNT","D_6_COUNT","COMMENT"
                                       };
            return columnList;
        }

        public override string ExportSheetFormName => string.Empty;

        public override bool IsReportAuditOperator => true;

        public override IEnumerable<SirdUniversityUnqualifiedAcadDirectorViewModel> FilterExecuting(string Parameter, bool IsAudit)
        {
            if (IsAudit)
                AddCondition(x => x.ACTIVE.Equals("N"));
            else
                AddCondition(x => x.ACTIVE.Equals("Y"));
            if (!string.IsNullOrEmpty(Parameter))
            {
                SirdUniversityUnqualifiedAcadDirectorParameterRequest parameters = ParameterTranslate.Deserialize<SirdUniversityUnqualifiedAcadDirectorParameterRequest>(Parameter);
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
            _FilterResult = _FilterResult.OrderBy(x => x.YEAR).ThenBy(x => x.UNIVERSITY_ID)
                    .ThenBy(x => x.D_5_COUNT).ThenBy(x => x.D_6_COUNT);
            return _FilterResult;
        }

        public StatCardModel BuildSampleData(IEnumerable<SirdUniversityUnqualifiedAcadDirectorViewModel> source, string objectId)
        {
            var sumList = source
                .GroupBy(x => new { x.YEAR, x.UNIVERSITY_KEY })
                .Select(m => new OpenDataSampleData
                {
                    Year = m.Key.YEAR,
                    ObjectId = m.Key.UNIVERSITY_KEY,
                    Total = m.Count()
                })
                .ToList().OrderBy(p => p.Total);

            SirdUniversityUnqualifiedAcadDirectorCardModel card = new SirdUniversityUnqualifiedAcadDirectorCardModel(sumList, objectId);
            card.ReportName = "學校學術主管不符合聘任資格統計";
            card.UnitOfMeasurement = "人";
            card.AddSampleData(sumList, objectId, "人數", "人");
            return card;
        }
    }
}