using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Research
{
    public class SirdFullTeacherAndForeignExpertAcadExchange
    {
        public SirdFullTeacherAndForeignExpertAcadExchange()
        {
            ActivitiesList = new List<Activities>();
        }

        public string Period { get; set; }

        public string DataSource { get; set; }

        public string Year { get; set; }

        public string UniversityId { get; set; }

        public string UniversityName { get; set; }

        public string UniversityKey { get; set; }

        public string IscedId { get; set; }

        public string DepartmentName { get; set; }

        public string NationArea { get; set; }

        public List<Activities> ActivitiesList { get; set; }
    }

    public class Activities
    {
        public string Object { get; set; }
        public string ItemName { get; set; }
        public int Count { get; set; }
    }
}