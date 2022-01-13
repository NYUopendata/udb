using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Student.SirdStudyPrograming.Command
{
    public class CreateStudyProgramingSituatuionReportCommand
    {
        public string Period { get; set; }
        public string DataSource { get; set; }
        public string ImportType { get; set; }

        public CreateStudyProgramingSituatuionReportCommand()
        {

        }

        public CreateStudyProgramingSituatuionReportCommand(string period,string dataSourde,string importType)
        {
            Period = period;
            DataSource = dataSourde;
            ImportType = importType;
        }
    }
}
