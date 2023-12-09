using ImportExcel.OpenDataInputModel.Shared.Command;
using ImportExcel.OpenDataInputModel.Teacher.SirdWorkingAfterRetirement.AggregateModel;
using ImportExcel.OpenDataInputModel.Teacher.SirdWorkingAfterRetirement.Command;
using ImportExcel.OpenDataInputModel.Teacher.StatTeacherSN.AggregateModel;
using ImportExcel.OpenDataInputModel.Teacher.StatTeacherSN.Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Teacher.StatTeacherSN.Command
{
    public class BatchInsertStatTeacherSerialNumberCommand
    {
        public BatchInsertStatTeacherSerialNumberCommand(StatTeacherSerialNumberReport report)
        {
            Report = report;
        }

        public StatTeacherSerialNumberReport Report { get; }
    }

    public class BatchInsertStatTeacherSerialNumberCommandHandler : IEventHandler<BatchInsertStatTeacherSerialNumberCommand>
    {
        private Agent_Conn _agentRepository;

        public BatchInsertStatTeacherSerialNumberCommandHandler(Agent_Conn agentRepository)
        {
            _agentRepository = agentRepository;
        }

        public DataTable Data()
        {
            DataTable obj = new DataTable();
            obj.TableName = "EXTERNAL_TECH_TEACHER";
            obj.Columns.Add("EXTERNAL_TEACHER_ID");
            obj.Columns.Add("YEAR", typeof(int));
            return obj;
        }

        public void Handle(BatchInsertStatTeacherSerialNumberCommand request)
        {
            DataTable insertDataTable = Data();
            foreach (var data in request.Report.Rows)
            {
                DataRow dr = insertDataTable.NewRow();
                dr["EXTERNAL_TEACHER_ID"] = data.SerialNumber;
                dr["YEAR"] = data.Year.Value;
                insertDataTable.Rows.Add(dr);
            }
            _agentRepository.ExecuteSqlBulkInsert(insertDataTable);
        }
    }
}