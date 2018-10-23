using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Reflection;
using System.Web.Mvc;

namespace IP_Web.Models
{
    public class StaticModel
    {
        public static List<int> createStaticData()
        {
            List<int> c_data = new List<int>();
            c_data.Add(70);
            return c_data;
        }

        public static List<int> createStaticFemaleData()
        {
            List<int> c_data = new List<int>();
            c_data.Add(30);
            return c_data;
        }
    }

    public class HideItem
    {
        private string Name { get; set; }
        private int Index { get; set; }
    }

    public class TableBase
    {
        public string SqlMasterQuery { get; set; }
        public string SqlLogQuery { get; set; }
        public string SqlHideQuery { get; set; }
        public string MasterTableName { get; set; }
        public string LogTableName { get; set; }
        public string SqlMasterSQLConstrain { get; set; }
        public string SqlLogConstrain { get; set; }
        public string ShowFilter { get; set; }
        public string MasterKeyColumnName { get; set; }
        public string MasterSerialKeyColumnName { get; set; }
        public string SqlHideDataQuery { get; set; }

        private DataTable _MasterTable;

        [DisplayName("主要顯示資料表")]
        public DataTable MasterTable
        {
            get { return _MasterTable; }
        }

        private DataTable _DetailTable;

        [DisplayName("次要顯示資料表")]
        public DataTable DetailTable
        {
            get { return _DetailTable; }
        }

        private DataTable _LogTable;

        [DisplayName("LOG資料表")]
        public DataTable LogTable
        {
            get { return _LogTable; }
        }

        private DataTable _HideTable;

        public DataTable HideTable
        {
            get { return _HideTable; }
        }

        public TableBase()
        {
        }

        public void Bind()
        {
            this._MasterTable = GetMasterData().Tables[0];
        }

        public DataSet GetMasterData()
        {
            string sql = @"SELECT *
FROM ({0}) BRM
WHERE 1=1
{1}";
            sql = string.Format(sql, SqlMasterQuery, SqlMasterSQLConstrain);
            return Client.ActiveucClient.GetDataSet(sql, "Master");
        }

        /// <summary>
        /// 取得隱藏資料
        /// </summary>
        /// <returns>隱藏資料</returns>
        public DataSet GetHideData()
        {
            string sql = @"SELECT *
FROM ({0}) BRM
WHERE 1=1
{1}";
            sql = string.Format(sql, SqlHideDataQuery, SqlMasterSQLConstrain);
            return Client.ActiveucClient.GetDataSet(sql, "Master");
        }

        /// <summary>
        /// 取得log table資料
        /// </summary>
        /// <param name="logKey">主table MasterKeyColumn 的值</param>
        /// <returns></returns>
        public DataSet GetLogData(string logKey)
        {
            string sql = @"SELECT *
FROM ({0}) BRM
WHERE BRM.{1}='{2}'
{3}";
            sql = string.Format(sql, SqlLogQuery
                                   , MasterKeyColumnName
                                   , logKey
                                   , SqlLogConstrain);
            return Client.ActiveucClient.GetDataSet(sql, "Log");
        }

        /// <summary>
        /// 取得Log table資料
        /// </summary>
        /// <param name="logKey">主table MasterKeyColumn 的值</param>
        /// <param name="logSerialKey">主table MasterSerialKeyColumn的值</param>
        /// <returns>取得的Log Table Data</returns>
        public DataSet GetLogData(string logKey, int logSerialKey)
        {
            string sql = @"SELECT *
FROM ({0}) BRM
WHERE BRM.{1}='{2}'
      AND BRM.{3}={4}
{5}";
            sql = string.Format(sql, SqlLogQuery
                                   , MasterKeyColumnName
                                   , logKey
                                   , MasterSerialKeyColumnName
                                   , logSerialKey
                                   , SqlLogConstrain);
            return Client.ActiveucClient.GetDataSet(sql, "Log");
        }

        #region
        /// <summary>
        /// 取得擴充欄位的DataSet資料
        /// </summary>
        /// <param name="ClassName">類別名稱</param>
        /// <param name="Key">目前欲修改的資料的KEY值</param>
        /// <param name="mui">文化特性</param>
        /// <returns>取得擴充的DataSet</returns>
        //public DataSet GetAttrData(string ClassName, string Key, CCulture mui)
        //{
        //    return GetAttrData(ClassName, Key, mui, ExtendColumnType.All);
        //}
        /// <summary>
        /// 取得擴充欄位的DataSet資料
        /// </summary>
        /// <param name="ClassName">類別名稱</param>
        /// <param name="Key">目前欲修改的資料的KEY值</param>
        /// <param name="mui">文化特性</param>
        /// <param name="coltype">擴充欄位的類型</param>
        /// <returns>取得擴充的DataSet</returns>
        //        public DataSet GetAttrData(string ClassName, string Key, CCulture mui, ExtendColumnType coltype)
        //        {
        //            ExtendDropDownDS = new DataSet();
        //            DataRow[] drSelect;
        //            string sql;
        //            #region 抓出擴充欄位的資訊
        //            DataSet ds = BRMPublic.GetExtend(ClassName, coltype, mui, MasterTableName);
        //            #endregion
        //            if (ds.Tables[0].Rows.Count == 0)
        //                return ds;
        //            #region 找出擴充欄位的下拉ExtDropDownDS
        //            ExtendDropDownDS = BRMPublic.GetExtendDropDownData(ds);
        //            #endregion
        //            #region 抓取此筆的所有資料
        //            sql = @"SELECT *
        //FROM {0}
        //WHERE {1}='{2}'";
        //            sql = string.Format(sql, MasterTableName, MasterKeyColumnName, Key);
        //            DataTable dtVal = CClient.ActiveucClient.GetDataSet(sql, "").Tables[0];

        //            #endregion
        //            foreach (DataRow dr in ds.Tables[0].Rows)
        //            {
        //                string Value = "";
        //                if (dtVal.Rows.Count > 0
        //                   && dtVal.Columns.Contains(dr["COLUMN_NAME"].ToString()))
        //                    Value = dtVal.Rows[0][dr["COLUMN_NAME"].ToString()].ToString().Trim();
        //                string DefaultValue = dr["DEFAULT_VALUE"].ToString().Trim();

        //                if (dr["DROPDOWN"].ToString() == "N")
        //                {
        //                    dr["VALUE"] = Value;
        //                    dr["NEW_VALUE"] = string.IsNullOrEmpty(Value) == false
        //                                    ? Value
        //                                    : DefaultValue;
        //                }
        //                else
        //                {
        //                    DataRow[] drDD = new DataRow[0];
        //                    if (string.IsNullOrEmpty(Value) == false)
        //                        drDD = ExtendDropDownDS.Tables[dr["COLUMN_NAME"].ToString()].Select(dr["VALUECOL_NAME"].ToString() + "='" + Value + "'");
        //                    if (drDD.Length > 0)
        //                    {
        //                        dr["VALUE"] = drDD[0][dr["DISPLAYCOL_NAME"].ToString()].ToString();
        //                        dr["NEW_VALUE"] = dr["VALUE"].ToString();
        //                    }
        //                    else if (string.IsNullOrEmpty(DefaultValue) == false)
        //                    {
        //                        drSelect = ExtendDropDownDS.Tables[dr["COLUMN_NAME"].ToString()].Select(dr["VALUECOL_NAME"].ToString() + "='" + DefaultValue + "'");
        //                        dr["NEW_VALUE"] = drSelect.Length > 0
        //                                        ? drSelect[0][dr["DISPLAYCOL_NAME"].ToString()].ToString().Trim()
        //                                        : null;
        //                    }
        //                    else
        //                        dr["NEW_VALUE"] = null;
        //                }
        //            }
        //            return ds;
        //        }
        #endregion
    }

    [AttributeUsage(AttributeTargets.Method, AllowMultiple = false, Inherited = true)]
    public class AcceptParameterAttribute : ActionNameSelectorAttribute
    {
        public string Name { get; set; }
        public string Value { get; set; }

        public override bool IsValidName(ControllerContext controllerContext, string actionName, MethodInfo methodInfo)
        {
            //return controllerContext.HttpContext.Request[Name] != null &&
            //    controllerContext.HttpContext.Request[Name] == Value;
            var req = controllerContext.RequestContext.HttpContext.Request;
            return req.Form[this.Name] == this.Value;
        }
    }

    public class Person
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public short Age { get; set; }
    }

    // public class AcceptParameterAttribute : ActionMethodSelectorAttribute
    // {
    //    public string Name { get; set; }
    //     public string Value { get; set; }

    //    public override bool IsValidForRequest(ControllerContext controllerContext, MethodInfo methodInfo)
    //    {
    //         var req = controllerContext.RequestContext.HttpContext.Request;
    //         return req.Form[this.Name] == this.Value;
    //    }
    //}
}