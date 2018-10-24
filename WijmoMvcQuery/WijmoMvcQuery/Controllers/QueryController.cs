using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Mvc;
using System.Web.Script.Serialization;
using WijmoMvcQuery.Filters;
using WijmoMvcQuery.Helpers;
using WijmoMvcQuery.Models;

namespace WijmoMvcQuery.Controllers
{
    //[RequireHttps]
    public class QueryController : Controller
    {
        private QueryEntities db = new QueryEntities();
        private const int Page = 1;
        private const int PageSize = 10;

        public static SelectList PageSizeSelectList()
        {
            var pageSizes = new List<string> { "10", "50", "100" };
            return new SelectList(pageSizes, "Value");
        }

        private QueryService Initial(string ModelName)
        {
            QueryService Query = new QueryService();
            Query.Initial(ModelName);
            return Query;
        }

        private LayoutModel Process(QueryService Query, FilterCollection Filter, int Pagesize, int Page)
        {
            Query.Process(Filter, Pagesize, Page);
            SetPager(Query.layout, Pagesize, Page);
            ViewData["Filter"] = Filter;
            Filter.Totalcount = Query.layout.TotalResultCount;
            var json = new JavaScriptSerializer().Serialize(Filter);
            ViewData["pageFilter"] = json;
            return Query.layout;
        }

        private void SetPager(LayoutModel model, int Pagesize, int Page)
        {
            Pager customPager = new Pager { PageIndex = Page, PageSize = Pagesize, ItemTotalCount = model.TotalResultCount };
            ViewData["FormName"] = model.DisplayView;
            ViewData["Totalcount"] = model.TotalResultCount;
            ViewData["customPager"] = customPager;
            ViewData["page"] = Page;
            ViewData["pageSize"] = Pagesize;
        }

        /// <summary>
        /// 重新生分頁
        /// </summary>
        /// <param name="Filter"></param>
        /// <returns></returns>
        public ActionResult GeneratePage(FilterCollection Filter)
        {
            Pager customPager = new Pager { PageIndex = Filter.Page, PageSize = Filter.Pagesize, ItemTotalCount = Filter.Totalcount };
            ViewData["Totalcount"] = Filter.Totalcount;
            ViewData["customPager"] = customPager;
            ViewData["page"] = Page;
            ViewData["pageSize"] = Filter.Pagesize;
            var json = new JavaScriptSerializer().Serialize(Filter);
            ViewData["Filter"] = Filter;
            ViewData["pageFilter"] = json;
            return PartialView("_Pager");
        }

        public ActionResult GenerateCollection(FilterCollection Filter)
        {
            IEnumerable<SYS_B_UNIVERSITY> unilist = db.University;
            if (Filter.BUILD_TYPE != null)
                unilist = unilist.Where(t => Filter.BUILD_TYPE.Any(x => x == t.UNIVERSITY_KIND));
            if (Filter.UNIVERSITY_TYPE != null)
                unilist = unilist.Where(t => Filter.UNIVERSITY_TYPE.Any(x => x == t.UNIVERSITY_TYPE));
            return PartialView("_UniversityList", unilist);
        }

        private ActionResult GenerateUniversity(FilterCollection Filter)
        {
            IEnumerable<SYS_B_UNIVERSITY> unilist = db.University;
            if (Filter.BUILD_TYPE != null)
                unilist.Where(t => Filter.BUILD_TYPE.Any(x => x == t.UNIVERSITY_KIND));
            if (Filter.UNIVERSITY_TYPE != null)
                unilist.Where(t => Filter.UNIVERSITY_TYPE.Any(x => x == t.UNIVERSITY_TYPE));
            return PartialView("_UniversityList", unilist);
        }

        public ActionResult GenerateArea(FilterCollection Filter)
        {
            IEnumerable<SSYS_COMBOBOX_LIST> arealist = db.ComboBoxList;
            arealist = arealist.Where(O => O.DATA_TYPE == "CITY");
            if (Filter.Area != null)
                arealist = arealist.Where(X => X.DATA_ID.Contains(Filter.Area));
            return PartialView("_AreaList", arealist);
        }

        //[Route("Query/{ModelName?}")]
        [ValidateInput(false)]
        //[AjaxValidateAntiForgeryTokenAttribute]
        public ActionResult Index(string ModelName)
        {
            if (string.IsNullOrEmpty(ModelName))
                return RedirectToAction("Index", "Home");
            QueryService Query = Initial(ModelName);
            SetPager(Query.layout, PageSize, Page);
            return View(Query.layout.DisplayView, Query.layout);
        }

        //[HttpPost]
        [Route("Query/StaticPager")]
        [ValidateInput(false)]
        public ActionResult StaticPager(FilterCollection Filter)
        {
            if (string.IsNullOrEmpty(Filter.QueryForm))
                return RedirectToAction("Index", "Home");
            LayoutModel layout = Process(Initial(Filter.QueryForm), Filter, Filter.Pagesize, Filter.Page);
            return PartialView(layout.ResultView, layout.DisplayResult.ToList());
        }

        //[HttpPost]
        [ValidateInput(false)]
        [AjaxValidateAntiForgeryTokenAttribute]
        [Throttle(TimeUnit = TimeUnit.Minute, Count = 60)]
        public async Task<ActionResult> AjaxQuery(FilterCollection collection)
        {
            if (string.IsNullOrEmpty(collection.QueryForm))
                return RedirectToAction("Index", "Home");
            LayoutModel layout = await Task.Run(() => Process(Initial(collection.QueryForm), collection, PageSize, Page));

            if (layout.isAjaxResultForm)
                return PartialView("_QueryResult", layout);
            else
                return PartialView("QueryResult", layout);
        }

        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);
        }
    }
}