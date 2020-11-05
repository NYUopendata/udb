using IP_Web.DataAccess.Heip;
using IP_Web.Domain.Teacher.OpenData;
using IP_Web.Domain.Teacher.ServiceLayer.Interface;
using IP_Web.Domain.Teacher.ServiceLayer.ViewModel;
using System.Collections.Generic;
using System.Linq;
using IP_Web.Domain.Teacher.ServiceLayer.PageParameter;
using IP_Web.Domain.Teacher.ServiceLayer.ToruCard;
using System.Web;
using IP_Web.Domain.Service.Report;
using IP_Web.Domain.Entities.StatCard;
using IP_Web.Domain.Entities.StatCard.Sample;
using IP_Web.Domain.Teacher.OpenData.Interface;
using IP_Web.Domain.Teacher.ServiceLayer.StatDefinition;
using Infrastructure.Helper.PageParameter;

namespace IP_Web.Domain.Teacher.ServiceLayer
{
    public class SirdEmplotmentCounselorService : ReadOnlyReportService<SirdEmplotmentCounselorViewModel, OPENDATA_SIRD_EMPLOYMENT_COUNSELOR_REPORT_VIEW>, ISirdEmplotmentCounselorService
    {
        public SirdEmplotmentCounselorService(
            ISirdEmplotmentCounselor sirdEmplotmentCounselor
            , SirdEmplotmentCounselorDefinitionCollection sirdEmplotmentCounselorDefinitionCollection
            ) : base(sirdEmplotmentCounselor, sirdEmplotmentCounselorDefinitionCollection)
        {
        }

        public override string[] ExportSheetHeader(string FormName, bool IsAuthenticated)
        {
            return new string[]  { FormName
            , "學年度", "學期", "設立別", "學校類別", "學校統計處代碼", "學校名稱", "專任輔導人員數", "兼任輔導人員數", "專任就業輔導人員數", "兼任就業輔導人員數" };
        }

        public override string[] ExportSheetColumn(bool IsAuthenticated)
        {
            string[] columnList = { "YEAR", "SEMESTER", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME", "D_5_COUNT", "D_6_COUNT", "D_7_COUNT", "D_8_COUNT" };
            return columnList;
        }

        public override string ExportSheetFormName => string.Empty;

        public override bool IsReportAuditOperator => true;

        public override IEnumerable<SirdEmplotmentCounselorViewModel> FilterExecuting(string Parameter, bool IsAudit)
        {
            if (IsAudit)
                AddCondition(x => x.ACTIVE.Equals("N"));
            else
                AddCondition(x => x.ACTIVE.Equals("Y"));
            if (!string.IsNullOrEmpty(Parameter))
            {
                SirdEmplotmentCounselorParameterRequest parameters = ParameterTranslate.Deserialize<SirdEmplotmentCounselorParameterRequest>(Parameter);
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
            }
            _FilterResult = _FilterResult.OrderBy(x => x.YEAR).ThenBy(x => x.SEMESTER).ThenBy(x => x.UNIVERSITY_ID);
            return _FilterResult;
        }

        public StatCardModel BuildSampleData(IEnumerable<SirdEmplotmentCounselorViewModel> source, string objectId)
        {
            var sumList = source
                .GroupBy(x => new { x.YEAR,x.SEMESTER, x.UNIVERSITY_KEY })
                .SelectMany(m => new List<OpenDataSampleData>()
                {
                    new OpenDataSampleData{ Year = m.Key.YEAR, Semester=m.Key.SEMESTER.ToString(), ObjectId = m.Key.UNIVERSITY_KEY, ItemType = "Total",Total=m.Sum(x => x.D_5_COUNT+x.D_6_COUNT) },
                    new OpenDataSampleData{ Year = m.Key.YEAR,Semester=m.Key.SEMESTER.ToString(), ObjectId = m.Key.UNIVERSITY_KEY, ItemType = "JobTotal",Total=m.Sum(x => x.D_7_COUNT+x.D_8_COUNT) },
                }).ToList();
            SirdEmplotmentCounselorCardModel card = new SirdEmplotmentCounselorCardModel(sumList, objectId);
            card.ReportName = "輔導人員數";
            card.UnitOfMeasurement = "人";
            card.AddSampleData(sumList.Where(x => x.ItemType.Equals("Total") && x.Semester.Equals("1")), objectId, "上學期輔導人員", "人");
            card.AddSampleData(sumList.Where(x => x.ItemType.Equals("Total") && x.Semester.Equals("2")), objectId, "下學期輔導人員", "人");
            card.AddSampleData(sumList.Where(x => x.ItemType.Equals("JobTotal") && x.Semester.Equals("1")), objectId, "上學期就業輔導人員", "人");
            card.AddSampleData(sumList.Where(x => x.ItemType.Equals("JobTotal") && x.Semester.Equals("2")), objectId, "下學期就業輔導人員", "人");
            return card;
        }
    }
}