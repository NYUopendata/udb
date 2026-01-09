using ImportExcel.OpenDataInputModel.Shared.Flag;

namespace ImportExcel.OpenDataInputModel.Teacher.MoeNonRegularTeacherStatistics.Dto
{
    /// <summary>
    /// DTO for MOE Non-Regular Teacher Statistics Excel import.
    /// Maps Excel columns to typed properties using [Header] attributes.
    /// </summary>
    public class MoeNonRegularTeacherStatisticsDto
    {
        [Header("學年度")]
        public string Year { get; set; }

        [Header("學校代碼")]
        public string UniversityId { get; set; }

        [Header("教師類別")]
        public string TeacherType { get; set; }

        [Header("專任教師數(不含其它教師)")]
        public string RegularTeacher { get; set; }

        [Header("編制外總數")]
        public string NonRegularTeacher { get; set; }

        [Header("編制外教授")]
        public string NonRegularProf { get; set; }

        [Header("編制外副教授")]
        public string NonRegularAp { get; set; }

        [Header("編制外助理教授")]
        public string NonRegularAsstProf { get; set; }

        [Header("編制外講師")]
        public string NonRegularInstructor { get; set; }

        /// <summary>
        /// Ratio of non-regular teachers (percentage).
        /// Supports two Excel column formats:
        /// - "編制外專任教師比率%" (with % symbol)
        /// - "編制外專任教師比率" (without % symbol)
        /// </summary>
        [Header("編制外專任教師比率%", "編制外專任教師比率")]
        public string NonRegularRatio { get; set; }
    }
}
