using System.Collections.Generic;
using System.Text;
using System.Web.Mvc;

namespace WijmoMvcQuery.Helpers
{
    public static class CheckBoxListHelper
    {
        /// <summary>
        /// Builds a CheckBoxList with selected items.
        /// </summary>
        /// <param name="Name">Used in to name the collection of checkboxes</param>
        /// <param name="items">List<ListItems> items you want selected</param>
        /// <returns>Html</returns>
        public static string CheckBoxList(this HtmlHelper helper, string name, IEnumerable<SelectListItem> items, string check)
        {
            return CheckBoxList(helper, name, items, null, check);
        }

        public static string CheckBoxList(this HtmlHelper helper, string name, IEnumerable<SelectListItem> items, IDictionary<string, object> checkboxHtmlAttributes, string check)
        {
            StringBuilder output = new StringBuilder();

            foreach (var item in items)
            {
                var span = new TagBuilder("span");
                var checkboxList = new TagBuilder("input");
                checkboxList.MergeAttribute("type", "checkbox");
                checkboxList.MergeAttribute("class", name);
                checkboxList.MergeAttribute("value", item.Value);
                switch (check)
                {
                    case "1":
                        checkboxList.MergeAttribute("onchange", "chkall('1')");
                        break;

                    case "2":
                        checkboxList.MergeAttribute("onchange", "chkall('2')");
                        break;

                    case "3":
                        checkboxList.MergeAttribute("onchange", "CountClass()");
                        break;

                    case "4":
                        checkboxList.MergeAttribute("onchange", "Countdet()");
                        break;

                    default:
                        checkboxList.MergeAttribute("onchange", "CountSchool()");
                        break;
                }

                // Check to see if it’s checked
                if (item.Selected)
                    checkboxList.MergeAttribute("checked", "checked");

                // Add any attributes
                if (checkboxHtmlAttributes != null)
                    checkboxList.MergeAttributes(checkboxHtmlAttributes);

                checkboxList.SetInnerText(item.Text);
                span.InnerHtml = checkboxList.ToString(TagRenderMode.SelfClosing) + "&nbsp&nbsp" + item.Text;

                output.Append(span);
                //output.Append(item.Text);
                //output.Append(checkboxList.ToString(TagRenderMode.SelfClosing));

                //output.Append("&nbsp&nbsp" + item.Text);
            }

            return output.ToString();
        }

        public static string CustomCheckBox(this HtmlHelper helper, string name, SelectListItem item, string check)
        {
            return CustomCheckBox(helper, name, item, null, check);
        }

        public static string CustomCheckBox(this HtmlHelper helper, string name, SelectListItem item, IDictionary<string, object> checkboxHtmlAttributes, string check)
        {
            StringBuilder output = new StringBuilder();
            var checkboxList = new TagBuilder("input");
            checkboxList.MergeAttribute("type", "checkbox");
            checkboxList.MergeAttribute("name", name);
            checkboxList.MergeAttribute("id", item.Value);
            checkboxList.MergeAttribute("value", item.Value);
            switch (check)
            {
                case "1":
                    //checkboxList.MergeAttribute("onchange", "chkall('1')");
                    checkboxList.MergeAttribute("onclick", "chkall('1')");
                    break;

                case "2":
                    checkboxList.MergeAttribute("onclick", "chkall('2')");
                    break;

                case "3":
                    checkboxList.MergeAttribute("onclick", "CountClass()");
                    break;

                case "4":
                    checkboxList.MergeAttribute("onclick", "Countdet()");
                    break;

                case "5":
                    checkboxList.MergeAttribute("onclick", "CountGrade()");
                    break;

                default:
                    checkboxList.MergeAttribute("onclick", "CountSchool()");
                    break;
            }

            // Check to see if it’s checked
            if (item.Selected)
                checkboxList.MergeAttribute("checked", "checked");

            // Add any attributes
            if (checkboxHtmlAttributes != null)
                checkboxList.MergeAttributes(checkboxHtmlAttributes);

            var hiden = new TagBuilder("input");
            hiden.MergeAttribute("type", "hidden");
            hiden.MergeAttribute("name", name);
            hiden.MergeAttribute("value", item.Value);

            var checkboxLable = new TagBuilder("label");
            checkboxLable.MergeAttribute("for", item.Value);
            checkboxLable.InnerHtml = string.Format("<span></span>{0}", item.Text);

            output.Append(checkboxList);
            output.Append(hiden);
            output.Append(checkboxLable);
            //output.Append(item.Text);
            return output.ToString();
        }
    }
}