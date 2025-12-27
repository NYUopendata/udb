using IP_Web.Domain.Entities.Report;
using IP_Web.Domain.Entities.ReportDefinition;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace IP_Web.Domain.UnitTests.ReportDefinition
{
    [TestClass]
    public class DefinitionCollectionJsonTests
    {
        private string _testJsonFilePath;
        private string _testOutputPath;

        [TestInitialize]
        public void TestInitialize()
        {
            // 設定測試用的檔案路徑
            _testJsonFilePath = Path.Combine(Path.GetTempPath(), "test-definitions.json");
            _testOutputPath = Path.Combine(Path.GetTempPath(), "output-definitions.json");

            // 清理測試檔案
            if (File.Exists(_testJsonFilePath))
                File.Delete(_testJsonFilePath);
            if (File.Exists(_testOutputPath))
                File.Delete(_testOutputPath);
        }

        [TestCleanup]
        public void TestCleanup()
        {
            // 清理測試檔案
            if (File.Exists(_testJsonFilePath))
                File.Delete(_testJsonFilePath);
            if (File.Exists(_testOutputPath))
                File.Delete(_testOutputPath);
        }

        [TestMethod]
        public void LoadFromJson_ValidJsonFile_ShouldLoadSuccessfully()
        {
            // Arrange
            CreateTestJsonFile(_testJsonFilePath);
            var collection = new DefinitionCollection();

            // Act
            collection.LoadFromJson(_testJsonFilePath, "Current");
            var definitions = collection.GetVersion("Current");

            // Assert
            Assert.IsNotNull(definitions);
            Assert.IsTrue(definitions.Count > 0);
        }

        [TestMethod]
        [ExpectedException(typeof(FileNotFoundException))]
        public void LoadFromJson_NonExistentFile_ShouldThrowException()
        {
            // Arrange
            var collection = new DefinitionCollection();
            var nonExistentPath = Path.Combine(Path.GetTempPath(), "non-existent-file.json");

            // Act
            collection.LoadFromJson(nonExistentPath);

            // Assert - Exception expected
        }

        [TestMethod]
        public void LoadFromJsonString_ValidJson_ShouldLoadSuccessfully()
        {
            // Arrange
            var collection = new DefinitionCollection();
            string jsonContent = @"[
                {
                    ""seq"": 0,
                    ""nodeType"": 0,
                    ""title"": ""測試標題"",
                    ""content"": ""測試內容"",
                    ""children"": []
                }
            ]";

            // Act
            collection.LoadFromJsonString(jsonContent, "Test");
            var definitions = collection.GetVersion("Test");

            // Assert
            Assert.IsNotNull(definitions);
            Assert.AreEqual(1, definitions.Count);
            Assert.AreEqual("測試標題", definitions[0].Title);
            Assert.AreEqual("測試內容", definitions[0].Content);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void LoadFromJsonString_EmptyString_ShouldThrowException()
        {
            // Arrange
            var collection = new DefinitionCollection();

            // Act
            collection.LoadFromJsonString(string.Empty);

            // Assert - Exception expected
        }

        [TestMethod]
        public void LoadFromJson_WithNestedChildren_ShouldLoadHierarchy()
        {
            // Arrange
            CreateTestJsonFileWithNestedChildren(_testJsonFilePath);
            var collection = new DefinitionCollection();

            // Act
            collection.LoadFromJson(_testJsonFilePath, "Current");
            var definitions = collection.GetVersion("Current");

            // Assert
            Assert.IsNotNull(definitions);
            var parentDef = definitions.FirstOrDefault(d => d.Title.Contains("父節點"));
            Assert.IsNotNull(parentDef);
            Assert.IsTrue(parentDef.DefinitionList.Count > 0);
            Assert.AreEqual("子節點", parentDef.DefinitionList[0].Title);
        }

        [TestMethod]
        public void ExportToJson_ShouldCreateValidJsonFile()
        {
            // Arrange
            var collection = new DefinitionCollection();
            var definitions = new List<IStatDefinition>
            {
                new OpenDataDefinition
                {
                    Seq = 0,
                    NodeType = DefinitionNodeType.Root,
                    Title = "測試",
                    Content = "內容"
                }
            };
            collection.AddVersion("Current", definitions);

            // Act
            collection.ExportToJson("Current", _testOutputPath);

            // Assert
            Assert.IsTrue(File.Exists(_testOutputPath));
            string fileContent = File.ReadAllText(_testOutputPath);
            Assert.IsTrue(fileContent.Contains("測試"));
            Assert.IsTrue(fileContent.Contains("內容"));
        }

        [TestMethod]
        public void LoadAndExport_RoundTrip_ShouldPreserveData()
        {
            // Arrange
            CreateTestJsonFile(_testJsonFilePath);
            var collection = new DefinitionCollection();

            // Act - Load
            collection.LoadFromJson(_testJsonFilePath, "Original");
            var originalDefinitions = collection.GetVersion("Original");

            // Act - Export
            collection.ExportToJson("Original", _testOutputPath);

            // Act - Re-load
            var newCollection = new DefinitionCollection();
            newCollection.LoadFromJson(_testOutputPath, "Reloaded");
            var reloadedDefinitions = newCollection.GetVersion("Reloaded");

            // Assert
            Assert.AreEqual(originalDefinitions.Count, reloadedDefinitions.Count);
            for (int i = 0; i < originalDefinitions.Count; i++)
            {
                Assert.AreEqual(originalDefinitions[i].Title, reloadedDefinitions[i].Title);
                Assert.AreEqual(originalDefinitions[i].Content, reloadedDefinitions[i].Content);
                Assert.AreEqual(originalDefinitions[i].Seq, reloadedDefinitions[i].Seq);
            }
        }

        [TestMethod]
        public void LoadFromJson_WithAttachedLinkAndName_ShouldPreserveAttachments()
        {
            // Arrange
            string jsonContent = @"[
                {
                    ""seq"": 0,
                    ""nodeType"": 0,
                    ""title"": ""標題"",
                    ""content"": ""內容"",
                    ""attachedLink"": ""https://example.com/file.pdf"",
                    ""attachedName"": ""附件檔案"",
                    ""children"": []
                }
            ]";
            var collection = new DefinitionCollection();

            // Act
            collection.LoadFromJsonString(jsonContent, "Current");
            var definitions = collection.GetVersion("Current");

            // Assert
            Assert.AreEqual("https://example.com/file.pdf", definitions[0].AttachedLink);
            Assert.AreEqual("附件檔案", definitions[0].AttachedName);
        }

        [TestMethod]
        public void ExportDefinitionArray_WithJsonLoadedDefinitions_ShouldReturnCorrectArray()
        {
            // Arrange
            CreateTestJsonFile(_testJsonFilePath);
            var collection = new DefinitionCollection();
            collection.LoadFromJson(_testJsonFilePath, "Current");

            // Act
            var array = collection.ExportDefinitionArray(isAuthenticated: false);

            // Assert
            Assert.IsNotNull(array);
            Assert.IsTrue(array.Length > 0);
        }

        #region Helper Methods

        private void CreateTestJsonFile(string filePath)
        {
            string jsonContent = @"[
                {
                    ""seq"": 0,
                    ""nodeType"": 0,
                    ""title"": ""統計說明"",
                    ""content"": "" "",
                    ""attachedLink"": null,
                    ""attachedName"": null,
                    ""entityId"": ""統計說明"",
                    ""faterNode"": null,
                    ""children"": []
                },
                {
                    ""seq"": 1,
                    ""nodeType"": 0,
                    ""title"": ""學年度[歷史資料]："",
                    ""content"": ""係指統計至前一學年度之歷史資料。"",
                    ""attachedLink"": null,
                    ""attachedName"": null,
                    ""entityId"": ""學年度[歷史資料]："",
                    ""faterNode"": null,
                    ""children"": []
                },
                {
                    ""seq"": 2,
                    ""nodeType"": 1,
                    ""title"": ""設立別："",
                    ""content"": ""包括公立、私立。"",
                    ""attachedLink"": null,
                    ""attachedName"": null,
                    ""entityId"": ""設立別："",
                    ""faterNode"": null,
                    ""children"": []
                }
            ]";

            File.WriteAllText(filePath, jsonContent, System.Text.Encoding.UTF8);
        }

        private void CreateTestJsonFileWithNestedChildren(string filePath)
        {
            string jsonContent = @"[
                {
                    ""seq"": 0,
                    ""nodeType"": 0,
                    ""title"": ""父節點"",
                    ""content"": ""父節點內容"",
                    ""children"": [
                        {
                            ""seq"": 1,
                            ""nodeType"": 1,
                            ""title"": ""子節點"",
                            ""content"": ""子節點內容"",
                            ""children"": []
                        }
                    ]
                }
            ]";

            File.WriteAllText(filePath, jsonContent, System.Text.Encoding.UTF8);
        }

        #endregion
    }
}
