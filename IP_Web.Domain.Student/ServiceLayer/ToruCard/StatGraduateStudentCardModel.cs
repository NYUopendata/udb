using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using IP_Web.Domain.Entities.StatCard;
using IP_Web.Domain.Entities.StatCard.Sample.Interface;

namespace IP_Web.Domain.Student.ServiceLayer.ToruCard
{
    public class StatGraduateStudentCardModel : StatCardModel
    {
        public StatGraduateStudentCardModel(IEnumerable<IOpenDataSampleData> origenalSampleSource, string objectId) : base(origenalSampleSource, objectId)
        {
            Definition = @"係指學校前一學年度畢業學生人數，包括原住民畢業生、畢業僑生等。例如106學年度統計105學年度畢業生數";
        }
    }
}