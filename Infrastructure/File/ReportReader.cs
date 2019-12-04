using Infrastructure.File.Interface;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Infrastructure.FileReader
{
    public class ReportReader : IReportReader
    {
        /// <summary>
        /// 讀檔欄位總計
        /// </summary>
        /// <param name="selectHeader">選擇計算表頭</param>
        /// <param name="sourceFilePath">檔案路徑</param>
        /// <returns>回傳該欄總計</returns>
        public List<ColumnList> GetColumnSum(string[] selectHeader, string sourceFilePath)
        {
            List<ColumnList> columnlist = new List<ColumnList>();
           
            string[] sourceHeader = System.IO.File.ReadAllLines(sourceFilePath).First().Split(',');
            var data = System.IO.File.ReadAllLines(sourceFilePath).Skip(1)
                .Select(row => Regex.Split(row, ",(?=(?:[^\"]*\"[^\"]*\")*[^\"]*$)"));
           
            foreach (var header in selectHeader)
            {
                var headerArrayNumber = Array.IndexOf(sourceHeader, header);
                var sumColumn = 0;
                if (headerArrayNumber != -1)
                {
                     sumColumn = data.Select(x => Convert.ToInt32(x[headerArrayNumber])).Aggregate((current, next) => current + next);
                    //foreach (var item in data)
                    //    sumColumn += Convert.ToInt32(item[headerArrayNumber]);
                }
                columnlist.Add(new ColumnList() { ColumnName = header, ColumnCount = sumColumn });
                // Console.WriteLine(string.Format("{0}(sum)：{1}", selectColumn, sumColumn));
            }
            

            return columnlist;

        }

    }
}

