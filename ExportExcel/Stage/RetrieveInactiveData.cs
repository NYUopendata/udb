using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.Sqlite;
using System;
using System.Data;
using System.Configuration;

namespace ExportExcel.Stage
{
    public class RetrieveInactiveData
    {
        private string path = ConfigurationSettings.AppSettings["ExportPath"];
        private string temporaryDBPath = "temporary.db"; 

        public RetrieveInactiveData(string reportId, string active)
        {
            StoreData(reportId, active);
        }

        private void StoreData(string reportId, string active)
        {
            using (var connection = new SqliteConnection("Data Source=" + path+temporaryDBPath))
            {
                connection.Open();
                              
                using (var command = connection.CreateCommand())
                {
                    command.CommandText = "CREATE TABLE IF NOT EXISTS TemporaryData (ReportId TEXT, Active TEXT)";
                    command.ExecuteNonQuery();
                }
             
                using (var insertCommand = connection.CreateCommand())
                {
                    insertCommand.CommandText = "INSERT INTO TemporaryData (ReportId, Active) VALUES (@ReportId, @Active)";
                    insertCommand.Parameters.AddWithValue("@ReportId", reportId);
                    insertCommand.Parameters.AddWithValue("@Active", active);
                    insertCommand.ExecuteNonQuery();
                }
            }
        }

        public List<(string ReportId, string Active)> RetrieveInactive()
        {
            var inactiveData = new List<(string ReportId, string Active)>();

            using (var connection = new SqliteConnection("Data Source=" + temporaryDBPath))
            {
                connection.Open();

                using (var command = connection.CreateCommand())
                {
                    command.CommandText = "SELECT ReportId, Active FROM TemporaryData WHERE Active = 'N'";
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            inactiveData.Add((reader.GetString(0), reader.GetString(1)));
                        }
                    }
                }
            }

            return inactiveData;
        }
    }
}
