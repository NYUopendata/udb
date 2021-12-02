using ImportExcel.OpenDataInputModel.Shared.Command;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Teacher.MoeTeacherAvgSalary.Command
{
    public class BatchInsertMoeTeacherAvgSalaryCommand
    {
        public IEnumerable<string> Keys { get; set; }
        public string DataSource { get; set; }
        public string TrxDate { get; set; }

        public IEnumerable<MoeTeacherAvgSalary> Rows { get; set; }

        public BatchInsertMoeTeacherAvgSalaryCommand()
        {

        }

        public BatchInsertMoeTeacherAvgSalaryCommand(string[] keys, string dataSource, IEnumerable<MoeTeacherAvgSalary> rows, string trxDate)
        {
            Keys = keys;
            Rows = rows;
            DataSource = dataSource;
            TrxDate = trxDate;
        }
    }

    public class BatchInsertMoeTeacherAvgSalaryCommandHandler : IEventHandler<BatchInsertMoeTeacherAvgSalaryCommand>
    {
        private Agent_Conn _agentRepository;
        public BatchInsertMoeTeacherAvgSalaryCommandHandler(Agent_Conn agentRepository)
        {
            _agentRepository = agentRepository;
        }
        public DataTable Data()
        {
            DataTable obj = new DataTable();
            obj.TableName = "MOE_TEACHER_AVG_SALARY";
            DataColumn dc = obj.Columns.Add("RPT_SEQ", typeof(int));
            dc.AutoIncrement = true;
            obj.Columns.Add("NON_REGULAR_AVG_SALARY_KEY");
            obj.Columns.Add("NON_REGULAR_AVG_SALARY_SERIAL_KEY", typeof(int));
            obj.Columns.Add("YEAR", typeof(int));
            obj.Columns.Add("DATA_SOURCE");
            obj.Columns.Add("UNIVERSITY_KEY");
            obj.Columns.Add("OFFICIAL_POST");
            obj.Columns.Add("TEACHER_KIND");
            obj.Columns.Add("CONTRACT_RANK");
            obj.Columns.Add("AVG_SALARY");
            obj.Columns.Add("AVG_RATIO");
            obj.Columns.Add("HAVE_DATA");
            obj.Columns.Add("ACTIVE");
            obj.Columns.Add("TRX_DATE");
            obj.Columns.Add("TRX_USER_KEY");
            obj.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
            return obj;
        }
        public void Handle(BatchInsertMoeTeacherAvgSalaryCommand request)
        {
            string[] key = request.Keys.ToArray();
            int i = 0;
            DataTable insertDataTable = Data();
            foreach (var data in request.Rows)
            {
                foreach (var item in data.AvgSalaries)
                {
                    DataRow dr = insertDataTable.NewRow();
                    dr["NON_REGULAR_AVG_SALARY_KEY"] = key[i].Trim();
                    dr["NON_REGULAR_AVG_SALARY_SERIAL_KEY"] = 1;
                    dr["YEAR"] = data.Year;
                    dr["DATA_SOURCE"] = request.DataSource;
                    dr["UNIVERSITY_KEY"] = data.University.Key;
                    dr["OFFICIAL_POST"] = data.Organization.Type.ToString();
                    dr["TEACHER_KIND"] = data.TeacherType.Id;
                    dr["CONTRACT_RANK"] = item.Rank.Id;
                    dr["AVG_SALARY"] = item.AverageSalary;
                    dr["AVG_RATIO"] = item.AverageRatio;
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
