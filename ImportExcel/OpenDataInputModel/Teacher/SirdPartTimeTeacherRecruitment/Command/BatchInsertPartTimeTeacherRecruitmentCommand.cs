using ImportExcel.OpenDataInputModel.Shared.Command;
using ImportExcel.OpenDataInputModel.Teacher.SirdPartTimeTeacherRecruitment.AggregateModel;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Teacher.SirdPartTimeTeacherRecruitment.Command
{
    public class BatchInsertPartTimeTeacherRecruitmentCommand
    {
        public BatchInsertPartTimeTeacherRecruitmentCommand(PartTimeTeacherRecruitmentReport report)
        {
            Report = report;
        }

        public PartTimeTeacherRecruitmentReport Report { get; }
    }

    public class BatchInsertPartTimeTeacherRecruitmentCommandHandler : IEventHandler<BatchInsertPartTimeTeacherRecruitmentCommand>
    {
        private Agent_Conn _agentRepository;
        public BatchInsertPartTimeTeacherRecruitmentCommandHandler(Agent_Conn agentRepository)
        {
            _agentRepository = agentRepository;
        }
        public DataTable Data()
        {
            DataTable obj = new DataTable();
            DataColumn dc = obj.Columns.Add("RPT_SEQ", typeof(int));
            obj.TableName = "sird_part_time_teacher_recruitment";
            dc.AutoIncrement = true;
            obj.Columns.Add("serial_number", typeof(int));
            obj.Columns.Add("year", typeof(int));
            obj.Columns.Add("data_source");
            obj.Columns.Add("university_key");
            obj.Columns.Add("situation");
            obj.Columns.Add("major_job");
            obj.Columns.Add("count");
            obj.Columns.Add("ACTIVE");
            obj.Columns.Add("TRX_DATE");
            obj.Columns.Add("TRX_USER_KEY");
            obj.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
            return obj;
        }
        public void Handle(BatchInsertPartTimeTeacherRecruitmentCommand request)
        {
            DataTable insertDataTable = Data();
            foreach (var data in request.Report.Rows)
            {
                foreach(var situation in data.Situations)
                {
                    DataRow dr = insertDataTable.NewRow();
                    dr["serial_number"] = data.SerialNumber.Value;
                    dr["year"] = data.Year.Value;
                    dr["data_source"] = request.Report.DataSource.Value;
                    dr["university_key"] = data.University.Key;
                    dr["situation"] = situation.Id;
                    dr["major_job"] = situation.MajorJob.Value;
                    dr["count"] = situation.Count.Value;
                    dr["ACTIVE"] = Public.YN.N.ToString();
                    dr["TRX_DATE"] = request.Report.TrxDate;
                    dr["TRX_USER_KEY"] = "Robot";
                    dr["TRX_USER_SERIAL_KEY"] = 1;
                    insertDataTable.Rows.Add(dr);
                }
            }
            _agentRepository.ExecuteSqlBulkInsert(insertDataTable);
        }
    }
}
