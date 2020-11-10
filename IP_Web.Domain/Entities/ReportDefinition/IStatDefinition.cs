using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Entities.Report
{
    public interface IStatDefinition
    {
        int Seq { get; set; }

        string EntityID { get; set; }

        DefinitionNodeType NodeType { get; set; }

        string FaterNode { get; set; }

        string Title { get; set; }

        string Content { get; set; }

        string AttachedLink { get; set; }

        string AttachedName { get; set; }

        List<IStatDefinition> DefinitionList { get; }
    }

    public interface IAttachedInfo
    {
        string AttachedLink { get; set; }

        string AttachedName { get; set; }
    }
}