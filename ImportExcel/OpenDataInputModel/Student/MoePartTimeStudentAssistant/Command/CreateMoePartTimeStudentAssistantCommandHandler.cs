using ImportExcel.OpenDataInputModel.Shared.Command;
using ImportExcel.OpenDataInputModel.Student.MoePartTimeStudentAssistant.AggregateModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Student.MoePartTimeStudentAssistant.Command
{
    
    public class CreateMoePartTimeStudentAssistantCommandHandler:IEventHandler<CreateMoePartTimeStudentAssistantCommand>
    {
        private MoePartTimeStudentAssistantReport _report;
        public CreateMoePartTimeStudentAssistantCommandHandler(MoePartTimeStudentAssistantReport report)
        {
            _report = report;
        }
        public void Handle(CreateMoePartTimeStudentAssistantCommand request)
        {
            MoePartTimeStudentAssistant data = new MoePartTimeStudentAssistant();
            data.Year = request.Year;
            data.DataSource = "MOE";
            data.UniversityId = request.UniversityId;
            data.UniversityKey = request.UniversityKey;
            data.UniversityName = request.UniversityName;
            data.AddEmploymentStituation("AWARD", int.Parse(request.Award));
            data.AddEmploymentStituation("LABOR", int.Parse(request.Labor));
            _report.AddData(data);
        }
    }
}
