using ImportExcel.OpenDataInputModel.Shared.Command;
using IP_Web.DataAccess.IP;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Student.MoePartTimeStudentAssistant.Command
{
    public class BatchMoePartTimeStudentAssistantCommandHandler : IEventHandler<BatchMoePartTimeStudentAssistantCommand>
    {
        private Agent_Conn _agentRepository;
        public BatchMoePartTimeStudentAssistantCommandHandler(Agent_Conn agentRepository)
        {
            _agentRepository = agentRepository;
        }

        private DataTable Data()
        {
            DataTable obj = new DataTable();
            DataColumn dc = obj.Columns.Add("RptSeq", typeof(int));
            dc.AutoIncrement = true;
            obj.Columns.Add("STUDENT_ASSISTANT_KEY");
            obj.Columns.Add("STUDENT_ASSISTANT_SERIAL_KEY", typeof(int));
            obj.Columns.Add("YEAR");
            obj.Columns.Add("DATA_SOURCE");
            obj.Columns.Add("UNIVERSITY_KEY");
            obj.Columns.Add("ASSISTANT_TYPE");
            obj.Columns.Add("COUNT", typeof(int));
            obj.Columns.Add("HAVE_DATA");
            obj.Columns.Add("ACTIVE");
            obj.Columns.Add("TRX_DATE");
            obj.Columns.Add("TRX_USER_KEY");
            obj.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
            return obj;
        }

        public void Handle(BatchMoePartTimeStudentAssistantCommand request)
        {
            request.Rows.ToList().ForEach(x => x.DataSource = request.DataSource);
            //string[] key = IPEntities.GetsysKey("SEQ_RPT", request.Rows.Count() * 2);
            string[] keys = request.Keys.ToArray();
            DataTable insertDataTable = Data();
            insertDataTable.TableName = "MOE_PART_TIME_STUDENT_ASSISTANT";
            int i = 0;
            foreach (var data in request.Rows)
            {
                foreach (var detail in data.Rows)
                {
                    DataRow dr = insertDataTable.NewRow();
                    dr["STUDENT_ASSISTANT_KEY"] = keys[i].Replace('[', ' ').Replace(']', ' ').Trim();
                    dr["STUDENT_ASSISTANT_SERIAL_KEY"] = 1;
                    dr["YEAR"] = data.Year;
                    dr["DATA_SOURCE"] = data.DataSource;
                    dr["UNIVERSITY_KEY"] = data.UniversityKey;
                    dr["ASSISTANT_TYPE"] = detail.AssistantType;
                    dr["COUNT"] = detail.Count;
                    dr["HAVE_DATA"] = Public.YN.Y.ToString();
                    dr["ACTIVE"] = Public.YN.N.ToString();
                    dr["TRX_DATE"] = IPEntities.GetSysDateTime();
                    dr["TRX_USER_KEY"] = "Robot";
                    dr["TRX_USER_SERIAL_KEY"] = 1;
                    insertDataTable.Rows.Add(dr);
                    i++;
                }
            }
            string Error = string.Empty;
            _agentRepository.ExecuteSqlBulkInsert(insertDataTable);
        }
    }
}
