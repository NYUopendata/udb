using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Entities.Report
{
    public class OpenDataDefinition : StatDefinition
    {
        public void AddSubDefinition(int seq, DefinitionNodeType nodetype, string content)
        {
            _DefinitionList.Add(new OpenDataDefinition() { Seq = seq, _EntityID = EntityID, NodeType = nodetype, Content = content });
        }

        public void AddSubDefinition(int seq, DefinitionNodeType nodetype, string content, string attachedLink)
        {
            _DefinitionList.Add(new OpenDataDefinition() { Seq = seq, _EntityID = EntityID, NodeType = nodetype, Content =  content, AttachedLink = attachedLink });
        }
    }
}