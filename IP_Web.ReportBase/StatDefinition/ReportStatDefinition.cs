using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.ReportBase.StatDefinition
{
    public class ReportStatDefinition : StatDefinition
    {
        public void AddSubDefinition(int Seq, string Content)
        {
            _DefinitionList.Add(new ReportStatDefinition() { Seq = Seq, _EntityID = this.EntityID, NodeType = "Sub", Content = Content });
        }
    }
}