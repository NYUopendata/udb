using System.Collections.Generic;
using System.Data;

namespace IP_Web.Models
{
    public interface IUserService
    {
        uUser GetUser(string name);

        uUser GetUser(string name, string password);
    }

    public interface IServer
    {
        string ClientIP { get; }
        string ClientName { get; }
        //string LocalIP { get; }
        //string LocalName { get; }

        string UserKey { get; }
        decimal UserSerialKey { get; }

        string[] GetCustomizeSysKey(string IDType, string ID, int serialLen, int Count);

        //string[] GetCustomizeSysKeyBySetting(SerialBasicInfo info, string IDType, int count);
        string[] GetSysKey(string ID, int count);

        DataTable GetDataReader(string sql, string tableName);

        DataTable GetDataReader(string sql);

        DataSet GetDataSet(string sql);

        DataSet GetDataSet(string sql, string tableName);

        DataSet GetDataSet(UDbCommand cmd);

        DataSet GetDataSet(UDbCommand cmd, string tableName);

        DataSet GetDataSetbyListString(List<string> sql);

        DataSet GetDataSetbySqls(List<string> sql);

        DataSet GetDataSetSchema(string tableName);

        //ExtendTableFactory ExtendTableFactory { get;}
        //DataSet GetExtendedTableStructure(string masterTableName);
        //Dictionary<string, SExtendedTableCache> GetExtendedTableInfo();

        string GetSysDateTime();

        void SQLExec(string sql, int count);

        void SQLExec(string sql);

        void SQLExec(List<string> sql);

        //TransCollector TransDataCollector { get; }
        bool UpdateDataSet(DataSet ds);

        void UpdateTransData();
    }
}