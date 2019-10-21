using IP_Web.DataAccess.Heip;
using IP_Web.Domain.Student.OpenData;
using IP_Web.Domain.Service.Report;
using IP_Web.Domain.Student.ServiceLayer.Interface;
using IP_Web.Domain.Student.ServiceLayer.ViewModel;
using System.Collections.Generic;
using System.Linq;
using IP_Web.Domain.Student.ServiceLayer.PageParameter;
using IP_Web.Domain.Helper.PageParameter;
using System.Web;
using IP_Web.Domain.Student.ServiceLayer.ToruCard;
using IP_Web.Domain.Entities.StatCard;
using IP_Web.Domain.Entities.StatCard.Sample;
using IP_Web.Domain.Student.OpenData.Interface;
using IP_Web.Domain.Student.ServiceLayer.StatDefinition;

namespace IP_Web.Domain.Student.ServiceLayer
{
    public class StudbChineseDegreeSuspensionStatusService : ReadOnlyReportService<StudbChineseDegreeSuspensionStatusViewModel, OPENDATA_S_STUDB_FOLLOW_UP_THE_STATUS_OF_CHINESE_DEGREE_SUSPENSION_STUDENT_VIEW>
        , IStudbChineseDegreeSuspensionStatusService
    {
        public StudbChineseDegreeSuspensionStatusService(
            IStudbChineseDegreeSuspensionStatus studbChineseDegreeSuspensionStatus
        , StudbChineseDegreeSuspensionStatusDefinitionCollection studbChineseDegreeSuspensionStatusDefinitionCollection
            ) : base(studbChineseDegreeSuspensionStatus, studbChineseDegreeSuspensionStatusDefinitionCollection)
        {
        }

        //public override string[] ExportStatisticalDefinition(bool IsAuthenticated)
        //{
        //    string[] arStats_Items =  {" "
        //                                              , "統計說明"
        //                                              , "一、學年度[歷史資料]：係指【學年度】為篩選條件。"
        //                                              , "二、設立別：係指【公立、私立】大學校院等分類。"
        //                                              , "三、學校類別：係指【一般大學、技專校院、宗教研修學院】等。"
        //                                              , "四、學校名稱：係指【學校校名】。"
        //                                              , "五、學制班別(日間)：係指日間【二專(日間)、五專、學士班(日間)】等學制班別；其中學士班(日間)包含大學四年制(或四技)、大學二年制(或二技)及學士後第二專長學位學程。"
        //                                              , "六、該學年度至學期底總休學人數："
        //                                              , "1.	至學期底總休學人數：係指至學期底仍為「休學」之學生人數，亦即包含本學期內新增辦理休學人數及以前學期休學尚未復學之人數。"
        //                                              , "2.	本表無論全學年休學或僅休1個學期（亦即上學期或下學期休學）者，均列計入。"
        //                                              , "七、次學年度第1學期原校(仍)在學：係指學校「該學年度至學期底總休學人數」(包含以前學年度休學者)為主體，勾稽該校「次學年度在學學生人數」後，其勾稽後狀態為：原校(仍)在學。"
        //                                              , "八、次學年度第1學期他校(仍)在學：係指學校「該學年度至學期底總休學人數」(包含以前學年度休學者)為主體，勾稽他校「次學年度在學學生」後，其勾稽後狀態為：他校(仍)在學。"
        //                                             ,"九、次學年度第1學期目前未在學：係指學生續休(於次學年度10月15日尚未復學或轉學者)、休學逾期被退學等，非屬原校(仍)在學、他校(仍)在學之狀況者，於次學年度第1學期之狀態列計為「目前未在學」。"

        //                                              ,"十、資料來源：資料由【大專校院學生基本資料庫】之「大專校院在學學生明細表」、「大專校院休學學生明細表」進行資訊勾稽與計算，並以每年10月15日為統計基準日。"
        //                };
        //    return arStats_Items;
        //}

        public override string[] ExportSheetHeader(string FormName)
        {
            return new string[]{FormName,"學年度", "設立別", "學校類別","學校統計處代碼", "學校名稱", "學制班別(日間)"
                    , "該學年度至學期底總休學人數"
                    , "次學年度第1學期-原校(仍)在學", "次學年度第1學期-他校(仍)在學", "次學年度第1學期-目前未在學"
            };
        }

        public override string[] ExportSheetColumn(bool IsAuthenticated)
        {
            string[] columnList = { "YEAR", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME", "SYSTEM_NAME"
                       ,"TOTAL_SUSPENSION_BY_YEAR"
                       , "STUDY_IN_ORIGINAL_SCHOOL", "STUDY_IN_OTHER_SCHOOL","NOT_STUDY"
            };
            return columnList;
        }

        public override string ExportSheetFormName => string.Empty;

        public override bool IsReportAuditOperator => true;

        public override IEnumerable<StudbChineseDegreeSuspensionStatusViewModel> FilterExecuting(string Parameter, bool IsAudit)
        {
            if (IsAudit)
                AddCondition(x => x.ACTIVE.Equals("N"));
            else
                AddCondition(x => x.ACTIVE.Equals("Y"));
            if (!string.IsNullOrEmpty(Parameter))
            {
                StudbChineseDegreeSuspensionStatusParameterRequest parameters = ParameterTranslate.Deserialize<StudbChineseDegreeSuspensionStatusParameterRequest>(Parameter);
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
                if (parameters.EduSystem != null && parameters.EduSystem.Length > 0)
                    AddCondition(x => parameters.EduSystem.Contains(x.SYSTEM_ID));
                if (parameters.EduSystemId != null && parameters.EduSystemId.Length > 0 && parameters.EduSystemId != "N")
                    AddCondition(x => x.SYSTEM_ID.Equals(parameters.EduSystemId));
            }
            _FilterResult = _FilterResult.OrderBy(x => x.YEAR).ThenBy(x => x.UNIVERSITY_ID)
                   .ThenBy(x => x.SORTING_CODE);
            return _FilterResult;
        }
    }
}