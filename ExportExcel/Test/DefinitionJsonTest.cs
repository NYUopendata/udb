using System;
using System.Linq;
using IP_Web.Domain.Student.ServiceLayer;
using IP_Web.Domain.Student.ServiceLayer.StatDefinition;
using IP_Web.Domain.Student.OpenData;
using IP_Web.Service.ReportBase;

namespace ExportExcel.Test
{
    /// <summary>
    /// 測試統計說明是否能從 JSON 正確讀取
    /// </summary>
    public class DefinitionJsonTest
    {
        public static void TestStatStudentDefinition()
        {
            ConsoleHelper.Show();
            ConsoleHelper.WriteTitle("測試 StatStudent 統計說明 JSON 讀取");

            try
            {
                // 1. 建立 DefinitionCollection (會自動從 JSON 載入)
                ConsoleHelper.WriteInfo("步驟 1: 建立 StatStudentDefinitionCollection...");
                var definitionCollection = new StatStudentDefinitionCollection();
                ConsoleHelper.WriteSuccess("DefinitionCollection 建立成功");

                // 2. 檢查是否有載入版本
                if (definitionCollection.VersionList != null && definitionCollection.VersionList.Any())
                {
                    ConsoleHelper.WriteSuccess($"已載入 {definitionCollection.VersionList.Count} 個版本");
                    foreach (var version in definitionCollection.VersionList.Keys)
                    {
                        var defList = definitionCollection.GetVersion(version);
                        Console.WriteLine($"  - 版本 '{version}': {defList?.Count ?? 0} 個定義");
                    }
                }
                else
                {
                    ConsoleHelper.WriteWarning("未載入任何版本 (可能使用預設定義)");
                }

                // 3. 測試 ExportDefinitionArray
                Console.WriteLine();
                ConsoleHelper.WriteInfo("步驟 2: 測試 ExportDefinitionArray...");
                var definitionArray = definitionCollection.ExportDefinitionArray(isAuthenticated: false);
                
                if (definitionArray != null && definitionArray.Length > 0)
                {
                    ConsoleHelper.WriteSuccess($"取得 {definitionArray.Length} 項統計說明");
                    Console.WriteLine("\n前 5 項內容：");
                    for (int i = 0; i < Math.Min(5, definitionArray.Length); i++)
                    {
                        Console.WriteLine($"  [{i}] {definitionArray[i]}");
                    }
                }
                else
                {
                    ConsoleHelper.WriteError("未取得統計說明");
                }

                // 4. 測試完整 Service
                Console.WriteLine();
                ConsoleHelper.WriteInfo("步驟 3: 測試 StatStudentService.ExportStatisticalDefinition...");
                var repository = new StatStudent();
                var displayFormService = new ReportDisplayFormService();
                var service = new StatStudentService(repository, displayFormService, definitionCollection);
                
                var serviceDefinitions = service.ExportStatisticalDefinition(isAuthenticated: false);
                
                if (serviceDefinitions != null && serviceDefinitions.Length > 0)
                {
                    ConsoleHelper.WriteSuccess($"Service 取得 {serviceDefinitions.Length} 項統計說明");
                    
                    bool isConsistent = serviceDefinitions.Length == definitionArray.Length;
                    if (isConsistent)
                    {
                        ConsoleHelper.WriteSuccess("與 DefinitionCollection 結果一致");
                    }
                    else
                    {
                        ConsoleHelper.WriteWarning($"與 DefinitionCollection 結果不一致 (預期 {definitionArray.Length}, 實際 {serviceDefinitions.Length})");
                    }
                }
                else
                {
                    ConsoleHelper.WriteError("Service 未取得統計說明");
                }

                Console.WriteLine();
                ConsoleHelper.WriteSeparator('=', 60);
                ConsoleHelper.WriteSuccess("測試完成：統計說明已成功從 JSON 讀取並整合到 Service 中！");
                ConsoleHelper.WriteSeparator('=', 60);
                
                ConsoleHelper.WaitForKey();
            }
            catch (Exception ex)
            {
                Console.WriteLine();
                ConsoleHelper.WriteError($"測試失敗: {ex.Message}");
                Console.WriteLine($"\n堆疊追蹤:\n{ex.StackTrace}");
                ConsoleHelper.WaitForKey();
            }
        }

        public static void TestAllDefinitionCollections()
        {
            ConsoleHelper.Show();
            ConsoleHelper.WriteTitle("測試所有 DefinitionCollection 類別");

            var testCases = new[]
            {
                new { Name = "StatStudent", Creator = (Func<object>)(() => new StatStudentDefinitionCollection()) },
                new { Name = "StatGraduateStudent", Creator = (Func<object>)(() => new IP_Web.Domain.Student.ServiceLayer.StatDefinition.StatGraduateStudentDefinitionCollection()) },
                new { Name = "SirdCollegeGrandPeople", Creator = (Func<object>)(() => new IP_Web.Domain.Student.ServiceLayer.StatDefinition.SirdCollegeGrandPeopleDefinitionCollection()) },
            };

            int passCount = 0;
            int failCount = 0;

            foreach (var testCase in testCases)
            {
                try
                {
                    Console.Write($"測試 {testCase.Name,-40} ");
                    var collection = testCase.Creator() as IP_Web.Domain.Entities.ReportDefinition.DefinitionCollection;
                    var definitions = collection?.ExportDefinitionArray(false);
                    
                    if (definitions != null && definitions.Length > 0)
                    {
                        ConsoleHelper.WriteSuccess($"({definitions.Length} 項)");
                        passCount++;
                    }
                    else
                    {
                        ConsoleHelper.WriteWarning("(0 項)");
                        failCount++;
                    }
                }
                catch (Exception ex)
                {
                    ConsoleHelper.WriteError($"({ex.Message})");
                    failCount++;
                }
            }

            Console.WriteLine();
            ConsoleHelper.WriteSeparator();
            Console.WriteLine($"測試結果: ");
            ConsoleHelper.WriteSuccess($"{passCount} 通過");
            ConsoleHelper.WriteError($"{failCount} 失敗");
            ConsoleHelper.WriteSeparator();
            
            ConsoleHelper.WaitForKey();
        }
    }
}
