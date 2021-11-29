using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Student.MoePartTimeStudentAssistant.Command
{
    public class CreateMoePartTimeStudentAssistantCommand
    {
        public string Year { get; set; }
        public string UniversityKey { get; set; }
        public string UniversityId { get; set; }
        public string UniversityName { get; set; }
        public string Award { get; set; }
        public string Labor { get; set; }

        public CreateMoePartTimeStudentAssistantCommand()
        {

        }

        public CreateMoePartTimeStudentAssistantCommand(string year,string key, string id, string name, string award, string labor)
        {
            Year = year;
            UniversityKey = key;
            UniversityId = id;
            UniversityName = name;
            Award = award;
            Labor = labor;
        }
    }
}
