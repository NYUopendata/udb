using IP_Web.Domain.Entities.StatCard.Interface;
using IP_Web.Domain.Helper.ToruCard;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Student.ServiceLayer.ToruCard
{
    public class SirdJointDualDegreeCaseCardModel : CardModel
    {
        public SirdJointDualDegreeCaseCardModel(IEnumerable<IOpenDataSampleData> origenalSampleSource, string objectId) : base(origenalSampleSource, objectId)
        {
            Definition = @" ";
        }

        /// <summary>
        /// 年度
        /// </summary>
        //public int Year;

        //public string Semester;

        //public int Total;
    }
}