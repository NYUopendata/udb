using IP_Web.DataAccess.Heip;
using IP_Web.DataAccess.Repository.DbContextFactory;
using IP_Web.Domain.Teacher.OpenData;
using IP_Web.Service.Base.BaseModel;
using IP_Web.ReportBase.ExecuteResult;
using IP_Web.Service.Teacher.OpenData.Interface;
using IP_Web.Service.Teacher.OpenData.ViewModel;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using IP_Web.ReportBase.ToruCard;
using IP_Web.Service.Teacher.PageParameter;
using IP_Web.ReportBase.PageParameter;
using System.Web;

namespace IP_Web.Service.Teacher.OpenData
{
    public class SirdUniversityOutsideRegularTeacherPayAndRateService : FilterService<SirdUniversityOutsideRegularTeacherPayAndRateViewModel, OPENDATA_T_SIRD_UNIVERSITY_OUTSIDE_REGULAR_TEACHER_PAY_AND_RATE_REPORT_VIEW, SirdUniversityOutsideRegularTeacherPayAndRate>, ISirdUniversityOutsideRegularTeacherPayAndRateService
    {
        public SirdUniversityOutsideRegularTeacherPayAndRateService()
            : this(new SirdUniversityOutsideRegularTeacherPayAndRate())
        {
        }

        public SirdUniversityOutsideRegularTeacherPayAndRateService(SirdUniversityOutsideRegularTeacherPayAndRate obj)
            : base(obj)
        { }

        //     public override SirdUniversityOutsideTeacherAndRateViewModel GetSingle(string pk)
        //     {
        //SirdUniversityOutsideTeacherAndRateViewModel model = this.GetAll(x => x.UNIVERSITY_ID.Equals(pk)).FirstOrDefault();
        //         return model;
        //     }

        public override string[] ExportStatisticalDefinition(bool IsAuthenticated)
        {
            string[] arStats_Items = {" "
                                                      , "統計說明"
                                                      , "一、學年度：係指【學年度】為篩選條件。"
                                                      , "二、設立別：係指【公立、私立】大學校院等分類。"
                                                      , "三、學校類別：係指【一般大學、技專校院、宗教研修學院】等。"
                                                      , "四、學校名稱：係指【學校校名】。"
                                                      , "五、教師類別：係指學校聘任編制外專任教師之【專案教學人員；專業技術人員；專業技術教師】等教師類別。"
                                                      , "六、編制外專任教師支給數額情形："
                                                      , "1.編制外專任教師支給數額之平均支給數額：係指學校聘任「編制外」【專案教學人員；專業技術人員；專業技術教師】之各聘任職級之【教授；副教授；助理教授；講師(聘書職級)】之月支數額："
                                                      , "(1)	以「本薪及學術研究加給」組成方式：本薪最低一級及學術研究加給(實際支給總額除以支給人數)之合計月支數額。"
                                                      , "(2)	以「定額」方式：實際支給總額除以支給人數。"
                                                      , "2.與公立學校支給數額相較之比率：係指學校編制外各職級教師【平均支給數額】占【公立學校支給數額】之比率，其中「公立學校」支給數額，簡述如下："
                                                      , "(1)	係依公立大專校院編制內各職級教師【教授；副教授；助理教授；講師(聘書職級)】本薪最低一級及學術研究加給之合計月支數額為基準。"
                                                      , "(2)	依教育部107年2月1日臺教人(四)字第1070018216號函轉行政院核定之各職級教師本薪及學術研究加給支給標準：教授100,165元；副教授80,670元；助理教授70,780元；講師58,135元。"
                                                      , "3.	本表不包括支給下列人員之薪資情形：公立學校教職員退休再任有給職務且支領薪資低於法定基本工資、客座講座教授、依科技部補助計畫及支給標準聘任人員或其他非屬一般薪資範圍(如生活津貼)。"
                                                      , "七、資料來源：資料由【教育部人事處】、【教育部高教司】、【教育部技職司】提供，並以每年10月15日為統計基準日。"
                        };
            return arStats_Items;
        }

        public override string[] ExportSheetHeader(bool IsAuthenticated)
        {
            string[] sheet_header =  {ExportSheetFormName(IsAuthenticated),"學年度", "設立別", "學校類別", "學校統計處代碼", "學校名稱"
                        , "教師類別"
                        , "編制外專任教師支給數額情形-教授-平均支給數額", "編制外專任教師支給數額情形-教授-與公立學校支給數額相較之比率"
                        , "編制外專任教師支給數額情形-副教授-平均支給數額", "編制外專任教師支給數額情形-副教授-與公立學校支給數額相較之比率"
                        , "編制外專任教師支給數額情形-助理教授-平均支給數額", "編制外專任教師支給數額情形-助理教授-與公立學校支給數額相較之比率"
                        , "編制外專任教師支給數額情形-講師-平均支給數額", "編制外專任教師支給數額情形-講師-與公立學校支給數額相較之比率"
                };

            return sheet_header;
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

        public override string ExportSheetFormName(bool IsAuthenticated)
        {
            return "教10. 公私立大專校院編制外專任教師平均支給數額與公立學校支給數額比較表-以「校」統計";
        }

        public override IEnumerable<SirdUniversityOutsideRegularTeacherPayAndRateViewModel> FilterExecuting(string Parameter)
        {
            IEnumerable<SirdUniversityOutsideRegularTeacherPayAndRateViewModel> FilterData = GetAllbyMemory(ExportSheetFormName(true), (x => x.ACTIVE.Equals("Y")));
            if (!string.IsNullOrEmpty(Parameter))
            {
                SirdUniversityOutsideRegularTeacherPayAndRateParameterRequest parameters = ParameterTranslate.Deserialize<SirdUniversityOutsideRegularTeacherPayAndRateParameterRequest>(Parameter);
                if (!string.IsNullOrEmpty(parameters.AuditStatus) && parameters.AuditStatus.Equals("Y"))
                {
                    try
                    {
                        if (HttpContext.Current.User.Identity.IsAuthenticated)
                            FilterData = base.GetAllbyMemory(string.Format("{0}-{1}", "Audit", ExportSheetFormName(true)), x => x.ACTIVE.Equals("N"));
                    }
                    catch (HttpException)
                    {
                    }
                }
                if (parameters.Year != null && parameters.Year.Length > 0)
                    FilterData = FilterData.Where(x => parameters.Year.Contains(x.YEAR.ToString()));
                //if (parameters.Semester != null && parameters.Semester.Length > 0)
                //    FilterData = FilterData.Where(x => parameters.Semester.Contains(x.SEMESTER.ToString()));
                if (parameters.BuildType != null && parameters.BuildType.Length > 0)
                    FilterData = FilterData.Where(x => parameters.BuildType.Contains(x.BUILD_TYPE_ID.ToUpper()));
                if (parameters.UniversityType != null && parameters.UniversityType.Length > 0)
                    FilterData = FilterData.Where(x => parameters.UniversityType.Contains(x.UNIVERSITY_TYPE_ID));
                if (parameters.UniversityList != null && parameters.UniversityList.Length > 0)
                    FilterData = FilterData.Where(x => parameters.UniversityList.Contains(x.UNIVERSITY_KEY));
                if (parameters.UniversityKey != null && parameters.UniversityKey.Length > 0)
                    FilterData = FilterData.Where(x => x.UNIVERSITY_KEY.Equals(parameters.UniversityKey));
                base.CurrentPageNumber = parameters.PageNumber;
                base.CurrentPageSize = parameters.PageSize;
            }
            return FilterData.OrderBy(x => x.YEAR).ThenBy(x => x.UNIVERSITY_ID);
        }

        public override CardModel GetTourCard(string Card, string Parameter)
        {
            throw new NotImplementedException();
        }
    }
}