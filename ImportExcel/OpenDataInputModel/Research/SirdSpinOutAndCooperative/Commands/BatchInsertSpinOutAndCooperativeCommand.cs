using ImportExcel.OpenDataInputModel.Research.SirdSpinOutAndCooperative.AggregateModel;
using ImportExcel.OpenDataInputModel.Research.SirdSpinOutAndCooperative.Repository;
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

        public SirdSpinOutAndCooperativeReport Report { get; }
    }

    public class BatchInsertSpinOutAndCooperativeCommandHandler
       : IEventHandler<BatchInsertSpinOutAndCooperativeCommand>
    {
        private ISpinOutAndCooperativeRepository _repository;

        public BatchInsertSpinOutAndCooperativeCommandHandler(ISpinOutAndCooperativeRepository repository)
        {
            _repository = repository;
        }

        public void Handle(BatchInsertSpinOutAndCooperativeCommand request)
        {
            DataTable insertDataTable = _repository.CreateMainDataTable();
            DataTable insertChildTable = _repository.CreateChildDataTable();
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
                foreach (var employ in data.Employees)
                {
                    DataRow child = insertChildTable.NewRow();
                    child["serial_number"] = data.SerialNumber.Value;
                    child["info_id"] = data.Id;
                    child["employees"] = employ.Employees;
                    child["count"] = employ.Count.Value;
                    child["ACTIVE"] = Public.YN.N.ToString();
                    child["TRX_DATE"] = request.Report.TrxDate;
                    child["TRX_USER_KEY"] = "Robot";
                    child["TRX_USER_SERIAL_KEY"] = 1;
                    insertChildTable.Rows.Add(child);
                }
            }
            _repository.BulkInsertData(insertDataTable);
            _repository.BulkInsertData(insertChildTable);
        }
    }
}