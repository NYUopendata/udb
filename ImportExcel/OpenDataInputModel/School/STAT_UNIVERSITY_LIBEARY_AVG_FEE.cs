using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel
{
    public class STAT_UNIVERSITY_LIBEARY_AVG_FEE: BaseInputModel
    {
        [Display(Name = "學年度")]
        public string YEAR;
        [Display(Name = "識別碼")]
        public string LIBEARY_AVG_FEE_KEY;
        [Display(Name = "修改次數")]
        public int LIBEARY_AVG_FEE_SERIAL_KEY;
        [Display(Name = "資料來源")]
        public string DATA_SOURCE;
        [Display(Name = "學校代碼")]
        public string UNIVERSITY_ID;
        [Display(Name = "學校識別碼")]
        public string UNIVERSITY_KEY;

        [Display(Name = "購買圖書經費")]
        public decimal CURRENT_BOOK_FEE;
        [Display(Name = "學生數")]
        public int CURRENT_STUDENT_COUNT;
        [Display(Name = "每生平均圖書經費")]
        public decimal CURRENT_STUDENT_AVG_FEE;


        [Display(Name = "前一年購買圖書經費")]
        public decimal NEARLY_1_BOOK_FEE;
        [Display(Name = "前一年學生數")]
        public int NEARLY_1_STUDENT_COUNT;
        [Display(Name = "前一年每生平均圖書經費")]
        public decimal NEARLY_1_STUDENT_AVG_FEE;


        [Display(Name = "前二年購買圖書經費")]
        public decimal NEARLY_2_BOOK_FEE;
        [Display(Name = "前二年學生數")]
        public int NEARLY_2_STUDENT_COUNT;
        [Display(Name = "前二年每生平均圖書經費")]
        public decimal NEARLY_2_STUDENT_AVG_FEE;

        [Display(Name = "近三年平均圖書經費")]
        public decimal NEARLY_3_BOOK_FEE;



    }
}
