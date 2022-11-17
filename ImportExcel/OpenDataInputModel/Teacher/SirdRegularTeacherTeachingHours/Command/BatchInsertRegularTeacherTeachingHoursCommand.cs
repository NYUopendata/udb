using ImportExcel.OpenDataInputModel.Shared.Command;
using ImportExcel.OpenDataInputModel.Teacher.SirdRegularTeacherTeachingHours.AggregateModel;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Teacher.SirdRegularTeacherTeachingHours.Command
{
    public class BatchInsertRegularTeacherTeachingHoursCommand
    {
        public BatchInsertRegularTeacherTeachingHoursCommand(RegularTeacherTeachingHoursReport report)
        {
            Report = report;
        }

        public RegularTeacherTeachingHoursReport Report { get; }
    }

    public class BatchInsertRegularTeacherTeachingHoursCommandHandler
    : IEventHandler<BatchInsertRegularTeacherTeachingHoursCommand>
    {
        private Agent_Conn _agentRepository;
        public BatchInsertRegularTeacherTeachingHoursCommandHandler(Agent_Conn agentRepository)
        {
            _agentRepository = agentRepository;
        }
        public DataTable Data()
        {
            DataTable obj = new DataTable();
            DataColumn dc = obj.Columns.Add("RPT_SEQ", typeof(int));
            obj.TableName = "sird_regular_teacher_teaching_hours";
            dc.AutoIncrement = true;
            obj.Columns.Add("serial_number", typeof(int));
            obj.Columns.Add("period_key");
            obj.Columns.Add("data_source");
            obj.Columns.Add("university_key");
            obj.Columns.Add("class");
            obj.Columns.Add("hours", typeof(decimal));
            obj.Columns.Add("ACTIVE");
            obj.Columns.Add("TRX_DATE");
            obj.Columns.Add("TRX_USER_KEY");
            obj.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
            return obj;
        }
        public void Handle(BatchInsertRegularTeacherTeachingHoursCommand request)
        {
            DataTable insertDataTable = Data();
            foreach (var data in request.Report.Rows)
            {
                foreach (var rank in data.Hours)
                {
                    DataRow dr = insertDataTable.NewRow();
                    dr["serial_number"] = data.SerialNumber.Value;
                    dr["period_key"] = data.Period.Key;
                    dr["data_source"] = request.Report.DataSource.Value;
                    dr["university_key"] = data.University.Key;
                    dr["class"] = rank.Rank.Id;
                    dr["hours"] = rank.Hour;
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
