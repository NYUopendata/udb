using IP_Web.Domain.Entities.StatCard.Interface;
using IP_Web.Domain.Helper.ToruCard;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Student.ServiceLayer.ToruCard
{
    public class StudbUniversityStudentSchoolAttendanceRateCardModel : CardModel
    {
        public StudbUniversityStudentSchoolAttendanceRateCardModel(IEnumerable<IOpenDataSampleData> origenalSampleSource, string objectId) : base(origenalSampleSource, objectId)
        {
            Definition = @"";
        }

        //public int Year;
        //public decimal Rate;
    }
}