using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Entities.Report
{
    public class ReportDefinition : StatDefinition
    {
        public void AddSubDefinition(int Seq, string Content)
        {
            _DefinitionList.Add(new ReportDefinition() { Seq = Seq, _EntityID = this.EntityID, NodeType = "Sub", Content = Content });
        }
    }
}