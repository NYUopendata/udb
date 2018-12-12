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
    public class SirdPrivateUniversityInsideRegularTeacherPayAndRateService : FilterService<SirdPrivateUniversityInsideRegularTeacherPayAndRateViewModel, OPENDATA_T_SIRD_PRIVATE_UNIVERSITY_INSIDE_REGULAR_TEACHER_PAY_AND_RATE_REPORT_VIEW, SirdPrivateUniversityInsideRegularTeacherPayAndRate>, ISirdPrivateUniversityInsideRegularTeacherPayAndRateService
    {
        public SirdPrivateUniversityInsideRegularTeacherPayAndRateService()
            : this(new SirdPrivateUniversityInsideRegularTeacherPayAndRate())
        {
        }

        public SirdPrivateUniversityInsideRegularTeacherPayAndRateService(SirdPrivateUniversityInsideRegularTeacherPayAndRate obj)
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
                                                      , "二、設立別：係指【私立】大學校院等分類。"
                                                      , "三、學校類別：係指【一般大學、技專校院、宗教研修學院】等。"
                                                      , "四、學校名稱：係指【學校校名】。"
                                                      , "五、編制內專任教師支給數額情形："
                                                      , "1.	查教師待遇條例第17條規定略以，私立學校教師之職務加給、學術研究加給及地域加給，各校準用前3條規定訂定，並應將所定支給數額納入教師聘約；私立學校在未與教師協議前，不得變更支給數額。究其立法理由，依本部102年10月24日臺教人(四)字第1020145899B號令，私立學校教師薪級架構及起敘標準，應依公立同級同類學校教師標準辦理，其薪額給與之月支數額，應不低於公立同級同類學校教師標準，至於教師本（年功）薪以外之其他給與，私立學校得衡酌公立學校教師支給數額標準、教師專業及校務發展自行訂定，並應將支給數額標準納入聘約，除法令另有規定外，在未與教師協議前，不得任意變更該支給數額標準。"
                                                      , "2.	編制內專任教師支給數額之平均支給數額：係指學校聘任「編制內」【包括一般教師、專業技術人員與專業及技術教師】之各聘任職級之【教授；副教授；助理教授；講師(聘書職級)】本薪最低一級(依107年10月各校填報之校務資料庫資料，所有學校編內專任教師本(年功)薪均與公立學校一致)及學術研究加給(依107年10月填報之校務資料庫資料，現行學術研究加給支給總額除以支給人數)之合計月支數額。各校各職級教師如有未聘任情形(支給人數為0)，學術研究加給則以107年10月填報校務資料庫之現行學術研究加給支給數額規定數額計算。"
                                                      , "3.	與公立學校支給數額相較之比率：係指學校編制內各職級教師【平均支給數額】占【公立學校支給數額】之比率，其中「公立學校」支給數額，簡述如下："
                                                      , "(1)	係依公立大專校院編制內各職級教師【教授；副教授；助理教授；講師(聘書職級)】本薪最低一級及學術研究加給之合計月支數額為基準。"
                                                      , "(2)	依教育部107年2月1日臺教人(四)字第1070018216號函轉行政院核定之各職級教師本薪及學術研究加給支給標準：教授100,165元；副教授80,670元；助理教授70,780元；講師58,135元。"
                                                      , "六、資料來源：資料由【教育部人事處】、【教育部高教司】、【教育部技職司】提供，並以每年10月15日為統計基準日。"
                        };
            return arStats_Items;
        }

        public override string[] ExportSheetHeader(bool IsAuthenticated)
        {
            string[] sheet_header =  {ExportSheetFormName(IsAuthenticated),"學年度", "設立別", "學校類別", "學校統計處代碼", "學校名稱"
                        , "編制內專任教師支給數額情形-教授-平均支給數額", "編制內專任教師支給數額情形-教授-與公立學校支給數額相較之比率"
                        , "編制內專任教師支給數額情形-副教授-平均支給數額", "編制內專任教師支給數額情形-副教授-與公立學校支給數額相較之比率"
                        , "編制內專任教師支給數額情形-助理教授-平均支給數額", "編制內專任教師支給數額情形-助理教授-與公立學校支給數額相較之比率"
                        , "編制內專任教師支給數額情形-講師-平均支給數額", "編制內專任教師支給數額情形-講師-與公立學校支給數額相較之比率"
                };

            return sheet_header;
        }

        public override string[] ExportSheetColumn(bool IsAuthenticated)
        {
            string[] columnList = { "YEAR", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME"
                        ,  "D_6_COUNT", "D_7_COUNT", "D_8_COUNT", "D_9_COUNT", "D_10_COUNT"
                        , "D_11_COUNT", "D_12_COUNT", "D_13_COUNT"
                };
            return columnList;
        }

        public override string ExportSheetFormName(bool IsAuthenticated)
        {
            return "教9. 私立學校編制內專任教師平均支給數額與公立學校支給數額比較表-以「校」統計";
        }

        private SirdPrivateUniversityInsideRegularTeacherPayAndRateParameterRequest parameters;

        public override IEnumerable<SirdPrivateUniversityInsideRegularTeacherPayAndRateViewModel> FilterExecuting(string Parameter)
        {
            IEnumerable<SirdPrivateUniversityInsideRegularTeacherPayAndRateViewModel> FilterData = GetAllbyMemory(ExportSheetFormName(true), (x => x.ACTIVE.Equals("Y")));
            if (!string.IsNullOrEmpty(Parameter))
            {
                parameters = ParameterTranslate.Deserialize<SirdPrivateUniversityInsideRegularTeacherPayAndRateParameterRequest>(Parameter);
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