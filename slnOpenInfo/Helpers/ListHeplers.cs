using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;
using System.Web.Mvc.Html;
using System.Web.Routing;

namespace OpenData.Helpers
{
    public static class ListHeplers
    {
        // Render BootStrap menu item with active class
        public static MvcHtmlString MenuItem(this HtmlHelper htmlHelper,
                                             string text, string action,
                                             string controller,
                                             object routeValues = null,
                                             object htmlAttributes = null)
        {
            var li = new TagBuilder("li");
            var routeData = htmlHelper.ViewContext.RouteData;
            var currentAction = routeData.GetRequiredString("action");
            var currentController = routeData.GetRequiredString("controller");
            if (string.Equals(currentAction,
                              action,
                              StringComparison.OrdinalIgnoreCase) &&
                string.Equals(currentController,
                              controller,
                              StringComparison.OrdinalIgnoreCase))
            {
                li.AddCssClass("active");
            }
            if (routeValues != null)
            {
                li.InnerHtml = (htmlAttributes != null)
                    ? htmlHelper.ActionLink(text,
                                            action,
                                            controller,
                                            routeValues,
                                            htmlAttributes).ToHtmlString()
                    : htmlHelper.ActionLink(text,
                                            action,
                                            controller,
                                            routeValues).ToHtmlString();
            }
            else
            {
                li.InnerHtml = (htmlAttributes != null)
                    ? htmlHelper.ActionLink(text,
                                            action,
                                            controller,
                                            null,
                                            htmlAttributes).ToHtmlString()
                    : htmlHelper.ActionLink(text,
                                            action,
                                            controller).ToHtmlString();
            }
            return MvcHtmlString.Create(li.ToString());
        }


        // As the text the: "<span class='glyphicon glyphicon-plus'></span>" can be entered
        public static MvcHtmlString NoEncodeActionLink(this HtmlHelper htmlHelper,
                                             string text, string title, string action,
                                             string controller,
                                             object routeValues = null,
                                             object htmlAttributes = null)
        {
            UrlHelper urlHelper = new UrlHelper(htmlHelper.ViewContext.RequestContext);

            TagBuilder builder = new TagBuilder("a");
            builder.InnerHtml = text;
            builder.Attributes["title"] = title;
            builder.Attributes["href"] = urlHelper.Action(action, controller, routeValues);
            builder.MergeAttributes(new RouteValueDictionary(HtmlHelper.AnonymousObjectToHtmlAttributes(htmlAttributes)));

            return MvcHtmlString.Create(builder.ToString());
        }
    }

   // public static class InputExtensions
   // {
   //     public static string CheckBoxList(this HtmlHelper htmlHelper, string name, List<CheckBoxListInfo> listInfo)
   //     {
   //         return htmlHelper.CheckBoxList(name, listInfo,
   //             ((IDictionary<string, object>) null));
   //    }
     
   //     public static string CheckBoxList(this HtmlHelper htmlHelper, string name, List<CheckBoxListInfo> listInfo,
   //        object htmlAttributes)
   //    {
   //        return htmlHelper.CheckBoxList(name, listInfo, 
   //            ((IDictionary<string, object>)new RouteValueDictionary(htmlAttributes)));
   //    }
    
   //    public static string CheckBoxList(this HtmlHelper htmlHelper, string name, List<CheckBoxListInfo> listInfo,
   //        IDictionary<string, object> htmlAttributes)
   //    {
   //        if (String.IsNullOrEmpty(name))
   //            throw new ArgumentException("The argument must have a value", "name");
   //        if (listInfo == null)
   //            throw new ArgumentNullException("listInfo");
   //        if (listInfo.Count < 1)
   //            throw new ArgumentException("The list must contain at least one value", "listInfo");
    
   //        StringBuilder sb = new StringBuilder();
    
   //        foreach (CheckBoxListInfo info in listInfo)
   //        {
   //            TagBuilder builder = new TagBuilder("input");
   //            if (info.IsChecked) builder.MergeAttribute("checked", "checked");
   //            builder.MergeAttributes<string, object>(htmlAttributes);
   //            builder.MergeAttribute("type", "checkbox");
   //            builder.MergeAttribute("value", info.Value);
   //            builder.MergeAttribute("name", name);
   //            builder.InnerHtml = info.DisplayText;
   //            sb.Append(builder.ToString(TagRenderMode.Normal));
   //            sb.Append("<br />");
   //        }
    
   //        return sb.ToString();
   //    }
   //}

   // public class CheckBoxListInfo
   //{
   //    public CheckBoxListInfo(string value, string displayText, bool isChecked)
   //    {
   //        this.Value = value;
   //       this.DisplayText = displayText;
   //        this.IsChecked = isChecked;
   //    }
    
   //    public string Value { get; private set; }
   //    public string DisplayText { get; private set; }
   //    public bool IsChecked { get; private set; }
   //}
}