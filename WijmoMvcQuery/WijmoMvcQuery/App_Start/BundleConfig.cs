using System.Web.Optimization;

namespace WijmoMvcQuery
{
    public class BundleConfig
    {
        // For more information on Bundling, visit http://go.microsoft.com/fwlink/?LinkId=254725
        public static void RegisterBundles(BundleCollection bundles)
        {
            bundles.Add(new ScriptBundle("~/bundles/jquery").Include(
                       "~/Scripts/jquery-2.2.4.js",
                       "~/Scripts/jquery-ui-1.12.1.js",
                       "~/Scripts/jquery.wijmo-open.all.3.20172.118.min.js",
                       "~/Scripts/jquery.wijmo-pro.all.3.20172.118.min.js",
                //"~/Scripts/jquery.wijmo-complete.all.2.4.1.min.js",
                       "~/Scripts/jquery.darktooltip.min.js"

                //"~/Scripts/bootstrap.min.js",
                //"~/Scripts/bootstrap-multiselect.js"
                //"~/Scripts/jquery.multiselect.js"

                       ));
            bundles.Add(new ScriptBundle("~/bundles/Mobile/jquery").Include(
                       "~/Scripts/jquery-2.1.4.min.js",
                       "~/Scripts/jquery.mobile-1.4.5.min.js"
                       ));

            bundles.Add(new ScriptBundle("~/bundles/QueryAction").Include(
                "~/Scripts/QueryAction.js"
                       ));

            bundles.Add(new ScriptBundle("~/bundles/PageAction").Include(
               "~/Scripts/PageAction.js"
                      ));

            bundles.Add(new ScriptBundle("~/bundles/FilterCollection").Include(
                "~/Scripts/FilterCollection.js"
                       ));

            bundles.Add(new ScriptBundle("~/bundles/jqueryui").Include(
                        "~/Scripts/jquery-ui-{version}.js"));

            bundles.Add(new ScriptBundle("~/bundles/jqueryval").Include(
                        "~/Scripts/jquery.unobtrusive*",
                        "~/Scripts/jquery.validate*"));

            // Use the development version of Modernizr to develop with and learn from. Then, when you're
            // ready for production, use the build tool at http://modernizr.com to pick only the tests you need.
            bundles.Add(new ScriptBundle("~/bundles/modernizr").Include(
                        "~/Scripts/modernizr-*"));

            bundles.Add(new ScriptBundle("~/bundles/bootstrap").Include(
                      "~/Scripts/bootstrap.js",
                      "~/Scripts/respond.js"));

            // Clear all items from the default ignore list to allow minified CSS and JavaScript files to be included in debug mode
            bundles.IgnoreList.Clear();

            // Add back the default ignore list rules sans the ones which affect minified files and debug mode
            bundles.IgnoreList.Ignore("*.intellisense.js");
            bundles.IgnoreList.Ignore("*-vsdoc.js");
            bundles.IgnoreList.Ignore("*.debug.js", OptimizationMode.WhenEnabled);

            // ==== Styles ====

            bundles.Add(new StyleBundle("~/Content/Mobile/Css").Include(
                        "~/Content/Mobile/MobileQuery.css",
                        "~/Content/Mobile/jquery.mobile.icons.min.css",
                        "~/Content/Mobile/jquery.mobile-1.4.5.min.css"
                        ));

            bundles.Add(new StyleBundle("~/Content/css").Include(
                        "~/Content/site.css",
                        "~/Content/bootstrap.css"
                        ));

            bundles.Add(new StyleBundle("~/Content/wijmo").Include(
                "~/Content/Query.css",
                        "~/Content/darktooltip.css",
                "~/Content/themes/aristo/jquery-wijmo.css",
                "~/Content/jquery.wijmo-complete.2.4.1.css",
                "~/Content/jquery.wijmo-open.3.20172.118.css",
                "~/Content/jquery.wijmo-pro.3.20172.118.css",
                        "~/Content/box36.css",
                        "~/Content/album-list.css"
                        ));

            bundles.Add(new StyleBundle("~/Content/themes/base/css").Include(
                        "~/Content/themes/base/jquery.ui.core.css",
                        "~/Content/themes/base/jquery.ui.resizable.css",
                        "~/Content/themes/base/jquery.ui.selectable.css",
                        "~/Content/themes/base/jquery.ui.accordion.css",
                        "~/Content/themes/base/jquery.ui.autocomplete.css",
                        "~/Content/themes/base/jquery.ui.button.css",
                        "~/Content/themes/base/jquery.ui.dialog.css",
                        "~/Content/themes/base/jquery.ui.slider.css",
                        "~/Content/themes/base/jquery.ui.tabs.css",
                        "~/Content/themes/base/jquery.ui.datepicker.css",
                        "~/Content/themes/base/jquery.ui.progressbar.css",
                        "~/Content/themes/base/jquery.ui.theme.css"));
        }
    }
}