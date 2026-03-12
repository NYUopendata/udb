using IP_Web.Domain.Entities.Report;
using IP_Web.Domain.Entities.ReportDefinition;
using System;
using System.Collections.Generic;
using System.IO;
using Xunit;

namespace IP_Web.Domain.UnitTests.ReportDefinition
{
    public class DefinitionCollectionJsonTests
    {
        /// <summary>
        /// 測試目標：確認 DefinitionCollection 可從包含 version 包裝物件的 JSON 載入定義，且採用呼叫端指定的版本名稱。
        /// </summary>
        [Fact]
        public void LoadFromJsonString_should_load_wrapped_json_into_requested_version()
        {
            var collection = new DefinitionCollection();
            var json = @"{
  ""version"": ""113"",
  ""definitions"": [
    {
      ""seq"": 1,
      ""nodeType"": 0,
      ""title"": ""Root Title"",
      ""content"": ""Root Content"",
      ""attachedLink"": ""https://example.com/root"",
      ""attachedName"": ""Root Link"",
      ""entityId"": ""RootEntity"",
      ""faterNode"": null,
      ""children"": [
        {
          ""seq"": 2,
          ""nodeType"": 1,
          ""title"": ""Child Title"",
          ""content"": ""Child Content"",
          ""entityId"": ""ChildEntity"",
          ""faterNode"": ""RootEntity""
        }
      ]
    }
  ]
}";

            collection.LoadFromJsonString(json, "114");

            var definitions = collection.GetVersion("114");
            var root = Assert.Single(definitions);
            Assert.Equal("Root Title", root.Title);
            Assert.Equal("Root Content", root.Content);
            Assert.Equal("https://example.com/root", root.AttachedLink);
            Assert.Equal("Root Link", root.AttachedName);
            Assert.Equal("RootEntity", root.EntityID);

            var child = Assert.Single(root.DefinitionList);
            Assert.Equal("Child Title", child.Title);
            Assert.Equal("Child Content", child.Content);
            Assert.Equal("ChildEntity", child.EntityID);
            Assert.Equal("RootEntity", child.FaterNode);
        }

        /// <summary>
        /// 測試目標：確認 DefinitionCollection 可從舊格式 JSON 陣列與 subDefinitions 別名載入巢狀定義。
        /// </summary>
        [Fact]
        public void LoadFromJsonString_should_load_legacy_array_json_with_subdefinitions_alias()
        {
            var collection = new DefinitionCollection();
            var json = @"[
  {
    ""seq"": 1,
    ""nodeType"": 0,
    ""title"": ""Legacy Root"",
    ""content"": ""Legacy Content"",
    ""subDefinitions"": [
      {
        ""seq"": 2,
        ""nodeType"": 1,
        ""title"": ""Legacy Child"",
        ""content"": ""Legacy Child Content""
      }
    ]
  }
]";

            collection.LoadFromJsonString(json, "Legacy");

            var definitions = collection.GetVersion("Legacy");
            var root = Assert.Single(definitions);
            Assert.Equal("Legacy Root", root.Title);
            Assert.Equal("Legacy Content", root.Content);

            var child = Assert.Single(root.DefinitionList);
            Assert.Equal("Legacy Child", child.Title);
            Assert.Equal("Legacy Child Content", child.Content);
        }

        /// <summary>
        /// 測試目標：確認 DefinitionCollection 匯出 JSON 時會保留根節點與子節點內容，供後續重新載入。
        /// </summary>
        [Fact]
        public void ExportToJson_should_write_root_and_child_definition_content()
        {
            var collection = new DefinitionCollection();
            var root = new OpenDataDefinition
            {
                Seq = 1,
                NodeType = DefinitionNodeType.Root,
                Title = "Export Root",
                Content = "Export Root Content",
                AttachedLink = "https://example.com/export-root",
                AttachedName = "Export Root Link",
                EntityID = "ExportRootEntity"
            };
            root.AddSubDefinition(new OpenDataDefinition
            {
                Seq = 2,
                NodeType = DefinitionNodeType.Sub,
                Title = "Export Child",
                Content = "Export Child Content",
                EntityID = "ExportChildEntity",
                FaterNode = "ExportRootEntity"
            });

            collection.AddVersion("Current", new List<IStatDefinition> { root });

            var outputPath = Path.Combine(Path.GetTempPath(), $"definition-collection-{Guid.NewGuid():N}.json");
            try
            {
                collection.ExportToJson("Current", outputPath);

                var json = File.ReadAllText(outputPath);
                Assert.Contains("\"title\": \"Export Root\"", json);
                Assert.Contains("\"content\": \"Export Root Content\"", json);
                Assert.Contains("\"attachedLink\": \"https://example.com/export-root\"", json);
                Assert.Contains("\"title\": \"Export Child\"", json);
                Assert.Contains("\"content\": \"Export Child Content\"", json);
                Assert.Contains("\"children\"", json);
            }
            finally
            {
                if (File.Exists(outputPath))
                    File.Delete(outputPath);
            }
        }
    }
}
