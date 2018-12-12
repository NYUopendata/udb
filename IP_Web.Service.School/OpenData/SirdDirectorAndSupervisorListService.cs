using IP_Web.DataAccess.Heip;
using IP_Web.DataAccess.Repository.DbContextFactory;
using IP_Web.Domain.School.OpenData;
using IP_Web.ReportBase.ExecuteResult;
using IP_Web.ReportBase.PageParameter;
using IP_Web.ReportBase.ToruCard;
using IP_Web.Service.Base.BaseModel;
using IP_Web.Service.School.OpenData.Interface;
using IP_Web.Service.School.OpenData.ViewModel;
using IP_Web.Service.School.OpenDataPageParameter;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace IP_Web.Service.School.OpenData
{
    public class SirdDirectorAndSupervisorListService : FilterService<SirdDirectorAndSupervisorListViewModel, OPENDATA_U_SIRD_DIRECTOR_AND_SUPERVISOR_LIST_REPORT_VIEW, SirdDirectorAndSupervisorList>, ISirdDirectorAndSupervisorListService
    {
        public SirdDirectorAndSupervisorListService()
            : this(new SirdDirectorAndSupervisorList())
        {
        }

        public SirdDirectorAndSupervisorListService(SirdDirectorAndSupervisorList obj)
            : base(obj)
        { }

        public override string[] ExportStatisticalDefinition(bool IsAuthenticated)
        {
            string[] arStats_Items =  { " "
                                                      , "統計說明"
                                                      , "一、學年度：係指【學年度】為篩選條件。"
                                                      , "二、設立別：係指【私立】大學校院等分類。"
                                                      , "三、學校類別：係指【一般大學、技專校院、宗教研修學院】等。"
                                                      , "四、學校名稱：係指【學校校名】。"
                                                      ,"五、學校財團法人名稱：係指學校所屬之【財團法人名稱】，即為各法人捐助章程所訂名稱。財團法人名稱：係指依私立學校法第2條、第8條規定設立各級各類私立學校之法人。"
                                                      ,"六、類別：係指學校【董事、監察人、公益監察人】等類別。董事、監察人、公益監察人名稱：係指依私立學校法第15條、第19條、學校財團法人公益監察人指派辦法。"
                                                      ,"七、性別：係指學校董事、監察人、公益監察人之【男、女】別。"
                                                      ,"八、姓名：係指學校之【董事、監察人、公益監察人】之【姓名】。"
                                                      ,"九、屆數：係指學校之【董事】之屆數。董事之屆數：係指依私立學校法第17條規定，每屆任期為四年所計算之屆數。"
                                                      ,"十、任期起迄年月日：係指上述身分之【任期起迄年月日】。董事、監察人任期係指：依私立學校法第21條第1項、第23條第2項由法人主管機關核定之任期起迄年月日。公益監察人依學財團法人公益監察人指派辦法第5條，由法人主管機關指派公益監察人之任期。"
                                                      ,"十一、備註：本表茲因「一貫道崇德學院」之設校法人為「社團法人中華民國一貫道崇德學院教育協會」。依人民團體法相關規定，該法人設有理事、監事等，故無相關董事、監察人資訊。相關理監事請見下列網址：http://foundations.olc.tw/foundations/view/5981717e-9814-4b8c-bedb-11e2acb5b862"
                                                      ,"十二、資料來源：資料由【教育部高教司大學校院校務資料庫】之「校25.私立學校董事、監察人名單及其任期資訊統計」以及【教育部技職司技專校院校務資料庫】之「表10-2.學校董事會暨財團法人現況明細表」提供，以每年10月15日為統計基準日。"
                        };
            return arStats_Items;
        }

        public override string[] ExportSheetHeader(bool IsAuthenticated)
        {
            string[] sheet_header =  {ExportSheetFormName(IsAuthenticated),"學年度", "設立別", "學校類別","學校統計處代碼", "學校名稱"
                        ,"學校財團法人名稱"
                        ,"類別"
                        ,"性別"
                        ,"姓名"
                        ,"屆數"
                        ,"任期起迄年月日"
						//,"任期起年月日"
						//,"任期迄年月日"
						};
            return sheet_header;
        }

        public override string[] ExportSheetColumn(bool IsAuthenticated)
        {
            string[] columnList = { "YEAR", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME"
                        , "D_5_COUNT", "D_6_COUNT", "D_7_COUNT", "D_8_COUNT", "D_9_COUNT"
                        , "D_10_COUNT"
						//, "D_10_COUNT", "D_11_COUNT"
				};
            return columnList;
        }

        public override string ExportSheetFormName(bool IsAuthenticated)
        {
            return "校13.私立學校法人之董事、監察人名單及其任期資訊-以「校」統計";
        }

        public override IEnumerable<SirdDirectorAndSupervisorListViewModel> FilterExecuting(string Parameter)
        {
            IEnumerable<SirdDirectorAndSupervisorListViewModel> FilterData = base.GetAllbyMemory(ExportSheetFormName(true), x => x.ACTIVE.Equals("Y"));
            if (!string.IsNullOrEmpty(Parameter))
            {
                SirdDirectorAndSupervisorListParameterRequest parameters = ParameterTranslate.Deserialize<SirdDirectorAndSupervisorListParameterRequest>(Parameter);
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