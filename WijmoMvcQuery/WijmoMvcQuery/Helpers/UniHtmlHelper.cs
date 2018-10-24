using System.ComponentModel.DataAnnotations;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace WijmoMvcQuery.Helpers
{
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