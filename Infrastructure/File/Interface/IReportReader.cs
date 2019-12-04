using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.File.Interface
{
    public interface IReportReader
    {
        List<ColumnList> GetColumnSum(string[] selectHeader, string sourceFilePath);
    }

    public class ColumnList
    {
        public string ColumnName { get; set; }
        public int ColumnCount { get; set; }
    }
}

