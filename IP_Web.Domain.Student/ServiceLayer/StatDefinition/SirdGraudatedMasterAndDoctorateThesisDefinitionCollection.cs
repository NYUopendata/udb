using IP_Web.Domain.Entities.Report;
using IP_Web.Domain.Entities.ReportDefinition;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Student.ServiceLayer.StatDefinition
{
    public class SirdGraudatedMasterAndDoctorateThesisDefinitionCollection : DefinitionCollection
    {
        public SirdGraudatedMasterAndDoctorateThesisDefinitionCollection()
        {
            List<IStatDefinition> currentDefinitionList = new List<IStatDefinition>
            {
                new OpenDataDefinition().BuildRootNode(0,DefinitionNodeType.Root,"統計說明"," "),
                new OpenDataDefinition().BuildRootNode(1,DefinitionNodeType.Root,"學年度[歷史資料]：",OpenDataShardDefinition.AcademicYearDescription ),
                new OpenDataDefinition().BuildRootNode(2,DefinitionNodeType.Sub,"設立別：",OpenDataShardDefinition.BuildTypeDescription),
                new OpenDataDefinition().BuildRootNode(3,DefinitionNodeType.Sub,"學校類別：",OpenDataShardDefinition.UniversityTypeDescription),
                new OpenDataDefinition().BuildRootNode(4,DefinitionNodeType.Sub,"學校名稱：",OpenDataShardDefinition.UniversityNameDescription),
                new OpenDataDefinition().BuildRootNode(5,DefinitionNodeType.Sub,"學院名稱：",OpenDataShardDefinition.CollegeDescription),
                new OpenDataDefinition().BuildRootNode(6,DefinitionNodeType.Sub,"系所名稱：",OpenDataShardDefinition.DepartmentNameDescription),
                new OpenDataDefinition().BuildRootNode(7,DefinitionNodeType.Sub,"學制班別：","係指【碩士班(日間)、碩士在職專班、博士班】等學制班別。"),
                new OpenDataDefinition().BuildRootNode(8,DefinitionNodeType.Sub,"學籍分組：","係指教育部核定各校依增設、調整系所班組審核作業規定並報部核定之學籍分組名稱。"),

                new OpenDataDefinition().BuildRootNode(9, DefinitionNodeType.Root, "畢業總人數：", "係指前一學年度之【碩士班(日間)、碩士在職專班、博士班】畢業學生總人數。"),
                new OpenDataDefinition().BuildRootNode(10, DefinitionNodeType.Root, "畢業生修讀學術倫理教育課程人數：", "係指學校前一學年度「碩士、博士」畢業生因畢業前完成修讀【課程必修或畢業條件(A1)；自主修讀(A2)；無修讀(A3)】修讀學術倫理教育課程之情形。"),
                new OpenDataDefinition().BuildRootNode(11, DefinitionNodeType.Root, "畢業生修讀學術倫理教育課程修習比率(%)：", "係指學生修讀學術倫理課程人數(課程必修或畢業條件(A1)人數+自主修讀(A2)人數)占畢業總人數之比率(%)。"),
                new OpenDataDefinition().BuildRootNode(12 , DefinitionNodeType.Root, "學位論文件數：", "")
                    .AddSubDefinition(13,DefinitionNodeType.Sub,"1. 依「學位授予法」第16條規定，國家圖書館保存之博士、碩士論文、書面報告、技術報告或專業實務報告，應提供公眾於館內閱覽紙本，或透過獨立設備讀取電子資料檔，但涉及機密、專利事項或依法不得提供，並經學校認定者，得不予提供或於一定期間內不為提供。")
                    .AddSubDefinition(14,DefinitionNodeType.Sub,"2. 係指【碩士班、碩士在職專班及博士班】等學制之學生學位論文【公開、延後公開、不公開】之件數。")
                    .AddSelectedSubDefinition("學位論文件數：-14",15,DefinitionNodeType.Sub,"(1) 公開：係指學位論文於「校內圖書館及國家圖書館」中提供民眾於館內閱覽紙本，或透過獨立設備取得電子資料檔者。")
                    .AddSelectedSubDefinition("學位論文件數：-14",16,DefinitionNodeType.Sub,"(2) 延後公開：係指學位論文經學校認定為涉及「機密、專利事項或依法不得提供」等資訊，故申請延後於一定時間後，再公開之學位論文件數。")
                    .AddSelectedSubDefinition("學位論文件數：-14",17,DefinitionNodeType.Sub,"(3) 不公開：係指學位論文經學校認定為涉及「機密、專利事項或依法不得提供」等資訊，故申請不對外公開之學位論文件數。"),
                new OpenDataDefinition().BuildRootNode(18, DefinitionNodeType.Root, "學位論文延後及不公開比率(%)：", "係指計算各研究所之【碩士班；碩士在職專班(包括暑期碩士在職專班)；博士班】等學制之學生學位論文不公開(延後公開(C2)+不公開(C3))件數占畢業總人數之比率(%)。"),
                new OpenDataDefinition().BuildRootNode(19 , DefinitionNodeType.Root, "學位論文考試委員人次考試委員：", "係指依「學位授予法」第8條及第10條規定，碩士學位或博士學位考試委員由校長遴聘，其考試委員資格，簡述如下：")
                    .AddSubDefinition(20,DefinitionNodeType.Sub,"1.	碩士學位考試委員，應對碩士學位學生之研究領域有專門研究，並應具備「(1)現任或曾任教授、副教授、助理教授；(2)中央研究院院士、現任或曾任中央研究院研究員、副研究員、助研究員；(3)獲有博士學位，且在學術上著有成就；(4)研究領域屬於稀少性、特殊性學科或屬專業實務，且在學術或專業上著有成就。」等資格者。")
                    .AddSubDefinition(21,DefinitionNodeType.Sub,"2. 博士學位考試委員，應對博士學位候選人之研究領域有專門研究，並具備「(1)現任或曾任教授、副教授；(2)中央研究院院士、現任或曾任中央研究院研究員、副研究員；(3)獲有博士學位，且在學術上著有成就；(4)研究領域屬於稀少性或特殊性學科，且在學術或專業上著有成就。」等資格者。")
                    .AddSubDefinition(22,DefinitionNodeType.Sub,"3. 碩士學位、博士學位考試委員，若屬於「(3)獲有博士學位，且在學術上著有成就；(4)研究領域屬於稀少性或特殊性學科，且在學術或專業上著有成就。」者，其遴聘資格認定基準，由辦理學位授予之各系、所、院務會議或學位學程事務會議定之。"),
                new OpenDataDefinition().BuildRootNode(23 , DefinitionNodeType.Root, "學位論文考試委員人次遴聘稀少或特殊條件之考試委員人次比率(%)：", "係指稀少或特殊條件遴聘之考試委員人次(G)占考試委員總人次比率(%)。"),
                new OpenDataDefinition().BuildRootNode(24 , DefinitionNodeType.Root, "資料來源：", "資料由【教育部高教司大學校院校務資料庫】之「學20-3.畢業碩、博士學位論文資料統計表」、【教育部技職司技專校院校務資料庫】之「表4-1-6畢業碩、博士學位論文資料統計表」提供，並以每年10月統計前一學年度畢業生資訊。")
            };
            AddVersion("Current", currentDefinitionList);
        }
    }
}