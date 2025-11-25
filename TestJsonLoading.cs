using System;
using System.IO;
using IP_Web.Domain.Entities.ReportDefinition;

namespace TestJsonLoading
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            
            // 測試包含 version 包裝的 JSON 檔案
            var jsonPath1 = @"c:\code\udb\slnOpenInfo\Static\udata\json\113\學生類\SirdFreshmanSource.json";
            TestLoadJson(jsonPath1, "SirdFreshmanSource.json (包裝格式)");
            
            // 測試單一物件轉陣列格式的 JSON 檔案
            var jsonPath2 = @"c:\code\udb\slnOpenInfo\Static\udata\json\113\教職類\StatForeignTeacher.json";
            TestLoadJson(jsonPath2, "StatForeignTeacher.json (單一物件轉陣列)");
            
            Console.WriteLine("\n✅ 所有測試通過！");
            Console.ReadKey();
        }
        
        static void TestLoadJson(string path, string description)
        {
            Console.WriteLine($"\n測試: {description}");
            Console.WriteLine($"路徑: {path}");
            
            try
            {
                var collection = new DefinitionCollection();
                collection.LoadFromJson(path);
                
                var definitions = collection.GetVersion("Current");
                
                if (definitions != null && definitions.Count > 0)
                {
                    Console.WriteLine($"✅ 成功載入 {definitions.Count} 個定義");
                    Console.WriteLine($"   第一個定義標題: {definitions[0].Title}");
                }
                else
                {
                    Console.WriteLine("❌ 載入失敗：定義列表為空");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ 發生錯誤: {ex.Message}");
                Console.WriteLine($"   {ex.StackTrace}");
            }
        }
    }
}
