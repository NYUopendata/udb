using IP_Web.Domain.Service.Report;
using IP_Web.DataAccess.Heip;
using IP_Web.Domain.School.OpenData;
using IP_Web.Domain.Helper.PageParameter;
using IP_Web.Domain.School.ServiceLayer.Interface;
using IP_Web.Domain.School.ServiceLayer.ViewModel;
using IP_Web.Domain.School.ServiceLayer.PageParameter;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using IP_Web.Domain.Helper.ToruCard;
using IP_Web.Domain.School.ServiceLayer.ToruCard;
using IP_Web.Domain.Entities.StatCard;

namespace IP_Web.Domain.School.ServiceLayer
{
    public class MoeTuitionsFeesWavierService : ReadOnlyReportService<MoeTuitionsFeesWavierViewModel, OPENDATA_MOE_U_TUITIONS_FEES_WAVIER_STATISTICS_REPORT_VIEW>, IMoeTuitionsFeesWavierService
    {
        public MoeTuitionsFeesWavierService() : base(new MoeTuitionsFeesWavier())
        {
        }

        public override string[] ExportStatisticalDefinition(bool IsAuthenticated)
        {
            string[] arStats_Items =   {" "
                                                    , "統計說明"
                                                    , "一、學年度[歷史資料]：係指【學年度】為篩選條件。"
                                                    , "二、學期：係指各學年度上、下學期，上學期為1；下學期為2。"
                                                    , "三、設立別：係指【公立、私立】大學校院等分類。"
                                                    , "四、學校類別：係指【一般大學、技專校院、宗教研修學院】等。"
                                                    , "五、學校名稱：係指【學校校名】。"
                                                    , "六、學雜費減免人數：係指學校各類就學優待減免學雜費補助對象，包括【低收入戶學生、中低收入戶學生、身心障礙學生及身心障礙人士子女、特殊境遇家庭之子女及原住民學生】等分類。"
                                                    , "七、資料來源：資料由【教育部高教司】、【教育部技職司】提供，並以每年10月提供前一學年度資料。"
                        };
            return arStats_Items;
        }

        public override string[] ExportSheetHeader(string FormName)
        {
            return new string[] {FormName,"學年度", "學期", "設立別", "學校類別","學校統計處代碼", "學校名稱"
                        ,"小計","低收入戶學生","中低收入戶學生","身心障礙學生及身心障礙人士子女","特殊境遇家庭之子女","原住民學生"
                };
        }

        public override string[] ExportSheetColumn(bool IsAuthenticated)
        {
            string[] columnList = { "YEAR", "SEMESTER", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME"
                    , "D_5_COUNT", "D_6_COUNT", "D_7_COUNT", "D_8_COUNT", "D_9_COUNT", "D_10_COUNT"
                    };
            return columnList;
        }

        public override string ExportSheetFormName => string.Empty;

        public override bool IsReportAuditOperator => true;

        public override IEnumerable<MoeTuitionsFeesWavierViewModel> FilterExecuting(string Parameter, bool IsAudit)
        {
            if (IsAudit)
                AddCondition(x => x.ACTIVE.Equals("N"));
            else
                AddCondition(x => x.ACTIVE.Equals("Y"));
            if (!string.IsNullOrEmpty(Parameter))
            {
                MoeTuitionsFeesWavierParameterRequest parameters = ParameterTranslate.Deserialize<MoeTuitionsFeesWavierParameterRequest>(Parameter);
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
            _FilterResult = _FilterResult.OrderBy(x => x.YEAR).ThenBy(x => x.UNIVERSITY_ID);
            return _FilterResult;
        }

        public CardModel GetTourCard(string Card, string Parameter)
        {
            IEnumerable<MoeTuitionsFeesWavierViewModel> FilterCard = FilterExecuting(Parameter, false);
            MoeTuitionsFeesWavierCardModel card = new MoeTuitionsFeesWavierCardModel();

            if (FilterCard.Count().Equals(0))
                card.IsEmpty = true;
            else
            {
                int Year = FilterCard.Max(x => x.YEAR);
                FilterCard = FilterCard.Where(x => x.YEAR.Equals(Year));
                if (FilterCard.Select(x => new { x.UNIVERSITY_ID }).Distinct().Count() > 1)
                    card.IsCombine = false;
                else
                {
                    card.Year = FilterCard.FirstOrDefault().YEAR;
                    card.Total = FilterCard.FirstOrDefault().D_6_COUNT + FilterCard.FirstOrDefault().D_7_COUNT + FilterCard.FirstOrDefault().D_8_COUNT + FilterCard.FirstOrDefault().D_9_COUNT + FilterCard.FirstOrDefault().D_10_COUNT;
                    card.Definition = "";
                    card.IsCombine = true;
                }
                card.CurrentPeriod = Year.ToString();
                card.UnitOfMeasurement = "人";
            }
            card.HaveStatData = true;
            return card;
        }

        public IEnumerable<OpenDataSampleData> BuildSampleData(IEnumerable<MoeTuitionsFeesWavierViewModel> source)
        {
            var sumList = source.GroupBy(x => new { x.YEAR, x.UNIVERSITY_KEY }).Select(m => new OpenDataSampleData
            {
                Year = m.Key.YEAR,
                ObjectId = m.Key.UNIVERSITY_KEY,
                Total = m.Sum(x => m.FirstOrDefault().D_6_COUNT + m.FirstOrDefault().D_7_COUNT + m.FirstOrDefault().D_8_COUNT + m.FirstOrDefault().D_9_COUNT + m.FirstOrDefault().D_10_COUNT)
            }).ToList().OrderBy(p => p.Total);
            return sumList;
        }
    }
}