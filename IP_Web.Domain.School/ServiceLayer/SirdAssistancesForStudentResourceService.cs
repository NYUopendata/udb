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

namespace IP_Web.Domain.School.ServiceLayer
{
    public class SirdAssistancesForStudentResourceService : ReadOnlyReportService<SirdAssistancesForStudentResourceViewModel, OPENDATA_U_SIRD_SELF_RAISED_FUNDS_TO_PROVIDE_STUDENT_GRANTS_REPORT_VIEW>, ISirdAssistancesForStudentResourceService
    {
        public SirdAssistancesForStudentResourceService(
            ISirdAssistancesForStudentResource sirdAssistancesForStudentResource
        , SirdAssistancesForStudentResourceDefinitionCollection sirdAssistancesForStudentResourceDefinitionCollection
            ) : base(sirdAssistancesForStudentResource, sirdAssistancesForStudentResourceDefinitionCollection)
        {
        }

        public override string[] ExportSheetHeader(string FormName, bool IsAuthenticated)
        {
            return new string[]   {FormName
            ,"學年度", "設立別", "學校類別","學校統計處代碼", "學校名稱", "生活助學金", "緊急紓困助學金", "住宿優惠"
                    , "工讀助學金", "研究生獎助學金" };
        }

        public override string[] ExportSheetColumn(bool IsAuthenticated)
        {
            string[] columnList = { "YEAR", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME"
                    , "LIFE_SUPPORT", "EMERGENCY_RELIEF", "ACCOMMODATION_OFFER", "WORK_STUDY_GRANT", "GRADUATE" };
            return columnList;
        }

        public override string ExportSheetFormName => string.Empty;

        public override bool IsReportAuditOperator => true;

        public override IEnumerable<SirdAssistancesForStudentResourceViewModel> FilterExecuting(string Parameter, bool IsAudit)
        {
            if (IsAudit)
                AddCondition(x => x.ACTIVE.Equals("N"));
            else
                AddCondition(x => x.ACTIVE.Equals("Y"));
            if (!string.IsNullOrEmpty(Parameter))
            {
                SirdAssistancesForStudentResourceParameterRequest parameters = ParameterTranslate.Deserialize<SirdAssistancesForStudentResourceParameterRequest>(Parameter);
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

        public StatCardModel BuildSampleData(IEnumerable<SirdAssistancesForStudentResourceViewModel> source, string objectId)
        {
            var sumList = source.GroupBy(x => new { x.YEAR, x.UNIVERSITY_KEY })
                .SelectMany(m => new List<OpenDataSampleData>()
                {
                    new OpenDataSampleData{ Year = m.Key.YEAR, ObjectId = m.Key.UNIVERSITY_KEY, ItemType = "DisadvantagedStudent",Total=m.Sum(x => double.Parse((x.LIFE_SUPPORT + x.EMERGENCY_RELIEF + x.ACCOMMODATION_OFFER ).ToString())) },
                    new OpenDataSampleData{ Year = m.Key.YEAR, ObjectId = m.Key.UNIVERSITY_KEY, ItemType = "PartTime",Total=m.Sum(x => double.Parse((x.WORK_STUDY_GRANT).ToString())) },
                    new OpenDataSampleData{ Year = m.Key.YEAR, ObjectId = m.Key.UNIVERSITY_KEY, ItemType = "MasterStudent",Total=m.Sum(x => double.Parse( x.GRADUATE.ToString())) },
                }).ToList().OrderBy(p => p.Total);
            SirdAssistancesForStudentResourceCardModel card = new SirdAssistancesForStudentResourceCardModel(sumList, objectId);
            card.ReportName = "學校自籌助學措施之金額";
            card.UnitOfMeasurement = "元";
            card.AddSampleData(sumList.Where(x => x.ItemType.Equals("DisadvantagedStudent")), objectId, "弱勢助學措施", "元");
            card.AddSampleData(sumList.Where(x => x.ItemType.Equals("PartTime")), objectId, "工讀助學金", "元");
            card.AddSampleData(sumList.Where(x => x.ItemType.Equals("MasterStudent")), objectId, "研究生獎學金", "元");
            return card;
        }
    }
}