using IP_Web.DataAccess.Heip;
using IP_Web.Domain.Service.Report;
using IP_Web.Domain.School.ServiceLayer.Interface;
using IP_Web.Domain.School.ServiceLayer.ViewModel;
using IP_Web.Domain.School.ServiceLayer.PageParameter;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using IP_Web.Domain.Entities.StatCard;
using IP_Web.Domain.Entities.StatCard.Sample;
using IP_Web.Domain.School.ServiceLayer.ToruCard;
using IP_Web.Domain.School.OpenData.Interface;
using IP_Web.Domain.School.ServiceLayer.StatDefinition;
using Infrastructure.Helper.PageParameter;

namespace IP_Web.Domain.School.ServiceLayer
{
    public class StatStudentDormitoryService : ReadOnlyReportService<StatStudentDormitoryViewModel, OPENDATA_STAT_U_STUDENT_DORMITORY_REPORT_VIEW>, IStatStudentDormitoryService
    {
        public StatStudentDormitoryService(
            IStatStudentDormitory statStudentDormitory
        , StatStudentDormitoryDefinitionCollection statStudentDormitoryDefinitionCollection
            ) : base(statStudentDormitory, statStudentDormitoryDefinitionCollection)
        {
        }

        public override string[] ExportSheetHeader(string FormName, bool IsAuthenticated)
        {
            return new string[]  {FormName,"學年度", "設立別", "學校類別","學校統計處代碼", "學校名稱","縣市別"
                        ,"申請學校宿舍人數(A)","學生實際住宿情形-自有宿舍住宿人數-小計(B)","學生實際住宿情形-自有宿舍住宿人數-男","學生實際住宿情形-自有宿舍住宿人數-女"
                        ,"學生實際住宿情形-學校租賃宿舍住宿人數-小計(C)","學生實際住宿情形-學校租賃宿舍住宿人數-男","學生實際住宿情形-學校租賃宿舍住宿人數-女"
                        ,"學生校外租屋人數(107學年度新增)-小計(D)","學生校外租屋人數(107學年度新增)-男","學生校外租屋人數(107學年度新增)-女"
                        ,"學校提供學生實際住宿之比率(%)E=(B+C)/（B+C+D）"
                };
        }

        public override string[] ExportSheetColumn(bool IsAuthenticated)
        {
            string[] columnList = { "YEAR", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME"
                        ,"CITY"
                        , "NUMBER_OF_APPLICANTS"
                        , "OWNERS_RESIDENCE_TOTAL" , "OWNERS_RESIDENCE_MALE", "OWNERS_RESIDENCE_FEMALE"
                        , "RENT_RESIDENCE_TOTAL", "RENT_RESIDENCE_MALE" , "RENT_RESIDENCE_FEMALE"
                        , "OUTSIDE_RENT_RESIDENCE_TOTAL", "OUTSIDE_RENT_RESIDENCE_MALE" , "OUTSIDE_RENT_RESIDENCE_FEMALE"
                        , "RESIDENCE_PERCENT"
                };
            return columnList;
        }

        public override string ExportSheetFormName => string.Empty;

        public override bool IsReportAuditOperator => true;

        public override IEnumerable<StatStudentDormitoryViewModel> FilterExecuting(string Parameter, bool IsAudit)
        {
            if (IsAudit)
                AddCondition(x => x.ACTIVE.Equals("N"));
            else
                AddCondition(x => x.ACTIVE.Equals("Y"));
            if (!string.IsNullOrEmpty(Parameter))
            {
                StatStudentDormitoryParameterRequest parameters = ParameterTranslate.Deserialize<StatStudentDormitoryParameterRequest>(Parameter);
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
                if (parameters.County != null && parameters.County.Length > 0)
                    AddCondition(x => parameters.County.Contains(x.CITY_ID));
            }
            _FilterResult = _FilterResult.OrderBy(x => x.YEAR).ThenBy(x => x.UNIVERSITY_ID);
            return _FilterResult;
        }

        public StatCardModel BuildSampleData(IEnumerable<StatStudentDormitoryViewModel> source, string objectId)
        {
            var sumList = source
                .GroupBy(x => new { x.YEAR, x.UNIVERSITY_KEY, x.CITY })
                .Select(m => new OpenDataSampleData
                {
                    Year = m.Key.YEAR,
                    ObjectId = m.Key.UNIVERSITY_KEY,
                    ItemType = m.Key.CITY,
                    Total = m.Sum(x => double.Parse(x.RESIDENCE_PERCENT.ToString()))
                }).ToList();
            string[] cityList = sumList.Where(x => x.ObjectId.Equals(objectId)).Select(x => x.ItemType).Distinct().ToArray();
            StatStudentDormitoryCardModel card = new StatStudentDormitoryCardModel(sumList, objectId);
            card.ReportName = "提供學生住宿比率";
            card.UnitOfMeasurement = "%";
            foreach (var city in cityList)
                card.AddSampleData(sumList.Where(x => x.ItemType.Equals(city)), objectId, city, "%");
            return card;
        }
    }
}