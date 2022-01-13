using ImportExcel.OpenDataInputModel.Shared.Command;
using IP_Web.DataAccess.IP;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.School.SirdDirectorAndSupervisor.Command
{
    public class BatchInsertDirectorAndSupervisorCommand
    {
        public IEnumerable<string> Keys { get; set; }
        public string DataSource { get; set; }

        public IEnumerable<DirectorAndSupervisor> Rows { get; set; }

        public BatchInsertDirectorAndSupervisorCommand()
        {

        }

        public BatchInsertDirectorAndSupervisorCommand(string[] keys, string dataSource, IEnumerable<DirectorAndSupervisor> rows)
        {
            Keys = keys;
            Rows = rows;
            DataSource = dataSource;
        }
    }

    public class BatchInsertDirectorAndSupervisorCommandHandler
        : IEventHandler<BatchInsertDirectorAndSupervisorCommand>
    {
        private Agent_Conn _agentRepository;
        public BatchInsertDirectorAndSupervisorCommandHandler(Agent_Conn agentRepository)
        {
            _agentRepository = agentRepository;
        }

        public DataTable Data()
        {
            DataTable obj = new DataTable();
            DataColumn dc = obj.Columns.Add("RPT_SEQ", typeof(int));
            dc.AutoIncrement = true;
            obj.Columns.Add("DIRECTOR_AND_SUPERVISOR_KEY");
            obj.Columns.Add("DIRECTOR_AND_SUPERVISOR_SERIAL_KEY", typeof(int));
            obj.Columns.Add("YEAR", typeof(int));
            obj.Columns.Add("DATA_SOURCE");
            obj.Columns.Add("UNIVERSITY_KEY");
            obj.Columns.Add("CORPORATE_NAME");
            obj.Columns.Add("STATUS");
            obj.Columns.Add("GENDER");
            obj.Columns.Add("NAME", typeof(string));
            obj.Columns.Add("PERIOD");
            obj.Columns.Add("BEGIN_DATE");
            obj.Columns.Add("END_DATE");
            obj.Columns.Add("HAVE_DATA");
            obj.Columns.Add("ACTIVE");
            obj.Columns.Add("TRX_DATE");
            obj.Columns.Add("TRX_USER_KEY");
            obj.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
            return obj;
        }
        public void Handle(BatchInsertDirectorAndSupervisorCommand request)
        {
            request.Rows.ToList().ForEach(x => x.DataSource = request.DataSource);
            List<string> lstsql = new List<string>();
            string[] keys = request.Keys.ToArray();
            string trxDate= IPEntities.GetSysDateTime();
            int i = 0;
            DataTable insertDataTable = Data();
            insertDataTable.TableName = "SIRD_DIRECTOR_AND_SUPERVISOR_LIST";
            foreach (var data in request.Rows)
            {
                DataRow dr = insertDataTable.NewRow();
                dr["DIRECTOR_AND_SUPERVISOR_KEY"] = keys[i];
                dr["DIRECTOR_AND_SUPERVISOR_SERIAL_KEY"] = 1;
                dr["YEAR"] = data.Year;
                dr["DATA_SOURCE"] = data.DataSource;
                dr["UNIVERSITY_KEY"] = data.UniversityKey;
                dr["CORPORATE_NAME"] = data.CorporateName;
                dr["STATUS"] = data.JobTitle;
                dr["GENDER"] = data.Gender;
                dr["NAME"] = data.Name;
                dr["PERIOD"] = data.Period;
                dr["BEGIN_DATE"] = data.BeginDate ?? "-";
                dr["END_DATE"] = data.EndDate ?? "-";
                dr["HAVE_DATA"] = Public.YN.Y.ToString();
                dr["ACTIVE"] = Public.YN.N.ToString();
                dr["TRX_DATE"] = trxDate;
                dr["TRX_USER_KEY"] = "Robot";
                dr["TRX_USER_SERIAL_KEY"] = 1;
                insertDataTable.Rows.Add(dr);
                i++;
            }
            _agentRepository.ExecuteSqlBulkInsert(insertDataTable);
        }
    }
}
