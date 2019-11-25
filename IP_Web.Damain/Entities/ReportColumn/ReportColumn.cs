using Infrastructure.Entity;
using IP_Web.Domain.Entities.ReportColumn.Interface;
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

    public enum ColumnGategory
    {
        Display, Import, Export
    }

    public class ColumnItem : IColumnItem
    {
        public string ColumnId { get; set; }
        public string ColumnName { get; set; }

        public ColumnNodeType NodeType { get; set; }

        public ColumnGategory Gategory { get; set; }
    }

    public class ReportColumn : BaseEntity
    {
        public string Version { get; set; }
        public List<ColumnItem> ColumnList { get; set; }
    }
}