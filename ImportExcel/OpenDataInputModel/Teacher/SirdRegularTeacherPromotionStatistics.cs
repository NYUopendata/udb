using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Teacher
{
    public class SirdRegularTeacherPromotionStatistics
    {
        public SirdRegularTeacherPromotionStatistics()
        {
            PromotionInfoList = new List<PromotionInfo>();
        }

        public string TeacherPromotionKey { get; set; }
        public int TeacherPromotionSerialKey { get; set; }

        public string DataSource { get; set; }

        public string Year { get; set; }

        public string Semester { get; set; }

        public string UniversityId { get; set; }

        public string UniversityName { get; set; }

        public string UniversityKey { get; set; }

        public string MoeAuthorize { get; set; }

        public List<PromotionInfo> PromotionInfoList { get; set; }
    }

    public class PromotionInfo
    {
        public int Id { get; set; }
        public string PromotionType { get; set; }

        public string PromotionStatus { get; set; }

        public string Rank { get; set; }

        public int Count { get; set; }
    }
}