using ImportExcel.OpenDataInputModel.Shared.Command;
using ImportExcel.OpenDataInputModel.Student.SirdStudySituation.Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Student.SirdStudySituation.Command
{
    public class BatchInsertStudySituationCommand
    {
        public IEnumerable<string> Keys { get; set; }
        public string DataSource { get; set; }
        public string TrxDate { get; set; }
        public IEnumerable<StudySituation> Rows { get; set; }
    }

    public class BatchInsertStudySituationCommandHandler:IEventHandler<BatchInsertStudySituationCommand>
    {
        private Agent_Conn _agentRepository;
        public BatchInsertStudySituationCommandHandler(Agent_Conn agentRepository)
        {
            _agentRepository = agentRepository;
        }
        public DataTable Data()
        {
            DataTable obj = new DataTable();
            obj.TableName = "SIRD_STUDY_SITUATION_STATISTICS";
            DataColumn dc = obj.Columns.Add("RPT_SEQ", typeof(int));
            dc.AutoIncrement = true;
            obj.Columns.Add("STUDY_SITUATION_KEY");
            obj.Columns.Add("STUDY_SITUATION_SERIAL_KEY", typeof(int));
            obj.Columns.Add("RPT_MST_KEY");
            obj.Columns.Add("DATA_SOURCE");
            obj.Columns.Add("UNIVERSITY_KEY");
            obj.Columns.Add("ISCED_ID");
            obj.Columns.Add("EXTERNAL_DEPARTMENT_ID");
            obj.Columns.Add("DEPARTMENT_ID");
            obj.Columns.Add("DEPARTMENT_NAME");
            obj.Columns.Add("SYSTEM_ID");
            obj.Columns.Add("STUDEY_KIND");
            obj.Columns.Add("GENDER");
            obj.Columns.Add("COUNT", typeof(int));
            obj.Columns.Add("HAVE_DATA");
            obj.Columns.Add("ACTIVE");
            obj.Columns.Add("TRX_DATE");
            obj.Columns.Add("TRX_USER_KEY");
            obj.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
            return obj;
        }
        public void Handle(BatchInsertStudySituationCommand request)
        {
            string[] keys = request.Keys.ToArray();
            int i = 0;
            DataTable insertDataTable = Data();
            foreach (var data in request.Rows)
            {
                foreach (var item in data.Situations)
                {
                    DataRow dr = insertDataTable.NewRow();
                    dr["STUDY_SITUATION_KEY"] = keys[i];
                    dr["STUDY_SITUATION_SERIAL_KEY"] = 1;
                    dr["RPT_MST_KEY"] = data.Period.Key;
                    dr["DATA_SOURCE"] =request.DataSource;
                    dr["UNIVERSITY_KEY"] = data.University.Key;
                    dr["ISCED_ID"] = data.Department.ISCED;
                    dr["EXTERNAL_DEPARTMENT_ID"] = "-";
                    dr["DEPARTMENT_ID"] = data.Department.ISCED;
                    dr["DEPARTMENT_NAME"] = data.Department.Name;
                    dr["SYSTEM_ID"] = data.EduSystem.Key;
                    dr["STUDEY_KIND"] = item.Type.ToString();
                    dr["GENDER"] = data.Gender.Id;
                    dr["COUNT"] = item.Count.Value;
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
