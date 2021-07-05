using ImportExcel.OpenDataInputModel.Shared;
using ImportExcel.OpenDataInputModel.Student.SirdCollegeGrandPeopleStatisticsAndDegreeInfo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Student.SirdContinuingEducationAndExchangeStudents.Entities
{

    public class ContinuingEducationAndExchangeStudentsAppService
    {
        public IEnumerable<ContinuingEducationAndExchangeStudents> Rows => _rows.AsReadOnly();

        private List<ContinuingEducationAndExchangeStudents> _rows;

        public IEnumerable<ErrorRow<ContinuingEducationAndExchangeStudents>> Errors => _errors.AsReadOnly();

        private readonly List<ErrorRow<ContinuingEducationAndExchangeStudents>> _errors;
        public ContinuingEducationAndExchangeStudentsAppService()
        {
            _rows = new List<ContinuingEducationAndExchangeStudents();
            _errors = new List<ErrorRow<ContinuingEducationAndExchangeStudents>>();
        }

        public void AddRow(ContinuingEducationAndExchangeStudents entity)
            =>_rows.Add(entity);

        public void Verify()
        {
            foreach(var entity in Rows)
            {
                entity.Validate();
                if (entity.Errors.Count() > 0)
                    _errors.Add(ErrorRow<ContinuingEducationAndExchangeStudents>.FromEntity(entity).AddErrors(entity.Errors));
            }
        }
    }

    public class ContinuingEducationAndExchangeStudents : ReportRow
    {
        public Period Period { get; private set; }
        public UniversityInfo University { get; private set; }
        public AcademicUnit Unit { get; private set; }
        public EduSystem EducationSystem { get; private set; }
        public Nation Nation { get; private set; }
        public CooperationOrganize Organize {get;private set;}
        public ExchangeCategory Category { get; private set; }
        public YesOrNo LearnChinese { get; private set; }
        public Exchanges Exchanges { get; private set; }        
        public Male Male { get; private set; }
        public Female Female { get; private set; }

        public ContinuingEducationAndExchangeStudents(int index) : base(index)
        {
            Period = Period.NoPeriod();
            University = UniversityInfo.NoUniversity();
            Unit = AcademicUnit.NoUnit();
            EducationSystem = EduSystem.NoEduSystem();
            Nation = Nation.NoNation();
            Organize = CooperationOrganize.NoOrganize();
            Category = ExchangeCategory.NoCategory();
            LearnChinese = YesOrNo.NoValue();
            Exchanges = Exchanges.NoNumber();
            Male = Male.NoNumber();
            Female = Female.NoNumber();
        }

        public void UpdateYear(string year )
        {
            Period = Period.FromString(year);
        }

        public void UpdateSemester(string semester)
            =>Period.UpdateSemester(semester);

        public void UpdateUniversity(string id)
        {
            University = UniversityInfo.FromString(id);
        }

        public void UpdateCollege(string name)
        {
            Unit.UpdateCollege(name);
        }

        public void UpdateEducationSystemById(string id)
        {
            EducationSystem = EduSystem.FromId(id);
        }

        public void UpdateEducationSystemByName(string name)
        {
            EducationSystem = EduSystem.FromName(name);
        }

        public void UpdateISCED(string id)
            =>Unit.UpdateDepartment(id);

        public void UpdateDepartmentName(string name)
            => Unit.Department.UpdateName(name);

        public void UpdateNationId(string id)
        {
            Nation = Nation.FromId(id);
        }

        public void UpdateNationName(string name)
        {
            Nation = Nation.FromName(name);
        }

        public  void UpdateOrganizeChineseName(string name)
            =>Organize.UpdateChineseName(name);

        public void UpdateOrganizeEnglishName(string name)
            => Organize.UpdateEnglishName(name);

        public void UpdateCategory(string value)
            => Category.UpdateId(value);

        public void UpdateLearnChinese(string value)
            => LearnChinese= YesOrNo.FromString(value);

        public void UpdateMale(string value)
            => Male = Male.Create(Count.Parse(value));

        public void UpdateFemale(string value)
            => Female = Female.Create(Count.Parse(value));

        public override void Validate()
        {
            _errors.AddRange(Period.Validate());
            _errors.AddRange(University.Validate());
            _errors.AddRange(Unit.Validate());
            _errors.AddRange(Organize.Validate());
            _errors.AddRange(Category.Validate());
            _errors.AddRange(LearnChinese.Validate());
            _errors.AddRange(Exchanges.Validate());
            _errors.AddRange(Male.Validate());
            _errors.AddRange(Female.Validate());
        }
    }
}
