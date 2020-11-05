using IP_Web.DataAccess.Heip;
using IP_Web.Domain.Teacher.ServiceLayer.Interface;
using IP_Web.Domain.Teacher.ServiceLayer.ViewModel;
using System.Collections.Generic;
using System.Linq;
using IP_Web.Domain.Teacher.ServiceLayer.PageParameter;
using System.Web;
using IP_Web.Domain.Service.Report;
using IP_Web.Domain.Teacher.ServiceLayer.ToruCard;
using IP_Web.Domain.Entities.StatCard.Sample;
using IP_Web.Domain.Entities.StatCard;
using IP_Web.Domain.Teacher.OpenData.Interface;
using IP_Web.Domain.Teacher.ServiceLayer.StatDefinition;
using Infrastructure.Helper.PageParameter;

namespace IP_Web.Domain.Teacher.ServiceLayer
{
    public class SirdUniversityOutsideTeacherAndRateService : ReadOnlyReportService<SirdUniversityOutsideTeacherAndRateViewModel, OPENDATA_T_SIRD_UNIVERSITY_OUTSIDE_TEACHER_AND_RATE_REPORT_VIEW>
        , ISirdUniversityOutsideTeacherAndRateService
    {
        public SirdUniversityOutsideTeacherAndRateService(
            ISirdUniversityOutsideTeacherAndRate sirdUniversityOutsideTeacherAndRate
            , SirdUniversityOutsideTeacherAndRateDefinitionCollection sirdUniversityOutsideTeacherAndRateDefinitionCollection
            ) : base(sirdUniversityOutsideTeacherAndRate, sirdUniversityOutsideTeacherAndRateDefinitionCollection)
        {
        }

        public override string[] ExportSheetHeader(string FormName, bool IsAuthenticated)
        {
            return new string[] {FormName,"學年度", "設立別", "學校類別", "學校統計處代碼", "學校名稱"
                        , "專任教師數(不含其他教師)"
                        , "編制外(專案教師、專業技術人員、專業技術教師)專任教師數(不包括其他教師)-總數"
                        , "編制外(專案教師、專業技術人員、專業技術教師)專任教師數(不包括其他教師)-教授"
                        , "編制外(專案教師、專業技術人員、專業技術教師)專任教師數(不包括其他教師)-副教授"
                        , "編制外(專案教師、專業技術人員、專業技術教師)專任教師數(不包括其他教師)-助理教授"
                        , "編制外(專案教師、專業技術人員、專業技術教師)專任教師數(不包括其他教師)-講師"
                        , "編制外專任教師比率(%)"
                };
        }

        public override string[] ExportSheetColumn(bool IsAuthenticated)
        {
            string[] columnList = { "YEAR", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME"
                        ,  "D_5_COUNT"
                        ,  "D_6_COUNT", "D_7_COUNT", "D_8_COUNT", "D_9_COUNT", "D_10_COUNT"
                        , "D_11_COUNT"
                };
            return columnList;
        }

        public override string ExportSheetFormName => string.Empty;

        public override bool IsReportAuditOperator => true;

        public override IEnumerable<SirdUniversityOutsideTeacherAndRateViewModel> FilterExecuting(string Parameter, bool IsAudit)
        {
            if (IsAudit)
                AddCondition(x => x.ACTIVE.Equals("N"));
            else
                AddCondition(x => x.ACTIVE.Equals("Y"));
            if (!string.IsNullOrEmpty(Parameter))
            {
                SirdUniversityOutsideTeacherAndRateParameterRequest parameters = ParameterTranslate.Deserialize<SirdUniversityOutsideTeacherAndRateParameterRequest>(Parameter);
                if (parameters.Year != null && parameters.Year.Length > 0)
                    AddCondition(x => parameters.Year.Contains(x.YEAR.ToString()));
                //if (parameters.Semester != null && parameters.Semester.Length > 0)
                //    AddCondition(x => parameters.Semester.Contains(x.SEMESTER.ToString()));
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

        public StatCardModel BuildSampleData(IEnumerable<SirdUniversityOutsideTeacherAndRateViewModel> source, string objectId)
        {
            var sumList = source.GroupBy(x => new { x.YEAR, x.UNIVERSITY_KEY }).Select(m => new OpenDataSampleData
            {
                Year = m.Key.YEAR,
                ObjectId = m.Key.UNIVERSITY_KEY,
                Total = m.Sum(x => double.Parse(x.D_11_COUNT.ToString()))
            }).ToList().OrderBy(p => p.Total);
            SirdUniversityOutsideTeacherAndRateCardModel card = new SirdUniversityOutsideTeacherAndRateCardModel(sumList, objectId);
            card.ReportName = "編制外專任教師比率";
            card.UnitOfMeasurement = "%";
            card.AddSampleData(sumList, objectId, "比率", "%");
            return card;
        }
    }
}