using IP_Web.Domain.Entities.Report;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace IP_Web.Domain.Entities.ReportDefinition
{
    public interface IDefinitionCollection
    {
        Dictionary<string, List<IStatDefinition>> VersionList { get; }

        void AddVersion(string version, List<IStatDefinition> definitionList);

        List<IStatDefinition> GetVersion(string version);

        List<IStatDefinition> GetVersion(bool isAuthenticated);

        void ExportDefinition(List<IStatDefinition> definitionList, ref List<string> definition);

        string[] ExportDefinitionArray(bool isAuthenticated);
    }

    public class DefinitionCollection : IDefinitionCollection
    {
        private Dictionary<string, List<IStatDefinition>> _versionList { get; set; }

        public Dictionary<string, List<IStatDefinition>> VersionList => _versionList;

        public string Version { get; set; }

        public DefinitionCollection()
        {
            _versionList = new Dictionary<string, List<IStatDefinition>>();
        }

        public void AddVersion(string version, List<IStatDefinition> definitionList)
        {
            if (!_versionList.Keys.Contains(version))
                _versionList.Add(version, definitionList);
        }

        public List<IStatDefinition> GetVersion(string version)
        {
            return _versionList.TryGetValue(version, out var definitions) ? definitions : new List<IStatDefinition>();
        }

        public List<IStatDefinition> GetVersion(bool isAuthenticated)
        {
            string version = "Current";
            if (isAuthenticated)
                if (_versionList.Keys.Contains("Test"))
                    version = "Test";
            return _versionList.TryGetValue(version, out var definitions) ? definitions : new List<IStatDefinition>();
        }

        public void ExportDefinition(List<IStatDefinition> definitionList, ref List<string> definition)
        {
            if (definitionList != null)
            {
                foreach (var item in definitionList)
                {
                    // 組合標題和內容
                    // 對於subDefinitions,如果Title已包含完整內容且Content為空,則只輸出Title
                    // 如果Title和Content都有內容,則合併輸出
                    string output;
                    if (!string.IsNullOrEmpty(item.Content))
                    {
                        output = $"{item.Title}{item.Content}";
                    }
                    else if (!string.IsNullOrEmpty(item.Title))
                    {
                        output = item.Title;
                    }
                    else
                    {
                        output = string.Empty;
                    }
                    
                    // 處理附件連結
                    if (!string.IsNullOrEmpty(item.AttachedLink) && !string.IsNullOrEmpty(item.AttachedName))
                    {
                        output = $"{output}\n{item.AttachedName}";
                    }
                    
                    if (!string.IsNullOrEmpty(output))
                    {
                        definition.Add(output);
                    }
                    
                    // 遞迴處理子定義
                    ExportDefinition(item.DefinitionList, ref definition);
                }
            }
        }

        public IEnumerable<IStatDefinition> ExportDefinition(List<IStatDefinition> definitionList)
        {
            List<IStatDefinition> totalDefinitionList = new List<IStatDefinition>();
            foreach (IStatDefinition item in definitionList)
            {
                GetAllChildDefinitions(item);
            }
            return totalDefinitionList;
            void GetAllChildDefinitions(IStatDefinition item)
            {
                totalDefinitionList.Add(item);
                foreach (IStatDefinition subDefinition in item.DefinitionList)
                {
                    GetAllChildDefinitions(subDefinition);
                }
            }
        }

        public string[] ExportDefinitionArray(bool isAuthenticated)
        {
            var definitionList = ExportDefinition(GetVersion(isAuthenticated));
            return definitionList.Select(x => x.Title + x.Content).ToArray();
        }

        /// <summary>
        /// 從 JSON 檔案載入定義
        /// </summary>
        /// <param name="jsonFilePath">JSON 檔案路徑</param>
        /// <param name="version">版本名稱。如果為 null，會根據檔案路徑中的學年度自動判斷；預設為 "Current"</param>
        public void LoadFromJson(string jsonFilePath, string version = null)
        {
            if (!File.Exists(jsonFilePath))
                throw new FileNotFoundException($"找不到 JSON 檔案：{jsonFilePath}");

            // 如果沒有指定版本，從檔案路徑自動判斷
            if (version == null)
            {
                var versions = DetermineVersionsFromPath(jsonFilePath);
                string jsonContent = File.ReadAllText(jsonFilePath, Encoding.UTF8);
                
                // 可能需要載入到多個版本（當 CurrentAcademicYear == TestAcademicYear 時）
                foreach (var ver in versions)
                {
                    LoadFromJsonString(jsonContent, ver);
                }
            }
            else
            {
                string jsonContent = File.ReadAllText(jsonFilePath, Encoding.UTF8);
                LoadFromJsonString(jsonContent, version);
            }
        }

        /// <summary>
        /// 根據檔案路徑判斷版本（可能返回多個版本）
        /// 讀取 Web.config 中的 CurrentAcademicYear 和 TestAcademicYear 設定
        /// 當兩個設定相同時，會同時載入到 Current 和 Test 版本
        /// </summary>
        /// <param name="filePath">JSON 檔案路徑</param>
        /// <returns>版本名稱列表</returns>
        private List<string> DetermineVersionsFromPath(string filePath)
        {
            var versions = new List<string>();
            
            try
            {
                // 讀取後台測試用學年度
                string testAcademicYear = System.Configuration.ConfigurationManager.AppSettings["TestAcademicYear"];
                
                // 讀取前台正式用學年度
                string currentAcademicYear = System.Configuration.ConfigurationManager.AppSettings["CurrentAcademicYear"];
                
                // 向後相容：如果沒有設定新的參數，從舊的 AcademicYear 讀取
                if (string.IsNullOrEmpty(testAcademicYear) && string.IsNullOrEmpty(currentAcademicYear))
                {
                    string legacyAcademicYear = System.Configuration.ConfigurationManager.AppSettings["CurrentAcademicYear"];
                    if (!string.IsNullOrEmpty(legacyAcademicYear))
                    {
                        testAcademicYear = legacyAcademicYear;
                    }
                }
                
                bool matchedTest = false;
                bool matchedCurrent = false;
                
                // 檢查是否為測試版本
                if (!string.IsNullOrEmpty(testAcademicYear))
                {
                    if (filePath.Contains($"{Path.DirectorySeparatorChar}{testAcademicYear}{Path.DirectorySeparatorChar}") ||
                        filePath.Contains($"\\{testAcademicYear}\\") ||
                        filePath.Contains($"/{testAcademicYear}/"))
                    {
                        versions.Add("Test");
                        matchedTest = true;
                    }
                }

                // 檢查是否為正式版本
                if (!string.IsNullOrEmpty(currentAcademicYear))
                {
                    if (filePath.Contains($"{Path.DirectorySeparatorChar}{currentAcademicYear}{Path.DirectorySeparatorChar}") ||
                        filePath.Contains($"\\{currentAcademicYear}\\") ||
                        filePath.Contains($"/{currentAcademicYear}/"))
                    {
                        versions.Add("Current");
                        matchedCurrent = true;
                    }
                }
            }
            catch
            {
                // 如果解析失敗，使用預設值
            }

            // 如果沒有匹配到任何版本，預設為 Current
            if (versions.Count == 0)
            {
                versions.Add("Current");
            }
            
            return versions;
        }

        /// <summary>
        /// 從 JSON 字串載入定義
        /// </summary>
        /// <param name="jsonContent">JSON 內容字串</param>
        /// <param name="version">版本名稱，預設為 "Current"。注意：此參數會覆蓋 JSON 中的 version 欄位</param>
        public void LoadFromJsonString(string jsonContent, string version = "Current")
        {
            if (string.IsNullOrWhiteSpace(jsonContent))
                throw new ArgumentException("JSON 內容不能為空");

            List<StatDefinitionJson> jsonDefinitions = null;

            // 嘗試解析為新格式（包含 version 包裝）
            try
            {
                var wrapper = JsonConvert.DeserializeObject<StatDefinitionJsonWrapper>(jsonContent);
                if (wrapper != null && wrapper.Definitions != null && wrapper.Definitions.Any())
                {
                    jsonDefinitions = wrapper.Definitions;
                    // 注意：不再使用 JSON 中的 version 欄位，改用參數傳入的版本
                    // 因為現在用資料夾結構（如 114）來區分版本
                }
            }
            catch
            {
                // 如果解析包裝格式失敗，繼續嘗試舊格式
            }

            // 如果新格式解析失敗，嘗試舊格式（直接陣列）
            if (jsonDefinitions == null)
            {
                jsonDefinitions = JsonConvert.DeserializeObject<List<StatDefinitionJson>>(jsonContent);
            }

            if (jsonDefinitions == null || !jsonDefinitions.Any())
                throw new ArgumentException("JSON 內容無效或為空");

            var definitionList = ConvertJsonToDefinitions(jsonDefinitions);
            AddVersion(version, definitionList);
        }

        /// <summary>
        /// 將定義匯出為 JSON 檔案
        /// </summary>
        /// <param name="version">要匯出的版本</param>
        /// <param name="outputPath">輸出檔案路徑</param>
        public void ExportToJson(string version, string outputPath)
        {
            var definitions = GetVersion(version);
            if (definitions == null)
                throw new ArgumentException($"找不到版本：{version}");

            var jsonDefinitions = ConvertDefinitionsToJson(definitions);
            string jsonContent = JsonConvert.SerializeObject(jsonDefinitions, Formatting.Indented);
            File.WriteAllText(outputPath, jsonContent, Encoding.UTF8);
        }

        /// <summary>
        /// 將 JSON 物件轉換為 IStatDefinition 列表
        /// </summary>
        private List<IStatDefinition> ConvertJsonToDefinitions(List<StatDefinitionJson> jsonDefinitions)
        {
            var result = new List<IStatDefinition>();

            foreach (var jsonDef in jsonDefinitions)
            {
                var definition = CreateDefinitionFromJson(jsonDef);
                result.Add(definition);
            }

            return result;
        }

        /// <summary>
        /// 遞迴建立定義物件
        /// </summary>
        private IStatDefinition CreateDefinitionFromJson(StatDefinitionJson jsonDef)
        {
            var definition = new OpenDataDefinition
            {
                Seq = jsonDef.Seq,
                NodeType = jsonDef.NodeType,
                Title = jsonDef.Title,
                Content = jsonDef.Content,
                AttachedLink = jsonDef.AttachedLink,
                AttachedName = jsonDef.AttachedName,
                EntityID = jsonDef.EntityID ?? jsonDef.Title,
                FaterNode = jsonDef.FaterNode
            };

            // 遞迴處理子定義
            if (jsonDef.Children != null && jsonDef.Children.Any())
            {
                foreach (var child in jsonDef.Children)
                {
                    var childDefinition = CreateDefinitionFromJson(child);
                    definition.AddSubDefinition(childDefinition);
                }
            }

            return definition;
        }

        /// <summary>
        /// 將 IStatDefinition 列表轉換為 JSON 物件
        /// </summary>
        private List<StatDefinitionJson> ConvertDefinitionsToJson(List<IStatDefinition> definitions)
        {
            var result = new List<StatDefinitionJson>();

            foreach (var def in definitions)
            {
                var jsonDef = ConvertDefinitionToJson(def);
                result.Add(jsonDef);
            }

            return result;
        }

        /// <summary>
        /// 遞迴轉換定義物件為 JSON
        /// </summary>
        private StatDefinitionJson ConvertDefinitionToJson(IStatDefinition definition)
        {
            var jsonDef = new StatDefinitionJson
            {
                Seq = definition.Seq,
                NodeType = definition.NodeType,
                Title = definition.Title,
                Content = definition.Content,
                AttachedLink = definition.AttachedLink,
                AttachedName = definition.AttachedName,
                EntityID = definition.EntityID,
                FaterNode = definition.FaterNode
            };

            // 遞迴處理子定義
            if (definition.DefinitionList != null && definition.DefinitionList.Any())
            {
                jsonDef.Children = new List<StatDefinitionJson>();
                foreach (var child in definition.DefinitionList)
                {
                    var childJson = ConvertDefinitionToJson(child);
                    jsonDef.Children.Add(childJson);
                }
            }

            return jsonDef;
        }
    }

    /// <summary>
    /// JSON 序列化用的定義類別
    /// </summary>
    public class StatDefinitionJson
    {
        [JsonProperty("seq")]
        public int Seq { get; set; }

        [JsonProperty("nodeType")]
        public DefinitionNodeType NodeType { get; set; }

        [JsonProperty("title")]
        public string Title { get; set; }

        [JsonProperty("content")]
        public string Content { get; set; }

        [JsonProperty("attachedLink")]
        public string AttachedLink { get; set; }

        [JsonProperty("attachedName")]
        public string AttachedName { get; set; }

        [JsonProperty("entityId")]
        public string EntityID { get; set; }

        [JsonProperty("faterNode")]
        public string FaterNode { get; set; }

        [JsonProperty("children")]
        public List<StatDefinitionJson> Children { get; set; }

        /// <summary>
        /// 子定義列表（別名支援，與 Children 等效）
        /// </summary>
        [JsonProperty("subDefinitions")]
        public List<StatDefinitionJson> SubDefinitions
        {
            get => Children;
            set => Children = value;
        }
    }

    /// <summary>
    /// JSON 檔案包裝類別（包含版本資訊）
    /// </summary>
    public class StatDefinitionJsonWrapper
    {
        [JsonProperty("version")]
        public string Version { get; set; }

        [JsonProperty("definitions")]
        public List<StatDefinitionJson> Definitions { get; set; }
    }
}