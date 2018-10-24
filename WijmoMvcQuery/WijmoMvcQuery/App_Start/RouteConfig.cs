using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace WijmoMvcQuery
{
    public class RouteConfig
    {
        public static void RegisterRoutes(RouteCollection routes)
        {
            routes.IgnoreRoute("{resource}.axd/{*pathInfo}");
            routes.MapMvcAttributeRoutes();
            //routes.LowercaseUrls = true;

            //routes.MapRoute(
            //name: "AreaQuery",
            //url: "Query/AjaxQuery/{QueryForm}/{Area}",
            //defaults: new { controller = "Query", action = "AjaxQuery", QueryForm = UrlParameter.Optional, Area = UrlParameter.Optional },
            //constraints: new { Filter = new ConditionConstraint() });

            routes.MapRoute(
                name: "AreaQuery",
                url: "Query/{QueryForm}/{Area}",
                defaults: new { controller = "Query", action = "AjaxQuery", QueryForm = UrlParameter.Optional, Area = UrlParameter.Optional }
                , constraints: new { QueryForm = "Area", Area = new AreaConstraint() }
            );

            routes.MapRoute(
                name: "SimpleQuery",
                url: "Query/{QUERYITEM}/{KeyWord}",
                defaults: new { controller = "Query", action = "AjaxQuery", QueryForm = UrlParameter.Optional, QUERYITEM = UrlParameter.Optional, KeyWord = UrlParameter.Optional }
                , constraints: new
                {
                    QueryForm = "SimpleQuery",
                    //QUERYITEM = new SimpleQueryConstraint()
                });

            routes.MapRoute(
                name: "DisciplineQuery",
                url: "Query/AjaxQuery/{QueryForm}/{DepartmentId}",
                defaults: new { controller = "Query", action = "AjaxQuery", QueryForm = UrlParameter.Optional, DepartmentId = UrlParameter.Optional }
                , constraints: new
                {
                    QueryForm = "Discipline",
                    //QUERYITEM = new SimpleQueryConstraint()
                });

            routes.MapRoute(
                name: "UniversityList",
                url: "Browse/{QueryForm}/{Area}",
                defaults: new { controller = "Browse", action = "UniversityList", QueryForm = UrlParameter.Optional, Area = UrlParameter.Optional }, constraints: new
                {
                    QueryForm = "UniversityList",
                    Area = new AreaConstraint()
                });

            routes.MapRoute(
                name: "QueryIndex",
                url: "Query/{ModelName}",
                defaults: new { controller = "Query", action = "Index", ModelName = UrlParameter.Optional }
                , constraints: new
                {
                    ModelName = new ModelConstraint(),
                    //QUERYITEM =
                });

            routes.MapRoute(
                name: "BrowseIndex",
                url: "Browse/{ModelName}",
                defaults: new { controller = "Browse", action = "Index", ModelName = UrlParameter.Optional }
                , constraints: new
                {
                    ModelName = new ModelConstraint(),
                    //QUERYITEM =
                });

            routes.MapRoute(
                name: "Default",
                url: "{controller}/{action}",
                defaults: new { controller = "Home", action = "Index" }
            );
        }

        public class ModelConstraint : IRouteConstraint
        {
            private readonly string[] _values;

            public ModelConstraint(params string[] values)
            {
                this._values = values;
            }

            public bool Match(HttpContextBase httpContext, Route route, string parameterName, RouteValueDictionary values,
                                RouteDirection routeDirection)
            {
                if (values.ContainsKey(parameterName))
                {
                    string condition = values[parameterName].ToString();
                    bool isModel = false;
                    string[] Model = { "Index", "Discipline", "Area", "SimpleQuery", "ComplexQuery", "TeacherQuery", "UniversityList" };
                    foreach (string obj in Model)
                    {
                        if (condition == obj)
                        {
                            isModel = true;
                            break;
                        }
                    }
                    return isModel;
                }
                return false;
            }
        }

        public class AreaConstraint : IRouteConstraint
        {
            private readonly string[] _values;

            public AreaConstraint(params string[] values)
            {
                this._values = values;
            }

            public bool Match(HttpContextBase httpContext, Route route, string parameterName, RouteValueDictionary values,
                                RouteDirection routeDirection)
            {
                if (values.ContainsKey(parameterName))
                {
                    string condition = values[parameterName].ToString().ToUpper();
                    bool isarea = false;
                    string[] Area = { "N", "M", "S", "E", "O" };
                    foreach (string obj in Area)
                    {
                        if (condition.Contains(obj))
                        {
                            isarea = true;
                            break;
                        }
                    }
                    return isarea;
                }
                return false;
            }
        }

        public class SimpleQueryConstraint : IRouteConstraint
        {
            private readonly string[] _values;

            public SimpleQueryConstraint(params string[] values)
            {
                this._values = values;
            }

            public bool Match(HttpContextBase httpContext, Route route, string parameterName, RouteValueDictionary values,
                                RouteDirection routeDirection)
            {
                if (values.ContainsKey(parameterName))
                {
                    string condition = values[parameterName].ToString();
                    bool isQueryItem = false;
                    string[] QueryItem = { "UNINAME", "DEPNAME" };
                    foreach (string obj in QueryItem)
                    {
                        if (condition == obj)
                        {
                            isQueryItem = true;
                            break;
                        }
                    }
                    return isQueryItem;
                }
                return false;
            }
        }

        public class ConditionConstraint : IRouteConstraint
        {
            private readonly string[] _values;

            public ConditionConstraint(params string[] values)
            {
                this._values = values;
            }

            public bool Match(HttpContextBase httpContext, Route route, string parameterName, RouteValueDictionary values,
                                RouteDirection routeDirection)
            {
                if (values.ContainsKey(parameterName))
                {
                    string condition = values[parameterName].ToString();
                    string[] Temp = condition.Split('-');
                    string newurl = string.Empty;
                    return values[parameterName].ToString().Contains("Condition");
                }
                return false;
            }
        }
    }
}