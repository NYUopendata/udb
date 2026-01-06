using ImportExcel.OpenDataInputModel.Shared.Flag;

namespace ImportExcel.OpenDataInputModel.Teacher.MoeTeacherAvgSalary.Dto
{
    public class MoeNonRegularTeacherAvgSalaryDto
    {
        [Header("學年度")]
        public string Year { get; set; }

        [Header("學校代碼")]
        public string UniversityId { get; set; }

        [Header("學校名稱")]
        public string UniversityName { get; set; }

        [Header("編制內/外")]
        public string Organization { get; set; }

        [Header("教師類別")]
        public string TeacherType { get; set; }

        [Header("專任教授平均支給數額")]
        public string RegularProSalary { get; set; }

        [Header("專任教授與公立學校支給數額相較之比率", "專任教授與公立學校支給數額相較之比率%")]
        public string RegularProRatio { get; set; }

        [Header("專任副教授平均支給數額")]
        public string RegularApSalary { get; set; }

        [Header("專任副教授與公立學校支給數額相較之比率", "專任副教授與公立學校支給數額相較之比率%")]
        public string RegularApRatio { get; set; }

        [Header("專任助理教授平均支給數額")]
        public string RegularAsstProfSalary { get; set; }

        [Header("專任助理教授與公立學校支給數額相較之比率", "專任助理教授與公立學校支給數額相較之比率%")]
        public string RegularAsstProRatio { get; set; }

        [Header("專任講師平均支給數額")]
        public string RegularInstructorSalary { get; set; }

        [Header("專任講師與公立學校支給數額相較之比率", "專任講師與公立學校支給數額相較之比率%")]
        public string RegularInstructorRatio { get; set; }
    }
}
