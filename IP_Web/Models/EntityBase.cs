using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace IP_Web.Models
{
    public interface EntityBase
    {
        IP_Web.Models.BaseForm.FormMode FormMode { get; set; }
        UserInfo userinfo { get; set; }
        string ACTIVE { get; set; }
        string TRX_DATE { get; set; }
        string TRX_USER_KEY { get; set; }
        int TRX_USER_SERIAL_KEY { get; set; }
        string TRX_USER_NAME { get; set; }
    }

    public class RptUser : EntityBase
    {
        #region

        [DisplayName("使用者識別碼")]
        public string USER_KEY { get; set; }

        [DisplayName("使用者修改次數")]
        public int USER_SERIAL_KEY { get; set; }

        [DisplayName("使用者代碼")]
        public string USER_ID { get; set; }

        [DisplayName("使用者名稱")]
        public string USER_NAME { get; set; }

        [DisplayName("職稱")]
        public string JOB_TITLE { get; set; }

        [DisplayName("登入密碼")]
        public string PASSWORD { get; set; }

        [DisplayName("電子信箱")]
        public string E_MAIL { get; set; }

        [DisplayName("電話")]
        public string TELEPHONE { get; set; }

        [DisplayName("分機")]
        public string EXTENSION { get; set; }

        [DisplayName("IP")]
        public string IP_ADR { get; set; }

        [DisplayName("手機")]
        public string MOBILE_PHONE { get; set; }

        [DisplayName("初次註冊")]
        public string FIRST_TIME { get; set; }

        [DisplayName("資料狀態")]
        public string ACTIVE { get; set; }

        [DisplayName("最後修改日期")]
        public string TRX_DATE { get; set; }

        [DisplayName("最後修改人員")]
        public string TRX_USER_KEY { get; set; }

        [DisplayName("最後修改人員次數")]
        public int TRX_USER_SERIAL_KEY { get; set; }

        public string USER_GROUP_KEY { get; set; }
        public string USER_GROUP_NAME { get; set; }
        #endregion
        public List<string> ShowColumnName { get; set; }
        public BaseForm.FormMode FormMode { get; set; }
        public string[] Header = { "USER_ID", "USER_NAME", "JOB_TITLE", "PASSWORD", "E_MAIL", "TELEPHONE", "EXTENSION", "MOBILE_PHONE", "ACTIVE", "TRX_DATE", "TRX_USER_KEY", "TRX_USER_SERIAL_KEY" };

        public UserInfo userinfo
        {
            get
            {
                throw new NotImplementedException();
            }
            set
            {
                throw new NotImplementedException();
            }
        }

        public string TRX_USER_NAME { get; set; }
    }

    public class RptGroup : EntityBase
    {
        [DisplayName("使用者群組識別碼")]
        public string USER_GROUP_KEY { get; set; }

        [DisplayName("使用者群組修改次數")]
        public int USER_GROUP_SERIAL_KEY { get; set; }

        [DisplayName("使用者群組代碼")]
        public string USER_GROUP_ID { get; set; }

        [DisplayName("使用者群組名稱")]
        public string USER_GROUP_NAME { get; set; }

        [DisplayName("使用者群組描述")]
        public string USER_GROUP_DESC { get; set; }

        [DisplayName("資料狀態")]
        public string ACTIVE { get; set; }

        [DisplayName("最後修改日期")]
        public string TRX_DATE { get; set; }

        [DisplayName("最後修改人員")]
        public string TRX_USER_KEY { get; set; }

        [DisplayName("最後修改人員名稱")]
        public string TRX_USER_NAME { get; set; }

        [DisplayName("最後修改人員次數")]
        public int TRX_USER_SERIAL_KEY { get; set; }

        public virtual ICollection<RptUser> Users { get; set; }
        public BaseForm.FormMode FormMode { get; set; }
        public UserInfo userinfo { get; set; }
        public Dictionary<string, string> GroupList { get; set; }
        public List<RptUser> AvailableUsers { get; set; }
        public List<RptUser> RequestedUsers { get; set; }
        public string[] AvailableSelected { get; set; }
        public string[] RequestedSelected { get; set; }
        public string SavedRequested { get; set; }
    }

    public class RptUserGroup : EntityBase
    {
        [DisplayName("群組對應識別碼")]
        public string USER_USER_GROUP_KEY { get; set; }

        [DisplayName("群組對應識別碼修改次數")]
        public int USER_USER_GROUP_SERIAL_KEY { get; set; }

        [DisplayName("使用者識別碼")]
        public string USER_KEY { get; set; }

        [DisplayName("使用者群組識別碼")]
        public string USER_GROUP_KEY { get; set; }

        public string NEW_USER_GROUP_KEY { get; set; }

        [DisplayName("使用者群組代碼")]
        public string USER_GROUP_ID { get; set; }

        [DisplayName("使用者群組名稱")]
        public string USER_GROUP_NAME { get; set; }

        [DisplayName("資料狀態")]
        public string ACTIVE { get; set; }

        [DisplayName("最後修改日期")]
        public string TRX_DATE { get; set; }

        [DisplayName("最後修改人員")]
        public string TRX_USER_KEY { get; set; }

        [DisplayName("最後修改人員名稱")]
        public string TRX_USER_NAME { get; set; }

        [DisplayName("最後修改人員次數")]
        public int TRX_USER_SERIAL_KEY { get; set; }

        public BaseForm.FormMode FormMode { get; set; }
        public UserInfo userinfo { get; set; }
        public List<RptUser> DetialData { get; set; }
        public Dictionary<string, string> GroupList { get; set; }
        public List<RptUser> AvailableUsers { get; set; }
        public List<RptUser> RequestedUsers { get; set; }
        public string[] AvailableSelected { get; set; }
        public string[] RequestedSelected { get; set; }
        public string SavedRequested { get; set; }
    }

    public class UserUserGroup
    {
        public IEnumerable<RptGroup> UserGroup { get; set; }
        public IEnumerable<RptUser> User { get; set; }
    }

    public class GroupFunction
    {
        public IEnumerable<RptGroup> UserGroups { get; set; }
        public IEnumerable<RptFunction> RptFunctions { get; set; }
        public BaseForm.FormMode FormMode { get; set; }
        public List<RptFunction> FunList { get; set; }
        public List<RptFunction> SelectedFunList { get; set; }
        public RptGroup UserGroup { get; set; }
        public RptFunction RptFunction { get; set; }
        public string CurrentRowKey { get; set; }
        public string Selected { get; set; }
    }

    public class RptFunction : EntityBase
    {
        [DisplayName("功能識別碼")]
        public string FUNCTION_KEY { get; set; }

        [DisplayName("功能修改次數")]
        public int FUNCTION_SERIAL_KEY { get; set; }

        [DisplayName("功能代碼")]
        public string FUNCTION_ID { get; set; }

        [DisplayName("功能名稱")]
        public string FUNCTION_NAME { get; set; }

        [DisplayName("功能描述")]
        public string FUNCTION_DESC { get; set; }

        [DisplayName("功能類型")]
        public string FUNCTION_TYPE { get; set; }

        public string FUNCTION_TYPE_NAME { get; set; }
        public string NEW_FUNCTION_TYPE { get; set; }

        [DisplayName("功能類型")]
        public string ROOT_TYPE { get; set; }

        public string ROOT_TYPE_NAME { get; set; }
        public string NEW_ROOT_TYPE { get; set; }

        [DisplayName("父階功能識別碼")]
        public string FATHER_FUNCTION_KEY { get; set; }

        public string FATHER_FUNCTION_NAME { get; set; }
        public string NEW_FATHER_FUNCTION_KEY { get; set; }

        [DisplayName("排列序號")]
        public int SEQUENCE { get; set; }

        [DisplayName("是否為子項目")]
        public string SUB_ITEM { get; set; }

        [DisplayName("動作名稱")]
        public string ACTION { get; set; }

        [DisplayName("控制器名稱")]
        public string CONTROLLER { get; set; }

        [DisplayName("資料狀態")]
        public string ACTIVE { get; set; }

        [DisplayName("最後修改日期")]
        public string TRX_DATE { get; set; }

        [DisplayName("最後修改人員")]
        public string TRX_USER_KEY { get; set; }

        [DisplayName("最後修改人員次數")]
        public int TRX_USER_SERIAL_KEY { get; set; }

        [DisplayName("最後修改人員名稱")]
        public string TRX_USER_NAME { get; set; }

        public Dictionary<string, string> FunctionList { get; set; }
        public Dictionary<string, string> RootType { get; set; }
        public Dictionary<string, string> FunctionType { get; set; }
        public BaseForm.FormMode FormMode { get; set; }

        public UserInfo userinfo
        {
            get
            {
                throw new NotImplementedException();
            }
            set
            {
                throw new NotImplementedException();
            }
        }
    }

    public class RptUserGroupFunction : EntityBase
    {
        public BaseForm.FormMode FormMode { get; set; }

        public UserInfo userinfo
        {
            get
            {
                throw new NotImplementedException();
            }
            set
            {
                throw new NotImplementedException();
            }
        }

        public string ACTIVE
        {
            get
            {
                throw new NotImplementedException();
            }
            set
            {
                throw new NotImplementedException();
            }
        }

        public string TRX_DATE
        {
            get
            {
                throw new NotImplementedException();
            }
            set
            {
                throw new NotImplementedException();
            }
        }

        public string TRX_USER_KEY
        {
            get
            {
                throw new NotImplementedException();
            }
            set
            {
                throw new NotImplementedException();
            }
        }

        public string TRX_USER_NAME
        {
            get
            {
                throw new NotImplementedException();
            }
            set
            {
                throw new NotImplementedException();
            }
        }

        public int TRX_USER_SERIAL_KEY
        {
            get
            {
                throw new NotImplementedException();
            }
            set
            {
                throw new NotImplementedException();
            }
        }
    }

    public class ComboBoxList : EntityBase
    {
        [DisplayName("COMBOBOX識別碼")]
        public string COMBOBOX_KEY { get; set; }

        [DisplayName("COMBOBOX修改次數")]
        public int COMBOBOX_SERIAL_KEY { get; set; }

        [DisplayName("對應Table的欄位名稱")]
        public string DATA_TYPE { get; set; }

        [DisplayName("清單型態名稱")]
        public string DATA_TYPE_NAME { get; set; }

        [DisplayName("清單代號")]
        public string DATA_ID { get; set; }

        [DisplayName("清單名稱")]
        public string DATA_NAME { get; set; }

        [DisplayName("清單顯示時資料的排列順序")]
        public int SORTING_CODE { get; set; }

        [DisplayName("預設值")]
        public string DEFAULT_VALUE { get; set; }

        [DisplayName("預留欄位")]
        public string RESERVE { get; set; }

        [DisplayName("資料狀態")]
        public string ACTIVE { get; set; }

        [DisplayName("交易時間")]
        public string TRX_DATE { get; set; }

        [DisplayName("資料產生人員識別碼")]
        public string TRX_USER_KEY { get; set; }

        [DisplayName("資料產生人員修改次數")]
        public int TRX_USER_SERIAL_KEY { get; set; }

        public string NEW_DATA_TYPE { get; set; }
        public Dictionary<string, string> ComboBoxlist { get; set; }
        public BaseForm.FormMode FormMode { get; set; }

        public UserInfo userinfo { get; set; }

        public string TRX_USER_NAME
        {
            get
            {
                throw new NotImplementedException();
            }
            set
            {
                throw new NotImplementedException();
            }
        }
    }

    public class Notice : EntityBase
    {
        [DisplayName("公告識別碼")]
        public string NOTICE_KEY { get; set; }

        [DisplayName("公告修改次數")]
        public int NOTICE_SERIAL_KEY { get; set; }

        [DisplayName("主旨")]
        public string NOTICE_TITLE { get; set; }

        [DisplayName("內容")]
        public string NOTICE_CONTENT { get; set; }

        [DisplayName("分類群組")]
        public string NOTICE_GROUP { get; set; }

        [DisplayName("資料狀態")]
        public string ACTIVE { get; set; }

        [DisplayName("交易時間")]
        public string TRX_DATE { get; set; }

        [DisplayName("資料產生人員識別碼")]
        public string TRX_USER_KEY { get; set; }

        [DisplayName("資料產生人員修改次數")]
        public int TRX_USER_SERIAL_KEY { get; set; }

        public BaseForm.FormMode FormMode { get; set; }

        public UserInfo userinfo { get; set; }

        public string TRX_USER_NAME
        {
            get
            {
                throw new NotImplementedException();
            }
            set
            {
                throw new NotImplementedException();
            }
        }
    }

    public class Statistics
    {
        public string COMBOBOX_KEY { get; set; }
        public string DATA_ID { get; set; }
        public string DATA_NAME { get; set; }
        public string DATA_TYPE { get; set; }
    }
}