using IP_Web.Domain.Entities.StatCard;
using IP_Web.Domain.Entities.StatCard.Sample.Interface;
using System.Collections.Generic;

namespace IP_Web.Domain.Student.ServiceLayer.ToruCard
{
    public class StatForeignGraduateStudentCardModel : StatCardModel
    {
        public StatForeignGraduateStudentCardModel(IEnumerable<IOpenDataSampleData> origenalSampleSource, string objectId) : base(origenalSampleSource, objectId)
        {
            Definition = @"";
        }
    }
}