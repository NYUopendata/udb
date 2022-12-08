using ImportExcel.OpenDataInputModel.Shared.Command;
using ImportExcel.OpenDataInputModel.Teacher.SirdPaymentOfAcademicResearch.AgreegateModel;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Teacher.SirdPaymentOfAcademicResearch.Commands
{
    public class BatchInsertPaymentOfAcademicResearchCommand
    {
        public BatchInsertPaymentOfAcademicResearchCommand(PaymentOfAcademicResearchReport report)
        {
            Report = report;
        }

        public PaymentOfAcademicResearchReport Report { get; }
    }

    public class BatchInsertPaymentOfAcademicResearchCommandHandler : IEventHandler<BatchInsertPaymentOfAcademicResearchCommand>
    {
        private Agent_Conn _agentRepository;
        public BatchInsertPaymentOfAcademicResearchCommandHandler(Agent_Conn agentRepository)
        {
            _agentRepository = agentRepository;
        }
        public DataTable Data()
        {
            DataTable obj = new DataTable();
            DataColumn dc = obj.Columns.Add("RPT_SEQ", typeof(int));
            obj.TableName = "sird_payment_of_academic_research";
            dc.AutoIncrement = true;
            obj.Columns.Add("serial_number", typeof(int));
            obj.Columns.Add("period_key");
            obj.Columns.Add("data_source");
            obj.Columns.Add("university_key");
            obj.Columns.Add("adjustment");
            obj.Columns.Add("payment");
            obj.Columns.Add("agreement");
            obj.Columns.Add("ACTIVE");
            obj.Columns.Add("TRX_DATE");
            obj.Columns.Add("TRX_USER_KEY");
            obj.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
            return obj;
        }
        public void Handle(BatchInsertPaymentOfAcademicResearchCommand request)
        {
            DataTable insertDataTable = Data();
            foreach (var data in request.Report.Rows)
            {
                    DataRow dr = insertDataTable.NewRow();
                    dr["serial_number"] = data.SerialNumber.Value;
                    dr["period_key"] = data.Period.Key;
                    dr["data_source"] = request.Report.DataSource.Value;
                    dr["university_key"] = data.University.Key;
                    dr["adjustment"] = data.Adjustment.Value;
                    dr["payment"] = data.Payment;
                    dr["agreement"] = data.Agreement;
                    dr["ACTIVE"] = Public.YN.N.ToString();
                    dr["TRX_DATE"] = request.Report.TrxDate;
                    dr["TRX_USER_KEY"] = "Robot";
                    dr["TRX_USER_SERIAL_KEY"] = 1;
                    insertDataTable.Rows.Add(dr);
            }
            _agentRepository.ExecuteSqlBulkInsert(insertDataTable);
        }
    }
}
