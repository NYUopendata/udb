using IP_Web.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Web.Mvc;

namespace IP_Web.Controllers
{
    [CreateMenu]
    [CheckSessionFilterAttribute]
    public class BaseFormController : BaseController
    {
        public const int OrgPageSize = 10;
        private BaseForm FrmBaseForm;
        private BaseFormEdit FrmBaseFormEdit;

        public BaseFormController()
        {
            FrmBaseForm = new BaseForm();
        }

        #region 分頁功能

        private void UpdatePagerViewData(int totalPages, int totalRows, int currentPage, int pageSize)
        {
            ViewData["pagerStats"] = GenPagerStats(totalRows, currentPage, pageSize);

            if (totalPages == 1)
            {
                ViewData["isPagerVisible"] = false;
                return;
            }

            int lastPage = totalPages;

            ViewData["isPagerVisible"] = true;
            ViewData["currentPage"] = currentPage;
            ViewData["totalPages"] = totalPages;

            if (currentPage == 1)
            {
                ViewData["isFirstPage"] = true;
            }
            else
            {
                ViewData["isFirstPage"] = false;
                ViewData["previousPage"] = currentPage - 1;
            }

            if (currentPage == lastPage)
            {
                ViewData["isLastPage"] = true;
            }
            else
            {
                ViewData["isLastPage"] = false;

                ViewData["nextPage"] = currentPage + 1;
                ViewData["lastPage"] = lastPage;
            }
        }

        private string GenPagerStats(int totalRows, int currentPage, int pageSize)
        {
            int firstRow = (currentPage - 1) * pageSize + 1;
            int lastRow = Math.Min(firstRow + pageSize - 1, totalRows);

            string stats;
            if (firstRow == lastRow)
                stats = "第 " + firstRow + " 筆  總筆數：" + totalRows;
            else
                stats = "第 " + firstRow + "-" + lastRow + " 筆 總筆數：" + totalRows;

            return stats;
        }

        public static SelectList PageSizeSelectList()
        {
            var pageSizes = new List<string> { "1", "2", "5", "10", "100" };
            return new SelectList(pageSizes, "Value");
        }

        #endregion 分頁功能

        #region 使用者設定

        [Authorize]
        [AcceptVerbs(HttpVerbs.Get)]
        public ActionResult RptUser()
        {
            int currentPage = 1;
            int pageSize = OrgPageSize;

            ViewData["currentPage"] = currentPage;
            ViewData["pageSize"] = pageSize;

            return RptUser(currentPage, pageSize, null);
        }

        [Authorize]
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult RptUser(int currentPage, int pageSize, string gridAction)
        {
            ViewData["Title"] = "使用者設定";
            FrmBaseForm = UserData();
            IQueryable<RptUser> query = QueryModelHelper<RptUser>.GetQueryable(new RptUser(), FrmBaseForm.tableBase.MasterTable);
            int totalRows = query.Count();
            if (totalRows == 0)
                return View(new List<RptUser>());

            int totalPages = (int)Math.Round((double)totalRows / (double)pageSize);
            if (totalPages != 1)
            {
                //paging
                query = query.Skip((currentPage - 1) * pageSize)
                                .Take(pageSize);
            }
            UpdatePagerViewData(totalPages, totalRows, currentPage, pageSize);
            List<RptUser> o = query.ToList();
            return View(o);
        }

        [Authorize]
        public BaseForm UserData()
        {
            FrmBaseForm.SQLMasterQuery = @"SELECT *
FROM SYS_RPT_USER U
WHERE ACTIVE='Y'";
            FrmBaseForm.SQLLogQuery = @"SELECT *
FROM SYS_RPT_USER U
WHERE ACTIVE='Y'";
            FrmBaseForm.SQLHideDataQuery = @"SELECT *
FROM SYS_RPT_USER U
WHERE ACTIVE='N'";
            FrmBaseForm.MasterSQLConst = @"ORDER BY USER_ID";
            FrmBaseForm.LogSQLConst = @"ORDER BY TRX_DATE DESC";
            FrmBaseForm.MasterKeyColumnName = @"USER_KEY";
            FrmBaseForm.MasterSerialKeyColumnName = @"USER_SERIAL_KEY";
            FrmBaseForm.MasterTableName = "SYS_RPT_USER";
            FrmBaseForm.LogTableName = "SYS_RPT_USER_LOG";
            FrmBaseForm.ShowFilter = "N";
            FrmBaseForm.EditForm = "_UserEdit";
            FrmBaseForm.MasterForm = "UserList";
            FrmBaseForm.Load();

            return FrmBaseForm;
        }

        [Authorize]
        public ActionResult Modify(string Key)
        {
            FrmBaseForm = UserData();
            FrmBaseForm.CurrentRowKey = Key;
            FrmBaseFormEdit = new BaseFormEdit();
            FrmBaseFormEdit.CurrentFormMode = IP_Web.Models.BaseForm.FormMode.Modify;
            RptUser user = QueryModelHelper<RptUser>.GetModel(new RptUser(), FrmBaseForm.GetCurrentRow());
            user.FormMode = IP_Web.Models.BaseForm.FormMode.Modify;
            if (Request != null && Request.IsAjaxRequest())
            {
                return PartialView("_UserEdit", user);
            }
            return View("BaseEdit", user);
        }

        [Authorize]
        public ActionResult AddNew()
        {
            FrmBaseForm = UserData();
            FrmBaseForm.CurrentRowKey = string.Empty;
            RptUser user = QueryModelHelper<RptUser>.GetModel(new RptUser(), FrmBaseForm.tableBase.MasterTable.NewRow());
            user.FormMode = IP_Web.Models.BaseForm.FormMode.AddNew;
            if (Request != null && Request.IsAjaxRequest())
            {
                FrmBaseForm = UserData();
                return PartialView("_UserEdit", user);
            }

            return View("BaseEdit", user);
        }

        [Authorize]
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult FrmUserEdit(RptUser Model)
        {
            DataTable dtMaster;
            RandomPassword PassWord = new RandomPassword();
            string key = PassWord.GetRandomPassword(8);
            UnicodeEncoding ucode = new UnicodeEncoding();
            switch (Model.FormMode)
            {
                case IP_Web.Models.BaseForm.FormMode.AddNew:
                    DataSet dsAdd = Client.ActiveucClient.GetDataSet(string.Format(@"SELECT * FROM SYS_RPT_USER WHERE 1=1"), "SYS_RPT_USER");
                    dtMaster = dsAdd.Tables[0];
                    DataRow drNew = dtMaster.NewRow();
                    drNew["USER_KEY"] = Client.ActiveucClient.GetSysKey("SEQ_RPT", 1)[0];
                    drNew["USER_SERIAL_KEY"] = 1;
                    drNew["USER_ID"] = Model.USER_ID;
                    drNew["USER_NAME"] = Model.USER_NAME;
                    drNew["JOB_TITLE"] = Model.JOB_TITLE;
                    drNew["PASSWORD"] = key;
                    drNew["FIRST_TIME"] = "Y";
                    drNew["E_MAIL"] = Model.E_MAIL;
                    drNew["IP_ADR"] = Model.IP_ADR;
                    drNew["TELEPHONE"] = Model.TELEPHONE;
                    drNew["EXTENSION"] = Model.EXTENSION;
                    drNew["MOBILE_PHONE"] = Model.MOBILE_PHONE;
                    drNew["ACTIVE"] = "Y";
                    drNew["TRX_DATE"] = Client.ActiveucClient.GetSysDateTime();
                    drNew["TRX_USER_KEY"] = "000000000001";
                    drNew["TRX_USER_SERIAL_KEY"] = 1;
                    dtMaster.Rows.Add(drNew);
                    Client.ActiveucClient.UpdateDataSet(dsAdd);
                    break;

                case IP_Web.Models.BaseForm.FormMode.Modify:
                    DataSet ds = Client.ActiveucClient.GetDataSet(string.Format(@"SELECT * FROM SYS_RPT_USER WHERE USER_KEY='{0}'", Model.USER_KEY), "SYS_RPT_USER");
                    dtMaster = ds.Tables[0];
                    DataRow dr = dtMaster.Rows[0];
                    dr["USER_SERIAL_KEY"] = int.Parse(dr["USER_SERIAL_KEY"].ToString()) + 1;
                    dr["USER_NAME"] = Model.USER_NAME;
                    dr["JOB_TITLE"] = Model.JOB_TITLE;
                    dr["PASSWORD"] = Model.PASSWORD;
                    dr["E_MAIL"] = Model.E_MAIL;
                    dr["TELEPHONE"] = Model.TELEPHONE;
                    dr["EXTENSION"] = Model.EXTENSION;
                    dr["MOBILE_PHONE"] = Model.MOBILE_PHONE;
                    dr["ACTIVE"] = "Y";
                    dr["TRX_DATE"] = Client.ActiveucClient.GetSysDateTime();
                    dr["TRX_USER_KEY"] = Model.TRX_USER_KEY;
                    dr["TRX_USER_SERIAL_KEY"] = Model.TRX_USER_SERIAL_KEY;
                    dtMaster.Rows[0].EndEdit();
                    Client.ActiveucClient.UpdateDataSet(ds);
                    break;
            }

            StringBuilder errorMessage = null;
            try
            {
                TempData["message"] = "<div style='color:blue; font-weight: bold'>Updated book information.</div><br/>";
            }
            catch (Exception exp)
            {
                errorMessage = new StringBuilder(200);
                errorMessage.AppendFormat("<div class=\"validation-summary-errors\">Server Error: {0}</div><br/>", exp.GetBaseException().Message);
                TempData["message"] = errorMessage.ToString();
            }

            ContactUs view = new ContactUs();
            view.Name = Model.USER_NAME.Substring(1, 2);
            view.JobTitle = Model.USER_NAME.Substring(0, 1) + Model.JOB_TITLE;
            view.Subject = "如何重設你的高等教育校務資訊整合平台密碼";
            view.Account = Model.USER_ID;
            view.PassWord = key;
            view.Email = Model.E_MAIL;
            try
            {
                INotificationService notificationService = new EmailNotificationService(new EmailNotification(view));
                notificationService.Send("Reg");
            }
            catch (NotificationException ex)
            {
            }
            if (Request.IsAjaxRequest())
            {
                return PartialView("BookList", Model);
            }
            else
            {
                return RedirectToAction("BaseForm");
            }
        }

        private string GetEmail(string Name)
        {
            string Email = string.Empty;
            string Sql = string.Format(@"SELECT E_MAIL FROM SYS_RPT_USER WHERE USER_NAME='{0}'", Name);
            DataTable dt = Client.ActiveucClient.GetDataReader(Sql, "");
            if (dt.Rows.Count > 0)
                Email = dt.Rows[0]["E_MAIL"].ToString();
            return Email;
        }

        #endregion 使用者設定

        #region 使用者群組設定

        [Authorize]
        [AcceptVerbs(HttpVerbs.Get)]
        public ActionResult UserGroup()
        {
            ViewData["Title"] = "使用者群組設定";
            int currentPage = 1;
            int pageSize = OrgPageSize;

            ViewData["currentPage"] = currentPage;
            ViewData["pageSize"] = pageSize;
            return UserGroup(currentPage, pageSize, null);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult UserGroup(int currentPage, int pageSize, string gridAction)
        {
            FrmBaseForm = UserGroupData();
            IQueryable<RptGroup> query = QueryModelHelper<RptGroup>.GetQueryable(new RptGroup(), FrmBaseForm.tableBase.MasterTable);
            int totalRows = query.Count();
            if (totalRows == 0)
                return View(new List<RptGroup>());

            int totalPages = (int)Math.Ceiling((double)totalRows / (double)pageSize);
            if (totalPages < 1) totalPages = 1;
            if (totalPages != 1)
            {
                //paging
                query = query.Skip((currentPage - 1) * pageSize)
                                .Take(pageSize);
            }
            UpdatePagerViewData(totalPages, totalRows, currentPage, pageSize);
            List<RptGroup> o = query.ToList();
            return View(o);
        }

        [Authorize]
        public ActionResult UserGroupAddNew()
        {
            FrmBaseForm = UserGroupData();
            FrmBaseForm.CurrentRowKey = string.Empty;
            RptGroup userGroup = QueryModelHelper<RptGroup>.GetModel(new RptGroup(), FrmBaseForm.tableBase.MasterTable.NewRow());
            userGroup.FormMode = IP_Web.Models.BaseForm.FormMode.AddNew;
            if (Request != null && Request.IsAjaxRequest())
            {
                return PartialView("_UserGroupEdit", userGroup);
            }

            return View("UserGroupEdit", userGroup);
        }

        [Authorize]
        public ActionResult UserGroupModify(string Key)
        {
            FrmBaseForm = UserGroupData();
            FrmBaseForm.CurrentRowKey = Key;
            FrmBaseFormEdit = new BaseFormEdit();
            FrmBaseFormEdit.CurrentFormMode = IP_Web.Models.BaseForm.FormMode.Modify;
            RptGroup userGroup = QueryModelHelper<RptGroup>.GetModel(new RptGroup(), FrmBaseForm.GetCurrentRow());
            userGroup.FormMode = IP_Web.Models.BaseForm.FormMode.Modify;
            if (Request != null && Request.IsAjaxRequest())
            {
                return PartialView("_UserGroupEdit", userGroup);
            }
            return View("UserGroupEdit", userGroup);
        }

        [Authorize]
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult UserGroupSave(RptGroup Model)
        {
            DataTable dtMaster;
            switch (Model.FormMode)
            {
                case IP_Web.Models.BaseForm.FormMode.AddNew:
                    DataSet dsAdd = Client.ActiveucClient.GetDataSet(string.Format(@"SELECT * FROM SYS_RPT_USER_GROUP WHERE 1=1"), "SYS_RPT_USER_GROUP");
                    dtMaster = dsAdd.Tables[0];
                    DataRow drNew = dtMaster.NewRow();
                    drNew["USER_GROUP_KEY"] = Client.ActiveucClient.GetSysKey("SEQ_RPT", 1)[0];
                    drNew["USER_GROUP_SERIAL_KEY"] = 1;
                    drNew["USER_GROUP_ID"] = Model.USER_GROUP_ID;
                    drNew["USER_GROUP_NAME"] = Model.USER_GROUP_NAME;
                    drNew["USER_GROUP_DESC"] = Model.USER_GROUP_DESC;
                    drNew["ACTIVE"] = "Y";
                    drNew["TRX_DATE"] = Client.ActiveucClient.GetSysDateTime();
                    drNew["TRX_USER_KEY"] = "000000000001";
                    drNew["TRX_USER_SERIAL_KEY"] = 1;
                    dtMaster.Rows.Add(drNew);
                    Client.ActiveucClient.UpdateDataSet(dsAdd);
                    break;

                case IP_Web.Models.BaseForm.FormMode.Modify:
                    DataSet ds = Client.ActiveucClient.GetDataSet(string.Format(@"SELECT * FROM SYS_RPT_USER_GROUP WHERE USER_GROUP_KEY='{0}'", Model.USER_GROUP_KEY), "SYS_RPT_USER_GROUP");
                    dtMaster = ds.Tables[0];
                    DataRow dr = dtMaster.Rows[0];
                    dr["USER_GROUP_SERIAL_KEY"] = int.Parse(dr["USER_GROUP_SERIAL_KEY"].ToString()) + 1;
                    dr["USER_GROUP_ID"] = Model.USER_GROUP_ID;
                    dr["USER_GROUP_NAME"] = Model.USER_GROUP_NAME;
                    dr["USER_GROUP_DESC"] = Model.USER_GROUP_DESC;
                    dr["ACTIVE"] = "Y";
                    dr["TRX_DATE"] = Client.ActiveucClient.GetSysDateTime();
                    dr["TRX_USER_KEY"] = Model.TRX_USER_KEY;
                    dr["TRX_USER_SERIAL_KEY"] = Model.TRX_USER_SERIAL_KEY;
                    dtMaster.Rows[0].EndEdit();
                    Client.ActiveucClient.UpdateDataSet(ds);
                    break;
            }

            StringBuilder errorMessage = null;
            try
            {
                TempData["message"] = "<div style='color:blue; font-weight: bold'>Updated book information.</div><br/>";
            }
            catch (Exception exp)
            {
                errorMessage = new StringBuilder(200);
                errorMessage.AppendFormat("<div class=\"validation-summary-errors\">Server Error: {0}</div><br/>", exp.GetBaseException().Message);
                TempData["message"] = errorMessage.ToString();
            }

            if (Request.IsAjaxRequest())
            {
                return PartialView("UserGroupList", Model);
            }
            else
            {
                return RedirectToAction("UserGroup");
            }
        }

        [Authorize]
        public BaseForm UserGroupData()
        {
            FrmBaseForm.SQLMasterQuery = @"SELECT UG.*,U.USER_NAME AS TRX_USER_NAME
FROM SYS_RPT_USER_GROUP UG
LEFT JOIN SYS_RPT_USER U ON UG.TRX_USER_KEY=U.USER_KEY
WHERE UG.ACTIVE ='Y'";
            FrmBaseForm.SQLLogQuery = @"SELECT UG.*,U.USER_NAME AS TRX_USER_NAME
FROM SYS_RPT_USER_GROUP UG
LEFT JOIN SYS_RPT_USER U ON UG.TRX_USER_KEY=U.USER_KEY
WHERE UG.ACTIVE ='Y'";
            FrmBaseForm.SQLHideDataQuery = @"SELECT UG.*,U.USER_NAME AS TRX_USER_NAME
FROM SYS_RPT_USER_GROUP UG
LEFT JOIN SYS_RPT_USER U ON UG.TRX_USER_KEY=U.USER_KEY
WHERE UG.ACTIVE ='N'";
            FrmBaseForm.MasterSQLConst = @"ORDER BY USER_GROUP_ID";
            FrmBaseForm.LogSQLConst = @"ORDER BY TRX_DATE DESC";
            FrmBaseForm.MasterKeyColumnName = @"USER_GROUP_KEY";
            FrmBaseForm.MasterSerialKeyColumnName = @"USER_GROUP_SERIAL_KEY";
            FrmBaseForm.MasterTableName = "SYS_RPT_USER_GROUP";
            FrmBaseForm.LogTableName = "SYS_RPT_USER_GROUP_LOG";
            FrmBaseForm.ShowFilter = "N";
            FrmBaseForm.EditForm = "_UserGroupEdit";
            FrmBaseForm.MasterForm = "UserGroupList";
            FrmBaseForm.Load();
            return FrmBaseForm;
        }

        #endregion 使用者群組設定

        #region 使用者對應使用者群組設定

        [Authorize]
        [AcceptVerbs(HttpVerbs.Get)]
        public ActionResult UserGroupSetting(string Key)
        {
            ViewData["Title"] = "使用者對應使用者群組設定";
            int currentPage = 1;
            int pageSize = OrgPageSize;

            ViewData["currentPage"] = currentPage;
            ViewData["pageSize"] = pageSize;
            return UserGroupSetting(currentPage, pageSize, null, Key);
        }

        [Authorize]
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult UserGroupSetting(int currentPage, int pageSize, string gridAction, string Key)
        {
            FrmBaseForm = UserGroupData();
            IQueryable<RptGroup> query = QueryModelHelper<RptGroup>.GetQueryable(new RptGroup(), FrmBaseForm.tableBase.MasterTable);
            int totalRows = query.Count();
            if (totalRows == 0)
                return View(new List<RptGroup>());

            int totalPages = (int)Math.Ceiling((double)totalRows / (double)pageSize);
            if (totalPages != 1)
            {
                //paging
                query = query.Skip((currentPage - 1) * pageSize)
                                .Take(pageSize);
            }
            UpdatePagerViewData(totalPages, totalRows, currentPage, pageSize);
            List<RptGroup> o = query.ToList();
            UserUserGroup ViewModel = new UserUserGroup();
            ViewModel.UserGroup = query;
            ViewModel.User = GetUser(Key);
            return View(ViewModel);
        }

        private List<RptUser> GetUser(string UserGroupKey)
        {
            string Sql = string.Format(@"
SELECT U.*,UUG.USER_GROUP_KEY,U1.USER_NAME AS TRX_USER_NAME
FROM SYS_RPT_USER_USER_GROUP UUG
LEFT JOIN SYS_RPT_USER U ON UUG.USER_KEY=U.USER_KEY
LEFT JOIN SYS_RPT_USER U1 ON UUG.TRX_USER_KEY=U1.USER_KEY
WHERE UUG.USER_GROUP_KEY='{0}'
", UserGroupKey);
            DataTable dtUser = Client.ActiveucClient.GetDataReader(Sql);
            List<RptUser> UserList = QueryModelHelper<RptUser>.GetModel(new RptUser(), dtUser);
            return UserList;
        }

        [Authorize]
        public ActionResult UserGroupSettingAddNew()
        {
            FrmBaseForm = UserGroupSetData();
            FrmBaseForm.CurrentRowKey = string.Empty;
            RptUserGroup Function = QueryModelHelper<RptUserGroup>.GetModel(new RptUserGroup(), FrmBaseForm.tableBase.MasterTable.NewRow());
            Function.FormMode = IP_Web.Models.BaseForm.FormMode.AddNew;
            Function.GroupList = GroupList();
            Function.AvailableUsers = UserList("");
            Function.RequestedUsers = new List<RptUser>();
            if (Request != null && Request.IsAjaxRequest())
            {
                return PartialView("_UserGroupSettingEdit", Function);
            }

            return View("UserGroupSettingEdit", Function);
        }

        [Authorize]
        public ActionResult UserGroupSettingModify(string Key)
        {
            FrmBaseForm = UserGroupData();
            FrmBaseForm.CurrentRowKey = Key;
            FrmBaseFormEdit = new BaseFormEdit();
            FrmBaseFormEdit.CurrentFormMode = IP_Web.Models.BaseForm.FormMode.Modify;
            RptGroup userGroup = QueryModelHelper<RptGroup>.GetModel(new RptGroup(), FrmBaseForm.GetCurrentRow());
            userGroup.FormMode = IP_Web.Models.BaseForm.FormMode.Modify;
            userGroup.GroupList = GroupList();
            userGroup.AvailableUsers = GetUserList(GetUser(Key));
            userGroup.RequestedUsers = GetUser(Key);
            TempData["ViewModel"] = userGroup;
            if (Request != null && Request.IsAjaxRequest())
            {
                return PartialView("_UserGroupSettingEdit", userGroup);
            }
            return View("UserGroupSettingEdit", userGroup);
        }

        [Authorize]
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult UserGroupSettingSave(RptGroup Model, string Event)
        {
            RptGroup UserGroup = TempData["ViewModel"] as RptGroup;
            if (UserGroup == null)
                UserGroup = Model;

            ModelState.Clear();
            RestoreSavedState(Model);
            UserGroup.RequestedSelected = Model.RequestedSelected;
            UserGroup.GroupList = GroupList();
            bool SaveFlag = false;
            switch (Event)
            {
                case ">>":
                    AddUsers(UserGroup);
                    break;

                case "<<":
                    RemoveUsers(UserGroup);
                    break;

                case "Save":
                    SaveData(UserGroup);
                    SaveFlag = true;
                    break;
            }
            SaveState(UserGroup);
            TempData["ViewModel"] = UserGroup;
            if (SaveFlag)
            {
                StringBuilder errorMessage = null;
                try
                {
                    TempData["message"] = "<div style='color:blue; font-weight: bold'>Updated book information.</div><br/>";
                }
                catch (Exception exp)
                {
                    errorMessage = new StringBuilder(200);
                    errorMessage.AppendFormat("<div class=\"validation-summary-errors\">Server Error: {0}</div><br/>", exp.GetBaseException().Message);
                    TempData["message"] = errorMessage.ToString();
                }

                if (Request.IsAjaxRequest())
                {
                    return PartialView("UserGroupList", UserGroup);
                }
                else
                {
                    return RedirectToAction("UserGroup");
                }
            }
            else
            {
                return PartialView("UserGroupSettingEdit", UserGroup);
            }
        }

        private void SaveState(RptGroup model)
        {
            //create comma delimited list of product ids
            model.SavedRequested = string.Join(",", model.RequestedUsers.Select(p => p.USER_KEY.ToString()).ToArray());

            //Available products = All - Requested
            List<string> Selected = new List<string>();
            foreach (RptUser obj in model.RequestedUsers)
            {
                Selected.Add(string.Format("'{0}'", obj.USER_KEY));
            }
            List<RptUser> Ulist = UserList(string.Join(",", Selected.ToArray()));
            model.AvailableUsers = Ulist.Except(model.RequestedUsers).ToList();
        }

        private void SaveData(RptGroup Model)
        {
            DataTable dtMaster;
            switch (Model.FormMode)
            {
                case IP_Web.Models.BaseForm.FormMode.AddNew:
                    DataSet dsAdd = Client.ActiveucClient.GetDataSet(string.Format(@"SELECT * FROM SYS_RPT_USER_USER_GROUP WHERE 1=1"), "SYS_RPT_USER_USER_GROUP");
                    dtMaster = dsAdd.Tables[0];
                    foreach (RptUser User in Model.RequestedUsers)
                    {
                        DataRow drNew = dtMaster.NewRow();
                        drNew["USER_USER_GROUP_KEY"] = Client.ActiveucClient.GetSysKey("SEQ_RPT", 1)[0];
                        drNew["USER_USER_GROUP_SERIAL_KEY"] = 1;
                        drNew["USER_KEY"] = User.USER_KEY;
                        drNew["USER_GROUP_KEY"] = Model.USER_GROUP_KEY;
                        drNew["ACTIVE"] = "Y";
                        drNew["TRX_DATE"] = Client.ActiveucClient.GetSysDateTime();
                        drNew["TRX_USER_KEY"] = "000000000001";
                        drNew["TRX_USER_SERIAL_KEY"] = 1;
                        dtMaster.Rows.Add(drNew);
                    }
                    Client.ActiveucClient.UpdateDataSet(dsAdd);
                    break;

                case IP_Web.Models.BaseForm.FormMode.Modify:
                    DataSet ds = Client.ActiveucClient.GetDataSet(string.Format(@"SELECT * FROM SYS_RPT_USER_USER_GROUP WHERE USER_USER_GROUP_KEY='{0}'", Model.USER_GROUP_KEY), "SYS_RPT_USER_USER_GROUP");
                    dtMaster = ds.Tables[0];
                    DataRow dr = dtMaster.Rows[0];
                    dr["USER_USER_GROUP_SERIAL_KEY"] = int.Parse(dr["USER_USER_GROUP_SERIAL_KEY"].ToString()) + 1;
                    dr["USER_KEY"] = Model.USER_GROUP_ID;
                    dr["USER_GROUP_KEY"] = Model.USER_GROUP_NAME;
                    dr["ACTIVE"] = "Y";
                    dr["TRX_DATE"] = Client.ActiveucClient.GetSysDateTime();
                    dr["TRX_USER_KEY"] = Model.TRX_USER_KEY;
                    dr["TRX_USER_SERIAL_KEY"] = Model.TRX_USER_SERIAL_KEY;
                    dtMaster.Rows[0].EndEdit();
                    Client.ActiveucClient.UpdateDataSet(ds);
                    break;
            }
        }

        private void RemoveUsers(RptGroup Model)
        {
            if (Model.RequestedSelected != null)
            {
                Model.RequestedUsers.RemoveAll(p => Model.RequestedSelected.Contains(p.USER_KEY));
                Model.RequestedSelected = null;
            }
        }

        private void RestoreSavedState(RptGroup Model)
        {
            Model.RequestedUsers = new List<RptUser>();
            //get the previously stored items
            if (!string.IsNullOrEmpty(Model.SavedRequested))
            {
                string[] prodids = Model.SavedRequested.Split(',');
                var prods = UserList("").Where(p => prodids.Contains(p.USER_KEY.ToString()));
                Model.RequestedUsers.AddRange(prods);
            }
        }

        private void AddUsers(RptGroup Model)
        {
            if (Model.AvailableSelected != null)
            {
                var User = UserList("").Where(p => Model.AvailableSelected.Contains(p.USER_KEY));
                if (Model.RequestedUsers == null)
                    Model.RequestedUsers = new List<RptUser>();
                Model.RequestedUsers.AddRange(User);
                Model.AvailableSelected = null;
            }
        }

        public BaseForm UserGroupSetData()
        {
            FrmBaseForm.SQLMasterQuery = @"SELECT DISTINCT
UG.USER_GROUP_NAME,UUG.USER_USER_GROUP_KEY,U.USER_NAME AS TRX_USER_NAME,UG.USER_GROUP_ID,UG.TRX_DATE,UG.USER_GROUP_KEY
FROM SYS_RPT_USER_USER_GROUP UUG
INNER JOIN SYS_RPT_USER_GROUP UG ON UUG.USER_GROUP_KEY=UG.USER_GROUP_KEY
INNER JOIN SYS_RPT_USER U ON UUG.TRX_USER_KEY=U.USER_KEY
INNER JOIN SYS_RPT_USER U1 ON UUG.USER_KEY=U.USER_KEY
WHERE UUG.ACTIVE='Y'";
            FrmBaseForm.SQLLogQuery = @"SELECT DISTINCT
UG.USER_GROUP_NAME,UUG.USER_USER_GROUP_KEY,U.USER_NAME AS TRX_USER_NAME,UG.USER_GROUP_ID,UG.TRX_DATE,UG.USER_GROUP_KEY
FROM SYS_RPT_USER_USER_GROUP UUG
INNER JOIN SYS_RPT_USER_GROUP UG ON UUG.USER_GROUP_KEY=UG.USER_GROUP_KEY
INNER JOIN SYS_RPT_USER U ON UUG.TRX_USER_KEY=U.USER_KEY
INNER JOIN SYS_RPT_USER U1 ON UUG.USER_KEY=U.USER_KEY
WHERE UUG.ACTIVE='Y'";
            FrmBaseForm.SQLHideDataQuery = @"SELECT DISTINCT
UG.USER_GROUP_NAME,UUG.USER_USER_GROUP_KEY,U.USER_NAME AS TRX_USER_NAME,UG.USER_GROUP_ID,UG.TRX_DATE,UG.USER_GROUP_KEY
FROM SYS_RPT_USER_USER_GROUP UUG
INNER JOIN SYS_RPT_USER_GROUP UG ON UUG.USER_GROUP_KEY=UG.USER_GROUP_KEY
INNER JOIN SYS_RPT_USER U ON UUG.TRX_USER_KEY=U.USER_KEY
INNER JOIN SYS_RPT_USER U1 ON UUG.USER_KEY=U.USER_KEY
WHERE UUG.ACTIVE='Y'";
            FrmBaseForm.MasterSQLConst = @"ORDER BY USER_USER_GROUP_KEY";
            FrmBaseForm.LogSQLConst = @"ORDER BY TRX_DATE DESC";
            FrmBaseForm.MasterKeyColumnName = @"USER_USER_GROUP_KEY";
            FrmBaseForm.MasterSerialKeyColumnName = @"USER_USER_GROUP_SERIAL_KEY";
            FrmBaseForm.MasterTableName = "SYS_RPT_USER_USER_GROUP";
            FrmBaseForm.LogTableName = "SYS_RPT_USER_USER_GROUP_LOG";
            FrmBaseForm.ShowFilter = "N";
            FrmBaseForm.EditForm = "_UserGroupSettingEdit";
            FrmBaseForm.MasterForm = "UserGroupSettingList";
            FrmBaseForm.Load();
            return FrmBaseForm;
        }

        public Dictionary<string, string> GroupList()
        {
            BaseBag GroupList = new BaseBag(@"
SELECT G.USER_GROUP_KEY,G.USER_GROUP_NAME
FROM SYS_RPT_USER_GROUP G
WHERE G.ACTIVE='Y'", "", "USER_GROUP_KEY", "USER_GROUP_NAME", "請選擇");
            GroupList.Bind();
            return GroupList.dictionaryList;
        }

        public List<RptUser> GetUserList(List<RptUser> user)
        {
            List<string> Selected = new List<string>();
            foreach (RptUser obj in user)
            {
                Selected.Add(string.Format("'{0}'", obj.USER_KEY));
            }
            List<RptUser> Ulist = UserList(string.Join(",", Selected.ToArray()));
            return Ulist;
        }

        public List<RptUser> UserList(string NotIn)
        {
            List<RptUser> UserList = new List<RptUser>();

            string sql = string.Format(@"
SELECT U.USER_KEY,U.USER_NAME,G.USER_GROUP_KEY
FROM SYS_RPT_USER U
LEFT JOIN SYS_RPT_USER_USER_GROUP G ON U.USER_KEY=G.USER_KEY
WHERE U.ACTIVE='Y' AND G.USER_GROUP_KEY IS NULL");
            if (!string.IsNullOrEmpty(NotIn))
                sql += " AND U.USER_KEY NOT IN " + string.Format("({0})", NotIn);
            DataTable dt = Client.ActiveucClient.GetDataReader(sql);
            foreach (DataRow dr in dt.Rows)
            {
                RptUser user = new RptUser();
                user.USER_KEY = dr["USER_KEY"].ToString();
                user.USER_NAME = dr["USER_NAME"].ToString();
                UserList.Add(user);
            }
            return UserList;
        }

        #endregion 使用者對應使用者群組設定

        #region 使用者功能設定

        [Authorize]
        [AcceptVerbs(HttpVerbs.Get)]
        public ActionResult Function()
        {
            int currentPage = 1;
            int pageSize = OrgPageSize;

            ViewData["currentPage"] = currentPage;
            ViewData["pageSize"] = pageSize;
            ViewData["Title"] = "使用者功能設定";
            return Function(currentPage, pageSize, null);
        }

        [Authorize]
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult Function(int currentPage, int pageSize, string gridAction)
        {
            FrmBaseForm = FunctionData();
            IQueryable<RptFunction> query = QueryModelHelper<RptFunction>.GetQueryable(new RptFunction(), FrmBaseForm.tableBase.MasterTable);
            int totalRows = query.Count();
            if (totalRows == 0)
                return View(new List<RptFunction>());

            int totalPages = (int)Math.Ceiling((double)totalRows / (double)pageSize);
            if (totalPages != 1)
            {
                //paging
                query = query.Skip((currentPage - 1) * pageSize)
                                .Take(pageSize);
            }
            UpdatePagerViewData(totalPages, totalRows, currentPage, pageSize);
            List<RptFunction> o = query.ToList();
            return View(o);
        }

        [Authorize]
        public ActionResult FunctionModify(string Key)
        {
            FrmBaseForm = FunctionData();
            FrmBaseForm.CurrentRowKey = Key;
            FrmBaseFormEdit = new BaseFormEdit();
            FrmBaseFormEdit.CurrentFormMode = IP_Web.Models.BaseForm.FormMode.Modify;
            RptFunction Function = QueryModelHelper<RptFunction>.GetModel(new RptFunction(), FrmBaseForm.GetCurrentRow());
            Function.FormMode = IP_Web.Models.BaseForm.FormMode.Modify;
            Function.FunctionList = FunctionList();
            Function.FunctionType = FunctionType();
            Function.RootType = RootType();
            if (Request != null && Request.IsAjaxRequest())
            {
                return PartialView("_FunctionEdit", Function);
            }
            return View("FunctionEdit", Function);
        }

        [Authorize]
        [AcceptVerbs(HttpVerbs.Get)]
        public ActionResult FunctionAddNew()
        {
            FrmBaseForm = FunctionData();
            FrmBaseForm.CurrentRowKey = string.Empty;
            RptFunction Function = QueryModelHelper<RptFunction>.GetModel(new RptFunction(), FrmBaseForm.tableBase.MasterTable.NewRow());
            Function.FormMode = IP_Web.Models.BaseForm.FormMode.AddNew;
            Function.FunctionList = FunctionList();
            Function.FunctionType = FunctionType();
            Function.RootType = RootType();
            if (Request != null && Request.IsAjaxRequest())
            {
                return PartialView("_FunctionEdit", Function);
            }

            return View("FunctionEdit", Function);
        }

        [Authorize]
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult FunctionSave(RptFunction Model)
        {
            DataTable dtMaster;
            switch (Model.FormMode)
            {
                case IP_Web.Models.BaseForm.FormMode.AddNew:
                    DataSet dsAdd = Client.ActiveucClient.GetDataSet(string.Format(@"SELECT * FROM SYS_RPT_FUNCTION WHERE 1=1"), "SYS_RPT_FUNCTION");
                    dtMaster = dsAdd.Tables[0];
                    DataRow drNew = dtMaster.NewRow();

                    drNew["FUNCTION_KEY"] = Client.ActiveucClient.GetSysKey("SEQ_RPT", 1)[0];
                    drNew["FUNCTION_SERIAL_KEY"] = 1;
                    drNew["FUNCTION_ID"] = Model.FUNCTION_ID;
                    drNew["FUNCTION_NAME"] = Model.FUNCTION_NAME;
                    drNew["FUNCTION_DESC"] = Model.FUNCTION_DESC;
                    drNew["FUNCTION_TYPE"] = Model.NEW_FUNCTION_TYPE;
                    drNew["ROOT_TYPE"] = Model.NEW_ROOT_TYPE;
                    drNew["FATHER_FUNCTION_KEY"] = Model.NEW_FATHER_FUNCTION_KEY;
                    drNew["SEQUENCE"] = Model.SEQUENCE;
                    drNew["SUB_ITEM"] = Model.SUB_ITEM;
                    drNew["ACTION"] = Model.ACTION;
                    drNew["CONTROLLER"] = Model.CONTROLLER;
                    drNew["ACTIVE"] = "Y";
                    drNew["TRX_DATE"] = Client.ActiveucClient.GetSysDateTime();
                    drNew["TRX_USER_KEY"] = "000000000001";
                    drNew["TRX_USER_SERIAL_KEY"] = 1;
                    dtMaster.Rows.Add(drNew);
                    Client.ActiveucClient.UpdateDataSet(dsAdd);
                    break;

                case IP_Web.Models.BaseForm.FormMode.Modify:
                    DataSet ds = Client.ActiveucClient.GetDataSet(string.Format(@"SELECT * FROM SYS_RPT_FUNCTION WHERE FUNCTION_KEY='{0}'", Model.FUNCTION_KEY), "SYS_RPT_FUNCTION");
                    dtMaster = ds.Tables[0];
                    DataRow dr = dtMaster.Rows[0];
                    dr["FUNCTION_SERIAL_KEY"] = int.Parse(dr["FUNCTION_SERIAL_KEY"].ToString()) + 1;
                    dr["FUNCTION_ID"] = Model.FUNCTION_ID;
                    dr["FUNCTION_NAME"] = Model.FUNCTION_NAME;
                    dr["FUNCTION_DESC"] = Model.FUNCTION_DESC;
                    dr["FUNCTION_TYPE"] = Model.NEW_FUNCTION_TYPE;
                    dr["ROOT_TYPE"] = Model.NEW_ROOT_TYPE;
                    dr["FATHER_FUNCTION_KEY"] = Model.NEW_FATHER_FUNCTION_KEY;
                    dr["SEQUENCE"] = Model.SEQUENCE;
                    dr["SUB_ITEM"] = Model.SUB_ITEM;
                    dr["ACTION"] = Model.ACTION;
                    dr["CONTROLLER"] = Model.CONTROLLER;
                    dr["ACTIVE"] = "Y";
                    dr["TRX_DATE"] = Client.ActiveucClient.GetSysDateTime();
                    dr["TRX_USER_KEY"] = Model.TRX_USER_KEY;
                    dr["TRX_USER_SERIAL_KEY"] = Model.TRX_USER_SERIAL_KEY;
                    dtMaster.Rows[0].EndEdit();
                    Client.ActiveucClient.UpdateDataSet(ds);
                    break;
            }

            if (Request.IsAjaxRequest())
            {
                return PartialView("FunctionList", Model);
            }
            else
            {
                return RedirectToAction("Function");
            }
        }

        public Dictionary<string, string> FunctionList()
        {
            BaseBag FunctionList = new BaseBag(@"
SELECT F.FUNCTION_NAME,F.FUNCTION_KEY
FROM SYS_RPT_FUNCTION F
WHERE F.ACTIVE='Y' AND ROOT_TYPE='ROOT' AND F.FATHER_FUNCTION_KEY IS NULL", "", "FUNCTION_KEY", "FUNCTION_NAME", "請選擇");
            FunctionList.Bind();
            return FunctionList.dictionaryList;
        }

        public Dictionary<string, string> FunctionType()
        {
            BaseBag FunctionType = new BaseBag(@"
SELECT SL.DATA_ID,SL.DATA_NAME
FROM SSYS_COMBOBOX_LIST SL
WHERE SL.ACTIVE='Y' AND SL.DATA_TYPE='FUNCTION_TYPE'", "", "DATA_ID", "DATA_NAME", "請選擇");
            FunctionType.Bind();
            return FunctionType.dictionaryList;
        }

        public Dictionary<string, string> RootType()
        {
            BaseBag RootType = new BaseBag(@"
SELECT SL.DATA_ID,SL.DATA_NAME
FROM SSYS_COMBOBOX_LIST SL
WHERE SL.ACTIVE='Y' AND SL.DATA_TYPE='ROOT_TYPE'", "", "DATA_ID", "DATA_NAME", "請選擇");
            RootType.Bind();
            return RootType.dictionaryList;
        }

        public BaseForm FunctionData()
        {
            FrmBaseForm.SQLMasterQuery = @"SELECT F.*,F1.FUNCTION_NAME AS FATHER_FUNCTION_NAME
,U.USER_NAME AS TRX_USER_NAME
,SL.DATA_NAME AS FUNCTION_TYPE_NAME
,SL1.DATA_NAME AS ROOT_TYPE_NAME
FROM SYS_RPT_FUNCTION F
LEFT JOIN SYS_RPT_FUNCTION F1 ON F.FATHER_FUNCTION_KEY=F1.FUNCTION_KEY
LEFT JOIN SYS_RPT_USER U ON F.TRX_USER_KEY=U.USER_KEY
LEFT JOIN SSYS_COMBOBOX_LIST SL ON F.FUNCTION_TYPE=SL.DATA_ID AND SL.DATA_TYPE='FUNCTION_TYPE'
LEFT JOIN SSYS_COMBOBOX_LIST SL1 ON F.ROOT_TYPE=SL1.DATA_ID AND SL1.DATA_TYPE='ROOT_TYPE'
WHERE F.ACTIVE='Y'";
            FrmBaseForm.SQLLogQuery = @"SELECT F.*,F1.FUNCTION_NAME AS FATHER_FUNCTION_NAME
,U.USER_NAME AS TRX_USER_NAME
,SL.DATA_NAME AS FUNCTION_TYPE_NAME
,SL1.DATA_NAME AS ROOT_TYPE_NAME
FROM SYS_RPT_FUNCTION F
LEFT JOIN SYS_RPT_FUNCTION F1 ON F.FATHER_FUNCTION_KEY=F1.FUNCTION_KEY
LEFT JOIN SYS_RPT_USER U ON F.TRX_USER_KEY=U.USER_KEY
LEFT JOIN SSYS_COMBOBOX_LIST SL ON F.FUNCTION_TYPE=SL.DATA_ID AND SL.DATA_TYPE='FUNCTION_TYPE'
LEFT JOIN SSYS_COMBOBOX_LIST SL1 ON F.ROOT_TYPE=SL1.DATA_ID AND SL1.DATA_TYPE='ROOT_TYPE'
WHERE F.ACTIVE='Y'";
            FrmBaseForm.SQLHideDataQuery = @"SELECT F.*,F1.FUNCTION_NAME AS FATHER_FUNCTION_NAME
,U.USER_NAME AS TRX_USER_NAME
,SL.DATA_NAME AS FUNCTION_TYPE_NAME
,SL1.DATA_NAME AS ROOT_TYPE_NAME
FROM SYS_RPT_FUNCTION F
LEFT JOIN SYS_RPT_FUNCTION F1 ON F.FATHER_FUNCTION_KEY=F1.FUNCTION_KEY
LEFT JOIN SYS_RPT_USER U ON F.TRX_USER_KEY=U.USER_KEY
LEFT JOIN SSYS_COMBOBOX_LIST SL ON F.FUNCTION_TYPE=SL.DATA_ID AND SL.DATA_TYPE='FUNCTION_TYPE'
LEFT JOIN SSYS_COMBOBOX_LIST SL1 ON F.ROOT_TYPE=SL1.DATA_ID AND SL1.DATA_TYPE='ROOT_TYPE'
WHERE F.ACTIVE='N'";
            FrmBaseForm.MasterSQLConst = @"ORDER BY FUNCTION_ID";
            FrmBaseForm.LogSQLConst = @"ORDER BY TRX_DATE DESC";
            FrmBaseForm.MasterKeyColumnName = @"FUNCTION_KEY";
            FrmBaseForm.MasterSerialKeyColumnName = @"FUNCTION_SERIAL_KEY";
            FrmBaseForm.MasterTableName = "SYS_RPT_FUNCTION";
            FrmBaseForm.LogTableName = "SYS_RPT_FUNCTION_LOG";
            FrmBaseForm.ShowFilter = "N";
            FrmBaseForm.EditForm = "_FunctionListEdit";
            FrmBaseForm.MasterForm = "FunctionList";
            FrmBaseForm.LogTableName = "SYS_RPT_FUNCTION";
            FrmBaseForm.Load();
            return FrmBaseForm;
        }

        #endregion 使用者功能設定

        #region 使用者群組對應功能

        [Authorize]
        [AcceptVerbs(HttpVerbs.Get)]
        public ActionResult GroupFunction(string Key)
        {
            ViewData["Title"] = "使用者群組對應功能";
            int currentPage = 1;
            int pageSize = OrgPageSize;

            ViewData["currentPage"] = currentPage;
            ViewData["pageSize"] = pageSize;
            return GroupFunction(currentPage, pageSize, null, Key);
        }

        [Authorize]
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult GroupFunction(int currentPage, int pageSize, string gridAction, string Key)
        {
            FrmBaseForm = UserGroupData();
            IQueryable<RptGroup> query = QueryModelHelper<RptGroup>.GetQueryable(new RptGroup(), FrmBaseForm.tableBase.MasterTable);
            int totalRows = query.Count();
            if (totalRows == 0)
                return View(new List<RptGroup>());

            int totalPages = (int)Math.Ceiling((double)totalRows / (double)pageSize);
            if (totalPages != 1)
            {
                //paging
                query = query.Skip((currentPage - 1) * pageSize)
                                .Take(pageSize);
            }
            UpdatePagerViewData(totalPages, totalRows, currentPage, pageSize);
            List<RptGroup> o = query.ToList();
            GroupFunction ViewModel = new GroupFunction();
            ViewModel.UserGroups = query;
            ViewModel.RptFunctions = GetFun(Key);
            return View(ViewModel);
        }

        [Authorize]
        public ActionResult GroupFunctionAddNew()
        {
            return View();
        }

        [Authorize]
        public ActionResult GroupFunctionModify(string Key)
        {
            FrmBaseForm = UserGroupData();
            List<RptGroup> Group = QueryModelHelper<RptGroup>.GetModel(new RptGroup(), FrmBaseForm.tableBase.MasterTable);
            TempData["Key"] = Key;
            GroupFunction ViewModel = new Models.GroupFunction();
            ViewModel.UserGroups = Group;
            ViewModel.CurrentRowKey = Key;
            ViewModel.FormMode = IP_Web.Models.BaseForm.FormMode.AddNew;
            ViewModel.FunList = GetFun("");
            ViewModel.SelectedFunList = new List<RptFunction>();
            if (Request != null && Request.IsAjaxRequest())
            {
                return PartialView("_GroupFunctionEdit", ViewModel);
            }

            return View("GroupFunctionEdit", ViewModel);
        }

        [Authorize]
        public ActionResult GroupFunctionSave(GroupFunction Model, string Event, FormCollection Form)
        {
            DataTable dtMaster;
            DataSet ds = Client.ActiveucClient.GetDataSet(string.Format(@" SELECT * FROM SYS_RPT_USER_GROUP_FUNCTION WHERE USER_GROUP_KEY='{0}'", Model.CurrentRowKey), "SYS_RPT_USER_GROUP_FUNCTION");
            switch (Model.FormMode)
            {
                case IP_Web.Models.BaseForm.FormMode.AddNew:
                    dtMaster = ds.Tables[0];
                    List<string> list = new List<string>();
                    foreach (string SelectedFun in Form.Keys)
                    {
                        if (Form[SelectedFun] == "on")
                        {
                            list.Add(SelectedFun);
                        }
                    }
                    DataTable Remove = dtMaster.Copy();
                    foreach (DataRow dr in dtMaster.Rows)
                    {
                        bool Unselect = true;
                        foreach (string key in list)
                        {
                            if (dr["FUNCTION_KEY"].ToString() == key)
                            {
                                Unselect = false;
                            }
                        }
                        if (Unselect)
                            dr.Delete();
                    }
                    foreach (string Key in list)
                    {
                        if (dtMaster.Select(string.Format(@"FUNCTION_KEY='{0}'", Key)).Length == 0)
                        {
                            DataRow drNew = dtMaster.NewRow();
                            drNew["USER_GROUP_FUN_KEY"] = Client.ActiveucClient.GetSysKey("SEQ_RPT", 1)[0];
                            drNew["USER_GROUP_FUN_SERIAL_KEY"] = 1;
                            drNew["USER_GROUP_KEY"] = Model.CurrentRowKey;
                            drNew["FUNCTION_KEY"] = Key;
                            drNew["UPDATEMODE"] = "";
                            drNew["INSERTMODE"] = "";
                            drNew["DELETEMODE"] = "";
                            drNew["ACTIVE"] = "Y";
                            drNew["TRX_DATE"] = Client.ActiveucClient.GetSysDateTime();
                            drNew["TRX_USER_KEY"] = "000000000001";
                            drNew["TRX_USER_SERIAL_KEY"] = 1;
                            dtMaster.Rows.Add(drNew);
                        }
                    }
                    break;

                case IP_Web.Models.BaseForm.FormMode.Modify:

                    dtMaster = ds.Tables[0];
                    foreach (string SelectedFun in Form.Keys)
                    {
                        if (Form[SelectedFun] == "CheckBoxOn")
                        {
                            if (dtMaster.Select(string.Format(@"FUNCTION_KEY='{0}'", SelectedFun)).Length == 0)
                            {
                                DataRow drNew = dtMaster.NewRow();
                                drNew["USER_GROUP_FUN_KEY"] = Client.ActiveucClient.GetSysKey("SEQ_RPT", 1)[0];
                                drNew["USER_GROUP_FUN_SERIAL_KEY"] = 1;
                                drNew["USER_GROUP_KEY"] = Model.CurrentRowKey;
                                drNew["FUNCTION_KEY"] = SelectedFun;
                                drNew["UPDATEMODE"] = "";
                                drNew["INSERTMODE"] = "";
                                drNew["DELETEMODE"] = "";
                                drNew["ACTIVE"] = "Y";
                                drNew["TRX_DATE"] = Client.ActiveucClient.GetSysDateTime();
                                drNew["TRX_USER_KEY"] = "000000000001";
                                drNew["TRX_USER_SERIAL_KEY"] = 1;
                                dtMaster.Rows.Add(drNew);
                            }
                        }
                    }
                    break;
            }
            Client.ActiveucClient.UpdateDataSet(ds);
            if (Request.IsAjaxRequest())
            {
                return PartialView("GroupFunctionList", Model);
            }
            else
            {
                return RedirectToAction("GroupFunction");
            }
        }

        private DataTable GetAllFunction(string Key)
        {
            string Sql = string.Format(@"SELECT F.*
FROM SYS_RPT_USER_GROUP UG
LEFT JOIN SYS_RPT_USER_GROUP_FUNCTION GF ON UG.USER_GROUP_KEY=GF.USER_GROUP_KEY
LEFT JOIN SYS_RPT_FUNCTION F ON GF.FUNCTION_KEY=F.FUNCTION_KEY
WHERE UG.ACTIVE='Y' AND UG.USER_GROUP_KEY='{0}'", Key);
            DataTable dt = Client.ActiveucClient.GetDataReader(Sql);
            return dt;
        }

        private bool isSelected(string FunctionKey, DataTable dt)
        {
            bool Selected = false;
            if (dt.Select(string.Format(@"FUNCTION_KEY='{0}'", FunctionKey)).Length > 0)
                Selected = true;
            return Selected;
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult GetTreeData()
        {
            string Key = TempData["key"] as string;
            DataTable obj = MenuModel.ActiveucMenu.GetAllFunction(Session["SiteType"].ToString());
            DataTable SelectedList = GetAllFunction(Key);
            List<RptFunction> FunList = QueryModelHelper<RptFunction>.GetModel(new RptFunction(), obj);
            List<JsTreeModel> TotalMenu = new List<JsTreeModel>();
            foreach (RptFunction Fun in FunList)
            {
                if (Fun.ROOT_TYPE == "ROOT" && string.IsNullOrEmpty(Fun.FATHER_FUNCTION_KEY))
                {
                    JsTreeModel Main = new JsTreeModel();
                    Main.data = Fun.FUNCTION_NAME;

                    Main.attributes = new JsTreeAttribute { id = Fun.FUNCTION_KEY, selected = isSelected(Fun.FUNCTION_KEY, SelectedList) };
                    FindChildList(Fun.FUNCTION_KEY, SelectedList, obj, ref Main);
                    TotalMenu.Add(Main);
                }
            }
            var tree = TotalMenu.ToArray();
            return Json(tree);
        }

        public void FindChildList(string FatherKey, DataTable AllFunList, DataTable SelectedList, ref JsTreeModel MainMenu)
        {
            DataRow[] drlist = AllFunList.Select(string.Format("FATHER_FUNCTION_KEY='{0}'", FatherKey));
            IQueryable<RptFunction> query = QueryModelHelper<RptFunction>.GetQueryable(new RptFunction(), AllFunList);
            List<RptFunction> RptList = query.Where(r => r.FATHER_FUNCTION_KEY == FatherKey).ToList();
            List<JsTreeModel> ChildList = new List<JsTreeModel>();
            foreach (RptFunction Rpt in RptList)
            {
                JsTreeModel MenuItem = new JsTreeModel();
                MenuItem.data = Rpt.FUNCTION_NAME;
                MenuItem.attributes = new JsTreeAttribute { id = Rpt.FUNCTION_KEY, selected = isSelected(Rpt.FUNCTION_KEY, SelectedList) };
                ChildList.Add(MenuItem);
            }
            MainMenu.children = ChildList.ToArray();
        }

        private List<RptFunction> GetFun(string UserGroupKey)
        {
            string Sql = @"
SELECT F.*,UUF.USER_GROUP_KEY,U.USER_NAME AS TRX_USER_NAME
FROM SYS_RPT_USER_GROUP_FUNCTION UUF
LEFT JOIN SYS_RPT_FUNCTION F ON UUF.FUNCTION_KEY=F.FUNCTION_KEY
LEFT JOIN SYS_RPT_USER U ON UUF.TRX_USER_KEY=U.USER_KEY";
            if (string.IsNullOrEmpty(UserGroupKey))
            {
                Sql += string.Format(@" WHERE UUF.USER_GROUP_KEY='{0}'", UserGroupKey);
            }
            DataTable dtFun = Client.ActiveucClient.GetDataReader(Sql);
            List<RptFunction> FunList = QueryModelHelper<RptFunction>.GetModel(new RptFunction(), dtFun);
            return FunList;
        }

        #endregion 使用者群組對應功能

        #region 公告設定

        [Authorize]
        [AcceptVerbs(HttpVerbs.Get)]
        public ActionResult NoticeSetting()
        {
            ViewData["Title"] = "公告設定";
            int currentPage = 1;
            int pageSize = OrgPageSize;

            ViewData["currentPage"] = currentPage;
            ViewData["pageSize"] = pageSize;
            return NoticeSetting(currentPage, pageSize, null);
        }

        [Authorize]
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult NoticeSetting(int currentPage, int pageSize, string gridAction)
        {
            FrmBaseForm = NoticeData();
            IQueryable<Notice> query = QueryModelHelper<Notice>.GetQueryable(new Notice(), FrmBaseForm.tableBase.MasterTable);
            int totalRows = query.Count();
            if (totalRows == 0)
                return View(new List<Notice>());

            int totalPages = (int)Math.Ceiling((double)totalRows / (double)pageSize);
            if (totalPages != 1)
            {
                //paging
                query = query.Skip((currentPage - 1) * pageSize)
                                .Take(pageSize);
            }
            UpdatePagerViewData(totalPages, totalRows, currentPage, pageSize);
            List<Notice> o = query.ToList();
            return View(o);
        }

        public BaseForm NoticeData()
        {
            FrmBaseForm.SQLMasterQuery = @"
SELECT * FROM SYS_NOTICE_BORAD
WHERE ACTIVE='Y'";
            FrmBaseForm.SQLLogQuery = @"
SELECT * FROM SYS_NOTICE_BORAD
WHERE ACTIVE='Y'";
            FrmBaseForm.SQLHideDataQuery = @"
SELECT * FROM SYS_NOTICE_BORAD
WHERE ACTIVE='N'";
            FrmBaseForm.MasterSQLConst = @"ORDER BY TRX_DATE DESC";
            FrmBaseForm.LogSQLConst = @"ORDER BY TRX_DATE DESC";
            FrmBaseForm.MasterKeyColumnName = @"NOTICE_KEY";
            FrmBaseForm.MasterSerialKeyColumnName = @"NOTICE_KEY_SERIAL_KEY";
            FrmBaseForm.MasterTableName = "SYS_NOTICE_BORAD";
            FrmBaseForm.LogTableName = "SYS_NOTICE_BORAD_LOG";
            FrmBaseForm.ShowFilter = "N";
            FrmBaseForm.EditForm = "_NoticeEdit";
            FrmBaseForm.MasterForm = "NoticeList";
            FrmBaseForm.Load();

            return FrmBaseForm;
        }

        [Authorize]
        public ActionResult NoticeAddNew()
        {
            FrmBaseForm = NoticeData();
            FrmBaseForm.CurrentRowKey = string.Empty;
            Notice userGroup = QueryModelHelper<Notice>.GetModel(new Notice(), FrmBaseForm.tableBase.MasterTable.NewRow());
            userGroup.FormMode = IP_Web.Models.BaseForm.FormMode.AddNew;
            if (Request != null && Request.IsAjaxRequest())
            {
                return PartialView("_NoticeEdit", userGroup);
            }

            return View("NoticeEdit", userGroup);
        }

        [Authorize]
        public ActionResult NoticeModify(string Key)
        {
            FrmBaseForm = NoticeData();
            FrmBaseForm.CurrentRowKey = Key;
            FrmBaseFormEdit = new BaseFormEdit();
            FrmBaseFormEdit.CurrentFormMode = IP_Web.Models.BaseForm.FormMode.Modify;
            Notice userGroup = QueryModelHelper<Notice>.GetModel(new Notice(), FrmBaseForm.GetCurrentRow());
            userGroup.FormMode = IP_Web.Models.BaseForm.FormMode.Modify;
            if (Request != null && Request.IsAjaxRequest())
            {
                return PartialView("_NoticeEdit", userGroup);
            }
            return View("NoticeEdit", userGroup);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult NoticeSave(Notice Model)
        {
            DataTable dtMaster;
            switch (Model.FormMode)
            {
                case IP_Web.Models.BaseForm.FormMode.AddNew:
                    DataSet dsAdd = Client.ActiveucClient.GetDataSet(string.Format(@"SELECT * FROM SYS_NOTICE_BORAD WHERE 1=1"), "SYS_NOTICE_BORAD");
                    dtMaster = dsAdd.Tables[0];
                    DataRow drNew = dtMaster.NewRow();
                    drNew["NOTICE_KEY"] = Client.ActiveucClient.GetSysKey("SEQ_RPT", 1)[0];
                    drNew["NOTICE_SERIAL_KEY"] = 1;
                    drNew["NOTICE_TITLE"] = Model.NOTICE_TITLE;
                    drNew["NOTICE_CONTENT"] = Model.NOTICE_CONTENT;
                    drNew["NOTICE_GROUP"] = Model.NOTICE_GROUP;
                    drNew["ACTIVE"] = "Y";
                    drNew["TRX_DATE"] = Client.ActiveucClient.GetSysDateTime();
                    drNew["TRX_USER_KEY"] = "000000000001";
                    drNew["TRX_USER_SERIAL_KEY"] = 1;
                    dtMaster.Rows.Add(drNew);
                    Client.ActiveucClient.UpdateDataSet(dsAdd);
                    break;

                case IP_Web.Models.BaseForm.FormMode.Modify:
                    DataSet ds = Client.ActiveucClient.GetDataSet(string.Format(@"SELECT * FROM SYS_NOTICE_BORAD WHERE NOTICE_KEY='{0}'", Model.NOTICE_KEY), "SYS_RPT_USER_GROUP");
                    dtMaster = ds.Tables[0];
                    DataRow dr = dtMaster.Rows[0];
                    dr["NOTICE_SERIAL_KEY"] = int.Parse(dr["NOTICE_SERIAL_KEY"].ToString()) + 1;
                    dr["NOTICE_TITLE"] = Model.NOTICE_TITLE;
                    dr["NOTICE_TITLE"] = Model.NOTICE_CONTENT;
                    dr["NOTICE_GROUP"] = Model.NOTICE_GROUP;
                    dr["ACTIVE"] = "Y";
                    dr["TRX_DATE"] = Client.ActiveucClient.GetSysDateTime();
                    dr["TRX_USER_KEY"] = Model.TRX_USER_KEY;
                    dr["TRX_USER_SERIAL_KEY"] = Model.TRX_USER_SERIAL_KEY;
                    dtMaster.Rows[0].EndEdit();
                    Client.ActiveucClient.UpdateDataSet(ds);
                    break;
            }

            StringBuilder errorMessage = null;
            try
            {
                TempData["message"] = "<div style='color:blue; font-weight: bold'>Updated book information.</div><br/>";
            }
            catch (Exception exp)
            {
                errorMessage = new StringBuilder(200);
                errorMessage.AppendFormat("<div class=\"validation-summary-errors\">Server Error: {0}</div><br/>", exp.GetBaseException().Message);
                TempData["message"] = errorMessage.ToString();
            }

            if (Request.IsAjaxRequest())
            {
                return PartialView("NoticeList", Model);
            }
            else
            {
                return RedirectToAction("NoticeSetting");
            }
        }

        #endregion 公告設定

        #region 系統下拉式選單型態設定

        [Authorize]
        [AcceptVerbs(HttpVerbs.Get)]
        public ActionResult ComboBoxList()
        {
            int currentPage = 1;
            int pageSize = OrgPageSize;
            ViewData["currentPage"] = currentPage;
            ViewData["pageSize"] = pageSize;
            ViewData["Title"] = "使用者功能設定";
            return ComboBoxList(currentPage, pageSize, null);
        }

        [Authorize]
        public ActionResult ComboBoxList(int currentPage, int pageSize, string gridAction)
        {
            FrmBaseForm = ComboListData();
            IQueryable<ComboBoxList> query = QueryModelHelper<ComboBoxList>.GetQueryable(new ComboBoxList(), FrmBaseForm.tableBase.MasterTable);
            int totalRows = query.Count();
            if (totalRows == 0)
                return View(new List<ComboBoxList>());

            int totalPages = (int)Math.Ceiling((double)totalRows / (double)pageSize);
            if (totalPages != 1)
            {
                //paging
                query = query.Skip((currentPage - 1) * pageSize)
                                .Take(pageSize);
            }
            UpdatePagerViewData(totalPages, totalRows, currentPage, pageSize);
            List<ComboBoxList> o = query.ToList();
            return View(o);
        }

        [Authorize]
        public ActionResult ComboAddNew()
        {
            BaseBag ComboListType = new BaseBag(@"
SELECT SLT.DATA_TYPE,SLT.DATA_TYPE_NAME
FROM SSYS_COMBOBOX_LIST_TYPE SLT", "", "DATA_TYPE", "DATA_TYPE_NAME");
            ComboListType.Bind();
            FrmBaseForm = ComboListData();
            FrmBaseForm.CurrentRowKey = string.Empty;
            ComboBoxList combo = QueryModelHelper<ComboBoxList>.GetModel(new ComboBoxList(), FrmBaseForm.tableBase.MasterTable.NewRow());
            combo.FormMode = IP_Web.Models.BaseForm.FormMode.AddNew;
            combo.ComboBoxlist = ComboListType.dictionaryList;
            if (Request != null && Request.IsAjaxRequest())
            {
                FrmBaseForm = UserData();
                return PartialView("_ComboListEdit", combo);
            }

            return View("ComboListEdit", combo);
        }

        [Authorize]
        public ActionResult ComboModify(string Key)
        {
            BaseBag ComboListType = new BaseBag(@"
SELECT SLT.DATA_TYPE,SLT.DATA_TYPE_NAME
FROM SSYS_COMBOBOX_LIST_TYPE SLT", "", "DATA_TYPE", "DATA_TYPE_NAME");
            ComboListType.Bind();
            FrmBaseForm = ComboListData();
            FrmBaseForm.CurrentRowKey = Key;
            FrmBaseFormEdit = new BaseFormEdit();
            FrmBaseFormEdit.CurrentFormMode = IP_Web.Models.BaseForm.FormMode.Modify;
            ComboBoxList combo = QueryModelHelper<ComboBoxList>.GetModel(new ComboBoxList(), FrmBaseForm.GetCurrentRow());
            combo.FormMode = IP_Web.Models.BaseForm.FormMode.Modify;
            combo.ComboBoxlist = ComboListType.dictionaryList;
            if (Request != null && Request.IsAjaxRequest())
            {
                return PartialView("_ComboListEdit", combo);
            }
            return View("ComboListEdit", combo);
        }

        [Authorize]
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult ComboSave(ComboBoxList Model)
        {
            DataTable dtMaster;
            switch (Model.FormMode)
            {
                case IP_Web.Models.BaseForm.FormMode.AddNew:
                    DataSet dsAdd = Client.ActiveucClient.GetDataSet(string.Format(@"SELECT * FROM SSYS_COMBOBOX_LIST WHERE 1=1"), "SSYS_COMBOBOX_LIST");
                    dtMaster = dsAdd.Tables[0];
                    DataRow drNew = dtMaster.NewRow();

                    drNew["COMBOBOX_KEY"] = Client.ActiveucClient.GetSysKey("SEQ_RPT", 1)[0];
                    drNew["COMBOBOX_SERIAL_KEY"] = 1;
                    drNew["DATA_TYPE"] = Model.NEW_DATA_TYPE;
                    drNew["DATA_ID"] = Model.DATA_ID;
                    drNew["DATA_NAME"] = Model.DATA_NAME;
                    drNew["SORTING_CODE"] = Model.SORTING_CODE;
                    drNew["DEFAULT_VALUE"] = Model.DEFAULT_VALUE;
                    drNew["RESERVE"] = Model.RESERVE;
                    drNew["ACTIVE"] = "Y";
                    drNew["TRX_DATE"] = Client.ActiveucClient.GetSysDateTime();
                    drNew["TRX_USER_KEY"] = "000000000001";
                    drNew["TRX_USER_SERIAL_KEY"] = 1;
                    dtMaster.Rows.Add(drNew);
                    Client.ActiveucClient.UpdateDataSet(dsAdd);
                    break;

                case IP_Web.Models.BaseForm.FormMode.Modify:
                    DataSet ds = Client.ActiveucClient.GetDataSet(string.Format(@"SELECT * FROM SSYS_COMBOBOX_LIST WHERE COMBOBOX_KEY='{0}'", Model.COMBOBOX_KEY), "SSYS_COMBOBOX_LIST");
                    dtMaster = ds.Tables[0];
                    DataRow dr = dtMaster.Rows[0];
                    dr["COMBOBOX_SERIAL_KEY"] = int.Parse(dr["COMBOBOX_SERIAL_KEY"].ToString()) + 1;
                    dr["DATA_TYPE"] = Model.NEW_DATA_TYPE;
                    dr["DATA_ID"] = Model.DATA_ID;
                    dr["DATA_NAME"] = Model.DATA_NAME;
                    dr["SORTING_CODE"] = Model.SORTING_CODE;
                    dr["DEFAULT_VALUE"] = Model.DEFAULT_VALUE;
                    dr["RESERVE"] = Model.RESERVE;
                    dr["ACTIVE"] = "Y";
                    dr["TRX_DATE"] = Client.ActiveucClient.GetSysDateTime();
                    dr["TRX_USER_KEY"] = Model.TRX_USER_KEY;
                    dr["TRX_USER_SERIAL_KEY"] = Model.TRX_USER_SERIAL_KEY;
                    dtMaster.Rows[0].EndEdit();
                    Client.ActiveucClient.UpdateDataSet(ds);
                    break;
            }

            if (Request.IsAjaxRequest())
            {
                return PartialView("ComboList", Model);
            }
            else
            {
                return RedirectToAction("ComboBoxList");
            }
        }

        public BaseForm ComboListData()
        {
            FrmBaseForm.SQLMasterQuery = @"SELECT SL.*,SLT.DATA_TYPE_NAME
FROM SSYS_COMBOBOX_LIST SL
LEFT JOIN SSYS_COMBOBOX_LIST_TYPE SLT ON SL.DATA_TYPE=SLT.DATA_TYPE
WHERE SL.ACTIVE ='Y'";
            FrmBaseForm.SQLLogQuery = @"SELECT SL.*,SLT.DATA_TYPE_NAME
FROM SSYS_COMBOBOX_LIST SL
LEFT JOIN SSYS_COMBOBOX_LIST_TYPE SLT ON SL.DATA_TYPE=SLT.DATA_TYPE
WHERE SL.ACTIVE ='Y'";
            FrmBaseForm.SQLHideDataQuery = @"SELECT SL.*,SLT.DATA_TYPE_NAME
FROM SSYS_COMBOBOX_LIST SL
LEFT JOIN SSYS_COMBOBOX_LIST_TYPE SLT ON SL.DATA_TYPE=SLT.DATA_TYPE
WHERE SL.ACTIVE ='N'";
            FrmBaseForm.MasterSQLConst = @"ORDER BY DATA_TYPE_NAME";
            FrmBaseForm.LogSQLConst = @"ORDER BY TRX_DATE DESC";
            FrmBaseForm.MasterKeyColumnName = @"COMBOBOX_KEY";
            FrmBaseForm.MasterSerialKeyColumnName = @"COMBOBOX_SERIAL_KEY";
            FrmBaseForm.MasterTableName = "SSYS_COMBOBOX_LIST";
            FrmBaseForm.LogTableName = "SSYS_COMBOBOX_LIST_LOG";
            FrmBaseForm.ShowFilter = "N";
            FrmBaseForm.EditForm = "_ComboListEdit";
            FrmBaseForm.MasterForm = "ComboList";
            FrmBaseForm.LogTableName = "SSYS_COMBOBOX_LIST";
            FrmBaseForm.Load();
            return FrmBaseForm;
        }

        #endregion 系統下拉式選單型態設定
    }
}