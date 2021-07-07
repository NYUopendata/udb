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

        public string[] Headers { get; private set; }

        public string FileName { get; private set; }

        public IEnumerable<ErrorRow<ContinuingEducationAndExchangeStudents>> Errors => _errors.AsReadOnly();

        private readonly List<ErrorRow<ContinuingEducationAndExchangeStudents>> _errors;

        public IReadOnlyDictionary<string, List<ErrorRow<ContinuingEducationAndExchangeStudents>>> StringSimilarityList => _stringSimilarityList;

        private readonly Dictionary<string, List<ErrorRow<ContinuingEducationAndExchangeStudents>>> _stringSimilarityList;

        public LevenshteinDistanceService _stringSimilarityService;
        public ContinuingEducationAndExchangeStudentsAppService()
        {
            _rows = new List<ContinuingEducationAndExchangeStudents>();
            _errors = new List<ErrorRow<ContinuingEducationAndExchangeStudents>>();
            _stringSimilarityService = new LevenshteinDistanceService();
            _stringSimilarityList = new Dictionary<string, List<ErrorRow<ContinuingEducationAndExchangeStudents>>>();
            Headers =new string[]{"學年度","學期","學校代碼","學校名稱","學院名稱","學系代碼","學系名稱","學制代碼","學制名稱","國別代碼","國別名稱","中文名稱","英文名稱","出國進修、交流期間", "出國進修、交流期間名稱", "附設華語文中心", "男","女","原因"};
            FileName = "本國學生出國進修、交流人數";
        }

        public void AddRow(ContinuingEducationAndExchangeStudents entity)
            =>_rows.Add(entity);

        public void Verify()
        {
            foreach(var entity in Rows)
            {
                entity.Validate();
                StringSimilarity(entity);
                if (entity.Errors.Count() > 0)
                {
                    _errors.Add(ErrorRow<ContinuingEducationAndExchangeStudents>
                        .FromEntity(entity)
                        .AddErrors(entity.Errors)
                        );
                }
            }
        }

        private List<string> _compareList => Rows.Select(x => x.Organize.Name).ToList();
        private List<CompareString> _issueList = new List<CompareString>();
        private List<string> exclusionSet = new List<string>();

        public void StringSimilarity(ContinuingEducationAndExchangeStudents entity)
        {
            var errorList = new List<ValidationResult>();
            var targetString = entity.Organize.Name;
            if (_issueList.Count() > 0)
                exclusionSet = _compareList.Except(_issueList.Select(x => x.Compare).Union(_issueList.Select(x => x.Compare).Except(_compareList))).ToList();
            else
                exclusionSet = _compareList;
            _stringSimilarityService.Calculate(entity.Organize.Name, exclusionSet);
            var total = _stringSimilarityService.Compares.Count();
            var orderby = _stringSimilarityService.Compares.OrderBy(x => x.Value);
            var firstPosition = total * 0.25;
            var thirdPosition = total * 0.75;
            var q1 = double.Parse(orderby.ElementAt(int.Parse(Math.Floor(firstPosition).ToString())).Value.ToString());
            var q3 = double.Parse(orderby.ElementAt(int.Parse(Math.Floor(thirdPosition).ToString())).Value.ToString());
            var iqr = q3 - q1;
            var minLimit = q1 - (iqr * 1.5);
            var maxLimit = q3 + (iqr * 1.5);
            //var outlier = _stringSimilarityService.Compares.Where(x => double.Parse(x.Value.ToString()) > maxLimit)
            var firstLimit = _stringSimilarityService.Compares.Where(x => double.Parse(x.Value.ToString()) >= 0.9);
            var secondLimit = _stringSimilarityService.Compares.Where(x => double.Parse(x.Value.ToString()) >= 0.8 && double.Parse(x.Value.ToString()) <0.9);
            var thirdLimit = _stringSimilarityService.Compares.Where(x => double.Parse(x.Value.ToString()) >= 0.7 && double.Parse(x.Value.ToString()) < 0.8);
            AddLimitError(firstLimit, entity, 90);
            AddLimitError(secondLimit, entity, 80);
            AddLimitError(thirdLimit, entity, 70);
            _stringSimilarityService.Clear();
         }

        private void AddLimitError(IEnumerable<CompareString> issues,ContinuingEducationAndExchangeStudents entity,int limit)
        {
            if (issues.Count() > 0)
            {
                //if(limit==90)
                //    _issueList.AddRange(issues.Distinct());
                var errorList = new List<ValidationResult>();
                foreach (var issue in issues)
                {
                    if (!_issueList.Contains(issue))
                        _issueList.Add(issue);
                    var errorItem = ValidationResult.CreateNew(nameof(CooperationOrganize), $"{limit}%界限：{issue.Compare}有{Math.Round(issue.Value * 100, 2)}%相似");
                    errorList.Add(errorItem);
                }
                if (!_stringSimilarityList.ContainsKey(limit.ToString()))
                {
                    var list = new List<ErrorRow<ContinuingEducationAndExchangeStudents>>();
                    list.Add(ErrorRow<ContinuingEducationAndExchangeStudents>.FromEntity(entity).AddErrors(errorList));
                    _stringSimilarityList.Add(limit.ToString(), list);
                }
                else
                {
                    _stringSimilarityList[limit.ToString()].Add(ErrorRow<ContinuingEducationAndExchangeStudents>.FromEntity(entity).AddErrors(errorList));
                }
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
            Male = Male.NoNumber();
            Female = Female.NoNumber();
        }

        public void UpdateYear(string year )
            =>Period.UpdateYear(year);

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
            var nation = NationQueryService.ActiveService.FindNationById(id);
            Nation = Nation.FromString(nation.Id, nation.Name);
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
            => Category=Category.UpdateId(value);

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
            _errors.AddRange(Male.Validate());
            _errors.AddRange(Female.Validate());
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
