using IP_Web.Extension.Pagination;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace OpenData.Helpers.UI.Pagination
{
    /// <summary>
    /// Renders a pager component from an IPagination datasource.
    /// </summary>
    public class Pager : IHtmlString
    {
        private readonly IPagination _pagination;
        private readonly ViewContext _viewContext;

        private string _paginationFormat = "Showing {0} - {1} of {2} ";
        private string _paginationSingleFormat = "Showing {0} of {1} ";
        private string _paginationFirst = "first";
        private string _paginationPrev = "prev";
        private string _paginationNext = "next";
        private string _paginationLast = "last";
        private string _pageQueryName = "page";
        protected bool showTotalSummary;
        private Func<int, string> _urlBuilder;

        /// <summary>
        /// Creates a new instance of the Pager class.
        /// </summary>
        /// <param name="pagination">The IPagination datasource</param>
        /// <param name="context">The view context</param>
        public Pager(IPagination pagination, ViewContext context)
        {
            _pagination = pagination;
            _viewContext = context;

            _urlBuilder = CreateDefaultUrl;
        }

        protected ViewContext ViewContext
        {
            get { return _viewContext; }
        }


        /// <summary>
        /// Specifies the query string parameter to use when generating pager links. The default is 'page'
        /// </summary>
        public Pager QueryParam(string queryStringParam)
        {
            _pageQueryName = queryStringParam;
            return this;
        }

        public Pager ShowTotalSummary(bool value)
        {
            this.showTotalSummary = value;
            return this;
        }
        /// <summary>
        /// Specifies the format to use when rendering a pagination containing a single page. 
        /// The default is 'Showing {0} of {1}' (eg 'Showing 1 of 3')
        /// </summary>
        public Pager SingleFormat(string format)
        {
            _paginationSingleFormat = format;
            return this;
        }

        /// <summary>
        /// Specifies the format to use when rendering a pagination containing multiple pages. 
        /// The default is 'Showing {0} - {1} of {2}' (eg 'Showing 1 to 3 of 6')
        /// </summary>
        public Pager Format(string format)
        {
            _paginationFormat = format;
            return this;
        }

        /// <summary>
        /// Text for the 'first' link.
        /// </summary>
        public Pager First(string first)
        {
            _paginationFirst = first;
            return this;
        }

        /// <summary>
        /// Text for the 'prev' link
        /// </summary>
        public Pager Previous(string previous)
        {
            _paginationPrev = previous;
            return this;
        }

        /// <summary>
        /// Text for the 'next' link
        /// </summary>
        public Pager Next(string next)
        {
            _paginationNext = next;
            return this;
        }

        /// <summary>
        /// Text for the 'last' link
        /// </summary>
        public Pager Last(string last)
        {
            _paginationLast = last;
            return this;
        }

        /// <summary>
        /// Uses a lambda expression to generate the URL for the page links.
        /// </summary>
        /// <param name="urlBuilder">Lambda expression for generating the URL used in the page links</param>
        public Pager Link(Func<int, string> urlBuilder)
        {
            _urlBuilder = urlBuilder;
            return this;
        }

        // For backwards compatibility with WebFormViewEngine
        public override string ToString()
        {
            return ToHtmlString();
        }

        public string ToHtmlString()
        {
            if (_pagination.TotalItems == 0)
            {
                return null;
            }
            var builder = new StringBuilder();

            builder.Append("<ul class=\"pagination\">");

            if (showTotalSummary && (_pagination.TotalPages > 0))
            {
                builder.Append(CreateSummaryItem(string.Format(_paginationFormat, _pagination.TotalItems)));
            }
            if (_pagination.PageNumber - 4 > 1)
            {
                builder.Append(CreatePageItem(1, _paginationFirst));
            }
            if (_pagination.HasPreviousPage)
            {
                builder.Append(CreatePageItem(_pagination.PageNumber - 1, _paginationPrev));
            }
            if (_pagination.TotalPages > 1)
            {
                int FirstIndividualPageIndex = _pagination.PageNumber - 4;
                int LastIndividualPageIndex = _pagination.PageNumber + 4;
                if (FirstIndividualPageIndex < 1)/*PageIndex 為最前4頁*/
                {
                    FirstIndividualPageIndex = 1;
                    LastIndividualPageIndex = _pagination.TotalPages >= FirstIndividualPageIndex + 8 ? FirstIndividualPageIndex + 8 : _pagination.TotalPages;
                }
                if (LastIndividualPageIndex > _pagination.TotalPages)/*PageIndex 為最後4頁*/
                {
                    LastIndividualPageIndex = _pagination.TotalPages;
                    FirstIndividualPageIndex = _pagination.TotalPages - 9 < 1 ? 1 : _pagination.TotalPages - 9;
                }
                for (int i = FirstIndividualPageIndex; i <= LastIndividualPageIndex; i++)
                {
                    builder.Append(CreatePageItem(i, i.ToString(), _pagination.PageNumber == i));
                }
            }
            if (_pagination.HasNextPage)
            {
                builder.Append(CreatePageItem(_pagination.PageNumber + 1, _paginationNext));
            }
            if (_pagination.PageNumber + 4 < _pagination.TotalPages)
            {
                builder.Append(CreatePageItem(_pagination.TotalPages, _paginationLast));
            }
            builder.Append("</ul>");

            return builder.ToString();
        }

        protected virtual int GetFirstIndividualPageIndex()
        {

            return (_pagination.PageNumber - (_pagination.PageSize / 2));
        }
        protected virtual int GetLastIndividualPageIndex()
        {
            int num = _pagination.PageSize / 2;
            if ((_pagination.PageSize % 2) == 0)
            {
                num--;
            }
            if ((_pagination.TotalPages < _pagination.PageSize) ||
                ((_pagination.PageNumber + num) >= _pagination.TotalPages))
            {
                return (_pagination.TotalPages - 1);
            }
            if ((_pagination.PageNumber - (_pagination.PageSize / 2)) < 0)
            {
                return (_pagination.PageSize - 1);
            }
            return (_pagination.PageNumber + num);
        }

        protected virtual void RenderLeftSideOfPager(StringBuilder builder)
        {
            builder.Append("<li >");

            //Special case handling where the page only contains 1 item (ie it's a details-view rather than a grid)
            if (_pagination.TotalPages == 1)
            {
                RenderNumberOfItemsWhenThereIsOnlyOneItemPerPage(builder);
            }
            else
            {
                RenderNumberOfItemsWhenThereAreMultipleItemsPerPage(builder);
            }
            builder.Append("</li>");
        }

        protected virtual void RenderRightSideOfPager(StringBuilder builder)
        {
            builder.Append("<li>");

            //If we're on page 1 then there's no need to render a link to the first page. 
            if (_pagination.PageNumber == 1)
            {
                builder.Append(CreatePageLink(1, _paginationFirst));
            }
            else
            {
                builder.Append(CreatePageLink(1, _paginationFirst));
            }

            builder.Append(" | ");

            //If we're on page 2 or later, then render a link to the previous page. 
            //If we're on the first page, then there is no need to render a link to the previous page. 
            if (_pagination.HasPreviousPage)
            {
                builder.Append(CreatePageLink(_pagination.PageNumber - 1, _paginationPrev));
            }
            else
            {
                builder.Append(_paginationPrev);
            }

            builder.Append(" | ");

            //Only render a link to the next page if there is another page after the current page.
            if (_pagination.HasNextPage)
            {
                builder.Append(CreatePageLink(_pagination.PageNumber + 1, _paginationNext));
            }
            else
            {
                builder.Append(_paginationNext);
            }

            builder.Append(" | ");

            int lastPage = _pagination.TotalPages;

            //Only render a link to the last page if we're not on the last page already.
            if (_pagination.PageNumber < lastPage)
            {
                builder.Append(CreatePageLink(lastPage, _paginationLast));
            }
            else
            {
                builder.Append(_paginationLast);
            }

            builder.Append("</li>");
        }

        protected virtual void GeneratePageLink(StringBuilder builder)
        {
            builder.AppendFormat("");
        }
        protected virtual void RenderNumberOfItemsWhenThereIsOnlyOneItemPerPage(StringBuilder builder)
        {
            var routeValues = new RouteValueDictionary();
            TagBuilder a = new TagBuilder("a");
            a.SetInnerText(string.Format(_paginationFormat, _pagination.TotalItems));
            builder.AppendFormat(_paginationSingleFormat, _pagination.FirstItem, _pagination.TotalItems);
        }

        protected virtual void RenderNumberOfItemsWhenThereAreMultipleItemsPerPage(StringBuilder builder)
        {
            builder.AppendFormat(_paginationFormat, _pagination.FirstItem, _pagination.LastItem, _pagination.TotalItems);
        }

        private string CreatePageLink(int pageNumber, string text)
        {
            var builder = new TagBuilder("a");
            builder.AddCssClass("page-link");
            builder.SetInnerText(text);

            var targetUrl = _urlBuilder != null ? _urlBuilder(pageNumber) : CreateDefaultUrl(pageNumber);
            builder.MergeAttribute("href", string.IsNullOrWhiteSpace(targetUrl) ? "#" : targetUrl);
            builder.MergeAttribute("data-page", pageNumber.ToString());
            builder.MergeAttribute("role", "button");

            return builder.ToString(TagRenderMode.Normal);
        }

        private string CreatePageItem(int pageNumber, string text, bool isActive = false)
        {
            var listItem = new TagBuilder("li");
            listItem.AddCssClass("page-item");

            if (isActive)
            {
                listItem.AddCssClass("active");
                listItem.MergeAttribute("aria-current", "page");
            }

            listItem.InnerHtml = CreatePageLink(pageNumber, text);
            return listItem.ToString(TagRenderMode.Normal);
        }

        private string CreateSummaryItem(string text)
        {
            var listItem = new TagBuilder("li");
            listItem.AddCssClass("page-item disabled");

            var content = new TagBuilder("span");
            content.AddCssClass("page-link text-nowrap");
            content.MergeAttribute("aria-disabled", "true");
            content.SetInnerText(text);

            listItem.InnerHtml = content.ToString(TagRenderMode.Normal);
            return listItem.ToString(TagRenderMode.Normal);
        }

        private List<string> CreateRouteValues(int pageNumber)
        {
            List<string> values = new List<string>();
            var routeValues = new RouteValueDictionary();
            foreach (var key in _viewContext.RequestContext.HttpContext.Request.QueryString.AllKeys.Where(key => key != null))
            {
                routeValues[key] = _viewContext.RequestContext.HttpContext.Request.QueryString[key];
                values.Add(_viewContext.RequestContext.HttpContext.Request.QueryString[key]);
            }
            routeValues[_pageQueryName] = pageNumber;
            values.Add(pageNumber.ToString());
            return values;
        }

        private string CreateDefaultUrl(int pageNumber)
        {
            var routeValues = new RouteValueDictionary();

            foreach (var key in _viewContext.RequestContext.HttpContext.Request.QueryString.AllKeys.Where(key => key != null))
            {
                routeValues[key] = _viewContext.RequestContext.HttpContext.Request.QueryString[key];
            }
            routeValues[_pageQueryName] = pageNumber;
            //routeValues.Add("onclick", "AjaxPaging('" + routeValues["Filter"] + "&" + pageNumber + "');return false");
            var url = UrlHelper.GenerateUrl(null, "Read", null, routeValues, RouteTable.Routes, _viewContext.RequestContext, true);
            return url;
        }
    }
}