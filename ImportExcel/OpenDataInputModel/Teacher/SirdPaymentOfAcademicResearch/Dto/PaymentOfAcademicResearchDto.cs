using ImportExcel.OpenDataInputModel.Shared.Flag;

namespace ImportExcel.OpenDataInputModel.Teacher.SirdPaymentOfAcademicResearch.Dto
{
    public class PaymentOfAcademicResearchDto
    {
        [Header("學年度")]
        public string Year { get; set; }

        [Header("學期")]
        public string Semester { get; set; }

        [Header("學校代碼")]
        public string UniversityId { get; set; }

        [Header("是否調整")]
        public string Adjustment { get; set; }

        [Header("支給數額調整情形")]
        public string Payment { get; set; }

        [Header("經教師協議同意調整")]
        public string Agreement { get; set; }
    }
}
