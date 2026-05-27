using Infrastructure.UI.MenuList;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Mvc.Html;
using System.Web.Routing;

namespace OpenData.Helpers.UI.Menu
{
    public static class MvcMenuExtensions
    {
        public static MvcMenu Menu(this HtmlHelper helper)
        {
            return new MvcMenu(helper);
        }

        public  class MvcMenu
        {
            #region Properties

            private HtmlHelper Helper { get; set; }
            private string Id { get; set; }
            private string Css { get; set; }
            private List<MenuList> Items { get; set; }
            private RouteValueDictionary HtmlProperties { get; set; }

            #endregion Properties

            #region Constructors

            public MvcMenu(HtmlHelper helper)
            {
                Helper = helper;
                Items = new List<MenuList>();
            }

            #endregion Constructors

            #region Methods

            public MvcMenu ClientId(string clientId)
            {
                Id = clientId;
                return this;
            }

            public MvcMenu CssClass(string clientCss)
            {
                Css = clientCss;
                return this;
            }

            public MvcMenu Add(MenuList item)
            {
                Items.Add(item);
                return this;
            }

            public MvcMenu Add(string text, string actionName, string controllerName, string clientCallbackMethod, List<MvcMenuItem> ChildList)
            {
                var item = new MenuList(text, actionName, controllerName, clientCallbackMethod, ChildList);
                Items.Add(item);
                return this;
            }

            public MvcMenu AddRange(IEnumerable<MenuList> items)
            {
                if (items != null && items.Count() > 0)
                    Items.AddRange(items);
                return this;
            }

            public MvcMenu Remove()
            {
                throw new NotSupportedException("Very unlikely that this method would be required.");
            }

            public MvcMenu HtmlAttributes(object dictionary)
            {
                HtmlProperties = new RouteValueDictionary(dictionary);
                return this;
            }

            public string Render()
            {
                var ulTag = new TagBuilder("ul");
                ulTag.MergeAttribute("id", Id ?? string.Empty);
                ulTag.MergeAttribute("class", Css ?? string.Empty);
                ulTag.Attributes.Add("data-widget", "tree");
                ulTag.MergeAttributes(HtmlProperties);
                //ulTag.InnerHtml += "<li class=\"header\">主要功能列</li>";
                foreach (var item in Items)
                {
                    string RootCss = string.Empty;
                    switch (item.MenuItem.Text)
                    {
                        case "使用者個人資料":
                            RootCss = "fa-solid fa-user";
                            break;

                        case "管理者功能":
                            RootCss = "fa-solid fa-pen-to-square";
                            break;

                        case "圖表分析":
                            RootCss = "fa-solid fa-chart-column";
                            break;

                        case "資訊公開資料匯入":
                            RootCss = "fa-solid  fa-download";
                            break;

                        case "整合平台檢核功能":
                            RootCss = "fa-solid fa-floppy-saved";
                            break;

                        case "一覽表檢核功能":
                            RootCss = "fa-solid fa-list";
                            break;

                        case "資訊公開表冊核章":
                            RootCss = "fa-solid fa-eye";
                            break;

                        case "校務統計表冊":
                            RootCss = "fa-solid fa-duplicate";
                            break;

                        case "一覽表查詢":
                            RootCss = "fa-solid fa-duplicate";
                            break;

                        case "整合平台檔案下載":
                            RootCss = "fa-solid fa-book";
                            break;

                        case "一覽表檔案下載":
                            RootCss = "fa-solid fa-book";
                            break;

                        case "相關連結":
                            RootCss = "fa-solid fa-link";
                            break;
                    }
                    var liTag = new TagBuilder("li");
                    liTag.AddCssClass("treeview");
                    if (item.MenuItem.ChildList.Count > 0)
                    {
                        if (!string.IsNullOrEmpty(item.MenuItem.ClientCallbackMethod))
                        {
                            liTag.InnerHtml = string.Format("<a href=\"javascript:;\" onclick=\"{1}\">{0}</a>", item.MenuItem.Text, item.MenuItem.ClientCallbackMethod);
                        }
                        else
                        {
                            if (item.MenuItem.ControllerName.Equals("N"))
                            {
                                var aTag = new TagBuilder("a");
                                aTag.Attributes.Add("href", "#");

                                aTag.InnerHtml = string.Format("<i class=\"{0}\"></i><span>{1}</span><span class=\"pull-right-container\"><i class=\"fa-solid fa-menu-left pull-right\"></i></span>", RootCss, item.MenuItem.Text);
                                liTag.InnerHtml += aTag.ToString();
                            }
                            else
                            {
                                liTag.InnerHtml = Helper.Encode(LinkExtensions.ActionLink(Helper, item.MenuItem.Text, item.MenuItem.ActionName, item.MenuItem.ControllerName ?? string.Empty, null, new { @class = " fa-solid fa-link" }));
                            }
                        }

                        liTag.InnerHtml += WirteHtmlString(item.MenuItem.ChildList);
                        ulTag.InnerHtml += liTag.ToString();
                    }
                    else
                    {
                        if (!string.IsNullOrEmpty(item.MenuItem.ClientCallbackMethod))
                        {
                            liTag.InnerHtml = string.Format("<a href=\"javascript:;\"onclick=\"{1}\">{0}</a>", item.MenuItem.Text, item.MenuItem.ClientCallbackMethod);
                        }
                        else
                        {
                            var aTag = new TagBuilder("a");
                            aTag.Attributes.Add("href", "#");
                            aTag.InnerHtml = string.Format("<i class=\"{0}\"></i><span>{1}</span><span class=\"pull-right-container\"><i class=\"fa-solid fa-menu-left pull-right\"></i></span>", RootCss, item.MenuItem.Text);
                            liTag.InnerHtml = aTag.ToString();
                            //liTag.InnerHtml = Helper.Encode(System.Web.Mvc.Html.LinkExtensions.ActionLink(Helper, item.MenuItem.Text, item.MenuItem.ActionName, item.MenuItem.ControllerName ?? string.Empty));
                        }

                        ulTag.InnerHtml += liTag.ToString();
                    }
                }

                return ulTag.ToString();
            }

            public string WirteHtmlString(List<MvcMenuItem> MenuList)
            {
                var ulTag = new TagBuilder("ul");
                ulTag.AddCssClass("treeview-menu");
                ulTag.MergeAttributes(HtmlProperties);
                foreach (var item in MenuList)
                {
                    var liTag = new TagBuilder("li");
                    if (item.ChildList.Count > 0)
                    {
                        liTag.AddCssClass("treeview");
                        var aTag = new TagBuilder("a");
                        aTag.Attributes.Add("href", "#");
                        aTag.InnerHtml = string.Format("<i class=\"fa-solid fa-plus\"></i>{0}<span class=\"pull-right-container\"><i class=\"fa-solid fa-menu-left pull-right\"></i></span>", item.Text);
                        liTag.InnerHtml += aTag.ToString();
                        liTag.InnerHtml += WirteHtmlString(item.ChildList);
                    }
                    else
                    {
                        liTag.InnerHtml = Helper.Encode(LinkExtensions.ActionLink(Helper, item.Text, item.ActionName, item.ControllerName ?? string.Empty, null, new { @class = " fa-solid fa-link" }));
                    }
                    if (!string.IsNullOrEmpty(item.ClientCallbackMethod))
                        liTag.InnerHtml = string.Format("<a href=\"javascript:;\" onclick=\"{1}\">{0}</a>", item.Text, item.ClientCallbackMethod);
                    ulTag.InnerHtml += liTag.ToString();
                }
                return ulTag.ToString();
            }

            #endregion Methods
        }
    }
}