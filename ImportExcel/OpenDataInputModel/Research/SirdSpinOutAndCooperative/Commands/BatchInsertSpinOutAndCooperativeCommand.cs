using ImportExcel.OpenDataInputModel.Research.SirdSpinOutAndCooperative.AggregateModel;
using ImportExcel.OpenDataInputModel.Shared.Command;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Research.SirdSpinOutAndCooperative.Commands
{
    public class BatchInsertSpinOutAndCooperativeCommand
    {
        public BatchInsertSpinOutAndCooperativeCommand(SirdSpinOutAndCooperativeReport report)
        {
            Report = report;
        }

        public SirdSpinOutAndCooperativeReport Report { get;}
    }

    public class BatchInsertSpinOutAndCooperativeCommandHandler
       : IEventHandler<BatchInsertSpinOutAndCooperativeCommand>
    {
        private Agent_Conn _agentRepository;
        public BatchInsertSpinOutAndCooperativeCommandHandler(Agent_Conn agentRepository)
        {
            _agentRepository = agentRepository;
        }
        public DataTable Data()
        {
            DataTable obj = new DataTable();
            DataColumn dc = obj.Columns.Add("RPT_SEQ", typeof(int));
            obj.TableName = "sird_spin_out_and_cooperative_info";
            dc.AutoIncrement = true;
            obj.Columns.Add("serial_number", typeof(int));
            obj.Columns.Add("YEAR", typeof(int));
            obj.Columns.Add("id");
            obj.Columns.Add("DATA_SOURCE");
            obj.Columns.Add("university_key");
            obj.Columns.Add("category", typeof(int));
            obj.Columns.Add("count", typeof(int));
            obj.Columns.Add("investment", typeof(decimal));
            obj.Columns.Add("feedback_fund", typeof(decimal));
            obj.Columns.Add("ACTIVE");
            obj.Columns.Add("TRX_DATE");
            obj.Columns.Add("TRX_USER_KEY");
            obj.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
            return obj;
        }

        public DataTable ChildData()
        {
            DataTable obj = new DataTable();
            obj.TableName = "sird_spin_out_and_cooperative_employees";
            DataColumn dc = obj.Columns.Add("RPT_SEQ", typeof(int));
            dc.AutoIncrement = true;
            obj.Columns.Add("serial_number", typeof(int));
            obj.Columns.Add("info_id");
            obj.Columns.Add("employees");
            obj.Columns.Add("count", typeof(int));
            obj.Columns.Add("ACTIVE");
            obj.Columns.Add("TRX_DATE");
            obj.Columns.Add("TRX_USER_KEY");
            obj.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
            return obj;
        }
        public void Handle(BatchInsertSpinOutAndCooperativeCommand request)
        {
            DataTable insertDataTable = Data();
            DataTable insertChildTable = ChildData();
            foreach (var data in request.Report.Rows)
            {
                    DataRow dr = insertDataTable.NewRow();
                    dr["serial_number"] = data.SerialNumber.Value;
                    dr["year"] = data.Year.Value;
                    dr["id"] = data.Id;
                    dr["DATA_SOURCE"] = request.Report.DataSource.Value;
                    dr["UNIVERSITY_KEY"] = data.University.Key;
                    dr["category"] = data.Category.Value;
                    dr["count"] = data.Count.Value;
                    dr["investment"] = data.Investment.Value;
                    dr["feedback_fund"] = data.FeedbackFund.Value;
                    dr["ACTIVE"] = Public.YN.N.ToString();
                    dr["TRX_DATE"] = request.Report.TrxDate;
                    dr["TRX_USER_KEY"] = "Robot";
                    dr["TRX_USER_SERIAL_KEY"] = 1;
                    insertDataTable.Rows.Add(dr);
                    foreach(var employ in data.Employees)
                    {
                        DataRow child = insertChildTable.NewRow();
                        child["serial_number"] = data.SerialNumber.Value;
                        child["info_id"] = data.Id;
                        child["employees"] = employ.Empoyees;
                        child["count"] = employ.Count.Value;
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
