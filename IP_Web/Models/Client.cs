using System;
using System.Collections.Generic;
using System.Data;

namespace IP_Web.Models
{
    public partial class Client : IServer
    {
        private UserInfo userInfo;
        private UserInfo loginUserInfo;

        //private TransCollector transDataCollector;    //收集交易資料的dataset
        private List<string> SQL = new List<string>();

        private ConnDB objConn = new ConnDB();

        public string ClientIP
        {
            get { throw new NotImplementedException(); }
        }

        public string ClientName
        {
            get { throw new NotImplementedException(); }
        }

        public string UserKey
        {
            get { throw new NotImplementedException(); }
        }

        public decimal UserSerialKey
        {
            get { throw new NotImplementedException(); }
        }

        public string[] GetCustomizeSysKey(string IDType, string ID, int serialLen, int Count)
        {
            throw new NotImplementedException();
        }

        public string[] GetSysKey(string ID, int count)
        {
            return objConn.GetKey(ID, count);
        }

        public System.Data.DataTable GetDataReader(string sql, string tableName)
        {
            DataTable dt = new DataTable();
            string strTableName = (tableName == string.Empty) ? "DATA" : tableName;
            dt = objConn.GetDataReader(sql, tableName);
            return dt;
        }

        public System.Data.DataTable GetDataReader(string sql)
        {
            return GetDataReader(sql, "Data");
        }

        public System.Data.DataSet GetDataSet(string sql)
        {
            return GetDataSet(sql, "Data");
        }

        public System.Data.DataSet GetDataSet(string sql, string tableName)
        {
            DataSet ds;
            string strTableName = (tableName == string.Empty) ? "DATA" : tableName;
            ds = MemoryCache.Cache.Get(sql, tableName, () => objConn.GetDataSet(sql, strTableName));
            return ds;
        }

        public System.Data.DataSet GetDataSet(UDbCommand cmd)
        {
            throw new NotImplementedException();
        }

        public System.Data.DataSet GetDataSet(UDbCommand cmd, string tableName)
        {
            throw new NotImplementedException();
        }

        public System.Data.DataSet GetDataSetbyListString(List<string> sql)
        {
            throw new NotImplementedException();
        }

        public System.Data.DataSet GetDataSetbySqls(List<string> sql)
        {
            DataSet ds = objConn.GetDataSetbyListString(sql);
            return ds;
        }

        public System.Data.DataSet GetDataSetSchema(string tableName)
        {
            throw new NotImplementedException();
        }

        public string GetSysDateTime()
        {
            return objConn.GetCurrentSysDateTime();
        }

        public void SQLExec(string sql, int count)
        {
            throw new NotImplementedException();
        }

        public void SQLExec(string sql)
        {
            string Error = string.Empty;
            objConn.SQLExec(sql, out Error);
        }

        public void SQLExec(List<string> sql)
        {
            string Error = string.Empty;
            objConn.SQLExec(sql.ToArray(), out Error);
        }

        public bool UpdateDataSet(System.Data.DataSet ds)
        {
            string Error = string.Empty;
            objConn.UpdateDataSet(ds, out Error);
            if (string.IsNullOrEmpty(Error))
                return true;
            else
                return false;
        }

        public void UpdateTransData()
        {
            throw new NotImplementedException();
        }
    }
}