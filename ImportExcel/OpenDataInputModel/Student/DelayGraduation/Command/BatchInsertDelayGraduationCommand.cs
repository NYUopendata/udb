using ImportExcel.OpenDataInputModel.Shared.Command;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Student.DelayGraduation.Command
{
    public class BatchInsertDelayGraduationCommand
    {
        public IEnumerable<string> Keys { get; set; }
        public string DataSource { get; set; }
        public string TrxDate { get; set; }

        public IEnumerable<DelayGraduation> Rows { get; set; }

        public BatchInsertDelayGraduationCommand()
        {

        }

        public BatchInsertDelayGraduationCommand(string[] keys, string dataSource, IEnumerable<DelayGraduation> rows,string trxDate)
        {
            Keys = keys;
            Rows = rows;
            DataSource = dataSource;
            TrxDate = trxDate;
        }
    }

    public class BatchInsertDelayGraduationCommandHandler
        : IEventHandler<BatchInsertDelayGraduationCommand>
    {
        private Agent_Conn _agentRepository;
        public BatchInsertDelayGraduationCommandHandler(Agent_Conn agentRepository)
        {
            _agentRepository = agentRepository;
        }
        public DataTable Data()
        {
            DataTable obj = new DataTable();
            DataColumn dc = obj.Columns.Add("RPT_SEQ", typeof(int));
            dc.AutoIncrement = true;
            obj.Columns.Add("DELAY_GRADUATION_KEY");
            obj.Columns.Add("DELAY_GRADUATION_SERIAL_KEY", typeof(int));
            obj.Columns.Add("RPT_MST_KEY");
            obj.Columns.Add("DATA_SOURCE");
            obj.Columns.Add("UNIVERSITY_KEY");
            obj.Columns.Add("COLLAGE_NAME");
            obj.Columns.Add("ISCED_ID");
            obj.Columns.Add("DEPARTMENT_ID");
            obj.Columns.Add("DEPARTMENT_NAME");
            obj.Columns.Add("SYSTEM_ID");
            obj.Columns.Add("GENDER");
            obj.Columns.Add("STATUS");
            obj.Columns.Add("DELAY_TIME", typeof(int));
            obj.Columns.Add("FACTOR");
            obj.Columns.Add("COUNT", typeof(int));
            obj.Columns.Add("HAVE_DATA");
            obj.Columns.Add("ACTIVE");
            obj.Columns.Add("TRX_DATE");
            obj.Columns.Add("TRX_USER_KEY");
            obj.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
            return obj;
        }

        public void Handle(BatchInsertDelayGraduationCommand request)
        {
            string[] keys = request.Keys.ToArray();
            int i = 0;
            DataTable insertDataTable = Data();
            insertDataTable.TableName = "SIRD_DELAY_GRADUATION_STATISTICS";
            foreach (var data in request.Rows)
            {
                foreach (var item in data.DelayFactors)
                {
                    DataRow dr = insertDataTable.NewRow();
                    dr["DELAY_GRADUATION_KEY"] = keys[i].Trim();
                    dr["DELAY_GRADUATION_SERIAL_KEY"] = 1;
                    dr["RPT_MST_KEY"] = data.Period.Key;
                    dr["DATA_SOURCE"] = request.DataSource;
                    dr["UNIVERSITY_KEY"] = data.University.Key;
                    dr["COLLAGE_NAME"] = data.College;
                    dr["DEPARTMENT_ID"] = data.Department.ISCED;
                    dr["ISCED_ID"] = data.Department.ISCED;
                    dr["DEPARTMENT_NAME"] = data.Department.Name;
                    dr["SYSTEM_ID"] = data.EduSystem.Key;
                    dr["GENDER"] = data.Gender.Id    ;
                    dr["STATUS"] = data.Identity.Id;
                    dr["DELAY_TIME"] = data.DelayTime;
                    dr["FACTOR"] = item.Factor;
                    dr["COUNT"] = item.Count;
                    dr["HAVE_DATA"] = Public.YN.Y.ToString();
                    dr["ACTIVE"] = Public.YN.N.ToString();
                    dr["TRX_DATE"] = request.TrxDate;
                    dr["TRX_USER_KEY"] = "Robot";
                    dr["TRX_USER_SERIAL_KEY"] = 1;
                    insertDataTable.Rows.Add(dr);
                    i++;
                }
            }
            _agentRepository.ExecuteSqlBulkInsert(insertDataTable);
        }
    }
}
