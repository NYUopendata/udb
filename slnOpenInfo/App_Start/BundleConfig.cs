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

            ///OpenData資料公開Jquery
            bundles.Add(new StyleBundle("~/Static/udata/js/Scripts/Jquery").Include(
               "~/Static/udata/js/Scripts/jquery-3.7.1.min.js",                     //JQuery
               "~/Static/udata/js/Scripts/jquery-ui-1.13.1.min.js",                   //JQuery UI
               "~/Static/udata/js/Scripts/bootstrap.min.js",
                "~/Static/udata/js/Scripts/jquery.validate",                           //驗證欄位使用
               "~/Static/udata/js/Scripts/jquery",                                    //驗證欄位使用
               "~/Static/udata/js/Scripts/messages_zh_TW"                             //驗證欄位使用訊息
                ));

            ///OpenData資訊公開Bootstrap Css樣式
            bundles.Add(new StyleBundle("~/Content/bootstrap").Include(
                 "~/Static/udata/css/bootstrap.css",
                  "~/Static/udata/css/bootstrap-theme.min.css"
                ));

            ///OpenData資訊公開Css樣式
            bundles.Add(new StyleBundle("~/Static/udata/css/OpenDataCss").Include(
                  "~/Static/udata/css/font-awesome.min.css",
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
                       //2017/04/02
                       //必要JS檔案如下
                       //"~/Scripts/jquery-2.1.4.js",
                       "~/Static/udata/js/Scripts/jquery-3.7.1.min.js",                     //JQuery
                       "~/Static/udata/js/Scripts/jquery-ui-1.13.1.min.js",                   //JQuery UI
                       "~/Static/udata/js/Scripts/bootstrap.min.js",
                       //"~/Scripts/bootstrap-multiselect.js",                //[新版]下拉選單,新舊無法同時使用
                       // "~/Scripts/jquery.multiselect.js",                     //[舊版]下拉選單 (速度較快,無過濾功能)
                       //"~/Scripts/jquery.wijmo-open.all.3.20143.59.min.js",   //Wijmo Dialog (只能在jquery-2.1.4.js執行)
                       "~/Static/udata/js/Scripts/jquery.validate",                           //驗證欄位使用
                       "~/Static/udata/js/Scripts/jquery",                                    //驗證欄位使用
                       "~/Static/udata/js/Scripts/messages_zh_TW"                             //驗證欄位使用訊息
                       ));

            //CSS (新版)
            bundles.Add(new StyleBundle("~/Content/CSS_File").Include(
                      //2017/04/02
                      //必要CSS檔案如下
                      "~/Static/udata/css/bootstrap.css",                      //放在01_New_CSS資料夾,filter的搜尋放大鏡和(X)圖示無法顯示.  使用bootstrap.min.css modal背景黑色無法呈現
                      "~/Static/udata/css/bootstrap-theme.min.css",

                      /*"~/Content/bootstrap-multiselect.css",*/         //[新版]下拉選單,新舊無法同時使用
                                                                         //"~/Content/jquery.multiselect.css",            //[舊版]下拉選單CSS  (速度較快,無過濾功能)
                      "~/Static/udata/css/font-awesome.min.css",              //放在01_New_CSS資料夾,會抓不到 font-awesome.min.css
                                                                                  //"~/Content/themes/aristo/jquery-wijmo.css",    //Wijmo Dialog(格式)
                                                                                  //"~/Content/jquery.wijmo-open.3.20143.59.css",  //Wijmo Dialog
                      "~/Static/udata/css/OpenInfoStyle.css"                  //資訊公開自訂的CSS
                      /*"~/Content/Org.css"*/                        //網站導覽CSS

                      //打開bootstrap.css,就有RWD功能,但原本DBsite.css格式會跑掉
                      //另外bootstrap.css和DBsite同時打開,RWD無法運作
                      //"~/Content/bootstrap.css",
                      //"~/Content/site.css",        引用它,畫面會整個跑掉
                      //"~/Content/bootstrap-multiselect.css",
                      //"~/Content/bootstrap.min.css",

                      //2016/12/2 沒有用
                      //"~/Content/Pager.css",

                      //2016/12/2 沒用的wijmo
                      //"~/Content/jquery.wijmo-pro.3.20143.59.css",
                      //"~/Content/jquery.wijmo-complete.2.4.1.css",

                      ));

            bundles.Add(new ScriptBundle("~/bundles/jqueryval").Include(
                       "~/Static/udata/js/Scripts/jquery.validate*"));

            bundles.Add(new StyleBundle("~/bundles/Css/Jasny").Include(
                  "~/Static/udata/css/bootstrap.css",
                  "~/Static/udata/css/adminBootstrap/slidebar.css",
                  "~/Static/udata/css/adminBootstrap/Css/test.css",
                  "~/Static/udata/css/adminBootstrap/Css/Skins/_all-skins.min.css",
                  "~/Static/udata/css/adminBootstrap/jasny-bootstrap.css",
                  "~/Static/udata/css/font-awesome.min.css",
                  "~/Static/udata/css/Ionicons/css/ionicons.min.css"
                  ));

            bundles.Add(new ScriptBundle("~/bundles/js/Jasny").Include(
                 "~/Static/udata/js/Scripts/bootstrap.js",
                 "~/Static/udata/js/Scripts/adminBootstrap/jasny-bootstrap.js",
                 "~/Static/udata/js/Scripts/jquery-3.7.1.js",
                 "~/Static/udata/js/Scripts/jquery-ui-1.12.1.js",
                     //"~/Scripts/jquery.validate.unobtrusive.js",
                     "~/Static/udata/js/Scripts/jquery.unobtrusive-ajax.js",
                 "~/Static/udata/js/Scripts/respond.js",
                   "~/Static/udata/js/Scripts/rpage.js",
                   "~/Static/udata/js/Scripts/jquery.validate.js",                           //驗證欄位使用
                                                                                          //"~/Scripts/jquery",                                    //驗證欄位使用
                   "~/Static/udata/js/Scripts/messages_zh_TW"                             //驗證欄位使用訊息
                       ));
        }
    }
}