using ImportExcel.OpenDataInputModel.Shared.Command;
using ImportExcel.OpenDataInputModel.Teacher.SirdPartTimeTeacherNotRehireReason.AggregateModel;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Teacher.SirdPartTimeTeacherNotRehireReason.Command
{
    public class BatchInsertPartTimeTeacherNotRehireReasonCommand
    {
        public BatchInsertPartTimeTeacherNotRehireReasonCommand(PartTimeTeacherNotRehireReasonReport report)
        {
            Report = report;
        }

        public PartTimeTeacherNotRehireReasonReport Report { get; }
    }

    public class BatchInsertPartTimeTeacherNotRehireReasonCommandHandler : IEventHandler<BatchInsertPartTimeTeacherNotRehireReasonCommand>
    {
        private Agent_Conn _agentRepository;
        public BatchInsertPartTimeTeacherNotRehireReasonCommandHandler(Agent_Conn agentRepository)
        {
            _agentRepository = agentRepository;
        }
        public DataTable Data()
        {
            DataTable obj = new DataTable();
            DataColumn dc = obj.Columns.Add("RPT_SEQ", typeof(int));
            obj.TableName = "sird_part_time_teacher_not_rehire_reasons";
            dc.AutoIncrement = true;
            obj.Columns.Add("serial_number", typeof(int));
            obj.Columns.Add("year", typeof(int));
            obj.Columns.Add("data_source");
            obj.Columns.Add("university_key");
            obj.Columns.Add("reasons");
            obj.Columns.Add("count", typeof(int));
            obj.Columns.Add("ACTIVE");
            obj.Columns.Add("TRX_DATE");
            obj.Columns.Add("TRX_USER_KEY");
            obj.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
            return obj;
        }
        public void Handle(BatchInsertPartTimeTeacherNotRehireReasonCommand request)
        {
            DataTable insertDataTable = Data();
            foreach (var data in request.Report.Rows)
            {
                foreach(var reason in data.NotRehireReasons)
                {
                    DataRow dr = insertDataTable.NewRow();
                    dr["serial_number"] = data.SerialNumber.Value;
                    dr["year"] = data.Year.Value;
                    dr["data_source"] = request.Report.DataSource.Value;
                    dr["university_key"] = data.University.Key;
                    dr["reasons"] = reason.Id;
                    dr["count"] = reason.Count.Value;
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
