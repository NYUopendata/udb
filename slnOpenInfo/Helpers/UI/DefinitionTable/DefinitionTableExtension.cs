using IP_Web.Domain.Entities.Report;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace OpenData.Helpers.UI.DefinitionTable
{
    public static class DefinitionTableExtension
    {
        public static MvcDefinitionTable DefinitionTable(this HtmlHelper helper)
        {
            return new MvcDefinitionTable(helper);
        }

        public  class MvcDefinitionTable
        {
            private readonly HtmlHelper Helper;
            private string Id { get; set; }
            private string Css { get; set; }
            private List<IStatDefinition> definitionList;

            public MvcDefinitionTable(HtmlHelper helper)
            {
                Helper = helper;
                definitionList = new List<IStatDefinition>();
            }

            public MvcDefinitionTable ClientId(string clientId)
            {
                Id = clientId;
                return this;
            }

            public MvcDefinitionTable CssClass(string clientCss)
            {
                Css = clientCss;
                return this;
            }

            public MvcDefinitionTable AddRange(IEnumerable<IStatDefinition> items)
            {
                if (items != null && items.Count() > 0)
                    definitionList.AddRange(items);
                return this;
            }

            public string Render()
            {
                // 檢查 definitionList 是否為空
                if (definitionList == null || !definitionList.Any())
                {
                    return "<h2>統計說明</h2><p>無統計說明資料</p>";
                }

                TagBuilder hr2 = new TagBuilder("h2");
                var firstDefinition = definitionList.Skip(0).Take(1).SingleOrDefault();
                hr2.InnerHtml = firstDefinition?.Title ?? "統計說明";
                var tableTag = new TagBuilder("table");
                tableTag.MergeAttribute("id", Id ?? string.Empty);
                tableTag.MergeAttribute("class", Css ?? string.Empty);

                var theadTag = new TagBuilder("thead");
                var trTag = new TagBuilder("tr");
                var thTag = new TagBuilder("th");
                trTag.InnerHtml += thTag.ToString();
                trTag.InnerHtml += thTag.ToString();
                theadTag.InnerHtml += trTag;
                var tbodyTag = new TagBuilder("tbody");
                foreach (var item in definitionList.Skip(1))
                {
                    // 加入 null 檢查
                    if (item == null) continue;

                    var contentRow = new TagBuilder("tr");
                    var ColumnTitle = new TagBuilder("td");
                    var ColumnContent = new TagBuilder("td");

                    if (item.DefinitionList?.Count() == 0 || item.DefinitionList == null)
                    {
                        ColumnTitle.InnerHtml = TitleWordBreak(item.Title);
                        var content = string.IsNullOrEmpty(item.AttachedLink)?
                            (item.Content ?? string.Empty):
                            (item.Content?.Replace("/link/",AttachedLink(item.AttachedName, item.AttachedLink)) ?? string.Empty);
                         ColumnContent.InnerHtml =$"<p>{content}</p>";
                        contentRow.InnerHtml += ColumnTitle.ToString();
                        contentRow.InnerHtml += ColumnContent.ToString();
                    }
                    else
                    {
                        var SubColumnTitle = new TagBuilder("td");
                        var SubColumnContent = new TagBuilder("td");
                        SubColumnTitle.InnerHtml = TitleWordBreak(item.Title);
                        SubColumnContent.InnerHtml += WirteSubDefinition(item.DefinitionList);
                        contentRow.InnerHtml += SubColumnTitle.ToString();
                        contentRow.InnerHtml += SubColumnContent.ToString();
                    }
                    tbodyTag.InnerHtml += contentRow.ToString();
                }
                tableTag.InnerHtml += theadTag.ToString();
                tableTag.InnerHtml += tbodyTag.ToString();
                return hr2.ToString() + tableTag.ToString();
            }

            private string TitleWordBreak(string title)
            {
                // 加入 null 和空字串檢查
                if (string.IsNullOrEmpty(title))
                    return "<p></p>";

                string breakContent = string.Empty;
                if (title.Contains("&"))
                {
                    string[] breakTitles = title.Split('&');
                    foreach (string breaktitle in breakTitles)
                    {
                        breakContent += $"<p>{breaktitle.Replace("：", "")}</p>";
                    }
                }
                else
                    breakContent = $"<p>{title.Replace("：", "")}</p>";
                return breakContent;
            }

            private string AttachedLink(string inner, string link) => AttachedLink("", "", inner, link);

            private string AttachedLink(string css, string title, string inner, string link)
            {
                if (string.IsNullOrEmpty(link))
                    return string.Empty;
                var attachedLink = new TagBuilder("a");
                attachedLink.AddCssClass(css);
                attachedLink.MergeAttribute("title", title ?? string.Empty);
                attachedLink.MergeAttribute("href", link ?? string.Empty);
                attachedLink.InnerHtml = inner;
                return attachedLink.ToString();
            }

            private string WirteSubDefinition(List<IStatDefinition> subItems)
            {
                // 加入 null 檢查
                if (subItems == null || !subItems.Any())
                    return string.Empty;

                string ColumnContent = string.Empty;
                foreach (var item in subItems)
                {
                    var pTag = new TagBuilder("p");

                    // 新增這裡的判斷邏輯，與上層一致
                    var content = string.IsNullOrEmpty(item?.AttachedLink)
                        ? (item?.Content ?? string.Empty)
                        : (item?.Content?.Replace("/link/", AttachedLink(item.AttachedName, item.AttachedLink)) ?? string.Empty);

                    pTag.InnerHtml = content;
                    ColumnContent += pTag.ToString();

                    // 若有更深層的子項目，遞迴處理
                    if (item?.DefinitionList?.Count > 0)
                        ColumnContent += WirteSubDefinition(item.DefinitionList);
                }
                return ColumnContent;
            }

        }
    }
}