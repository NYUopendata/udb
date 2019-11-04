using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel
{
    public class SIRD_INTERNATIONAL_UNIVERSITY_COOPERATION
    {
        [Display(Name = "學年度")]
        public string YEAR;

        [Display(Name = "學期")]
        public string SEMESTER;

        [Display(Name = "識別碼")]
        public string COOPERATION_KEY;

        [Display(Name = "修改次數")]
        public int COOPERATION_SERIAL_KEY;

        [Display(Name = "資料來源")]
        public string DATA_SOURCE;

        [Display(Name = "學校代碼")]
        public string UNIVERSITY_ID;

        [Display(Name = "學校識別碼")]
        public string UNIVERSITY_KEY;

        [Display(Name = "國別代碼")]
        public string NATION_ID;

        [Display(Name = "合作數")]
        public int COUNT;

        public List<CooperationItemType> ItemList;
    }

    public class CooperationItemType
    {
        public string ItemType;
        public int Count;
    }
}