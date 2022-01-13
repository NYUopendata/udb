using ImportExcel.OpenDataInputModel.Shared.Command;
using ImportExcel.OpenDataInputModel.Student.SirdStudySituation.AggregateModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Student.SirdStudySituation.Command
{
    public class CreateReportCommand
    {
        public string DataSource { get; set; }
        public string TrxDate { get; set; }

        public CreateReportCommand()
        {

        }

        public CreateReportCommand(string dataSource,string trxDate)
        {
            DataSource = dataSource;
            TrxDate = trxDate;
        }
    }

    public class CreateReportCommandHandler : IEventHandler<CreateReportCommand, StudySituationReport>
    {
        public CreateReportCommandHandler()
        {

        }
        public StudySituationReport Handle(CreateReportCommand request)
            => StudySituationReport.CreateNew(request.DataSource, request.TrxDate);
    }
}
