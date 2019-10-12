using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Entities.ReportDefinition.Interface
{
    public interface IReportDefinitionCollection
    {
        IDefinitionCollection DefinitionCollection { get; }
    }
}