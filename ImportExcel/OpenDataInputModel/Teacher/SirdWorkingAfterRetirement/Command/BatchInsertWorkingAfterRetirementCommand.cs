using ImportExcel.OpenDataInputModel.Shared.Command;
using ImportExcel.OpenDataInputModel.Teacher.SirdWorkingAfterRetirement.AggregateModel;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Teacher.SirdWorkingAfterRetirement.Command
{
    public class BatchInsertWorkingAfterRetirementCommand
    {
        public BatchInsertWorkingAfterRetirementCommand(WorkingAfterRetirementReport report)
        {
            Report = report;
        }

        public WorkingAfterRetirementReport Report { get; }
    }

    public class BatchInsertWorkingAfterRetirementCommandHandler : IEventHandler<BatchInsertWorkingAfterRetirementCommand>
    {
        private Agent_Conn _agentRepository;
        public BatchInsertWorkingAfterRetirementCommandHandler(Agent_Conn agentRepository)
        {
            _agentRepository = agentRepository;
        }
        public DataTable Data()
        {
            DataTable obj = new DataTable();
            DataColumn dc = obj.Columns.Add("RPT_SEQ", typeof(int));
            obj.TableName = "sird_working_after_retirement";
            dc.AutoIncrement = true;
            obj.Columns.Add("serial_number", typeof(int));
            obj.Columns.Add("year");
            obj.Columns.Add("data_source");
            obj.Columns.Add("university_key");
            obj.Columns.Add("position");
            obj.Columns.Add("count", typeof(int));
            obj.Columns.Add("ACTIVE");
            obj.Columns.Add("TRX_DATE");
            obj.Columns.Add("TRX_USER_KEY");
            obj.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
            return obj;
        }
        public void Handle(BatchInsertWorkingAfterRetirementCommand request)
        {
            DataTable insertDataTable = Data();
            foreach (var data in request.Report.Rows)
            {
                foreach (var position in data.Positions)
                {
                    DataRow dr = insertDataTable.NewRow();
                    dr["serial_number"] = data.SerialNumber.Value;
                    dr["year"] = data.Year.Value;
                    dr["data_source"] = request.Report.DataSource.Value;
                    dr["university_key"] = data.University.Key;
                    dr["position"] = position.Id;
                    dr["count"] = position.Count.Value;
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
