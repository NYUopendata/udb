using System;
using System.IO;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            IWorkbook workbook = null;
            string[] filePath = new string[]
            {
                @"C:\Users\User\source\repos\ConsoleApp1\檢核清單-提供技專.xls"
                , @"C:\Users\User\source\repos\ConsoleApp1\109表13.xlsx"
                , @"C:\Users\User\source\repos\ConsoleApp1\109.11.02_109學年度大專校院一覽表.xls"
                , @"C:\Users\User\source\repos\ConsoleApp1\4.學生類.xlsx"
                , @"C:\Users\User\source\repos\ConsoleApp1\107.xlsx"
                , @"C:\Users\User\source\repos\ConsoleApp1\學2-3. 畢業授予學位之中英文名稱及人數表-以「系(所)」統計問題.xlsx"
                , @"C:\Users\User\source\repos\ConsoleApp1\技專校院-學2-3. 畢業授予學位之中英文名稱及人數表-以「系(所)」統計問題.xlsx"
            };
            int[] sheetAt = new int[]
            {
                10, 0, 15, 1, 0, 0, 0
            };
            int[] cellAt = new int[]
            {
                4, 7, 7, 8, 2, 10, 10
            };
            int targetIndex = 6;
            FileStream fileStream = new FileStream(filePath[targetIndex], FileMode.Open, FileAccess.Read);
            
            if (fileStream.Name.Contains(".xlsx"))
            {
                workbook = new XSSFWorkbook(fileStream);
            }
            else
            {
                workbook = new HSSFWorkbook(fileStream);
            }
            ISheet sheet = workbook.GetSheetAt(sheetAt[targetIndex]);
            IRow row;
            for(int i = 0; i < sheet.LastRowNum; i++)
            {
                row = sheet.GetRow(i);
                string cellValue = row.GetCell(cellAt[targetIndex]).ToString();

                /*if (Tool.ValidateName(cellValue) == false){
                    Console.WriteLine(cellValue);
                }*/

                if (Tool.ValidateDegreeChinese(cellValue) == false){
                    Console.WriteLine(cellValue);
                }

                cellValue = row.GetCell(cellAt[targetIndex]+1).ToString();
                if (Tool.ValidateDegreeEnglish(cellValue) == false){
                    Console.WriteLine(cellValue);
                }

                cellValue = row.GetCell(cellAt[targetIndex]+2).ToString();
                if (Tool.ValidateDegreeEnglish(cellValue) == false){
                    Console.WriteLine(cellValue);
                }
            }

            Console.WriteLine("END");
        }
    }
}
