using IP_Web.DataAccess.Heip;
using IP_Web.Domain.Service.Report;
using System.Collections.Generic;
using System.Linq;
using IP_Web.Domain.Teacher.ServiceLayer.ViewModel;
using IP_Web.Domain.Teacher.ServiceLayer.Interface;
using IP_Web.Domain.Teacher.ServiceLayer.PageParameter;
using IP_Web.Domain.Entities.StatCard;
using IP_Web.Domain.Entities.StatCard.Sample;
using IP_Web.Domain.Teacher.ServiceLayer.ToruCard;
using IP_Web.Domain.Teacher.OpenData.Interface;
using IP_Web.Domain.Teacher.ServiceLayer.StatDefinition;
using Infrastructure.Helper.PageParameter;

namespace IP_Web.Domain.Teacher.ServiceLayer
{
    public class MoeUniversityOutsideRegularTeacherPayAndRateService : ReadOnlyReportService<MoeUniversityOutsideRegularTeacherPayAndRateViewModel, OPENDATA_T_MOE_UNIVERSITY_OUTSIDE_REGULAR_TEACHER_PAY_AND_RATE_REPORT_VIEW>, IMoeUniversityOutsideRegularTeacherPayAndRateService
    {
        public MoeUniversityOutsideRegularTeacherPayAndRateService(
            IMoeUniversityOutsideRegularTeacherPayAndRate moeUniversityOutsideRegularTeacherPayAndRate
            , MoeUniversityOutsideRegularTeacherPayAndRateDefinitionCollection moeUniversityOutsideRegularTeacherPayAndRateDefinitionCollection
            ) : base(moeUniversityOutsideRegularTeacherPayAndRate, moeUniversityOutsideRegularTeacherPayAndRateDefinitionCollection)
        {
        }

        public override string[] ExportSheetHeader(string FormName, bool IsAuthenticated)
        {
            return new string[] {FormName,"學年度", "設立別", "學校類別", "學校統計處代碼", "學校名稱"
                        , "教師類別"
                        , "編制外專任教師支給數額情形-教授-平均支給數額", "編制外專任教師支給數額情形-教授-與公立學校支給數額相較之比率(%)"
                        , "編制外專任教師支給數額情形-副教授-平均支給數額", "編制外專任教師支給數額情形-副教授-與公立學校支給數額相較之比率(%)"
                        , "編制外專任教師支給數額情形-助理教授-平均支給數額", "編制外專任教師支給數額情形-助理教授-與公立學校支給數額相較之比率(%)"
                        , "編制外專任教師支給數額情形-講師-平均支給數額", "編制外專任教師支給數額情形-講師-與公立學校支給數額相較之比率(%)"};
        }

        public override string[] ExportSheetColumn(bool IsAuthenticated)
        {
            string[] columnList = { "YEAR", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME"
                        ,  "TEACHER_TYPE"
                        ,  "D_6_COUNT", "D_7_COUNT", "D_8_COUNT", "D_9_COUNT", "D_10_COUNT"
                        , "D_11_COUNT", "D_12_COUNT", "D_13_COUNT"
                };
            return columnList;
        }

        public override string ExportSheetFormName => string.Empty;

        public override bool IsReportAuditOperator => true;

        public override IEnumerable<MoeUniversityOutsideRegularTeacherPayAndRateViewModel> FilterExecuting(string Parameter, bool IsAudit)
        {
            if (IsAudit)
                AddCondition(x => x.ACTIVE.Equals("N"));
            else
                AddCondition(x => x.ACTIVE.Equals("Y"));
            if (!string.IsNullOrEmpty(Parameter))
            {
                MoeUniversityOutsideRegularTeacherPayAndRateParameterRequest parameters =
                    ParameterTranslate.Deserialize<MoeUniversityOutsideRegularTeacherPayAndRateParameterRequest>(Parameter);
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
                if (parameters.TeacherType != null && parameters.TeacherType.Length > 0)
                    AddCondition(x => parameters.TeacherType.Contains(x.TEACHER_TYPE));
            }
            _FilterResult = _FilterResult.OrderBy(x => x.YEAR).ThenBy(x => x.UNIVERSITY_ID);
            return _FilterResult;
        }

        public StatCardModel BuildSampleData(IEnumerable<MoeUniversityOutsideRegularTeacherPayAndRateViewModel> source, string objectId)
        {
            var sumList = source.GroupBy(x => new { x.YEAR, x.UNIVERSITY_KEY })
                          .Select(m => new OpenDataSampleData
                          {
                              Year = m.Key.YEAR,
                              ObjectId = m.Key.UNIVERSITY_KEY,
                              Total = 0
                          }).ToList().OrderBy(p => p.Total);
            MoeUniversityOutsideRegularTeacherPayAndRateCardModel card = new MoeUniversityOutsideRegularTeacherPayAndRateCardModel(sumList, objectId);
            card.ReportName = " 公私立大專校院編制外專任教師平均支給數額與公立學校支給數額比較表";
            return card;
        }
    }
}