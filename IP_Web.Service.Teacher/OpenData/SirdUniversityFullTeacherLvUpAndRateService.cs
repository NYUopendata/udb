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
    public class
        SirdUniversityFullTeacherLvUpAndRateService : FilterService<SirdUniversityFullTeacherLvUpAndRateViewModel, OPENDATA_T_SIRD_UNIVERSITY_FULL_TEACHER_LVUP_AND_RATE_REPORT_VIEW, SirdUniversityFullTeacherLvUpAndRate>, ISirdUniversityFullTeacherLvUpAndRateService
    {
        public SirdUniversityFullTeacherLvUpAndRateService()
            : this(new SirdUniversityFullTeacherLvUpAndRate())
        {
        }

        public SirdUniversityFullTeacherLvUpAndRateService(SirdUniversityFullTeacherLvUpAndRate obj)
            : base(obj)
        { }

        //     public override SirdUniversityFullTeacherLvUpAndRateViewModel GetSingle(string pk)
        //     {
        //SirdUniversityFullTeacherLvUpAndRateViewModel model = this.GetAll(x => x.UNIVERSITY_ID.Equals(pk)).FirstOrDefault();
        //         return model;
        //     }

        public override string[] ExportStatisticalDefinition(bool IsAuthenticated)
        {
            string[] arStats_Items =
                        {
                             " "
                                                      , "統計說明"
                                                      , "一、學年度[歷史資料]：係指【學年度】為篩選條件。"
                                                      , "二、設立別：係指【公立、私立】大學校院等分類。"
                                                      , "三、學校類別：係指【一般大學、技專校院、宗教研修學院】等。"
                                                      , "四、學校名稱：係指【學校校名】。"
                                                      ,"五、是否為教育部全部授權自審學校：係指學校依「教育部授權專科以上學校自行審查教師資格作業要點」第3點規定，經教育部全部授權自行審查「各等級教師資格」者(含授權自審觀察期)，則為【是】；若僅經教育部授權「部分教師等級」自審者或未經教育部授權者，則為【否】。"
                                                      ,"六、專任教師升等方式：1.專任教師升等方式：係指學校專任教師依「專科以上學校教師資格審定辦法」(審定辦法)條文送審之類別，包括學位論文(文憑送審)；專門著作；藝術作品(作品及成就)；應用科技(技術報告)；體育成就(作品及成就)；教學實務(技術報告)】等："
                                                      ,"(1)  學位論文(文憑送審)：係指符合「專科以上學校教師資格審定辦法」第19條規定送審。"
                                                      ,"(2) 專門著作：係指符合「專科以上學校教師資格審定辦法」第14條規定送審。"
                                                      ,"(3) 藝術作品(作品及成就)：係指符合「專科以上學校教師資格審定辦法」第17條規定送審。"
                                                      ,"(4) 應用科技(技術報告)：係指符合「專科以上學校教師資格審定辦法」第15條規定送審。"
                                                      ,"(5)  體育成就(作品及成就)：係指符合「專科以上學校教師資格審定辦法」第18條規定送審。"
                                                      ,"(6) 教學實務(技術報告)：係指符合「專科以上學校教師資格審定辦法」辦法第16條送審。"
                                                      ,"七、專任教師申請升等之人數："
                                                      ,"1.	專任教師升等人數：係指學校依據「教師法」、「教育人員任用條例」、「國立大學校務基金進用教學人員研究人員及工作人員實施原則」、「專科學校專業及技術教師遴聘辦法」、「學校教職員退休條例」、「學校法人及其所屬私立學校教職員退休撫卹離職資遣條例」、「公立專科以上學校辦理教授副教授延長服務案件處理要點」、學校制定「專任教師基本授課時數」等相關規定聘任之專任教師，包括任教中、帶職帶薪、留職停薪及借調到政府單位之專任教師申請升等人數，不包括借調至他校或民間之專任教師升等人數。"
                                                      ,"2.	專任教師申請升等之人數：係指符合前揭定義之學校專任教師【申請各等級教師升等審查】人數。"
                                                      ,"八、專任教師通過升等之各職級人數：係指學校專任教師通過並獲教育部核發【教授；副教授；助理教授】證書之各等級升等人數。"
                                                      ,"九、專任教師通過升等比率：係指學校【通過升等專任教師人數】占【申請升等之專任教師人數】之比率。"
                                                      ,"十、資料來源：資料由【教育部高教司大學校院校務資料庫】之「教3.專任教師通過升等明細表」、【教育部技職司技專校院校務資料庫】之「表1-5.教師升等資料表」提供，每年10月統計前一學年度資料。"
                        };
            return arStats_Items;
        }

        public override string[] ExportSheetHeader(bool IsAuthenticated)
        {
            string[] sheet_header =  {ExportSheetFormName(IsAuthenticated),"學年度", "設立別", "學校類別","學校統計處代碼", "學校名稱"
                        ,"是否為教育部全部授權自審學校", "專任教師升等方式", "專任教師申請升等之人數(A)"
                        , "專任教師通過升等之各職級人數-升等教授人數(B)"
                        , "專任教師通過升等之各職級人數-升等副教授人數(C)"
                        , "專任教師通過升等之各職級人數-升等助理教授人數(D)"
                        , "專任教師通過升等之各職級人數-小計((E)=B+C+D)"
                        , "專任教師通過升等比率(F)=(E/A)X100%"
                };
            return sheet_header;
        }

        public override string[] ExportSheetColumn(bool IsAuthenticated)
        {
            string[] columnList = { "YEAR","BUILD_TYPE_NAME","UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME"
						//,"ISCED_ID", "ISCED_NAME"
                        ,"D_5_COUNT","D_6_COUNT","D_7_COUNT"
                        ,"D_8_COUNT","D_9_COUNT","D_10_COUNT"
                        ,"D_11_COUNT","D_12_COUNT"
                                       };
            return columnList;
        }

        public override string ExportSheetFormName(bool IsAuthenticated)
        {
            return "教7.專任教師升等通過人數及其通過比率-以「校」統計";
        }

        public override IEnumerable<SirdUniversityFullTeacherLvUpAndRateViewModel> FilterExecuting(string Parameter)
        {
            IEnumerable<SirdUniversityFullTeacherLvUpAndRateViewModel> FilterData = GetAllbyMemory(ExportSheetFormName(true), (x => x.ACTIVE.Equals("Y")));
            if (!string.IsNullOrEmpty(Parameter))
            {
                SirdUniversityFullTeacherLvUpAndRateParameterRequest parameters = ParameterTranslate.Deserialize<SirdUniversityFullTeacherLvUpAndRateParameterRequest>(Parameter);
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
                if (parameters.BuildType != null && parameters.BuildType.Length > 0)
                    FilterData = FilterData.Where(x => parameters.BuildType.Contains(x.BUILD_TYPE_ID.ToUpper()));
                if (parameters.UniversityType != null && parameters.UniversityType.Length > 0)
                    FilterData = FilterData.Where(x => parameters.UniversityType.Contains(x.UNIVERSITY_TYPE_ID));
                if (parameters.UniversityList != null && parameters.UniversityList.Length > 0)
                    FilterData = FilterData.Where(x => parameters.UniversityList.Contains(x.UNIVERSITY_KEY));
                if (parameters.UniversityKey != null && parameters.UniversityKey.Length > 0)
                    FilterData = FilterData.Where(x => x.UNIVERSITY_KEY.Equals(parameters.UniversityKey));
                //if (parameters.IscedId != null && parameters.IscedId.Length > 0 && parameters.IscedId != "N")
                //    FilterData = FilterData.Where(x => x.ISCED_ID.StartsWith(parameters.IscedId));
                //if (!string.IsNullOrEmpty(parameters.DepartmentName))
                //{
                //    FilterData = FilterData.Where(x => x.ISCED_NAME.Contains(parameters.DepartmentName));
                //    /// 模糊比對，待修正，需計算字符編輯距離，才能得出最正確結果
                //    //List<string> strArray = new List<string>();
                //    //IEnumerator stringArray = departmentName.GetEnumerator();
                //    //while (stringArray.MoveNext())
                //    //{
                //    //    //政{ 1,1}|\n | 資{ 1,1}|\n | 管{ 1,1}|\n
                //    //    string strregexmatch = "{1,1}|\n";
                //    //    strArray.Add(string.Format("{0}{1}", stringArray.Current.ToString(), strregexmatch));
                //    //}
                //    //string regexparameter = string.Join("|", strArray.ToArray());
                //    //var rx = new Regex(regexparameter, RegexOptions.IgnoreCase);

                //    //var deviceIds = FilterDate.Select(x => x.D_4_COUNT).AsEnumerable();
                //    //var matchingIds = deviceIds.Where(name => rx.IsMatch(name)).ToList();
                //    //FilterDate = FilterDate.Where(x => matchingIds.Contains(x.D_4_COUNT));
                //}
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