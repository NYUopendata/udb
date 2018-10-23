using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.ExternalInputModel
{
    public class PartTimeAssistantAndExpenditure
    {
        public string ASSISTANT_EXPENDITURE_KEY { get; set; }
        public int ASSISTANT_EXPENDITURE_SERIAL_KEY { get; set; }
        [Display(Name = "學年")]
        public string YEAR { get; set; }
        [Display(Name = "學期")]
        public string SEMESTER { get; set; }
        [Display(Name = "期數")]
        public string RPT_MST_KEY { get; set; }
        [Display(Name = "統計處學校代碼")]
        public string UNIVERSITY_ID { get; set; }
        [Display(Name = "學校名稱")]
        public string UNIVERSITY_NAME { get; set; }
        [Display(Name = "學校代碼")]
        public string UNIVERSITY_KEY { get; set; }
        
         [Display(Name = "兼任助理類別")]
        public string POSITION { get; set; }
        [Display(Name = "學習型；勞僱型")]
        public string CONTRACT { get; set; }
        [Display(Name = "一般學生;具身心障礙身份")]
        public string IDENTITY { get; set; }
        [Display(Name = "學習型兼任助理人數")]
        public int LEARNING_PART_TIME_COUNT { get; set; }
        [Display(Name = "勞僱型兼任助理一般學生數")]
        public int EMPLOYED_PART_TIME_COUNT { get; set; }
        [Display(Name = "勞僱型兼任助理具身心障礙身份學生數")]
        public int EMPLOYED_SPECIAL_PART_TIME_COUNT { get; set; }
        [Display(Name = "人數")]
        public int COUNT { get; set; }
        [Display(Name = "勞保費")]
        public int LABOR { get; set; }
        [Display(Name = "健保費")]
        public int HEALTH { get; set; }
        [Display(Name = "勞退費")]
        public int RETIRED { get; set; }
    }
}
