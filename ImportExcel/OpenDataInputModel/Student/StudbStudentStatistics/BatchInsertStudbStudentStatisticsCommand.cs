using ImportExcel;
using ImportExcel.OpenDataInputModel.Shared.Command;
using IP_Web.DataAccess.IP;
using IP_Web.Service.System.Interface;
using System.Data;
using System.Linq;

namespace ImportExcel.OpenDataInputModel.Student.StudbStudentStatistics
{
    public class BatchInsertStudbStudentStatisticsCommand
    {
        public BatchInsertStudbStudentStatisticsCommand(StudbStudentStatisticsReport report)
        {
            Report = report;
        }

        public StudbStudentStatisticsReport Report { get; }
    }

    public class BatchInsertStudbStudentStatisticsCommandHandler : IEventHandler<BatchInsertStudbStudentStatisticsCommand>
    {
        private readonly Agent_Conn _agentRepository;
        private readonly ISysSequenceService _sysSequenceService;

        public BatchInsertStudbStudentStatisticsCommandHandler(Agent_Conn agentRepository, ISysSequenceService sysSequenceService)
        {
            _agentRepository = agentRepository;
            _sysSequenceService = sysSequenceService;
        }

        private DataTable CreateTable()
        {
            DataTable obj = new DataTable
            {
                TableName = "STUDB_STUDENT_STATISTICS"
            };
            DataColumn dc = obj.Columns.Add("RPT_SEQ", typeof(int));
            dc.AutoIncrement = true;
            obj.Columns.Add("STUDB_STUDENT_KEY");
            obj.Columns.Add("STUDB_STUDENT_SERIAL_KEY", typeof(int));
            obj.Columns.Add("YEAR", typeof(int));
            obj.Columns.Add("DATA_SOURCE");
            obj.Columns.Add("UNIVERSITY_KEY");
            obj.Columns.Add("EDU_SYSTEM_ID");
            obj.Columns.Add("COUNT", typeof(int));
            obj.Columns.Add("HAVE_DATA");
            obj.Columns.Add("ACTIVE");
            obj.Columns.Add("TRX_DATE");
            obj.Columns.Add("TRX_USER_KEY");
            obj.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
            return obj;
        }

        public void Handle(BatchInsertStudbStudentStatisticsCommand request)
        {
            var insertDataTable = CreateTable();
            var totalRows = request.Report.Rows.Sum(r => r.Row.Details.Count);
            var keys = _sysSequenceService.GetsysKey("SEQ_RPT", totalRows);

            int i = 0;
            foreach (var data in request.Report.Rows)
            {
                foreach (var detail in data.Row.Details)
                {
                    DataRow dr = insertDataTable.NewRow();
                    dr["STUDB_STUDENT_KEY"] = keys[i];
                    dr["STUDB_STUDENT_SERIAL_KEY"] = 1;
                    dr["YEAR"] = data.Row.Year;
                    dr["DATA_SOURCE"] = request.Report.DataSource.Id;
                    dr["UNIVERSITY_KEY"] = data.Row.University.Key;
                    dr["EDU_SYSTEM_ID"] = detail.EduSystemId;
                    dr["COUNT"] = detail.Count;
                    dr["HAVE_DATA"] = Public.YN.Y.ToString();
                    dr["ACTIVE"] = Public.YN.N.ToString();
                    dr["TRX_DATE"] = request.Report.TrxDate;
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
