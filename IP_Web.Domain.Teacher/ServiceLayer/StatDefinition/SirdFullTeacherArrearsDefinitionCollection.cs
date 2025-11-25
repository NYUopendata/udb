using IP_Web.Domain.Entities.Report;
using IP_Web.Domain.Entities.ReportDefinition;
using System;
using System.Configuration;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Teacher.ServiceLayer.StatDefinition
{
    public class SirdFullTeacherArrearsDefinitionCollection : DefinitionCollection
    {
        public SirdFullTeacherArrearsDefinitionCollection()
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
                Console.WriteLine("Loading JSON definition failed: {ex.Message}, using default definitions.");
                LoadDefaultDefinitions();
            }
        }

        private string GetJsonFilePath()
        {
            string academicYear = ConfigurationManager.AppSettings["AcademicYear"] ?? "113";
            string baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
            string[] possiblePaths = new[]
            {
                Path.Combine(baseDirectory, "Static", "udata", "json", academicYear, "教職類",  "SirdFullTeacherArrears.json"),
                Path.Combine(baseDirectory, "..", "..", "..", "..", "slnOpenInfo", "Static", "udata", "json", academicYear, "教職類",  "SirdFullTeacherArrears.json"),
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "Static", "udata", "json", academicYear, "教職類",  "SirdFullTeacherArrears.json")
            };

            foreach (var path in possiblePaths)
            {
                string fullPath = Path.GetFullPath(path);
                if (File.Exists(fullPath)) return fullPath;
            }
            return possiblePaths[0];
        }

        private void LoadDefaultDefinitions()
        { var currentDefinitionList = new List<IStatDefinition>
            {
                new OpenDataDefinition().BuildRootNode(0, DefinitionNodeType.Root, "統計說明", ""),
                new OpenDataDefinition().BuildRootNode(1, DefinitionNodeType.Root, "學年度", OpenDataShardDefinition.AcademicYearDescription),
                new OpenDataDefinition().BuildRootNode(2, DefinitionNodeType.Root, "設立別：", OpenDataShardDefinition.BuildTypeByPrivateDescription),
                new OpenDataDefinition().BuildRootNode(3, DefinitionNodeType.Root, "學校類別：", OpenDataShardDefinition.UniversityTypeDescription),
                new OpenDataDefinition().BuildRootNode(4, DefinitionNodeType.Root, "學校名稱：", OpenDataShardDefinition.UniversityNameDescription)
            };
            AddVersion("Current", currentDefinitionList);
        
        }
    }
}
