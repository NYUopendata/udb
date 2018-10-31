using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Research
{
    public class SirdFullTeacherAndForeignExpertAcadExchange
    {
        public string Period { get; set; }

        public string DataSource { get; set; }

        public string Year { get; set; }

        public string UniversityId { get; set; }

        public string UniversityName { get; set; }

        public string UniversityKey { get; set; }

        public string NationArea { get; set; }

        public int ForeignVisit { get; set; }

        public int TeacherParticipate { get; set; }
    }
}