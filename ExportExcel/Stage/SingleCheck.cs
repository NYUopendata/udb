using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExportExcel.Stage
{
    public static class SingleCheck
    {
        public static List<string> ReportList()
        {
            //匯出清單表冊
            List<string> ReportList = new List<string>()
            {
                "StatUniversityRegularTeacherPreparedByDegree",
            };

            return ReportList;
        }

        public static List<string> UniversityList()
        {
            //匯出單一學校
            List<string> Universitys = new List<string>()
            {
                "1036",
            };
       
            return Universitys;
        }
    }
}
