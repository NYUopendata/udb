using ImportExcel.OpenDataInputModel.Shared.Command;
using IP_Web.DataAccess.IP;
using IP_Web.Service.System.Interface;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Evaluation.InstituionalEvaluation
{
    public class BatchInsertInstituionalEvaluationCommand
    {
        public BatchInsertInstituionalEvaluationCommand(InstituionalEvaluationReport report)
        {
            Report = report;
        }


        public InstituionalEvaluationReport Report { get; }
    }

    public class BatchInsertInstituionalEvaluationCommandHandler : IEventHandler<BatchInsertInstituionalEvaluationCommand>
    {
        private Agent_Conn _agentRepository;
        private ISysSequenceService _sysSequenceService;
        public BatchInsertInstituionalEvaluationCommandHandler(
            Agent_Conn agentRepository,
            ISysSequenceService sysSequenceService)
        {
            _agentRepository = agentRepository;
            _sysSequenceService = sysSequenceService;
        }
        private DataTable Data()
        {
            DataTable obj = new DataTable();
            DataColumn dc = obj.Columns.Add("RPT_SEQ", typeof(int));
            dc.AutoIncrement = true;
            obj.TableName = "sird_institutional_evaluation";
            obj.Columns.Add("institutional_evaluation_key");
            obj.Columns.Add("version", typeof(int));
            obj.Columns.Add("cycle_start", typeof(int));
            obj.Columns.Add("cycle_end", typeof(int));
            obj.Columns.Add("cycle_seq", typeof(int));
            obj.Columns.Add("data_source");
            obj.Columns.Add("university_key");
            obj.Columns.Add("category");
            obj.Columns.Add("value");
            obj.Columns.Add("have_data");
            obj.Columns.Add("ACTIVE");
            obj.Columns.Add("TRX_DATE");
            obj.Columns.Add("TRX_USER_KEY");
            obj.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
            obj.Columns.Add("name");
            return obj;
        }
        public void Handle(BatchInsertInstituionalEvaluationCommand request)
        {
            DataTable insertDataTable = Data();
            var total = request.Report.Rows.Count();
            var key = _sysSequenceService.GetsysKey("SEQ_RPT", total);
            int i = 0;
            foreach (var data in request.Report.Rows)
            {
                DataRow dr = insertDataTable.NewRow();
                dr["institutional_evaluation_key"] = key[i];
                dr["version"] = 1;
                dr["cycle_start"] = data.Row.Cycle.Start;
                dr["cycle_end"] = data.Row.Cycle.End;
                dr["cycle_seq"] = data.Row.Cycle.Seq;
                dr["data_source"] = request.Report.DataSource.Id;
                dr["university_key"] = data.Row.University.Key;
                dr["name"] = data.Row.Name;
                dr["category"] = data.Row.Item.Name;
                dr["value"] = data.Row.Item.Value;
                dr["HAVE_DATA"] = Public.YN.Y.ToString();
                dr["ACTIVE"] = Public.YN.N.ToString();
                dr["TRX_DATE"] = IPEntities.GetSysDateTime();
                dr["TRX_USER_KEY"] = "Robot";
                dr["TRX_USER_SERIAL_KEY"] = 1;
                insertDataTable.Rows.Add(dr);
                i++;
            }
            _agentRepository.ExecuteSqlBulkInsert(insertDataTable);
        }
    }
}
