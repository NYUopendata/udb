using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Student.MoePartTimeStudentAssistant.Dto
{
    public class MoePartTimeStudentAssistantDto
    {
        public string Year { get;  set; }
        public string UniversityId { get;  set; }
        public string UniversityName { get;  set; }
        public string Award { get;  set; }
        public string Labor { get;  set; }

        public MoePartTimeStudentAssistantDto(string year,string id,string name,string award,string labor)
        {
            Year = year;
            UniversityId = id;
            UniversityName = name;
            Award = award;
            Labor = labor;
        }
    }
}
