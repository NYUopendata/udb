using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using IP_Web.Domain.Entities.StatCard;
using IP_Web.Domain.Entities.StatCard.Sample.Interface;

namespace IP_Web.Domain.Student.ServiceLayer.ToruCard
{
    public class StatForeignStudentCardModel : StatCardModel
    {
        public StatForeignStudentCardModel(IEnumerable<IOpenDataSampleData> origenalSampleSource, string objectId) : base(origenalSampleSource, objectId)
        {
            Definition = @"係指學校當學年度具備正式學籍之【外國學生、僑生、港澳生、大陸地區來臺】就讀之學位生人數。";
        }
    }
}