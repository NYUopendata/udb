using IP_Web.Domain.Helper.ToruCard;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Student.ServiceLayer.ToruCard
{
    public class SirdProlongedStudyStudentCardModel : CardModel
    {
        /// <summary>
        /// 年度
        /// </summary>
        public int Year { get; set; }

        public int Total { get; set; }

        public int UnCompletedCredits { get; set; }

        public int DidNotPassGraduateCondition { get; set; }

        public int DoubleMajors { get; set; }

        public int Minors { get; set; }

        public int JointDegree { get; set; }

        public int StudyAbroad { get; set; }

        public int TeacherEducationProgram { get; set; }

        public int Other { get; set; }

        /// <summary>
        /// 定義
        /// </summary>
        public string Definition { get; set; }
    }
}