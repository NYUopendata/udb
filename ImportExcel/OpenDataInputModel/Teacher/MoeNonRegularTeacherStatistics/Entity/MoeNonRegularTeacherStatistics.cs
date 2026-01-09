using ImportExcel.OpenDataInputModel.Shared;
using System.ComponentModel.DataAnnotations;

namespace ImportExcel.OpenDataInputModel.Teacher.MoeNonRegularTeacherStatistics.Entity
{
    /// <summary>
    /// Domain entity representing MOE non-regular teacher statistics with value objects.
    /// Uses value objects to encapsulate validation logic and ensure type safety.
    /// </summary>
    public class MoeNonRegularTeacher
    {
        [Display(Name = "識別碼")]
        public string NON_REGULAR_TEACHER_KEY { get; set; }

        [Display(Name = "修改次數")]
        public string NON_REGULAR_TEACHER_SERIAL_KEY { get; set; }

        /// <summary>
        /// Academic year as value object
        /// </summary>
        [Display(Name = "學年度")]
        public AcademicYear Year { get; set; }

        /// <summary>
        /// Data source identifier (HEDB/TVEDB/STAT/ACCOUNTING/MOE)
        /// </summary>
        [Display(Name = "資料來源")]
        public string DataSource { get; set; }

        /// <summary>
        /// University information value object (contains Id, Key, Name, BuildType, etc.)
        /// </summary>
        [Display(Name = "學校資訊")]
        public UniversityInfo University { get; set; }

        /// <summary>
        /// Teacher type enumeration
        /// </summary>
        [Display(Name = "教師類別")]
        public TeacherType TeacherType { get; set; }

        /// <summary>
        /// Number of regular teachers as Count value object
        /// </summary>
        [Display(Name = "專任教師數(不含其他教師)")]
        public Count RegularTeacher { get; set; }

        /// <summary>
        /// Non-regular professors as Count value object
        /// </summary>
        [Display(Name = "編制外專任教授")]
        public Count NonRegularProf { get; set; }

        /// <summary>
        /// Non-regular associate professors as Count value object
        /// </summary>
        [Display(Name = "編制外專任副教授")]
        public Count NonRegularAp { get; set; }

        /// <summary>
        /// Non-regular assistant professors as Count value object
        /// </summary>
        [Display(Name = "編制外專任助理教授")]
        public Count NonRegularAsstProf { get; set; }

        /// <summary>
        /// Non-regular instructors as Count value object
        /// </summary>
        [Display(Name = "編制外專任講師")]
        public Count NonRegularInstructor { get; set; }

        /// <summary>
        /// Total non-regular teachers as Count value object
        /// </summary>
        [Display(Name = "編制外專任教師總數")]
        public Count NonRegularTeacher { get; set; }

        /// <summary>
        /// Percentage ratio as Percent value object
        /// </summary>
        [Display(Name = "編制外專任教師比率")]
        public Percent NonRegularRatio { get; set; }
    }
}
