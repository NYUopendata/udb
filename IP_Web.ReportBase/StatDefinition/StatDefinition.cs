using IP_Web.Damain.Helper.Extension;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.ReportBase.StatDefinition
{
    public abstract class StatDefinition : IStatDefinition
    {
        public int Seq { get; set; }

        public string NodeType { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public string FaterNode { get; set; }
        protected string _EntityID { get; set; }
        public string EntityID { get; }

        protected List<IStatDefinition> _DefinitionList { get; set; }
        public List<IStatDefinition> DefinitionList => _DefinitionList;

        public StatDefinition()
        {
            EntityID = Guid.NewGuid().ToString();
            _DefinitionList = new List<IStatDefinition>();
        }
    }
}