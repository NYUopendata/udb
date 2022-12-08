using ImportExcel.OpenDataInputModel.Shared.Command;
using ImportExcel.OpenDataInputModel.Teacher.SirdPrivateUniversityBackPay.AggregateModel;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Teacher.SirdPrivateUniversityBackPay.Commands
{
    public class BatchInsertPrivateUniversityBackPayCommand
    {
        public BatchInsertPrivateUniversityBackPayCommand(PrivateUniversityBackPayReport report)
        {
            Report = report;
        }

        public PrivateUniversityBackPayReport Report { get; }
    }

    public class BatchInsertPrivateUniversityBackPayCommandHandler : IEventHandler<BatchInsertPrivateUniversityBackPayCommand>
    {
        private Agent_Conn _agentRepository;
        public BatchInsertPrivateUniversityBackPayCommandHandler(Agent_Conn agentRepository)
        {
            _agentRepository = agentRepository;
        }
        public DataTable Data()
        {
            DataTable obj = new DataTable();
            DataColumn dc = obj.Columns.Add("RPT_SEQ", typeof(int));
            obj.TableName = "sird_private_university_back_pay";
            dc.AutoIncrement = true;
            obj.Columns.Add("serial_number", typeof(int));
            obj.Columns.Add("year");
            obj.Columns.Add("data_source");
            obj.Columns.Add("university_key");
            obj.Columns.Add("back_pay");
            obj.Columns.Add("start_date");
            obj.Columns.Add("last_date");
            obj.Columns.Add("improvement_date");
            obj.Columns.Add("reason");
            obj.Columns.Add("ACTIVE");
            obj.Columns.Add("TRX_DATE");
            obj.Columns.Add("TRX_USER_KEY");
            obj.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
            return obj;
        }
        public void Handle(BatchInsertPrivateUniversityBackPayCommand request)
        {
            DataTable insertDataTable = Data();
            foreach (var data in request.Report.Rows)
            {
                DataRow dr = insertDataTable.NewRow();
                dr["serial_number"] = data.SerialNumber.Value;
                dr["year"] = data.Year.Value;
                dr["data_source"] = request.Report.DataSource.Value;
                dr["university_key"] = data.University.Key;
                dr["back_pay"] = data.BackPay.Value;
                dr["start_date"] = data.StartDate;
                dr["last_date"] = data.LastDate;
                dr["improvement_date"] = data.ImprovementDate;
                dr["reason"] = data.Reason;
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
