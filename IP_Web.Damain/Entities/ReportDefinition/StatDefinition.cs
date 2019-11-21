using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Entities.Report
{
    public enum DefinitionNodeType
    {
        Root, Sub
    }

    public abstract class StatDefinition : IStatDefinition
    {
        public int Seq { get; set; }

        public DefinitionNodeType NodeType { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public string FaterNode { get; set; }
        public string AttachedLink { get; set; }

        public string AttachedName { get; set; }
        public string EntityID { get; set; }

        protected List<IStatDefinition> _DefinitionList { get; set; }

        public List<IStatDefinition> DefinitionList
        {
            get { return _DefinitionList; }
            set { _DefinitionList = value; }
        }

        public StatDefinition(int seq, DefinitionNodeType nodeType,string title,string content)
        {
            if (string.IsNullOrEmpty(title))
                throw new ArgumentException(nameof(title), string.Format("title value:{0}", title));
            //if (string.IsNullOrEmpty(content))
            //    throw new ArgumentException(nameof(content), string.Format("Content value:{0}", content));
            this.Seq = seq;
            this.NodeType = nodeType;
            this.Title = title;
            this.EntityID = title;
            this.Content = content;
            Initial();
        }

        public StatDefinition()
        {
            Initial();
        }

        public void Initial()
        {
            _DefinitionList = new List<IStatDefinition>();
        }

        public void AddSubDefinition(IStatDefinition subItem)
        {
            _DefinitionList.Add(subItem);
        }
    }
}