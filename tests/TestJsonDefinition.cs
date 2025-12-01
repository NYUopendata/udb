using IP_Web.Domain.Student.ServiceLayer.StatDefinition;
using System;
using System.Linq;

namespace TestJsonDefinition
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== 測試 StatStudentDefinitionCollection 讀取 JSON ===");
            Console.WriteLine();

            try
            {
                // 建立實例（會自動從 JSON 載入）
                var collection = new StatStudentDefinitionCollection();
                
                // 取得 Current 版本的定義
                var definitions = collection.GetVersion("Current");
                
                if (definitions == null || !definitions.Any())
                {
                    Console.WriteLine("❌ 無法載入定義");
                    return;
                }

                Console.WriteLine($"✅ 成功載入 {definitions.Count} 個定義項目");
                Console.WriteLine();
                Console.WriteLine("=== 定義內容 ===");
                
                // 顯示所有定義
                foreach (var def in definitions)
                {
                    DisplayDefinition(def, 0);
                }

                // 測試匯出為陣列
                Console.WriteLine();
                Console.WriteLine("=== 測試 ExportDefinitionArray ===");
                var array = collection.ExportDefinitionArray(false);
                Console.WriteLine($"匯出 {array.Length} 個定義項目");
                
                Console.WriteLine();
                Console.WriteLine("按任意鍵結束...");
                Console.ReadKey();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ 發生錯誤: {ex.Message}");
                Console.WriteLine($"堆疊追蹤: {ex.StackTrace}");
                Console.WriteLine();
                Console.WriteLine("按任意鍵結束...");
                Console.ReadKey();
            }
        }

        static void DisplayDefinition(IP_Web.Domain.Entities.Report.IStatDefinition def, int level)
        {
            string indent = new string(' ', level * 2);
            Console.WriteLine($"{indent}[{def.Seq}] {def.NodeType} - {def.Title}");
            
            if (!string.IsNullOrEmpty(def.Content))
            {
                string content = def.Content.Length > 50 
                    ? def.Content.Substring(0, 50) + "..." 
                    : def.Content;
                Console.WriteLine($"{indent}    內容: {content}");
            }

            // 顯示子定義
            if (def.DefinitionList != null && def.DefinitionList.Any())
            {
                foreach (var child in def.DefinitionList)
                {
                    DisplayDefinition(child, level + 1);
                }
            }
        }
    }
}
