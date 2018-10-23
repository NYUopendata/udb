using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Web;
using System.Web.Mvc;
using System.Web.Mvc.Html;
using System.Web.Routing;

namespace IP_Web.HtmlHelp
{
    public class MenuTab
    {
        private MenuTab(string text, string action, string controller)
        {
            Text = text;
            Action = action;
            Controller = controller;
        }

        public static MenuTab Create(string text, string action, string controller)
        {
            return new MenuTab(text, action, controller);
        }

        public string Text { get; private set; }
        public string Action { get; private set; }
        public string Controller { get; private set; }
    }

    public static class MyHtmlHelper
    {
        public static string TabbedMenu(this HtmlHelper helper, IEnumerable<MenuTab> tabs)
        {
            var route = helper.ViewContext.RequestContext.RouteData;
            var controller = route.GetRequiredString("controller");
            var action = route.GetRequiredString("action");
            var menu = "\n\n<ul id=\"menu\">";
            foreach (var tab in tabs)
            {
                if (controller == tab.Controller && action == tab.Action)
                    menu += "\n\t" + helper.ActionLink(tab.Text, tab.Action,
                        tab.Controller, null, new { @class = "selected" }) + "";
                else
                    menu += "\n\t" + helper.ActionLink(tab.Text,
                        tab.Action, tab.Controller) + "";
            }
            menu += "\n</ul>\n\n";
            return menu;
        }
    }

    public class IPPager
    {
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public int ItemTotalCount { get; set; }
        public int PageCount { get { return (int)Math.Ceiling((double)ItemTotalCount / PageSize); } }
    }

    public static class PagerExtension
    {
        public static MvcHtmlString PagerHelper(this HtmlHelper helper, IPPager pager, string action, RouteValueDictionary routeValues)
        {
            if (routeValues == null)
                routeValues = new RouteValueDictionary();

            if (!string.IsNullOrEmpty(action))
                if (!routeValues.ContainsKey("action"))
                    routeValues.Add("action", action);

            StringBuilder sb = new StringBuilder();

            sb.Append("<div class=\"Pager\">");
            //sb.Append(string.Format("<p>共有{0}項結果</p>", pager.ItemTotalCount));
            sb.Append(GeneratePageLink(string.Format("共有{0}項結果", pager.ItemTotalCount), 1, helper, routeValues, null));
            // 「<<(前10頁)」 與 「First(第一頁)」連結
            if (pager.PageIndex - 4 > 1)
            {
                sb.Append(GeneratePageLink("第一頁", 1, helper, routeValues, null));
                if ((pager.ItemTotalCount / 10) > 10)
                    sb.Append(GeneratePageLink("上10頁", (pager.PageIndex - 10 >= 1) ? pager.PageIndex - 10 : 1, helper, routeValues, null));
            }

            // 目前頁數非第1頁顯示「上一頁」連結
            if (pager.PageIndex > 1)
                sb.Append(GeneratePageLink("上一頁", pager.PageIndex - 1, helper, routeValues, null));

            // pageNumber : [4 / 1(Current) / 4]

            #region 設定顯示頁數的起始值

            int below = pager.PageIndex - 4;
            int above = pager.PageIndex + 4;

            if (below < 1)/*PageIndex 為最前4頁*/
            {
                below = 1;
                above = pager.PageCount >= below + 8 ? below + 8 : pager.PageCount;
            }
            if (above > pager.PageCount)/*PageIndex 為最後4頁*/
            {
                above = pager.PageCount;
                below = pager.PageCount - 9 < 1 ? 1 : pager.PageCount - 9;
            }

            #endregion 設定顯示頁數的起始值

            for (int i = below; i <= above; i++)
            {
                //目前頁數設定Css Class Name Current
                object htmlAttributes = null;
                if (i == pager.PageIndex)
                    htmlAttributes = new { @class = "Current" };

                sb.Append(GeneratePageLink(i.ToString(), i, helper, routeValues, htmlAttributes));
            }

            if (pager.PageCount > 10)
            {
                if (pager.PageIndex != pager.PageCount)
                {
                    //sb.Append("<span>..</span>");
                    //sb.Append(GeneratePageLink(pager.PageCount.ToString(), pager.PageCount, helper, routeValues, null));
                }
            }

            // 目前頁數非最後1頁顯示「下一頁」連結
            if (pager.PageIndex < pager.PageCount)
            {
                sb.Append(GeneratePageLink("下一頁", pager.PageIndex + 1, helper, routeValues, null));
            }

            // 「<<(後10頁)」 與 「Last(最後一頁)」連結
            if (pager.PageIndex + 4 < pager.PageCount)
            {
                if ((pager.ItemTotalCount / 10) > 10)
                    sb.Append(GeneratePageLink("下10頁", (pager.PageIndex + 10 <= pager.PageCount) ? pager.PageIndex + 10 : pager.PageCount, helper, routeValues, null));
                sb.Append(GeneratePageLink("最後一頁", pager.PageCount, helper, routeValues, null));
            }

            sb.Append("</div>");
            return MvcHtmlString.Create(sb.ToString());
        }

        private static string GeneratePageLink(string linkText, int linkPageIndex, HtmlHelper helper, RouteValueDictionary routeValues, object htmlAttributes)
        {
            var htmlAttr = new RouteValueDictionary(htmlAttributes);
            switch (linkText)
            {
                case "上一頁":
                    htmlAttr.Add("title", "上一頁");
                    break;

                case "第一頁":
                    htmlAttr.Add("title", "第一頁");
                    break;

                case "上十頁":
                    htmlAttr.Add("title", "上十頁");
                    break;

                case "下十頁":
                    htmlAttr.Add("title", "下十頁");
                    break;

                case "最後一頁":
                    htmlAttr.Add("title", "最後一頁");
                    break;

                default:
                    if (linkText.Contains("結果"))
                        htmlAttr.Add("title", linkText);
                    else
                        htmlAttr.Add("title", string.Format(@"第{0}頁", linkPageIndex));
                    break;
            }

            var pageLinkValueDictionary = new RouteValueDictionary(routeValues);
            pageLinkValueDictionary.Add("page", linkPageIndex);

            htmlAttr.Add("onclick", "AjaxPaging('" + pageLinkValueDictionary["tableEngName"] + "&" + linkPageIndex + "');return false");

            return helper.RouteLink(linkText, pageLinkValueDictionary, htmlAttr).ToString();
        }
    }

    public static class HtmlHelperExtensions
    {
        public static IHtmlString DivSuccessMessage(this HtmlHelper html, string successMessage)
        {
            return DivSuccessMessage(html, successMessage, null, null);
        }

        public static IHtmlString DivSuccessMessage(this HtmlHelper html, string successMessage, string id)
        {
            return DivSuccessMessage(html, successMessage, id, null);
        }

        public static IHtmlString DivSuccessMessage(this HtmlHelper html, string successMessage, string id, object htmlAttributes)
        {
            if (html.ViewData.ModelState.IsValid && html.ViewData["success"] != null)
            {
                var attributes = new RouteValueDictionary(htmlAttributes);
                var builder = new TagBuilder("div");
                builder.InnerHtml = successMessage;

                builder.GenerateId(id);

                builder.MergeAttributes(attributes);
                builder.MergeAttribute("style", "display: block");
                builder.AddCssClass("success-message");

                return html.Raw(builder.ToString(TagRenderMode.Normal));
            }

            if (id != null)
                return html.Raw(string.Format("<div id=\"{0}\" class=\"success-message\"></div>", id));

            return new HtmlString("");
        }
    }

    public class ValidateEmailAttribute : RegularExpressionAttribute
    {
        public ValidateEmailAttribute()
            : base(@"[A-z0-9!#$%&'*+/=?^_`{|}~-]+(?:\.[A-z0-9!#$%&'*+/=?^_`{|}~-]+)*@(?:[A-z0-9](?:[a-z0-9-]*[A-z0-9])?\.)+[a-z0-9](?:[A-z0-9-]*[A-z0-9])?")
        {
        }
    }
}