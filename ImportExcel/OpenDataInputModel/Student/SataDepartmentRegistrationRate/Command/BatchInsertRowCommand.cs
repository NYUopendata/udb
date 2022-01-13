using ImportExcel.OpenDataInputModel.Shared.Command;
using ImportExcel.OpenDataInputModel.Student.SataDepartmentRegistrationRate.Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Student.SataDepartmentRegistrationRate.Command
{
    public class BatchInsertRowCommand
    {
        public IEnumerable<string> Keys { get; set; }
        public string DataSource { get; set; }
        public string TrxDate { get; set; }
        public IEnumerable<DepartmentRegistrationRate> Rows { get; set; }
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
            obj.TableName = "STAT_DEPARTMENT_REGISTRATION_RATE_STATISTICS";
            DataColumn dc = obj.Columns.Add("RPT_SEQ", typeof(int));
            dc.AutoIncrement = true;
            obj.Columns.Add("DEPARTMENT_REGISTRATION_KEY");
            obj.Columns.Add("DEPARTMENT_REGISTRATION_SERIAL_KEY", typeof(int));
            obj.Columns.Add("RPT_MST_KEY");
            obj.Columns.Add("DATA_SOURCE");
            obj.Columns.Add("UNIVERSITY_KEY");
            obj.Columns.Add("DEPARTMENT_ID");
            obj.Columns.Add("DEPARTMENT_NAME");
            obj.Columns.Add("LEVEL");
            obj.Columns.Add("DNS");
            obj.Columns.Add("FEATURES");
            obj.Columns.Add("WEB_SITE");
            obj.Columns.Add("NEW_STUDENT_ALLOWED_COUNT", typeof(int));
            obj.Columns.Add("KEEP_QUALIFICATION_COUNT", typeof(int));
            obj.Columns.Add("REGISTER_COUNT", typeof(int));
            obj.Columns.Add("REGISTER_PERCENT", typeof(decimal));
            obj.Columns.Add("HAVE_DATA");
            obj.Columns.Add("ACTIVE");
            obj.Columns.Add("TRX_DATE");
            obj.Columns.Add("TRX_USER_KEY");
            obj.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
            obj.Columns.Add("FOREIGN_REGISTER_COUNT", typeof(int));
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
                dr["DEPARTMENT_REGISTRATION_KEY"] = keys[i];
                dr["DEPARTMENT_REGISTRATION_SERIAL_KEY"] = 1;
                dr["RPT_MST_KEY"] = data.Period.Key;
                dr["DATA_SOURCE"] = request.DataSource;
                dr["UNIVERSITY_KEY"] = data.University.Key;
                dr["DEPARTMENT_ID"] = data.Department.ISCED;
                dr["DEPARTMENT_NAME"] = data.Department.Name;
                dr["LEVEL"] = data.EduSystem.Level;
                dr["DNS"] = data.EduSystem.Dns;
                dr["FEATURES"] = data.Features.Comment;
                dr["WEB_SITE"] = data.Features.Url;
                dr["NEW_STUDENT_ALLOWED_COUNT"] = data.AllowedStudent.Value;
                dr["KEEP_QUALIFICATION_COUNT"] = data.KeepQualification.Value;
                dr["FOREIGN_REGISTER_COUNT"] = data.ForeignRegister.Value;
                dr["REGISTER_COUNT"] = data.Register.Value;
                dr["REGISTER_PERCENT"] = data.RegisterPercent.Value;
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
