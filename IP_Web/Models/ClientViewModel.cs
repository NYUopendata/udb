using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data;

namespace IP_Web.Models
{
    public interface IDisplayModel
    {
        object ExportToModel(Type TargetType, params object[] context);

        void ImportFromModel(object model, params object[] context);
    }

    public class ClientViewModel : IDisplayModel
    {
        public List<string> Keywords { get; set; }
        public List<string> SelectedKeywords { get; set; }

        [StringLength(10, ErrorMessage = "The maximum length of field {0} is 10")]
        [Display(Name = "Item to add", Prompt = "Add new keyword")]
        public string ItemToAdd { get; set; }

        public ClientViewModel()
        {
            SelectedKeywords = new List<string>();
            ItemToAdd = "";
        }

        public object ExportToModel(Type TargetType, params object[] context)
        {
            return Keywords;
        }

        public void ImportFromModel(object model, params object[] context)
        {
            Keywords = model as List<string>;
            if (Keywords == null)
                Keywords = new List<string>();
        }

        private void test()
        {
        }
    }

    public class BaseForm
    {
        #region enum

        /// <summary> 畫面目前所在的模式
        /// </summary>
        public enum FormMode
        {
            /// <summary> 主畫面在一般模式
            /// </summary>
            Normal,

            /// <summary> 主畫面在新增模式
            /// </summary>
            AddNew,

            /// <summary> 主畫面在複製模式
            /// </summary>
            Copy,

            /// <summary> 主畫面在修改模式
            /// </summary>
            Modify,

            /// <summary> 主畫面在顯示模式
            /// </summary>
            Show,

            /// <summary> 主畫面在刪除模式
            /// </summary>
            Delete,
        }

        /// <summary> 最後一次資料更新的結果
        /// </summary>
        public enum UpdateResult
        {
            /// <summary> 最後一次更新資料庫成功(預設值)
            /// </summary>
            Success,

            /// <summary> 最後一次資料庫更新失敗
            /// </summary>
            DBUpdateFault,

            /// <summary> 使用者自行中斷更新
            /// </summary>
            UserCheckFault
        }

        #endregion enum

        public TableBase tableBase;
        private BaseFormEdit brmBaseEdit;
        public DataSet dataSetOthers = new DataSet();
        public string EditForm;
        public string MasterForm;
        public string Controller;

        public UserInfo Userinfo
        {
            get { return _Userinfo; }
            set { _Userinfo = value; }
        }

        public FormMode CurrentFormMode
        {
            get;
            private set;
        }

        private UserInfo _Userinfo;
        private int Count = 12;
        private string logTableName;                       //log table 的名稱
        private string masterKeyColumnName;                //主要欄位名稱
        private string masterSerialKeyColumnName;          //主要更新次數欄位的名稱
        private string sqlMasterQuery;                     //「清單」的sql查詢語句
        private string sqlLogQuery;                        //「LOG」的sql查詢語句
        private string sqlHideDataQuery;                   //「隱藏資料」的sql查詢語句
        private string masterSqlConstrain;
        private string logSqlConstrain;
        public string MasterSQLConst { get { return masterSqlConstrain; } set { masterSqlConstrain = value; tableBase.SqlMasterSQLConstrain = value; } }
        public string LogSQLConst { get { return logSqlConstrain; } set { logSqlConstrain = value; tableBase.SqlLogConstrain = value; } }
        public string SQLMasterQuery { get { return sqlMasterQuery; } set { sqlMasterQuery = value; tableBase.SqlMasterQuery = value; } }
        public string SQLLogQuery { get { return sqlLogQuery; } set { sqlLogQuery = value; tableBase.SqlLogQuery = value; } }
        public string SQLHideDataQuery { get { return sqlHideDataQuery; } set { sqlHideDataQuery = value; tableBase.SqlHideDataQuery = value; } }
        public string MasterTableName { get { return tableBase.MasterTableName; } set { tableBase.MasterTableName = value; } }
        public string ShowFilter { get { return tableBase.ShowFilter; } set { tableBase.ShowFilter = value; } }
        public string LogTableName { get { return logTableName; } set { logTableName = value; tableBase.LogTableName = value; } }
        public string MasterKeyColumnName { get { return masterKeyColumnName; } set { masterKeyColumnName = value; tableBase.MasterKeyColumnName = value; } }
        public string MasterSerialKeyColumnName { get { return masterSerialKeyColumnName; } set { masterSerialKeyColumnName = value; tableBase.MasterSerialKeyColumnName = value; } }
        public List<string> ShowColumnName { get { return _ShowColumnName; } set { _ShowColumnName = value; } }
        private List<string> _ShowColumnName;
        public List<string> HideColumnName { get { return _HideColumnName; } set { _HideColumnName = value; } }
        private List<string> _HideColumnName;
        public string CurrentRowKey { get; set; }

        public BaseForm()
        {
            tableBase = new TableBase();
            _HideColumnName = new List<string>();
            _ShowColumnName = new List<string>();
        }

        public void Load()
        {
            #region 檢查參數

            if (MasterSQLConst == null)
                MasterSQLConst = "";
            if (LogSQLConst == null)
                LogSQLConst = "";
            if (string.IsNullOrEmpty(SQLMasterQuery))
            {
                //ShowMessage(this, "SQLMasterQuery is null！", IconType.Error);
                return;
            }
            if (string.IsNullOrEmpty(SQLLogQuery))
            {
                //ShowMessage(this, "SQLLogQuery is null！", IconType.Error);
                return;
            }
            if (string.IsNullOrEmpty(SQLHideDataQuery))
            {
                //ShowMessage(this, "SQLHideDataQuery is null", IconType.Error);
                return;
            }
            if (string.IsNullOrEmpty(MasterTableName))
            {
                //ShowMessage(this, "MasterTableName is null", IconType.Error);
                return;
            }
            if (string.IsNullOrEmpty(LogTableName))
            {
                //ShowMessage(this, "LogTableName is null", IconType.Error);
                return;
            }
            if (string.IsNullOrEmpty(MasterKeyColumnName))
            {
                //ShowMessage(this, "MasterKeyColumnName is null", IconType.Error);
                return;
            }
            if (string.IsNullOrEmpty(MasterSerialKeyColumnName))
            {
                //ShowMessage(this, "MasterSerialKeyColumnName is null", IconType.Error);
                return;
            }

            #endregion 檢查參數

            #region 取得Table資料

            tableBase.LogTableName = logTableName;
            tableBase.MasterKeyColumnName = masterKeyColumnName;
            tableBase.MasterSerialKeyColumnName = masterSerialKeyColumnName;
            tableBase.SqlMasterQuery = sqlMasterQuery;
            tableBase.SqlLogQuery = sqlLogQuery;
            tableBase.SqlHideDataQuery = sqlHideDataQuery;
            tableBase.SqlMasterSQLConstrain = MasterSQLConst;
            tableBase.SqlLogConstrain = logSqlConstrain;
            tableBase.Bind();
            SetColumn(tableBase.GetMasterData().Tables[0]);

            #endregion 取得Table資料

            CurrentFormMode = FormMode.Normal;
        }

        private void SetColumn(DataTable objdt)
        {
            foreach (DataColumn col in objdt.Columns)
            {
                if (!_HideColumnName.Contains(col.ColumnName))
                    _ShowColumnName.Add(col.ColumnName);
            }
        }

        public DataRow GetCurrentRow()
        {
            DataRow objdr = this.tableBase.MasterTable.Select(string.Format(@"{0}='{1}'", MasterKeyColumnName, CurrentRowKey))[0];
            return objdr;
        }
    }
}