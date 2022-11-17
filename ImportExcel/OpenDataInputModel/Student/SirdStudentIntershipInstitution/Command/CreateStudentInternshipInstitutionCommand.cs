using ImportExcel.OpenDataInputModel.Shared;
using ImportExcel.OpenDataInputModel.Shared.Command;
using ImportExcel.OpenDataInputModel.Shared.Flag;
using ImportExcel.OpenDataInputModel.Student.SirdStudentIntershipInstitution.Entity;
using ImportExcel.Queries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Student.SirdStudentIntershipInstitution.Command
{
    public class CreateStudentInternshipInstitutionCommand
    {
        [Header("學年度")]
        public string Year { get; set; }
        [Header("學校代碼")]
        public string UniversityId { get; set; }
        [Header("學系代碼")]
        public string IscedId { get; set; }
        [Header("學系名稱")]
        public string DepartmentName { get; set; }
        [Header("學制名稱")]
        public string EducationSystemName { get; set; }
        [Header("實習機構行業別")]
        public string industry { get; set; }
        [Header("實習機構數")]
        public string NumberOfInstitution { get; set; }
        [Header("投保勞保")]
        public string LaborProtection { get; set; }
        [Header("投保校外實習保險")]
        public string IntershipInsurance { get; set; }
        [Header("投保兩者皆有")]
        public string BothofInsurances { get; set; }
        [Header("投保兩者皆無")]
        public string NeitherOfInsurances { get; set; }
        [Header("待遇工資")]
        public string Salary { get; set; }
        [Header("待遇獎學金")]
        public string Scholarship { get; set; }
        [Header("待遇津貼")]
        public string Allowance { get; set; }
        [Header("待遇無")]
        public string None { get; set; }
    }

    public class CreateStudentInternshipInstitutionCommandHandler
       : IEventHandler<CreateStudentInternshipInstitutionCommand, StudentInternshipInstitution>
    {
        private IUniversityQueryService _university;
        private IEduSystemQueryService _edu;
        public CreateStudentInternshipInstitutionCommandHandler(IUniversityQueryService university, IEduSystemQueryService edu)
        {
            _university = university;
            _edu = edu;
        }
        public StudentInternshipInstitution Handle(CreateStudentInternshipInstitutionCommand request)
        {
            var entity = StudentInternshipInstitution.CreateNew(
                AcademicYear.FromValue(request.Year)
                , UniversityInfo.FromString(request.UniversityId, _university)
                ,AcademicDepartment.FromString(request.IscedId,request.DepartmentName)
                ,EduSystem.FromName(request.EducationSystemName, _edu)
                ,request.industry
                ,request.NumberOfInstitution);
            entity.AddEquities("投保勞保", request.LaborProtection);
            entity.AddEquities("投保校外實習保險", request.LaborProtection);
            entity.AddEquities("投保兩者皆有", request.LaborProtection);
            entity.AddEquities("投保兩者皆無", request.LaborProtection);
            entity.AddEquities("待遇工資", request.LaborProtection);
            entity.AddEquities("待遇獎學金", request.LaborProtection);
            entity.AddEquities("待遇津貼", request.LaborProtection);
            entity.AddEquities("待遇無", request.LaborProtection);
            return entity;

        }
    }
}
