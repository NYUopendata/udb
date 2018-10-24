using System.Web;
using System.Web.Optimization;

namespace OpenData
{
    public class BundleConfig
    {
        // 如需「搭配」的詳細資訊，請瀏覽 http://go.microsoft.com/fwlink/?LinkId=301862
        public static void RegisterBundles(BundleCollection bundles)
        {
            //以前拿掉,就沒什麼影響
            //bundles.Add(new ScriptBundle("~/bundles/jquery").Include(
            //            "~/Scripts/jquery-{version}.js"));

            //2016/12/12 拿掉沒影響
            //bundles.Add(new ScriptBundle("~/bundles/jqueryval").Include(
            //            "~/Scripts/jquery.validate*"));

            // 使用開發版本的 Modernizr 進行開發並學習。然後，當您
            // 準備好實際執行時，請使用 http://modernizr.com 上的建置工具，只選擇您需要的測試。
            //bundles.Add(new ScriptBundle("~/bundles/modernizr").Include(
            //            "~/Scripts/modernizr-*"));

            ///OpenData資料公開Jquery
            bundles.Add(new StyleBundle("~/Scripts/Jquery").Include(
               "~/Scripts/jquery-3.3.1.min.js",                     //JQuery
               "~/Scripts/jquery-ui-1.12.1.min.js",                   //JQuery UI
               "~/Scripts/bootstrap.min.js",
                "~/Scripts/jquery.validate",                           //驗證欄位使用
               "~/Scripts/jquery",                                    //驗證欄位使用
               "~/Scripts/messages_zh_TW"                             //驗證欄位使用訊息
                ));

            ///OpenData資訊公開Bootstrap Css樣式
            bundles.Add(new StyleBundle("~/Content/bootstrap").Include(
                 "~/Content/bootstrap.css",
                  "~/Content/bootstrap-theme.min.css"
                ));

            ///OpenData資訊公開Css樣式
            bundles.Add(new StyleBundle("~/Content/OpenDataCss").Include(
                  "~/Content/font-awesome.min.css",
                  "~/Content/OpenInfoStyle.css",
                  "~/Content/CustomizeBootstrap.css",
                  "~/Content/Query.css"
                ));

            //左右項目JavaScript
            bundles.Add(new ScriptBundle("~/bundles/JS_scrolltabs").Include(
                        "~/Scripts/mousewheel.js",
                        "~/Scripts/scrolltabs.js"));
            ///CardList
            bundles.Add(new ScriptBundle("~/bundles/CardList").Include(
                    "~/Scripts/CardList/DisplayCard.js"));

            //資訊公開,自行開發的JavaScript
            bundles.Add(new ScriptBundle("~/bundles/OpenInfo_JQuery").Include(
                        "~/Scripts/01_Form_JQuery.js"));

            //JS 外掛 (新版)
            bundles.Add(new ScriptBundle("~/bundles/JS_File").Include(
                       //2017/04/02
                       //必要JS檔案如下
                       //"~/Scripts/jquery-2.1.4.js",
                       "~/Scripts/jquery-3.3.1.min.js",                     //JQuery
                       "~/Scripts/jquery-ui-1.12.1.min.js",                   //JQuery UI
                       "~/Scripts/bootstrap.min.js",
                       //"~/Scripts/bootstrap-multiselect.js",                //[新版]下拉選單,新舊無法同時使用
                       // "~/Scripts/jquery.multiselect.js",                     //[舊版]下拉選單 (速度較快,無過濾功能)
                       //"~/Scripts/jquery.wijmo-open.all.3.20143.59.min.js",   //Wijmo Dialog (只能在jquery-2.1.4.js執行)
                       "~/Scripts/jquery.validate",                           //驗證欄位使用
                       "~/Scripts/jquery",                                    //驗證欄位使用
                       "~/Scripts/messages_zh_TW"                             //驗證欄位使用訊息
                       ));

            //CSS (新版)
            bundles.Add(new StyleBundle("~/Content/CSS_File").Include(
                      //2017/04/02
                      //必要CSS檔案如下
                      "~/Content/bootstrap.css",                      //放在01_New_CSS資料夾,filter的搜尋放大鏡和(X)圖示無法顯示.  使用bootstrap.min.css modal背景黑色無法呈現
                      "~/Content/bootstrap-theme.min.css",

                      /*"~/Content/bootstrap-multiselect.css",*/         //[新版]下拉選單,新舊無法同時使用
                                                                         //"~/Content/jquery.multiselect.css",            //[舊版]下拉選單CSS  (速度較快,無過濾功能)
                      "~/Content/font-awesome.min.css",              //放在01_New_CSS資料夾,會抓不到 font-awesome.min.css
                                                                     //"~/Content/themes/aristo/jquery-wijmo.css",    //Wijmo Dialog(格式)
                                                                     //"~/Content/jquery.wijmo-open.3.20143.59.css",  //Wijmo Dialog
                      "~/Content/OpenInfoStyle.css"                  //資訊公開自訂的CSS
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
                       "~/Scripts/jquery.validate*"));

            bundles.Add(new StyleBundle("~/bundles/Css/Jasny").Include(
                  "~/Content/bootstrap.css",
                  "~/Content/adminBootstrap/slidebar.css",
                  "~/Content/adminBootstrap/Css/test.css",
                  "~/Content/adminBootstrap/Css/Skins/_all-skins.min.css",
                  "~/Content/adminBootstrap/jasny-bootstrap.css",
                  "~/bower_components/font-awesome/css/font-awesome.min.css",
                  "~/bower_components/Ionicons/css/ionicons.min.css"
                  ));

            bundles.Add(new ScriptBundle("~/bundles/js/Jasny").Include(
                 "~/Scripts/bootstrap.js",
                 "~/Scripts/adminBootstrap/jasny-bootstrap.js",
                 "~/Scripts/jquery-3.3.1.js",
                 "~/Scripts/jquery-ui-1.12.1.js",
                     //"~/Scripts/jquery.validate.unobtrusive.js",
                     "~/Scripts/jquery.unobtrusive-ajax.js",
                 "~/Scripts/respond.js",
                   "~/Scripts/rpage.js",
                   "~/Scripts/jquery.validate.js",                           //驗證欄位使用
                                                                             //"~/Scripts/jquery",                                    //驗證欄位使用
                   "~/Scripts/messages_zh_TW"                             //驗證欄位使用訊息
                       ));
            //JS 外掛(舊版)
            //bundles.Add(new ScriptBundle("~/bundles/JS_File").Include(
            //           //2016/12/12
            //           //必要
            //           //"~/Scripts/jquery-2.1.4.js",
            //           "~/Scripts/jquery-2.1.4.min.js",                       //JQuery
            //           "~/Scripts/jquery-ui-1.11.4.min.js",                   //JQuery UI
            //           "~/Scripts/jquery.wijmo-open.all.3.20143.59.min.js",   //Wijmo Dialog
            //           "~/Scripts/jquery.multiselect.js"                      //舊版下拉選單
            //            //==================================
            //            //沒用的wijmo
            //            //"~/Scripts/jquery.wijmo-pro.all.3.20143.59.js",
            //            //"~/Scripts/jquery.wijmo-complete.all.2.4.1.min.js",

            //           //"~/Scripts/bootstrap.min.js",
            //           //"~/Scripts/bootstrap-multiselect.js"

            //           ));

            ////CSS(舊版)
            //bundles.Add(new StyleBundle("~/Content/CSS_File").Include(
            //          //2016/12/2
            //          //必要
            //          "~/Content/DBsite.css",                        //舊版CSS
            //          "~/Content/jquery.multiselect.css",            //舊版多選下拉CSS
            //           "~/Content/themes/aristo/jquery-wijmo.css",
            //          "~/Content/jquery.wijmo-open.3.20143.59.css"   //Wijmo Dialog

            //          //打開bootstrap.css,就有RWD功能,但原本DBsite.css格式會跑掉
            //          //另外bootstrap.css和DBsite同時打開,RWD無法運作
            //          //"~/Content/bootstrap.css",
            //          //"~/Content/site.css",        引用它,畫面會整個跑掉
            //          //"~/Content/bootstrap-multiselect.css",
            //          //"~/Content/bootstrap.min.css",

            //          //2016/12/2 沒有用
            //          //"~/Content/Pager.css",

            //          //2016/12/2 沒用的wijmo
            //          //"~/Content/jquery.wijmo-pro.3.20143.59.css",
            //          //"~/Content/jquery.wijmo-complete.2.4.1.css",

            //          ));

            // 使用開發版本的 Modernizr 進行開發並學習。然後，當您
            // 準備好實際執行時，請使用 http://modernizr.com 上的建置工具，只選擇您需要的測試。
            //2016/12/2
            //bundles.Add(new ScriptBundle("~/bundles/modernizr").Include(
            //            "~/Scripts/modernizr-*"));

            //bootstrap for JS
            //2016/12/2
            //bundles.Add(new ScriptBundle("~/bundles/bootstrap").Include(
            //          //"~/Scripts/bootstrap.js",
            //          "~/Scripts/respond.js"      //2016/12/2沒有用
            //          ));
        }
    }
}