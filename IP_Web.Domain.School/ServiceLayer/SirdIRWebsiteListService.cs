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
using IP_Web.Domain.School.ServiceLayer.ToruCard;
using IP_Web.Domain.Entities.StatCard.Sample;
using IP_Web.Domain.School.OpenData.Interface;
using IP_Web.Domain.School.ServiceLayer.StatDefinition;

namespace IP_Web.Domain.School.ServiceLayer
{
    public class SirdIRWebsiteListService : ReadOnlyReportService<SirdIRWebsiteListViewModel, OPENDATA_U_SIRD_IR_WEBSITE_LIST_REPORT_VIEW>
        , ISirdIRWebsiteListService
    {
        public SirdIRWebsiteListService(
            ISirdIRWebsiteList sirdIRWebsiteList
            , SirdIRWebsiteListDefinitionCollection sirdIRWebsiteListDefinitionCollection
            ) : base(sirdIRWebsiteList, sirdIRWebsiteListDefinitionCollection)
        {
        }

        //public override string[] ExportStatisticalDefinition(bool IsAuthenticated)
        //{
        //    string[] arStats_Items =  {" "
        //                                              , "統計說明"
        //                                              , "一、學年度：係指【學年度】為篩選條件。"
        //                                              , "二、設立別：係指【公立、私立】大學校院等分類。"
        //                                              , "三、學校類別：係指【一般大學、技專校院、宗教研修學院】等。"
        //                                              , "四、學校名稱：係指【學校校名】。"
        //                                              ,"五、課程資訊公開網址：係指學校【課程資訊公開】之網址。"
        //                                              ,"六、採購案件公告網址：係指學校【採購案件公告】之網址。"
        //                                              ,"七、學校資訊公開網址：係指學校【校務資訊公開】之網址。"
        //                                              ,"八、資料來源：資料由【教育部高教司大學校院校務資料庫】之「校26.學校課程、採購及校務資訊公開網址」、【教育部技職司技專校院校務資料庫】之「表13-1.學校基本資料表」提供，以每年10月15日為統計基準日。"
        //                };
        //    return arStats_Items;
        //}

        public override string[] ExportSheetHeader(string FormName)
        {
            return new string[] {FormName
            ,"學年度", "設立別", "學校類別","學校統計處代碼", "學校名稱"
                        ,"課程資訊公開網址"
                        ,"採購案件公告網址"
                        ,"學校資訊公開網址"
                        };
        }

        public override string[] ExportSheetColumn(bool IsAuthenticated)
        {
            string[] columnList = { "YEAR", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME"
                        , "D_5_COUNT", "D_6_COUNT", "D_7_COUNT"
						//, "D_8_COUNT", "D_9_COUNT"
						//, "D_10_COUNT"
                };
            return columnList;
        }

        public override string ExportSheetFormName => string.Empty;

        public override bool IsReportAuditOperator => true;

        public override IEnumerable<SirdIRWebsiteListViewModel> FilterExecuting(string Parameter, bool IsAudit)
        {
            if (IsAudit)
                AddCondition(x => x.ACTIVE.Equals("N"));
            else
                AddCondition(x => x.ACTIVE.Equals("Y"));
            if (!string.IsNullOrEmpty(Parameter))
            {
                SirdIRWebsiteListParameterRequest parameters = ParameterTranslate.Deserialize<SirdIRWebsiteListParameterRequest>(Parameter);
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

        public StatCardModel BuildSampleData(IEnumerable<SirdIRWebsiteListViewModel> source, string objectId)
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

            SirdIRWebsiteListCardModel card = new SirdIRWebsiteListCardModel(sumList, objectId);
            card.ReportName = "學校課程、採購及校務資訊公開網址";
            //card.UnitOfMeasurement = "人";
            //card.AddSampleData(sumList, objectId, "人數", "人");
            return card;
        }
    }
}