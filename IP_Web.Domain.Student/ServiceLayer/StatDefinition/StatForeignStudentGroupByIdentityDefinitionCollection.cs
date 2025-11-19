using IP_Web.Domain.Entities.Report;
using IP_Web.Domain.Entities.ReportDefinition;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Student.ServiceLayer.StatDefinition
{
    public class StatForeignStudentGroupByIdentityDefinitionCollection : DefinitionCollection
    {
        public StatForeignStudentGroupByIdentityDefinitionCollection()
        {
            try
            {
                string jsonFilePath = GetJsonFilePath();
                if (File.Exists(jsonFilePath))
                {
                    LoadFromJson(jsonFilePath, "Current");
                }
                else
                {
                    LoadDefaultDefinitions();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"載入 JSON 定義失敗: {ex.Message}，使用預設定義。");
                LoadDefaultDefinitions();
            }
        }

        private string GetJsonFilePath()
        {
            string academicYear = ConfigurationManager.AppSettings["AcademicYear"] ?? "113";
            string baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
            string[] possiblePaths = new[]
            {
                Path.Combine(baseDirectory, "Static", "udata", "json", academicYear, "學生類", "StatForeignStudentGroupByIdentity.json"),
                Path.Combine(baseDirectory, "..", "..", "..", "..", "slnOpenInfo", "Static", "udata", "json", academicYear, "學生類", "StatForeignStudentGroupByIdentity.json"),
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "Static", "udata", "json", academicYear, "學生類", "StatForeignStudentGroupByIdentity.json")
            };
            foreach (var path in possiblePaths)
            {
                string fullPath = Path.GetFullPath(path);
                if (File.Exists(fullPath)) return fullPath;
            }
            return possiblePaths[0];
        }

        private void LoadDefaultDefinitions()
        {
            List<IStatDefinition> currentDefinitionList = new List<IStatDefinition>
            {
                new OpenDataDefinition().BuildRootNode(0,DefinitionNodeType.Root,"統計說明",""),
                new OpenDataDefinition().BuildRootNode(1,DefinitionNodeType.Root,"學年度：",OpenDataShardDefinition.AcademicYearDescription ),
                new OpenDataDefinition().BuildRootNode(2,DefinitionNodeType.Sub,"設立別：",OpenDataShardDefinition.BuildTypeDescription),
                new OpenDataDefinition().BuildRootNode(3,DefinitionNodeType.Sub,"學校類別：",OpenDataShardDefinition.UniversityTypeDescription),
                new OpenDataDefinition().BuildRootNode(4,DefinitionNodeType.Sub,"學校名稱：",OpenDataShardDefinition.UniversityNameDescription),
                new OpenDataDefinition().BuildRootNode(7,DefinitionNodeType.Sub,"學制班別(日間)：",OpenDataShardDefinition.EduSystemDayDescription),
                new OpenDataDefinition().BuildRootNode(8,DefinitionNodeType.Sub,"國家(地區)別：","係指學生所屬之國家(地區) 別之中文名稱。"),
                 new OpenDataDefinition().BuildRootNode( new OpenDataDefinition{Seq=9, NodeType= DefinitionNodeType.Root, Title ="國家(地區)區域別：", Content ="係指學生所屬之國家(地區)區域別，包括【東協；南亞；大陸地區；港澳；其他亞洲地區；北美洲；中南美洲；歐洲；非洲】之國家，詳細國家之區域別，請參閱/link/", AttachedName ="附件", AttachedLink=OpenDataShardDefinition.NactionListPdf }),

                new OpenDataDefinition().BuildRootNode(10, DefinitionNodeType.Root, "境外學位生總人數：", "係以學校當學年度各該學制班別之境外學位生總人數，包括外國學生、僑生、港澳生及大陸地區來臺學位生之在學學生人數之加總。"),
                new OpenDataDefinition().BuildRootNode(11, DefinitionNodeType.Root, "境外學位生數：", "")
                  .AddSubDefinition(9,DefinitionNodeType.Sub,"1.	本表境外學位生數：包括學校【外國學生、僑生、港澳生、大陸地區來臺學位生】之【男、女】加總，不含境外專班之外國學生及國立臺灣師範大學僑生先修部人數。")
                  .AddSubDefinition(9,DefinitionNodeType.Sub,"2.	外國學生(不含境外專班之外國學生)：")
                  .AddSubDefinition(9,DefinitionNodeType.Sub,"(1)	外國學生：係指未具僑生身分，依「外國學生來臺就學辦法」或依國內一般升學管道入學，並具正式學籍之外國學生。")
                  .AddSubDefinition(9,DefinitionNodeType.Sub,"(2)	雙聯學制外國學生係指國內各大學校院透過與國外大學建立學術合作關係簽訂合作合約，並符合「大學辦理國外學歷採認辦法」之相關規定者，且於二校當地修習學分數，累計須各達獲頒學位所需總學分數之1/3以上，同時符合「大學辦理國外學歷採認辦法」第6條修讀期間之規定，並由二校各頒或共頒合乎各校所遵行之教育法令之學位。")
                  .AddSubDefinition(9,DefinitionNodeType.Sub,"3.	僑生：係指符合「僑生回國就學及輔導辦法」或依國內一般升學管道入學，並具正式學籍之僑生，不包括國立臺灣師範大學僑生先修部人數。")
                  .AddSubDefinition(9,DefinitionNodeType.Sub,"4.	港澳生：係指依「香港澳門居民來臺就學辦法」或依國內一般升學管道入學，並具正式學籍之港澳學生，不包括國立臺灣師範大學僑生先修部人數。")
                  .AddSubDefinition(9,DefinitionNodeType.Sub,"5.	大陸地區來臺學位生：係指依「大陸地區人民來臺就讀專科以上學校辦法」入學並具正式學籍之大陸地區學生。")
                  .AddSubDefinition(9,DefinitionNodeType.Sub,"6.	本表113學年度外國學生、僑生、港澳生包括國際專修部之學位先修生。")

                  ,
                new OpenDataDefinition().BuildRootNode(12, DefinitionNodeType.Root, "資料來源：", "資料由【教育部統計處】彙整提供，以每年10月15日為統計基準日。"),
            };
            AddVersion("Current", currentDefinitionList);
        }
    }
}