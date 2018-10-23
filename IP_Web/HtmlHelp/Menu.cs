using System;
using System.Collections.Generic;
using System.Web.Mvc;
using System.Web.Mvc.Ajax;
using System.Web.Routing;

namespace IP_Web.HtmlHelp
{
    public class MvcMenuItem
    {
        public string Text { get; set; }
        public string ActionName { get; set; }
        public string ControllerName { get; set; }
        public string ClientCallbackMethod { get; set; }
        public string Role { get; set; }
        public List<MvcMenuItem> ChildList { get; set; }

        public MvcMenuItem(string text, string actionName, string controllerName, string clientCallbackMethod, string role, MvcMenuItem menuitem)
            : this()
        {
            Text = text;
            ActionName = actionName;
            ControllerName = controllerName;
            ClientCallbackMethod = clientCallbackMethod;
            Role = role;
            ChildList.Add(menuitem);
        }

        public MvcMenuItem(string text, string actionName, string controllerName, string clientCallbackMethod, string role)
            : this()
        {
            Text = text;
            ActionName = actionName;
            ControllerName = controllerName;
            ClientCallbackMethod = clientCallbackMethod;
            Role = role;
        }

        public MvcMenuItem(string text, string actionName, string controllerName, string clientCallbackMethod)
            : this()
        {
            Text = text;
            ActionName = actionName;
            ControllerName = controllerName;
            ClientCallbackMethod = clientCallbackMethod;
        }

        public MvcMenuItem(string text, string actionName, string controllerName)
            : this()
        {
            Text = text;
            ActionName = actionName;
            ControllerName = controllerName;
        }

        public MvcMenuItem(string text, string clientCallbackMethod)
            : this()
        {
            Text = text;
            ClientCallbackMethod = clientCallbackMethod;
        }

        public MvcMenuItem(string text)
            : this()
        {
            Text = text;
        }

        public MvcMenuItem()
        {
            Text = string.Empty;
            ActionName = string.Empty;
            ControllerName = string.Empty;
            ClientCallbackMethod = string.Empty;
            Role = string.Empty;
            ChildList = new List<MvcMenuItem>();
        }
    }

    public class MenuList
    {
        public MvcMenuItem MenuItem;
        public List<MvcMenuItem> ChildList { get; set; }

        public MenuList(string text, string actionName, string controllerName, string clientCallbackMethod, List<MvcMenuItem> Child)
            : this()
        {
            MenuItem.Text = text;
            MenuItem.ActionName = actionName;
            MenuItem.ControllerName = controllerName;
            MenuItem.ClientCallbackMethod = clientCallbackMethod;
            ChildList = Child;
        }

        public MenuList()
        {
            MenuItem = new MvcMenuItem();
            ChildList = new List<MvcMenuItem>();
            MenuItem.Text = string.Empty;
            MenuItem.ActionName = string.Empty;
            MenuItem.ControllerName = string.Empty;
            MenuItem.ClientCallbackMethod = string.Empty;
        }
    }

    public static class MvcMenuExtensions
    {
        public static MvcMenu Menu(this HtmlHelper helper)
        {
            return new MvcMenu(helper);
        }

        public sealed class MvcMenu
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

            //public MvcMenu Add(string text, string actionName, string controllerName)
            //{
            //    return Add(text, actionName, controllerName, string.Empty);
            //}

            //public MvcMenu Add(string text, string clientCallbackMethod)
            //{
            //    return Add(text, string.Empty, string.Empty, string.Empty);
            //}

            //public MvcMenu Add(string text)
            //{
            //    return Add(text, string.Empty, string.Empty, string.Empty);
            //}

            public MvcMenu AddRange(List<MenuList> items)
            {
                if (items != null && items.Count > 0)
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
                ulTag.MergeAttributes(HtmlProperties);

                foreach (var item in Items)
                {
                    var liTag = new TagBuilder("li");
                    if (item.ChildList.Count > 0)
                    {
                        if (!string.IsNullOrEmpty(item.MenuItem.ClientCallbackMethod))
                            liTag.InnerHtml = string.Format("<a href=\"javascript:;\" onclick=\"{1}\">{0}</a>", item.MenuItem.Text, item.MenuItem.ClientCallbackMethod);
                        else
                        {
                            liTag.InnerHtml = Helper.Encode(System.Web.Mvc.Html.LinkExtensions.ActionLink(Helper, item.MenuItem.Text, item.MenuItem.ActionName, item.MenuItem.ControllerName ?? string.Empty));
                        }

                        liTag.InnerHtml += WirteHtmlString(item.ChildList);
                        ulTag.InnerHtml += liTag.ToString();
                    }
                    else
                    {
                        if (!string.IsNullOrEmpty(item.MenuItem.ClientCallbackMethod))
                            liTag.InnerHtml = string.Format("<a href=\"javascript:;\" onclick=\"{1}\">{0}</a>", item.MenuItem.Text, item.MenuItem.ClientCallbackMethod);
                        else
                            liTag.InnerHtml = Helper.Encode(System.Web.Mvc.Html.LinkExtensions.ActionLink(Helper, item.MenuItem.Text, item.MenuItem.ActionName, item.MenuItem.ControllerName ?? string.Empty));
                        ulTag.InnerHtml += liTag.ToString();
                    }
                }

                return ulTag.ToString();
            }

            public string WirteHtmlString(List<MvcMenuItem> MenuList)
            {
                var ulTag = new TagBuilder("ul");
                ulTag.MergeAttributes(HtmlProperties);
                foreach (var item in MenuList)
                {
                    //if (item.ChildList.Count > 0)
                    //{
                    //    ulTag.InnerHtml += WirteHtmlString(item.ChildList);
                    //}
                    //else
                    //{
                    var liTag = new TagBuilder("li");
                    if (!string.IsNullOrEmpty(item.ClientCallbackMethod))
                    {
                        liTag.InnerHtml = string.Format("<a href=\"javascript:;\" onclick=\"{1}\">{0}</a>", item.Text, item.ClientCallbackMethod);
                    }
                    else
                    {
                        liTag.InnerHtml = Helper.Encode(System.Web.Mvc.Html.LinkExtensions.ActionLink(Helper, item.Text, item.ActionName, item.ControllerName ?? string.Empty));
                        if (item.ChildList.Count > 0)
                            liTag.InnerHtml += WirteHtmlString(item.ChildList);
                    }
                    ulTag.InnerHtml += liTag.ToString();
                    //}
                }
                return ulTag.ToString();
            }

            #endregion Methods
        }
    }

    public static class ImageActionLinkHelper
    {
        public static string ImageActionLink(this AjaxHelper helper, string imageUrl, string altText, string actionName, object routeValues, AjaxOptions ajaxOptions)
        {
            var builder = new TagBuilder("img");
            builder.MergeAttribute("src", imageUrl);
            builder.MergeAttribute("alt", altText);
            var link = helper.ActionLink(string.Format("[replaceme]", builder.ToString(TagRenderMode.SelfClosing)), actionName, routeValues, ajaxOptions);
            return link.ToString();
        }

        //public static string ImageActionLink(this HtmlHelper Helper, string imageUrl, string altText, string actionName, object routeValues,object htmlattValues)
        //{
        //    var imgTag = new TagBuilder("img");
        //    imgTag.MergeAttribute("src", imageUrl);
        //    imgTag.MergeAttribute("alt", altText);
        //    imgTag.MergeAttribute("class", "Edit");
        //    imgTag.MergeAttribute("id", "Edit");
        //    imgTag.MergeAttribute("onlick", actionName);
        //    var aTag = new TagBuilder("a");
        //    aTag.InnerHtml = Helper.Encode(System.Web.Mvc.Html.LinkExtensions.ActionLink(Helper, "[replaceme]", actionName, routeValues, htmlattValues));
        //    //return aTag.InnerHtml.ToString();
        //    return aTag.InnerHtml.ToString().Replace("[replaceme]", imgTag.ToString(TagRenderMode.SelfClosing));
        //}

        public static MvcHtmlString ActionImageLink(this HtmlHelper Helper, string imageUrl, string altText, string actionName, string controller, object routeValues, object htmlattValues)
        {
            var builder = new TagBuilder("img");
            builder.MergeAttribute("src", imageUrl);
            builder.MergeAttribute("alt", altText);
            var link = Helper.Encode(System.Web.Mvc.Html.LinkExtensions.ActionLink(Helper, "[replaceme]", actionName, routeValues, htmlattValues));
            return new MvcHtmlString(link.ToString().Replace("[replaceme]", builder.ToString(TagRenderMode.SelfClosing)));
        }
    }
}