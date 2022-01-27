using Infrastructure.Helper.Log;
using IP_Web.Domain.Report;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Transactions;
using System.Web;

namespace IP_Web.Domain.Report
{
    public class SqlBulkWrite
    {
        SqlBulkCopy sqlBulkCopy;
        string Connectionstring = ConfigurationManager.ConnectionStrings["HEIP_Conn"].ConnectionString;

        public SqlBulkWrite()
        {
           
            sqlBulkCopy =new SqlBulkCopy(Connectionstring);
           
            sqlBulkCopy.BatchSize = 1000;
            sqlBulkCopy.NotifyAfter = 100;
            sqlBulkCopy.SqlRowsCopied +=
                (o, args) =>
                {
                    var s = args.RowsCopied;
                };
            sqlBulkCopy.BulkCopyTimeout = 60;
            sqlBulkCopy.ColumnMappings.Add("DOWNLOAD_LOG_KEY", "DOWNLOAD_LOG_KEY");
            sqlBulkCopy.ColumnMappings.Add("DOWNLOAD_LOG_SERIAL_KEY", "DOWNLOAD_LOG_SERIAL_KEY");
            sqlBulkCopy.ColumnMappings.Add("USER_ID", "USER_ID");
            sqlBulkCopy.ColumnMappings.Add("IP_ADR", "IP_ADR");
            sqlBulkCopy.ColumnMappings.Add("ACTION", "ACTION");
            sqlBulkCopy.ColumnMappings.Add("ACTIVE", "ACTIVE");
            sqlBulkCopy.ColumnMappings.Add("TRX_DATE", "TRX_DATE");
            sqlBulkCopy.ColumnMappings.Add("TRX_USER_KEY", "TRX_USER_KEY");
            sqlBulkCopy.ColumnMappings.Add("TRX_USER_SERIAL_KEY", "TRX_USER_SERIAL_KEY");
            sqlBulkCopy.ColumnMappings.Add("SYSTEM_NAME", "SYSTEM_NAME");
            sqlBulkCopy.ColumnMappings.Add("EVENT_NAME", "EVENT_NAME");
            sqlBulkCopy.ColumnMappings.Add("EVENT_ID", "EVENT_ID");
            sqlBulkCopy.ColumnMappings.Add("HOST_IP", "HOST_IP");

            sqlBulkCopy.DestinationTableName = "dbo.SYS_DOWNLOAD_TEST_LOG";
        }
                  
    
        public void Import<T>(IList<T> data)
        {

            using (var transaction =new TransactionScope(TransactionScopeOption.Suppress))
            {
                using (var sql = new SqlConnection(Connectionstring))
                {
                    sql.Open();
                    using(sqlBulkCopy)
                    {
                        var dt = ListToDataTabe.ConvertToDataTable(data);
                        var ErrorImportPath = $@"{AppDomain.CurrentDomain.BaseDirectory}\Log\ErrorImport";

                        if (!Directory.Exists(ErrorImportPath))                      
                            Directory.CreateDirectory(ErrorImportPath);
                        DateTime.Now.ToString("yyy-MM-dd");
                        
                        try
                        {
                            sqlBulkCopy.WriteToServer(dt);
                        }
                        catch (Exception ex)
                        {
                            foreach (DataRow dr in dt.Rows)
                            {
                                for (int i = 0; i < dr.ItemArray.Length; i++)
                                {
                                    Debug.WriteLine($@"{dr.Table.Columns[i].ColumnName}:{dr[i]}");
                                    SaveToCSV(dt, $@"{ErrorImportPath}\{DateTime.Now.ToString("yyy-MM-dd")}.csv");
                                }
                            }

                            var errormessage =ex.Message;
                        }
                     
                        transaction.Complete();
                    }
                    sql.Close();
                }                
            }  
    }
        public void SaveToCSV(DataTable dt, string FilePath)
        {
            string data = "";
            StreamWriter wr = new StreamWriter(FilePath, false, System.Text.Encoding.Default);
            foreach (DataColumn column in dt.Columns)
            {
                data += column.ColumnName + ",";
            }
            data += "\n";
            wr.Write(data);
            data = "";

            foreach (DataRow row in dt.Rows)
            {
                foreach (DataColumn column in dt.Columns)
                {
                    data += row[column].ToString().Trim() + ",";
                }
                data += "\n";
                wr.Write(data);
                data = "";
            }
            data += "\n";

            wr.Dispose();
            wr.Close();
        }
    }
}