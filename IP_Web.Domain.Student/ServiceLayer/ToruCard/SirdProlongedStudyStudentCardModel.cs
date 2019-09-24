using IP_Web.Domain.Entities.StatCard;
using IP_Web.Domain.Entities.StatCard.Sample.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Student.ServiceLayer.ToruCard
{
    public class SirdProlongedStudyStudentCardModel : StatCardModel
    {
        public SirdProlongedStudyStudentCardModel(IEnumerable<IOpenDataSampleData> origenalSampleSource, string objectId) : base(origenalSampleSource, objectId)
        {
            Definition = @"";
        }

        /// <summary>
        /// 年度
        /// </summary>
        //public int Year { get; set; }

        //public int Total { get; set; }

        //public int UnCompletedCredits { get; set; }

        //public int DidNotPassGraduateCondition { get; set; }

        //public int DoubleMajors { get; set; }

        //public int Minors { get; set; }

        //public int JointDegree { get; set; }

        //public int StudyAbroad { get; set; }

        //public int TeacherEducationProgram { get; set; }

        //public int Other { get; set; }
    }
}