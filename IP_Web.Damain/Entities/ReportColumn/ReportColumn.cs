using Infrastructure.Entity;
using IP_Web.Domain.Entities.ReportColumn.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Entities.Report
{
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
        public string ColumnId { get; private set; }
        public string ColumnName { get; private set; }

        public ColumnNodeType NodeType { get; private set; }

        public ColumnGategory Gategory { get; private set; }

        public ColumnItem(string id,string name, ColumnNodeType nodeType, ColumnGategory category)
        {
            ColumnId = id;
            ColumnName = name;
            NodeType = nodeType;
            Gategory = category;
        }
    }

    public class ReportColumn : BaseEntity
    {
        public string Version { get; set; }
        public List<IColumnItem> ColumnList { get; set; }

        public ReportColumn()
        {
            ColumnList = new List<IColumnItem>();
        }

        public void AddColumn(IColumnItem colItem)
        {
            ColumnList.Add(colItem);
        }

        public void GetAll(string version)
        {

        }
    }
}