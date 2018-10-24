using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;
using System.Web.Mvc.Html;
using System.Web.Routing;
using System.Web.Helpers;

namespace OpenData.Helpers
{

    public class clsPager
    {
        //clsPager是一個Class屬性如下:
        public int PageIndex { get; set; }

        //(一頁顯示筆數)
        public int PageSize { get; set; }

        //(全部資料筆數)
        public int ItemTotalCount { get; set; }   

        public int PageCount { get { return (int)Math.Ceiling((double)ItemTotalCount / PageSize); } }
    }

    public static class PagerExtension
    {
        //路徑:OpenData\Helpers\PagerHelpers.cs
        //產生 [上一頁][1][2]....[9][下一頁]語法
        //回傳MvcHtmlString
        public static MvcHtmlString PagerHelper(this HtmlHelper helper,clsPager clsPager)
        {

            //clsPager是一個Class屬性如下:
            //ItemTotalCount:3    (全部資料筆數)
            //PageCount:1         (總共幾個分頁)
            //PageIndex:1         (目前頁碼)
            //PageSize:10         (一頁顯示筆數)

            //strAction = “StaticPager”

            //dicHrefFormat架構如下:


            //如果dicHrefFormat是null,則new一個
            //if (dicHrefFormat == null)
            //{
            //    dicHrefFormat = new RouteValueDictionary();
            //}


            //if (!string.IsNullOrEmpty(strAction))
            //{
            //    //dicHrefFormat 如果沒有action key和value,則加入dicHrefFormat
            //    if (!dicHrefFormat.ContainsKey("action"))
            //    {
            //        //增加action key
            //        dicHrefFormat.Add("action", strAction);
            //    }
            //}


            int iCurPage = clsPager.PageIndex;      //目前分頁
            int iTotalPage = clsPager.PageCount;    //全部分頁           

            //object objButtonCSS = new { @class = "numbutton" };
            object objButtonCSS = new { @class = "" };
            object objPageCSS = null;

          

            ////==============================================================
            StringBuilder sb = new StringBuilder();

            //sb.Append("<div class=\"PagerCenter\">");

            sb.Append("<div class=\"text-center\">");
            sb.Append("<ul class=\"pagination\">");

            ////clsPager.ItemTotalCount (全部資料筆數)
            ////總筆數不需要加超連結
            //sb.Append(string.Format("共有{0}項結果", clsPager.ItemTotalCount));

            //sb.Append(string.Format("共有{0}項結果", clsPager.ItemTotalCount));

            sb.Append("<li><a>");
            sb.Append(string.Format("共有{0}項結果", clsPager.ItemTotalCount));
            sb.Append("</a></li>");
            //==================================================
            //[第一頁]和[上10頁]
            //(目前頁碼PageIndex - 4) 大於 1
            if (iCurPage - 4 > 1)
            {
                //增加class
                //objTitle = new { @class = "numbutton" };

                //[第一頁]:直接跳到分頁1
                sb.Append("<li>");
                sb.Append(funGenPageLink("第一頁", 1, helper, objButtonCSS));
                sb.Append("</li>");                

                // (全部筆數/10) 如果大於 10, 顯示[上10頁超連結]
                if (iTotalPage > 10)
                {
                    int intPreTenPage = 0;

                    //[目前分頁] - [10頁],如果大於等於1,表示前面頁數足夠
                    if (iCurPage - 10 >= 1)
                    {
                        intPreTenPage = iCurPage - 10;
                    }
                    else
                    {
                        //前面頁數不足10頁,上10頁設為[分頁1]
                        intPreTenPage = 1;
                    }

                    sb.Append("<li>");
                    sb.Append(funGenPageLink("上10頁", intPreTenPage, helper, objButtonCSS));
                    sb.Append("</li>");
                    
                }     
            }

            //==================================================
            // 目前頁數大於1,則顯示[上一頁]
            if (iCurPage > 1)
            {
                sb.Append("<li>");
                sb.Append(funGenPageLink("上一頁", iCurPage - 1, helper, objButtonCSS));
                sb.Append("</li>");                
            }


            ////[最左分頁] = [目前分頁] - [4頁]
            ////[最右分頁] = [目前分頁] + [4頁]
            ////[最左分頁] ..[目前分頁]..[最右分頁]  (等距概念)

            //下面是預設值(必要),後面程式為調整[最左分頁][最右分頁]
            int iLeftPage = iCurPage - 4;
            int iRightPage = iCurPage + 4;
            //==================================================
            //[目前分頁] - [4頁] 小於1
            //[最左分頁] = 1
            //[最右分頁] = [目前分頁] + [9頁]
            if (iCurPage - 4 < 1)
            {
                //[最左分頁]iLeftPage設為1, 因為不會有0或負數的分頁
                iLeftPage = 1;

                //分頁號: 1~9, 最多9個分頁號
                //PageCount: 1(總共幾個分頁)

                //[全部頁數]小於9
                if (iTotalPage < 9)
                {
                    //[右邊分頁] = 全部頁數
                    iRightPage = iTotalPage;
                }
                else
                {
                    //[右邊分頁] = 9, 最多一次顯示9頁
                    iRightPage = 9;
                }                
            }

            //==================================================
            //[最右分頁]大於[全部分頁]
            if (iCurPage + 4 > iTotalPage)
            {

                //[最右分頁]設為[全部分頁]
                iRightPage = iTotalPage;

                //==================================================  
                //[最左分頁]:往左9個分頁, 不足9個分頁時, 最左邊為1
                //[全部頁數 - 9]
                if ((iTotalPage - 9) < 1)
                {
                    //[最左分頁] = 1
                    iLeftPage = 1;
                }
                else
                {
                    //[最左分頁] = [全部頁數 - 9]
                    iLeftPage = iTotalPage - 9;
                }
            }

            //=====================================================
            //產生[最左分頁]至[最右分頁]
            for (int i = iLeftPage; i <= iRightPage; i++)
            {
                //目前頁數設定Css Class Name Current

                //[i變數值]=[目前分頁],設為作用中
                if (i == iCurPage)
                {
                    //作用中分頁,CSS                   
                    sb.Append("<li class=\"active\">");
                }
                else
                {
                    //非作用中分頁,CSS                   
                    sb.Append("<li>");
                }

                //分頁,加入超連結和呼叫js function               
                sb.Append(funGenPageLink(i.ToString(), i, helper, objPageCSS));
                sb.Append("</li>");
            }

            //=====================================================
            //[目前分頁]比[總分頁]小的話,則顯示[下一頁]按鈕
            if (iCurPage < iTotalPage)
            {
                sb.Append("<li>");
                sb.Append(funGenPageLink("下一頁", iCurPage + 1, helper, objButtonCSS));
                sb.Append("</li>");                
            }

            //=====================================================
            //[目前分頁 + 4]仍比[總分頁]小的話,則顯示[最後一頁]按鈕
            if (iCurPage + 4 < iTotalPage)
            {
                //[分頁按鈕]CSS
                //objTitle = new { @class = "numbutton" };

                sb.Append("<li>");
                sb.Append(funGenPageLink("最後一頁", iTotalPage, helper, objButtonCSS));
                sb.Append("</li>");
                

                //[全部分頁]大於[10頁],則顯示[下10頁]按鈕
                if (iTotalPage > 10)
                {
                    int iNextTenPage = 0;

                    //[目前分頁] + [10頁] 仍小於等於[總分頁數]
                    if (iCurPage + 10 <= iTotalPage)
                    {
                        ////[目前分頁] + [10頁] <= [總分頁數]
                        //[下10頁] = 目前分頁 + 10頁
                        iNextTenPage = iCurPage + 10;
                    }
                    else
                    {
                        //[目前分頁] + [10頁] > [總分頁數]
                        //[下10頁] = 總分頁數
                        iNextTenPage = iTotalPage;
                    }

                    sb.Append("<li>");
                    sb.Append(funGenPageLink("下10頁", iNextTenPage, helper, objButtonCSS));
                    sb.Append("</li>");
                   
                }
            }

            sb.Append("</ul>");
            sb.Append("</div>");

            //======================================================
            //sb.Append("<div class=\"center\">");
            //sb.Append("<ul class=\"pagination\">");

            //sb.Append("<li>");
            //sb.Append(funGenPageLink("1", 1, helper, objButtonCSS));
            //sb.Append("</li>");

            //sb.Append("<li class=\"active\">");
            //sb.Append(funGenPageLink("5", 5, helper, objButtonCSS));
            //sb.Append("</li>");

            //sb.Append("</ul>");
            //sb.Append("</div>");       


            //回傳MvcHtmlString字串
            return MvcHtmlString.Create(sb.ToString());
        }
      
        //分頁超連結
        private static string funGenPageLink(string strLinkText,
                                                  int intLinkPageIndex,
                                               HtmlHelper helper,                                                
                                               object objTitle)
        {
            //strLinkText 超連結要顯示的文字

            //Href參數 (這裡寫死,實際沒有用)
            var dicHref = new RouteValueDictionary();
            dicHref.Add("action", "funThisPageData");
            dicHref.Add("page", intLinkPageIndex);

            //Title參數
            var dicTitle = new RouteValueDictionary(objTitle);

            if (strLinkText == "上10頁" || strLinkText == "下10頁" 
             || strLinkText == "上一頁" || strLinkText == "下一頁"
             || strLinkText == "第一頁" || strLinkText == "最後一頁" 
             || strLinkText == "結果")
            {
                dicTitle.Add("title", strLinkText);
            }
            else
            {
                dicTitle.Add("title", string.Format(@"第{0}頁", intLinkPageIndex));
            }
                   

            //switch (strLinkText)
            //{
            //    case "上一頁":
            //        dicTitle.Add("title", strLinkText);
            //        break;
            //    case "第一頁":
            //        dicTitle.Add("title", "第一頁");
            //        break;    
            //    case "最後一頁":
            //        dicTitle.Add("title", "最後一頁");
            //        break;
            //    default:
            //        if (strLinkText.Contains("結果"))
            //        {
            //            dicTitle.Add("title", strLinkText);
            //        }
            //        else
            //        {
            //            dicTitle.Add("title", string.Format(@"第{0}頁", intLinkPageIndex));
            //        }

            //        break;
            //}

            //呼叫 funThisPageData('tableEngName & intLinkPageIndex')
            dicTitle.Add("onclick", "funThisPageData('" + dicHref["tableEngName"]
                      + "&" + intLinkPageIndex + "');return false");            

            //(超連結要顯示的文字, page="1" onclick="funThisPageData('table&pageindex');return false",dicTitle)
            //最後轉成字串並且回傳字串
            //helper.RouteLink("超連結的顯示文字","href參數","html參數(class,tilte(工具提示文字),onclick)")
            return helper.RouteLink(strLinkText, dicHref, dicTitle).ToString();
        }
    }
}