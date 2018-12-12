using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.ReportBase.StatDefinition
{
    public interface IStatDefinition
    {
        int Seq { get; set; }

        string EntityID { get; }

        string NodeType { get; set; }

        string FaterNode { get; set; }

        string Title { get; set; }

        string Content { get; set; }

        List<IStatDefinition> DefinitionList { get; }
    }
}