using ImportExcel.OpenDataInputModel.Shared.Command;
using ImportExcel.OpenDataInputModel.Teacher.SirdEmpoymentCounselor.AggregateModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Teacher.SirdEmpoymentCounselor.Command
{
    public class CreateReportCommand
    {
        public string DataSource { get; set; }
        public string TrxDate { get; set; }

        public CreateReportCommand(string dataSource,string trxDate)
        {
            DataSource = dataSource;
            TrxDate = trxDate;
        }
    }

    public class CreateReportCommandHandler 
        : IEventHandler<CreateReportCommand, EmploymentCounselorReport>
    {
        public CreateReportCommandHandler()
        {

        }
        public EmploymentCounselorReport Handle(CreateReportCommand request)
            => EmploymentCounselorReport.CreateNew(request.DataSource, request.TrxDate);
    }
}
