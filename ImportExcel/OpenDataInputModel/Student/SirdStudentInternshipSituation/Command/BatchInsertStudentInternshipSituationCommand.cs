using ImportExcel.OpenDataInputModel.Shared.Command;
using ImportExcel.OpenDataInputModel.Student.SirdStudentInternshipSituation.AggregateModel;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Student.SirdStudentInternshipSituation.Command
{
    public class BatchInsertStudentInternshipSituationCommand
    {
        public BatchInsertStudentInternshipSituationCommand(StudentInternshipSituationReport report)
        {
            Report = report;
        }

        public StudentInternshipSituationReport Report { get; }
    }

    public class BatchInsertStudentInternshipSituationCommandHandler
       : IEventHandler<BatchInsertStudentInternshipSituationCommand>
    {
        private Agent_Conn _agentRepository;
        public BatchInsertStudentInternshipSituationCommandHandler(Agent_Conn agentRepository)
        {
            _agentRepository = agentRepository;
        }
        public DataTable Data()
        {
            DataTable obj = new DataTable();
            DataColumn dc = obj.Columns.Add("RPT_SEQ", typeof(int));
            obj.TableName = "sird_student_internship_situation";
            dc.AutoIncrement = true;
            obj.Columns.Add("serial_number", typeof(int));
            obj.Columns.Add("id");
            obj.Columns.Add("year", typeof(int));
            obj.Columns.Add("data_source");
            obj.Columns.Add("university_key");
            obj.Columns.Add("isced_id");
            obj.Columns.Add("department_name");
            obj.Columns.Add("school_system_id");
            obj.Columns.Add("ACTIVE");
            obj.Columns.Add("TRX_DATE");
            obj.Columns.Add("TRX_USER_KEY");
            obj.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
            return obj;
        }

        public DataTable Stat()
        {
            DataTable obj = new DataTable();
            obj.TableName = "sird_student_internship_period_stats";
            DataColumn dc = obj.Columns.Add("RPT_SEQ", typeof(int));
            dc.AutoIncrement = true;
            obj.Columns.Add("serial_number", typeof(int));
            obj.Columns.Add("situation_id");
            obj.Columns.Add("internship");
            obj.Columns.Add("gender");
            obj.Columns.Add("count", typeof(int));
            obj.Columns.Add("ACTIVE");
            obj.Columns.Add("TRX_DATE");
            obj.Columns.Add("TRX_USER_KEY");
            obj.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
            return obj;
        }

        public DataTable Hour()
        {
            DataTable obj = new DataTable();
            obj.TableName = "sird_student_internship_period_hours";
            DataColumn dc = obj.Columns.Add("RPT_SEQ", typeof(int));
            dc.AutoIncrement = true;
            obj.Columns.Add("serial_number", typeof(int));
            obj.Columns.Add("situation_id");
            obj.Columns.Add("internship");
            obj.Columns.Add("total_hour", typeof(decimal));
            obj.Columns.Add("ACTIVE");
            obj.Columns.Add("TRX_DATE");
            obj.Columns.Add("TRX_USER_KEY");
            obj.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
            return obj;
        }
        public void Handle(BatchInsertStudentInternshipSituationCommand request)
        {
            DataTable insertDataTable = Data();
            DataTable statTable = Stat();
            DataTable hourTable = Hour();
            foreach (var data in request.Report.Rows)
            {
                DataRow dr = insertDataTable.NewRow();
                dr["serial_number"] = data.SerialNumber.Value;
                dr["id"] = data.Id;
                dr["year"] = data.Year.Value;
                dr["data_source"] = request.Report.DataSource.Value;
                dr["university_key"] = data.University.Key;
                dr["isced_id"] = data.Department.ISCED;
                dr["department_name"] = data.Department.Name;
                dr["school_system_id"] = data.System.Key;
                dr["ACTIVE"] = Public.YN.N.ToString();
                dr["TRX_DATE"] = request.Report.TrxDate;
                dr["TRX_USER_KEY"] = "Robot";
                dr["TRX_USER_SERIAL_KEY"] = 1;
                insertDataTable.Rows.Add(dr);
                foreach (var stat in data.PeriodStats)
                {
                    DataRow child = statTable.NewRow();
                    child["serial_number"] = data.SerialNumber.Value;
                    child["situation_id"] = data.Id;
                    child["internship"] = stat.Id;
                    child["gender"] = stat.Gender.Id;
                    child["count"] = stat.Count.Value;
                    child["ACTIVE"] = Public.YN.N.ToString();
                    child["TRX_DATE"] = request.Report.TrxDate;
                    child["TRX_USER_KEY"] = "Robot";
                    child["TRX_USER_SERIAL_KEY"] = 1;
                    statTable.Rows.Add(child);
                }
                foreach (var hour in data.Hours)
                {
                    DataRow hourRow = hourTable.NewRow();
                    hourRow["serial_number"] = data.SerialNumber.Value;
                    hourRow["situation_id"] = data.Id;
                    hourRow["internship"] = hour.Id;
                    hourRow["total_hour"] = hour.Value;
                    hourRow["ACTIVE"] = Public.YN.N.ToString();
                    hourRow["TRX_DATE"] = request.Report.TrxDate;
                    hourRow["TRX_USER_KEY"] = "Robot";
                    hourRow["TRX_USER_SERIAL_KEY"] = 1;
                    hourTable.Rows.Add(hourRow);
                }
            }
            _agentRepository.ExecuteSqlBulkInsert(insertDataTable);
            _agentRepository.ExecuteSqlBulkInsert(statTable);
            _agentRepository.ExecuteSqlBulkInsert(hourTable);
        }
    }
}
