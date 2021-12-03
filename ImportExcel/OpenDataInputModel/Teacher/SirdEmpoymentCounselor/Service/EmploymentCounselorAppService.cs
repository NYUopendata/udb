using ImportExcel.OpenDataInputModel.Teacher.SirdEmpoymentCounselor.AggregateModel;
using ImportExcel.OpenDataInputModel.Teacher.SirdEmpoymentCounselor.Command;
using ImportExcel.OpenDataInputModel.Teacher.SirdEmpoymentCounselor.Validation;
using ImportExcel.Queries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Teacher.SirdEmpoymentCounselor.Service
{
    public class EmploymentCounselorAppService
    {
        public int? RowCount => _report?.Rows.Count();
        private readonly IUniversityQueryService _university;
        private readonly IPeriodQueryService _period;
        private readonly Agent_Conn _agentRepository;
        private EmploymentCounselorReport _report;
        public EmploymentCounselorAppService(
             IUniversityQueryService university
            , IPeriodQueryService period
            , Agent_Conn agentRepository)
        {
            _university = university;
            _period = period;
            _agentRepository = agentRepository;
        }

        public void CreateReport(CreateReportCommand command)
        {
            var handler = new CreateReportCommandHandler();
            _report = handler.Handle(command);
        }

        public void AddRow(CreateRowCommand command)
        {
            var handler = new CreateRowCommandHandler(_university, _period);
            var entity = handler.Handle(command);
            var validation = new EmploymentCounselorValidation(entity);
            validation.Validate();
            if(_report.Rows.Any(x=>x==entity))
            {
                Console.WriteLine($"學年度：{entity.Period.Year},學期：{entity.Period.Semester},學校代碼：{entity.University.Id},學校名稱：{entity.University.Name},專兼任：{entity.Regular.Value},是否具有專業證照：{entity.HaveLicense},輔導人員：{entity.Counselist},就業輔導人員數：{entity.EmploymentCounselist},錯誤原因：資料列重覆");
            }
            _report.AddDataRow(entity);
        }

        public void BatchInsert(string[] keys)
        {
            var command = new BatchInsertRowCommand
            {
                Keys = keys,
                DataSource = _report.DataSource.Id,
                TrxDate = _report.TrxDate,
                Rows = _report.Rows
            };
            var handler = new BatchInsertRowCommandHandler(_agentRepository);
            handler.Handle(command);
        }
    }
}
