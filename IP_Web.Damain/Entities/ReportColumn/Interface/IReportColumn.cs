using IP_Web.Domain.Entities.Report;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Entities.ReportColumn.Interface
{
    public interface IColumnItem
    {
        string ColumnId { get;  }
        string ColumnName { get;  }
        ColumnNodeType NodeType { get;  }

        ColumnGategory Gategory { get; }
    }
}