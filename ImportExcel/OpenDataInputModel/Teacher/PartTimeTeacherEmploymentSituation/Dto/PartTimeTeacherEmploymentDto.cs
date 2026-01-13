using ImportExcel.OpenDataInputModel.Shared.Flag;

namespace ImportExcel.OpenDataInputModel.Teacher.PartTimeTeacherEmploymentSituation.Dto
{
    public class PartTimeTeacherEmploymentDto
    {
        [Header("學年度")]
        public string Year { get; set; }

        [Header("學期")]
        public string Semester { get; set; }

        [Header("學校代碼")]
        public string UniversityId { get; set; }

        [Header("學校名稱")]
        public string UniversityName { get; set; }

        [Header("兼任教師類別")]
        public string HasMainJob { get; set; }

        [Header("前一學期兼任教師聘任人數(A)")]
        public string PreviousSemesterCount { get; set; }

        [Header("當學期兼任教師聘任人數再聘(B)")]
        public string CurrentRepeatCount { get; set; }

        [Header("當學期兼任教師聘任人數新聘(C)")]
        public string CurrentNewCount { get; set; }

        [Header("當學期兼任教師聘任人數不再續聘")]
        public string NoRehire_Total { get; set; }

        [Header("僅規劃單一學期開課")]
        public string NoRehire_Reason01 { get; set; }

        [Header("課程調整無開課需求")]
        public string NoRehire_Reason02 { get; set; }

        [Header("兼任教師專業與課程不符")]
        public string NoRehire_Reason03 { get; set; }

        [Header("原開設課程改由專任教師授課")]
        public string NoRehire_Reason04 { get; set; }

        [Header("原開設課程改由其他兼任教師授課")]
        public string NoRehire_Reason05 { get; set; }

        [Header("轉任校內專任教師")]
        public string NoRehire_Reason06 { get; set; }

        [Header("轉任校內其他職務")]
        public string NoRehire_Reason07 { get; set; }

        [Header("無繼續任教意願")]
        public string NoRehire_Reason08 { get; set; }

        [Header("教學滿意度不佳")]
        public string NoRehire_Reason09 { get; set; }

        [Header("因學生選課人數未達開課標準")]
        public string NoRehire_Reason10 { get; set; }

        [Header("轉任其他單位專任職務")]
        public string NoRehire_Reason11 { get; set; }

        [Header("兼任教師本職機關未同意授課")]
        public string NoRehire_Reason12 { get; set; }

        [Header("未能配合課程安排時間")]
        public string NoRehire_Reason13 { get; set; }

        [Header("兼任教師個人健康因素")]
        public string NoRehire_Reason14 { get; set; }

        [Header("兼任教師個人生涯規劃")]
        public string NoRehire_Reason15 { get; set; }

        [Header("經學校聘任程序審議後，未通過聘任")]
        public string NoRehire_Reason16 { get; set; }

        [Header("死亡")]
        public string NoRehire_Reason17 { get; set; }

        [Header("其他因素")]
        public string NoRehire_Reason18 { get; set; }
    }
}
