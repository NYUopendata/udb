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
            bundles.Add(new StyleBundle("~/static/js/Scripts/Jquery").Include(
               "~/static/js/Scripts/jquery-3.5.1.min.js",                     //JQuery
               "~/static/js/Scripts/jquery-ui-1.13.1.min.js",                   //JQuery UI
               "~/static/js/Scripts/bootstrap.min.js",
                "~/static/js/Scripts/jquery.validate",                           //驗證欄位使用
               "~/static/js/Scripts/jquery",                                    //驗證欄位使用
               "~/static/js/Scripts/messages_zh_TW"                             //驗證欄位使用訊息
                ));

            ///OpenData資訊公開Bootstrap Css樣式
            bundles.Add(new StyleBundle("~/Content/bootstrap").Include(
                 "~/static/css/Content/bootstrap.css",
                  "~/static/css/Content/bootstrap-theme.min.css"
                ));

            ///OpenData資訊公開Css樣式
            bundles.Add(new StyleBundle("~/static/css/Content/OpenDataCss").Include(
                  "~/static/css/Content/font-awesome.min.css",
                  "~/static/css/Content/OpenInfoStyle.css",
                  "~/static/css/Content/CustomizeBootstrap.css",
                  "~/static/css/Content/Query.css"
                ));

            //左右項目JavaScript
            bundles.Add(new ScriptBundle("~/bundles/JS_scrolltabs").Include(
                        "~/static/js/Scripts/mousewheel.js",
                        "~/static/js/Scripts/scrolltabs.js"));
            ///CardList
            bundles.Add(new ScriptBundle("~/bundles/CardList").Include(
                    "~/static/js/Scripts/CardList/DisplayCard.js"));

            //資訊公開,自行開發的JavaScript
            bundles.Add(new ScriptBundle("~/bundles/OpenInfo_JQuery").Include(
                        "~/static/js/Scripts/01_Form_JQuery.js"));

            //JS 外掛 (新版)
            bundles.Add(new ScriptBundle("~/bundles/JS_File").Include(
                       //2017/04/02
                       //必要JS檔案如下
                       //"~/Scripts/jquery-2.1.4.js",
                       "~/static/js/Scripts/jquery-3.5.1.min.js",                     //JQuery
                       "~/static/js/Scripts/jquery-ui-1.13.1.min.js",                   //JQuery UI
                       "~/static/js/Scripts/bootstrap.min.js",
                       //"~/Scripts/bootstrap-multiselect.js",                //[新版]下拉選單,新舊無法同時使用
                       // "~/Scripts/jquery.multiselect.js",                     //[舊版]下拉選單 (速度較快,無過濾功能)
                       //"~/Scripts/jquery.wijmo-open.all.3.20143.59.min.js",   //Wijmo Dialog (只能在jquery-2.1.4.js執行)
                       "~/static/js/Scripts/jquery.validate",                           //驗證欄位使用
                       "~/static/js/Scripts/jquery",                                    //驗證欄位使用
                       "~/static/js/Scripts/messages_zh_TW"                             //驗證欄位使用訊息
                       ));

            //CSS (新版)
            bundles.Add(new StyleBundle("~/Content/CSS_File").Include(
                      //2017/04/02
                      //必要CSS檔案如下
                      "~/static/css/Content/bootstrap.css",                      //放在01_New_CSS資料夾,filter的搜尋放大鏡和(X)圖示無法顯示.  使用bootstrap.min.css modal背景黑色無法呈現
                      "~/static/css/Content/bootstrap-theme.min.css",

                      /*"~/Content/bootstrap-multiselect.css",*/         //[新版]下拉選單,新舊無法同時使用
                                                                         //"~/Content/jquery.multiselect.css",            //[舊版]下拉選單CSS  (速度較快,無過濾功能)
                      "~/static/css/Content/font-awesome.min.css",              //放在01_New_CSS資料夾,會抓不到 font-awesome.min.css
                                                                                  //"~/Content/themes/aristo/jquery-wijmo.css",    //Wijmo Dialog(格式)
                                                                                  //"~/Content/jquery.wijmo-open.3.20143.59.css",  //Wijmo Dialog
                      "~/static/css/Content/OpenInfoStyle.css"                  //資訊公開自訂的CSS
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
                       "~/static/js/Scripts/jquery.validate*"));

            bundles.Add(new StyleBundle("~/bundles/Css/Jasny").Include(
                  "~/static/css/Content/bootstrap.css",
                  "~/static/css/Content/adminBootstrap/slidebar.css",
                  "~/static/css/Content/adminBootstrap/Css/test.css",
                  "~/static/css/Content/adminBootstrap/Css/Skins/_all-skins.min.css",
                  "~/static/css/Content/adminBootstrap/jasny-bootstrap.css",
                  "~/static/css/font-awesome/css/font-awesome.min.css",
                  "~/static/css/Ionicons/css/ionicons.min.css"
                  ));

            bundles.Add(new ScriptBundle("~/bundles/js/Jasny").Include(
                 "~/static/js/Scripts/bootstrap.js",
                 "~/static/js/Scripts/adminBootstrap/jasny-bootstrap.js",
                 "~/static/js/Scripts/jquery-3.5.1.js",
                 "~/static/js/Scripts/jquery-ui-1.12.1.js",
                     //"~/Scripts/jquery.validate.unobtrusive.js",
                     "~/static/js/Scripts/jquery.unobtrusive-ajax.js",
                 "~/static/js/Scripts/respond.js",
                   "~/static/js/Scripts/rpage.js",
                   "~/static/js/Scripts/jquery.validate.js",                           //驗證欄位使用
                                                                                          //"~/Scripts/jquery",                                    //驗證欄位使用
                   "~/static/js/Scripts/messages_zh_TW"                             //驗證欄位使用訊息
                       ));
        }
    }
}