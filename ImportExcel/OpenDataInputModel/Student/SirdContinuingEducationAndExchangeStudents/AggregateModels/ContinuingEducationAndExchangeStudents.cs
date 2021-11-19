using ImportExcel.OpenDataInputModel.Shared;
using ImportExcel.OpenDataInputModel.Student.Shared;
using ImportExcel.OpenDataInputModel.Student.SirdCollegeGrandPeopleStatisticsAndDegreeInfo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Student.SirdContinuingEducationAndExchangeStudents.Entities
{



    public class ContinuingEducationAndExchangeStudent : ReportRow
    {
        public Period Period { get; private set; }
        public UniversityInfo University { get; private set; }
        public AcademicUnit Unit { get; private set; }
        public EduSystem EducationSystem { get; private set; }
        public Nation Nation { get; private set; }
        public CooperationOrganize Organize {get;private set;}
        public ExchangeCategory Category { get; private set; }
        public YesOrNo LearnChinese { get; private set; }   
        public Male Male { get; private set; }
        public Female Female { get; private set; }

        public ContinuingEducationAndExchangeStudent(int index) : base(index)
        {
            Period = Period.NoPeriod();
            University = UniversityInfo.NoUniversity();
            Unit = AcademicUnit.NoUnit();
            EducationSystem = EduSystem.NoEduSystem();
            Nation = Nation.NoNation();
            Organize = CooperationOrganize.NoOrganize();
            Category = ExchangeCategory.NoCategory();
            LearnChinese = YesOrNo.NoValue();
            Male = Male.NoNumber();
            Female = Female.NoNumber();
        }

        public static ContinuingEducationAndExchangeStudent CreateNew(int rowIndex,Period period,UniversityInfo university,AcademicUnit unit,
            EduSystem eduSystem,Nation nation,CooperationOrganize organize,ExchangeCategory category,
            YesOrNo learnChinese,Male male,Female female)
            => new ContinuingEducationAndExchangeStudent(rowIndex)
            {
                Period = period,
                University = university,
                Unit = unit,
                EducationSystem = eduSystem,
                Nation = nation,
                Organize = organize,
                Category = category,
                LearnChinese = learnChinese,
                Male = male,
                Female = female
            };
        public override void Validate()
        {
            AddError(Period.Validate());
            AddError(University.Validate());
            AddError(Unit.Validate());
            AddError(EducationSystem.Validate());
            AddError(Organize.Validate());
            AddError(Category.Validate());
            AddError(LearnChinese.Validate());
            AddError(Male.Validate());
            AddError(Female.Validate());
        }

        public override IEnumerable<object> GetAtomicValues()
        {
            yield return Period.Year.Value;
            yield return Period.Semester;
            yield return University.Id;
            yield return University.Name;
            yield return Unit.College;
            yield return Unit.Department.ISCED;
            yield return Unit.Department.Name;
            yield return EducationSystem.Id;
            yield return EducationSystem.Name;
            yield return Nation.Id;
            yield return Nation.Name;
            yield return Organize.ChineseName;
            yield return Organize.EnglishName;
            yield return Category.Id;
            yield return Category.Name;
            yield return LearnChinese.Value;
            yield return Male.Value;
            yield return Female.Value;
        }
    }
}
