using IP_Web.Domain.Entities.Report;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Entities.ReportDefinition
{
    public static class DefinitionExtensions
    {
        public static IStatDefinition BuildRootNode(this IStatDefinition rootNode, IStatDefinition subItem) => new OpenDataDefinition
        {
            Seq = subItem.Seq,
            NodeType = subItem.NodeType,
            Title = subItem.Title,
            EntityID = subItem.EntityID ?? subItem.Title,
            Content = subItem.Content,
            AttachedName = subItem.AttachedName,
            AttachedLink = subItem.AttachedLink,
        };

        public static IStatDefinition BuildRootNode(this IStatDefinition rootNode,
                                                    int seq,
                                                    DefinitionNodeType nodetype,
                                                    string title,
                                                    string content) => new OpenDataDefinition
                                                    {
                                                        Seq = seq,
                                                        NodeType = nodetype,
                                                        Title = title,
                                                        EntityID = title,
                                                        Content = content
                                                    };

        public static IStatDefinition AddSubDefinition(this IStatDefinition rootNode, IStatDefinition subitem)
        {
            rootNode.DefinitionList.Add(subitem);
            return rootNode;
        }

        public static IStatDefinition AddSubDefinition(this IStatDefinition rootNode, int seq, DefinitionNodeType nodetype, string content)
        {
            rootNode.DefinitionList.Add(new OpenDataDefinition() { Seq = seq, EntityID = $"{rootNode.EntityID}-{seq}", FaterNode = rootNode.EntityID, NodeType = nodetype, Content = content });
            return rootNode;
        }

        public static IStatDefinition AddSelectedSubDefinition(this IStatDefinition rootNode, IStatDefinition subitem)
        {
            if (rootNode.DefinitionList != null)
            {
                foreach (var item in rootNode.DefinitionList)
                {
                    if (item.EntityID.Equals(subitem.EntityID))
                        item.DefinitionList.Add(subitem);
                    else
                        AddSelectedSubDefinition(item, subitem);
                }
            }
            return rootNode;
        }

        public static IStatDefinition AddSelectedSubDefinition(this IStatDefinition rootNode, string entity, int seq, DefinitionNodeType nodetype, string content)
        {
            if (rootNode.DefinitionList != null)
            {
                foreach (var subitem in rootNode.DefinitionList)
                {
                    if (subitem.EntityID.Equals(entity))
                        subitem.DefinitionList.Add(new OpenDataDefinition() { Seq = seq, EntityID = $"{entity}-{seq}", FaterNode = entity, NodeType = nodetype, Content = content });
                    else
                        AddSelectedSubDefinition(subitem, entity, seq, nodetype, content);
                }
            }
            return rootNode;
        }
    }
}