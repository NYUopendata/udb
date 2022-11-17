using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.School.SirdMemberOfTheBoardRelativesByBlood.Commands
{
    public class AddMemberOfTheBoardRelativeByBloodCommand
    {
        public string Year { get; set; }
        public string UniversityId { get; set; }
        public string UniversityName { get; set; }
        public string Count { get; set; }
    }
}
