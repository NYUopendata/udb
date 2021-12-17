using ImportExcel.OpenDataInputModel.Shared;
using ImportExcel.Ulist.Contracts;
using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.UlistInputModel.AppService
{
    public interface IUlistAppService
    {
        ImmutableList<string> SHEET_NAMES { get; }
        //IReadOnlyDictionary<string, Univerty> UniversityList { get; }
        Dictionary<string, Univerty> UniversityList { get; set; }

        void AddUniversity(AddUniversityCommand university);
        void AddDetail(AddDetailCommand detail);
        void AddArea(AddAreaCommand area);
        bool AddCollege(AddCollegeCommand college);
        void AddUnit(AddUnitCommand unit);
        bool AddDepartment(AddDepartmentCommand department);
        bool AddEduSystem(AddEduSystemCommand edusystem);
        ErrorRow<Teacher> AddManager(AddAdminManagerCommand adminManager);

        ErrorRow<Teacher> AddManager(AddCollegeManagerCommand collegeManager);

        ErrorRow<Teacher> AddManager(AddDepartmentManagerCommand collegeManager);

        ErrorRow<Teacher> AddTeacher(AddAdminTeacherCommand adminTeacher);

        ErrorRow<Teacher> AddTeacher(AddCollegeTeacherCommand collegeTeacher);

        ErrorRow<Teacher> AddTeacher(AddDepartmentTeacherCommand collegeTeacher);
    }
}
