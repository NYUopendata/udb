using ImportExcel.OpenDataInputModel.Shared.Command;
using ImportExcel.OpenDataInputModel.Student.SataDepartmentRegistrationRate.AggregateModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Student.SataDepartmentRegistrationRate.Command
{
    public class CreateReportCommand
    {
        public string DataSource { get; private set; }
        public string TrxDate { get; private set; }

        public CreateReportCommand(string dataSource,string trxDate)
        {
            DataSource = dataSource;
            TrxDate = trxDate;
        }
    }

    public class CreateReportCommandHandler : IEventHandler<CreateReportCommand, DepartmentRegistrationRateReport>
    {
        public DepartmentRegistrationRateReport Handle(CreateReportCommand request)
            => DepartmentRegistrationRateReport.CreateNew(
                request.DataSource,request.TrxDate);
    }
}
