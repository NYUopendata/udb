using Microsoft.Office.Interop.Excel;
using System.Web;
using System.Web.Optimization;

namespace OpenData
{
    public sealed  class BundleConfig
    {
        // 如需「搭配」的詳細資訊，請瀏覽 http://go.microsoft.com/fwlink/?LinkId=301862
        public static void RegisterBundles(BundleCollection bundles)
        {
            BundleTable.EnableOptimizations = false;
            
            /* ===============================
             * Bootstrap 5 + helpers（合併、安全）
             * =============================== */
            bundles.Add(new Bundle("~/bundles/bootstrap5").Include(
                "~/Static/udata/js/Scripts/bootstrap.bundle.min.js",
                "~/Static/udata/js/Scripts/bootstrap5-helpers.js"
            ));

            ///OpenData資料公開Jquery
            bundles.Add(new ScriptBundle("~/Static/udata/js/Scripts/Jquery").Include(
                "~/Static/udata/js/Scripts/jquery-3.7.1.min.js",
                "~/Static/udata/js/Scripts/jquery-ui-1.13.1.min.js",
                "~/Static/udata/js/Scripts/jquery.validate.min.js",
                "~/Static/udata/js/Scripts/messages_zh_TW.js"                         //驗證欄位使用訊息
                ));

            ///OpenData資訊公開Bootstrap Css樣式
            bundles.Add(new StyleBundle("~/Content/bootstrap").Include(
                 "~/Static/udata/css/bootstrap.css"
                ));

            ///OpenData資訊公開Css樣式
            bundles.Add(new StyleBundle("~/Static/udata/css/OpenDataCss").Include(
                  "~/Static/udata/css/OpenInfoStyle.css",
                  "~/Static/udata/css/CustomizeBootstrap.css",
                  "~/Static/udata/css/Query.css"
                ));
            
            //左右項目JavaScript
            bundles.Add(new ScriptBundle("~/bundles/JS_scrolltabs").Include(
                        "~/Static/udata/js/Scripts/mousewheel.js",
                        "~/Static/udata/js/Scripts/scrolltabs.js"));
            ///CardList
            bundles.Add(new ScriptBundle("~/bundles/CardList").Include(
                    "~/Static/udata/js/Scripts/CardList/DisplayCard.js"));

            //資訊公開,自行開發的JavaScript
            bundles.Add(new ScriptBundle("~/bundles/OpenInfo_JQuery").Include(
                        "~/Static/udata/js/Scripts/01_Form_JQuery.js"));

            //JS 外掛 (新版)
            bundles.Add(new ScriptBundle("~/bundles/JS_File").Include(
                        "~/Static/udata/js/Scripts/jquery-3.7.1.min.js",
                        "~/Static/udata/js/Scripts/jquery-ui-1.13.1.min.js",
                        "~/Static/udata/js/Scripts/jquery.validate.min.js",
                        "~/Static/udata/js/Scripts/messages_zh_TW.js"
                        ));


            //CSS (新版)
            bundles.Add(new StyleBundle("~/Content/CSS_File").Include(
                      //2017/04/02
                      //必要CSS檔案如下
                      "~/Static/udata/css/bootstrap.css",    //放在01_New_CSS資料夾,filter的搜尋放大鏡和(X)圖示無法顯示.  使用bootstrap.min.css modal背景黑色無法呈現
                      "~/Static/udata/css/bootstrap-glyphicons.css",
                      "~/Static/udata/css/OpenInfoStyle.css",    //資訊公開自訂的CSS
                      "~/Static/udata/css/all.min.css",
                      "~/Static/udata/css/fontawesome.min.css",
                      "~/Static/udata/css/regular.min.css",
                      "~/Static/udata/css/brands.min.css",
                      "~/Static/udata/css/solid.min.css"
                      ));

            bundles.Add(new ScriptBundle("~/bundles/jqueryval").Include(
                       "~/Static/udata/js/Scripts/jquery.validate*"));

            bundles.Add(new StyleBundle("~/bundles/Css/Jasny").Include(
                    "~/Static/udata/css/adminBootstrap/slidebar.css",
                    "~/Static/udata/css/adminBootstrap/Css/test.css",
                    "~/Static/udata/css/adminBootstrap/Css/Skins/_all-skins.min.css",
                    "~/Static/udata/css/adminBootstrap/jasny-bootstrap.css",
                    "~/Static/udata/css/Ionicons/css/ionicons.min.css"
                  ));

            bundles.Add(new ScriptBundle("~/bundles/js/Jasny").Include(
                "~/Static/udata/css/adminBootstrap/Js/app.js"
                ));

            // bootstrap-select (BS5 相容)
            bundles.Add(new StyleBundle("~/Content/bootstrap-select").Include(
                "~/Static/udata/css/Select/bootstrap-select.min.css"
            ));

            bundles.Add(new ScriptBundle("~/bundles/bootstrap-select").Include(
                "~/Static/udata/js/Scripts/Select/bootstrap-select.min.js",
                "~/Static/udata/js/Scripts/Select/bootstrap-select.defaults.zh-TW.js"
            ));
        }
    }
}