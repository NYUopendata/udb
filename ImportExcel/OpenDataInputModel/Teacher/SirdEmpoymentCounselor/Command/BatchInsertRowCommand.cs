using ImportExcel.OpenDataInputModel.Shared.Command;
using ImportExcel.OpenDataInputModel.Teacher.SirdEmpoymentCounselor.Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Teacher.SirdEmpoymentCounselor.Command
{
    public class BatchInsertRowCommand
    {
        public IEnumerable<string> Keys { get; set; }
        public string DataSource { get; set; }
        public string TrxDate { get; set; }
        public IEnumerable<EmploymentCounselor> Rows { get; set; }
    }

    public class BatchInsertRowCommandHandler : IEventHandler<BatchInsertRowCommand>
    {
        private Agent_Conn _agentRepository;
        public BatchInsertRowCommandHandler(Agent_Conn agentRepository)
        {
            _agentRepository = agentRepository;
        }

        public DataTable Data()
        {
            DataTable obj = new DataTable();
            obj.TableName = "SIRD_EMPLOYMENT_COUNSELOR";
            DataColumn dc = obj.Columns.Add("RPT_SEQ", typeof(int));
            dc.AutoIncrement = true;
            obj.Columns.Add("EMPLOYMENT_COUNSELOR_KEY");
            obj.Columns.Add("EMPLOYMENT_COUNSELOR_SERIAL_KEY", typeof(int));
            obj.Columns.Add("DATA_SOURCE");
            obj.Columns.Add("RPT_MST_KEY");
            obj.Columns.Add("UNIVERSITY_KEY");
            obj.Columns.Add("SERVICE_KIND");
            obj.Columns.Add("HAVE_LICENSE");
            obj.Columns.Add("COUNSELOR");
            obj.Columns.Add("EMPLOYMENT_COUNSELOR");
            obj.Columns.Add("HAVE_DATA");
            obj.Columns.Add("ACTIVE");
            obj.Columns.Add("TRX_DATE");
            obj.Columns.Add("TRX_USER_KEY");
            obj.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
            return obj;
        }

        public void Handle(BatchInsertRowCommand request)
        {
            string[] keys = request.Keys.ToArray();
            int i = 0;
            DataTable insertDataTable = Data();
            foreach (var data in request.Rows)
            {
                DataRow dr = insertDataTable.NewRow();
                dr["EMPLOYMENT_COUNSELOR_KEY"] = keys[i];
                dr["EMPLOYMENT_COUNSELOR_SERIAL_KEY"] = 1;
                dr["RPT_MST_KEY"] = data.Period.Key;
                dr["DATA_SOURCE"] = request.DataSource;
                dr["UNIVERSITY_KEY"] = data.University.Key;
                dr["SERVICE_KIND"] = data.Regular.Id;
                dr["HAVE_LICENSE"] = data.HaveLicense.Value;
                dr["COUNSELOR"] = data.Counselist.Value;
                dr["EMPLOYMENT_COUNSELOR"] = data.EmploymentCounselist.Value;
                dr["HAVE_DATA"] = Public.YN.Y.ToString();
                dr["ACTIVE"] = Public.YN.N.ToString();
                dr["TRX_DATE"] = request.TrxDate;
                dr["TRX_USER_KEY"] = "Robot";
                dr["TRX_USER_SERIAL_KEY"] = 1;
                insertDataTable.Rows.Add(dr);
                i++;
            }
            _agentRepository.ExecuteSqlBulkInsert(insertDataTable);
        }
    }
}
