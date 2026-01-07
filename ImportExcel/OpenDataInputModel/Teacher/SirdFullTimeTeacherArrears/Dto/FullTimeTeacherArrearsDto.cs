using ImportExcel.OpenDataInputModel.Shared.Flag;

namespace ImportExcel.OpenDataInputModel.Teacher.Dto
{
    public class FullTimeTeacherArrearsDto
    {
        [Header("學年度")]
        public string Year { get; set; }

        [Header("學期")]
        public string Semester { get; set; }

        [Header("學校代碼")]
        public string UniversityId { get; set; }

        [Header("學校名稱")]
        public string UniversityName { get; set; }

        [Header("單位代碼")]
        public string DepartmentId { get; set; }

        [Header("單位名稱")]
        public string DepartmentName { get; set; }

        [Header("教師姓名")]
        public string Name { get; set; }

        [Header("是否有積欠專任教師薪資情形")]
        public string HasBackPay { get; set; }

        [Header("積欠年度月份")]
        public string Date { get; set; }

        [Header("積欠原因")]
        public string Reason { get; set; }
    }
}
