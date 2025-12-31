using ImportExcel.OpenDataInputModel.Shared.Flag;

namespace ImportExcel.OpenDataInputModel.Evaluation.InstituionalEvaluation.Dto
{
    public class InstituionalEvaluationDto
    {
        [Header("週期")]
        public int Seq { get; set; }

        [Header("起")]
        public int Start { get; set; }

        [Header("迄")]
        public int End { get; set; }

        [Header("學校代碼")]
        public string UniversityId { get; set; }

        [Header("學校名稱")]
        public string UniversityName { get; set; }

        [Header("項目")]
        public string Item { get; set; }

        [Header("值")]
        public string Value { get; set; }
    }
}
