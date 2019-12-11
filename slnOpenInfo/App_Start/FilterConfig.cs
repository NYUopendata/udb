using System.Web;
using System.Web.Mvc;

namespace OpenData
{
    public sealed  class FilterConfig
    {
        public static void RegisterGlobalFilters(GlobalFilterCollection filters)
        {
            //filters.Add(new CustomHandleErrorAttribute());
             filters.Add(new HandleErrorAttribute());
        }
    }
}
