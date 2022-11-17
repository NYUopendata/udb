using ImportExcel.OpenDataInputModel.Shared.Command;
using ImportExcel.OpenDataInputModel.Student.SirdStudentIntershipInstitution.AggregateModel;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Student.SirdStudentIntershipInstitution.Command
{
    public class BatchInsertStudentInternshipInstitutionCommand
    {
        public BatchInsertStudentInternshipInstitutionCommand(StudentInternshipInstitutionReport report)
        {
            Report = report;
        }

        public StudentInternshipInstitutionReport Report { get; }
    }

    public class BatchInsertStudentInternshipInstitutionCommandHandler
       : IEventHandler<BatchInsertStudentInternshipInstitutionCommand>
    {
        private Agent_Conn _agentRepository;
        public BatchInsertStudentInternshipInstitutionCommandHandler(Agent_Conn agentRepository)
        {
            _agentRepository = agentRepository;
        }
        public DataTable Data()
        {
            DataTable obj = new DataTable();
            DataColumn dc = obj.Columns.Add("RPT_SEQ", typeof(int));
            obj.TableName = "sird_student_internship_institution";
            dc.AutoIncrement = true;
            obj.Columns.Add("serial_number", typeof(int));
            obj.Columns.Add("id");
            obj.Columns.Add("year", typeof(int));
            obj.Columns.Add("data_source");
            obj.Columns.Add("university_key");
            obj.Columns.Add("isced_id");
            obj.Columns.Add("department_name");
            obj.Columns.Add("school_system_id");
            obj.Columns.Add("industry");
            obj.Columns.Add("count", typeof(int));
            obj.Columns.Add("ACTIVE");
            obj.Columns.Add("TRX_DATE");
            obj.Columns.Add("TRX_USER_KEY");
            obj.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
            return obj;
        }

        public DataTable ChildData()
        {
            DataTable obj = new DataTable();
            obj.TableName = "sird_student_internship_equity";
            DataColumn dc = obj.Columns.Add("RPT_SEQ", typeof(int));
            dc.AutoIncrement = true;
            obj.Columns.Add("serial_number", typeof(int));
            obj.Columns.Add("internship_id");
            obj.Columns.Add("equity");
            obj.Columns.Add("item");
            obj.Columns.Add("count", typeof(int));
            obj.Columns.Add("ACTIVE");
            obj.Columns.Add("TRX_DATE");
            obj.Columns.Add("TRX_USER_KEY");
            obj.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
            return obj;
        }
        public void Handle(BatchInsertStudentInternshipInstitutionCommand request)
        {
            DataTable insertDataTable = Data();
            DataTable insertChildTable = ChildData();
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
                dr["industry"] = data.Industry;
                dr["count"] = data.NumberOfInstitution.Value;
                dr["ACTIVE"] = Public.YN.N.ToString();
                dr["TRX_DATE"] = request.Report.TrxDate;
                dr["TRX_USER_KEY"] = "Robot";
                dr["TRX_USER_SERIAL_KEY"] = 1;
                insertDataTable.Rows.Add(dr);
                foreach (var equity in data.InternshipEquities)
                {
                    DataRow child = insertChildTable.NewRow();
                    child["serial_number"] = data.SerialNumber.Value;
                    child["internship_id"] = data.Id;
                    child["equity"] = equity.Id;
                    child["item"] = equity.Item;
                    child["count"] = equity.Count.Value;
                    child["ACTIVE"] = Public.YN.N.ToString();
                    child["TRX_DATE"] = request.Report.TrxDate;
                    child["TRX_USER_KEY"] = "Robot";
                    child["TRX_USER_SERIAL_KEY"] = 1;
                    insertChildTable.Rows.Add(child);
                }
            }
            _agentRepository.ExecuteSqlBulkInsert(insertDataTable);
            _agentRepository.ExecuteSqlBulkInsert(insertChildTable);
        }
    }
}
