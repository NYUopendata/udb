using IP_Web.HtmlHelp;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace IP_Web.Models
{
    public class MenuModel
    {
        public string UserKey { get; set; }

        private static MenuModel Menu;

        public static MenuModel ActiveucMenu
        {
            get
            {
                if (Menu == null)
                {
                    Menu = new MenuModel();
                }
                return Menu;
            }
        }

        public MenuModel(string ClientUserKey)
            : this()
        {
            UserKey = ClientUserKey;
        }

        public MenuModel()
        {
            UserKey = string.Empty;
        }

        public DataTable GetAllFunction(string USER_ID)
        {
            string Sql = string.Format(@"SELECT F.*,F1.FUNCTION_NAME AS FATHER_FUNCTION_NAME
,U.USER_NAME AS TRX_USER_NAME
,SL.DATA_NAME AS FUNCTION_TYPE_NAME
,SL1.DATA_NAME AS ROOT_TYPE_NAME
FROM SYS_RPT_USER U
LEFT JOIN SYS_RPT_USER_USER_GROUP UUG ON UUG.USER_KEY=U.USER_KEY
LEFT JOIN SYS_RPT_USER_GROUP UG ON UUG.USER_GROUP_KEY=UG.USER_GROUP_KEY
LEFT JOIN SYS_RPT_USER_GROUP_FUNCTION UUGF ON UG.USER_GROUP_KEY =UUGF.USER_GROUP_KEY
LEFT JOIN SYS_RPT_FUNCTION F ON UUGF.FUNCTION_KEY=F.FUNCTION_KEY
LEFT JOIN SYS_RPT_FUNCTION F1 ON F.FATHER_FUNCTION_KEY=F1.FUNCTION_KEY
LEFT JOIN SSYS_COMBOBOX_LIST SL ON F.FUNCTION_TYPE=SL.DATA_ID AND SL.DATA_TYPE='FUNCTION_TYPE'
LEFT JOIN SSYS_COMBOBOX_LIST SL1 ON F.ROOT_TYPE=SL1.DATA_ID AND SL1.DATA_TYPE='ROOT_TYPE'
WHERE U.USER_ID='{0}' AND U.ACTIVE='Y' AND F.ACTIVE='Y'
ORDER BY F.SEQUENCE
", USER_ID);
            ConnDB objconn = new ConnDB();
            DataTable obj = objconn.GetDataReader(Sql, "");
            return obj;
        }

        public List<MenuList> CreateMenu(string WebSite_Type)
        {
            List<MenuList> TotalMenu = new List<MenuList>();
            DataTable obj = GetAllFunction(WebSite_Type);
            List<RptFunction> FunList = QueryModelHelper<RptFunction>.GetModel(new RptFunction(), obj);
            foreach (RptFunction Fun in FunList)
            {
                if (Fun.ROOT_TYPE == "ROOT" && string.IsNullOrEmpty(Fun.FATHER_FUNCTION_KEY))
                {
                    MenuList Main = new MenuList();
                    Main.MenuItem.Text = Fun.FUNCTION_NAME;
                    Main.MenuItem.ControllerName = Fun.CONTROLLER;
                    Main.MenuItem.ActionName = Fun.ACTION;
                    FindChildList(Fun.FUNCTION_KEY, obj, ref Main);
                    TotalMenu.Add(Main);
                }
            }
            return TotalMenu;
        }

        public void FindChildList(string FatherKey, DataTable AllFunList, ref MenuList MainMenu)
        {
            DataRow[] drlist = AllFunList.Select(string.Format("FATHER_FUNCTION_KEY='{0}'", FatherKey));
            IQueryable<RptFunction> query = QueryModelHelper<RptFunction>.GetQueryable(new RptFunction(), AllFunList);
            List<RptFunction> RptList = query.Where(r => r.FATHER_FUNCTION_KEY == FatherKey).ToList();
            List<MvcMenuItem> ChildList = new List<MvcMenuItem>();
            foreach (RptFunction Rpt in RptList)
            {
                MvcMenuItem MenuItem = new MvcMenuItem();
                MenuItem.Text = Rpt.FUNCTION_NAME;
                MenuItem.ControllerName = Rpt.CONTROLLER;
                MenuItem.ActionName = Rpt.ACTION;
                if (Rpt.ROOT_TYPE == "ROOT")
                {
                    FindChildListC(Rpt.FUNCTION_KEY, AllFunList, ref MenuItem);
                }
                MainMenu.ChildList.Add(MenuItem);
            }
        }

        public void FindChildListC(string FatherKey, DataTable AllFunList, ref MvcMenuItem MainMenu)
        {
            DataRow[] drlist = AllFunList.Select(string.Format("FATHER_FUNCTION_KEY='{0}'", FatherKey));
            IQueryable<RptFunction> query = QueryModelHelper<RptFunction>.GetQueryable(new RptFunction(), AllFunList);
            List<RptFunction> RptList = query.Where(r => r.FATHER_FUNCTION_KEY == FatherKey).ToList();
            List<MvcMenuItem> ChildList = new List<MvcMenuItem>();
            foreach (RptFunction Rpt in RptList)
            {
                MvcMenuItem MenuItem = new MvcMenuItem();
                MenuItem.Text = Rpt.FUNCTION_NAME;
                MenuItem.ControllerName = Rpt.CONTROLLER;
                MenuItem.ActionName = Rpt.ACTION;
                MainMenu.ChildList.Add(MenuItem);
            }
        }
    }
}