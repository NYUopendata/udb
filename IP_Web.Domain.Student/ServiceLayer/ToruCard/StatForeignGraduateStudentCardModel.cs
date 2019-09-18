using IP_Web.Domain.Entities.StatCard.Interface;
using IP_Web.Domain.Helper.ToruCard;
using System.Collections.Generic;

namespace IP_Web.Domain.Student.ServiceLayer.ToruCard
{
    public class StatForeignGraduateStudentCardModel : CardModel
    {
        public StatForeignGraduateStudentCardModel(IEnumerable<IOpenDataSampleData> origenalSampleSource, string objectId) : base(origenalSampleSource, objectId)
        {
            Definition = @"";
        }
    }
}