using IP_Web.Domain.Entities.ReportColumn.Interface;
using IP_Web.Validation.Interface;
using IP_Web.Validation.Validation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Entities.Report
{
    //public class ReportColumn : ISelfValidation
    //{
    //    public string ReportID { get; set; }
    //    public string ColumnID { get; set; }
    //    public string ColumnName { get; set; }
    //    public string ColumnType { get; set; }
    //    public int ColumnSeq { get; set; }

    //    private List<OpenDataDefinition> efinitions = new List<OpenDataDefinition>();

    //    public ValidationResult ValidationResult => throw new NotImplementedException();

    //    public bool IsValid => throw new NotImplementedException();
    //}
    public enum ColumnNodeType
    {
        Root, Sub
    }

    public class ReportColumn : IReportColumn
    {
        public string ColumnId { get; set; }
        public string ColumnName { get; set; }
        public bool IsDisplay { get; set; }
        public bool IsExport { get; set; }
        public ColumnNodeType NodeType { get; set; }
    }
}