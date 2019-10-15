using IP_Web.DataAccess.Heip;
using IP_Web.Domain.School.OpenData;
using IP_Web.Domain.Helper.PageParameter;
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

        //public override string[] ExportStatisticalDefinition(bool IsAuthenticated)
        //{
        //    string[] arStats_Items =   {" "
        //                                              , "統計說明"
        //                                              , "一、學年度：係指【學年度】為篩選條件。"
        //                                              , "二、設立別：係指【公立、私立】大學校院等分類。"
        //                                              , "三、學校類別：係指【一般大學、技專校院、宗教研修學院】等。"
        //                                              , "四、學校名稱：係指【學校校名】。"
        //                                              , "五、縣市別：係指宿舍位處之所屬縣市別。"
        //                                              , "六、申請學校宿舍人數(A) ：係指具備正式學籍之全體學生正式向學校提出【申請學校宿舍之人數】。"
        //                                              , "七、實際住宿學生人數-自有宿舍住宿人數(B)學生租賃宿舍住宿人數(C) ："
        //                                              , "1.	學生實際住宿情形：係指學校提供全體學生實際住學校【自有宿舍、租賃宿舍】之人數。"
        //                                              , "2.	學校宿舍類別，包括【自有宿舍、租賃宿舍】等類："
        //                                              , "(1)	學校自有宿舍：包括校內非BOT；校內BOT等類別，其中「校內BOT宿舍」係指依促參法規定學校委託民間興建營運之學生宿舍。"
        //                                              , "(2)	學校租賃宿舍：係指學校向外機構承租宿舍(如學校向台糖、國泰建設、民間業主等承租建築提供給學生住宿)。"
        //                                              , "八、學生校外租屋人數(D)(107學年度新增)：係指學生自行於校外租賃房屋之人數。"
        //                                              , "九、學校提供學生實際住宿之比率(%)E"
        //                                              , "1.本表106學年度學校提供學生實際住宿之比率(%)E：係指【學生實際住宿人數(B+C)】除以【申請學校宿舍人數(A)】。"
        //                                              , "2.本表107學年度學校提供學生實際住宿之比率(%)E：係指學校【學生實際住宿人數(B+C)】除以【學生實際住宿人數(B+C)+學生校外租屋人數(D)】。"
        //                                              , "十、資料來源：資料由【教育部高教司大學校院校務資料庫】之「校5.學校學生住宿狀況表」、【教育部技職司技專校院校務資料庫】之「表4-9-2學校學生住宿狀況資料表」產出，並由【教育部統計處】彙整提供，以每年10月15日為統計基準日。"
        //                };
        //    return arStats_Items;
        //}

        public override string[] ExportSheetHeader(string FormName)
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
            card.ReportName = "學生宿舍床位數及其比率";
            card.UnitOfMeasurement = "%";
            foreach (var city in cityList)
                card.AddSampleData(sumList.Where(x => x.ItemType.Equals(city)), objectId, city, "%");
            return card;
        }
    }
}