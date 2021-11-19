using ImportExcel.OpenDataInputModel.Shared;
using ImportExcel.OpenDataInputModel.Student.Shared;
using ImportExcel.OpenDataInputModel.Student.SirdContinuingEducationAndExchangeStudents.Entities;
using ImportExcel.Queries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Student.SirdContinuingEducationAndExchangeStudents.AppService
{
    public class ContinuingEducationAndExchangeStudentsAppService
    {
        public IEnumerable<ContinuingEducationAndExchangeStudent> Rows => _rows.AsReadOnly();

        private List<ContinuingEducationAndExchangeStudent> _rows;

        public string[] ErrorHeaders { get; private set; }

        public string FileName { get; private set; }

        public IEnumerable<ErrorRow<ContinuingEducationAndExchangeStudent>> Errors => _errors.AsReadOnly();

        private readonly List<ErrorRow<ContinuingEducationAndExchangeStudent>> _errors;

        public IReadOnlyDictionary<string, List<ErrorRow<ContinuingEducationAndExchangeStudent>>> StringSimilarityList => _stringSimilarityList;

        private readonly Dictionary<string, List<ErrorRow<ContinuingEducationAndExchangeStudent>>> _stringSimilarityList;

        public LevenshteinDistanceService _stringSimilarityService;

        private IPeriodQueryService _periodQuery;

        private IUniversityQueryService _universityQuery;

        private IEduSystemQueryService _eduSystemQuery;
        public ContinuingEducationAndExchangeStudentsAppService()
        {
            _rows = new List<ContinuingEducationAndExchangeStudent>();
            _errors = new List<ErrorRow<ContinuingEducationAndExchangeStudent>>();
            _stringSimilarityService = new LevenshteinDistanceService();
            _periodQuery = new PeriodQuerySerivce();
            _universityQuery = new UniversityQuerySerivce();
            _eduSystemQuery = new EduSystemQuerySerivce();
            _stringSimilarityList = new Dictionary<string, List<ErrorRow<ContinuingEducationAndExchangeStudent>>>();
            ErrorHeaders = new string[] { "學年度", "學期", "學校代碼", "學校名稱", "學院名稱", "學系代碼", "學系名稱", "學制代碼", "學制名稱", "國別代碼", "國別名稱", "中文名稱", "英文名稱", "出國進修、交流期間", "出國進修、交流期間名稱", "附設華語文中心", "男", "女", "原因" };
            FileName = "本國學生出國進修、交流人數";
        }

        public void AddRow(ContinuingEducationAndExchangeStudentsDto dto)
            => _rows.Add(ContinuingEducationAndExchangeStudent.CreateNew(dto.RowIndex,
                Period.FromString(dto.Year, dto.Semester, _periodQuery),
                UniversityInfo.FromString(dto.UniversityId, _universityQuery),
                AcademicUnit.FromString(dto.College, dto.DepartmentId, dto.DepartmentName),
                string.IsNullOrEmpty(dto.EducationSystemId)==true? EduSystem.FromName(dto.EducationSystemName, _eduSystemQuery) : EduSystem.FromId(dto.EducationSystemId, _eduSystemQuery),
                Nation.FromString(dto.NationId,dto.NationName),
                CooperationOrganize.FromString(dto.OrganizeChineseName, dto.OrganizeEnglishName),
                ExchangeCategory.FromString(dto.Category),
                dto.LearnChinese==null?YesOrNo.NoValue():YesOrNo.FromString(dto.LearnChinese),
                Male.Create(Count.Parse(dto.Male)),
                Female.Create(Count.Parse(dto.Female))
                ));

        public void Verify()
        {
            foreach (var entity in Rows)
            {
                entity.Validate();
                StringSimilarity(entity);
                if (entity.Errors.Count() > 0)
                {
                    _errors.Add(ErrorRow<ContinuingEducationAndExchangeStudent>
                        .FromEntity(entity)
                        .AddErrors(entity.Errors)
                        );
                }
            }
        }

        private List<string> _compareList => Rows.Select(x => x.Organize.Name).ToList();
        private List<CompareString> _issueList = new List<CompareString>();
        private List<string> exclusionSet = new List<string>();

        public void StringSimilarity(ContinuingEducationAndExchangeStudent entity)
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
            var secondLimit = _stringSimilarityService.Compares.Where(x => double.Parse(x.Value.ToString()) >= 0.8 && double.Parse(x.Value.ToString()) < 0.9);
            var thirdLimit = _stringSimilarityService.Compares.Where(x => double.Parse(x.Value.ToString()) >= 0.7 && double.Parse(x.Value.ToString()) < 0.8);
            AddLimitError(firstLimit, entity, 90);
            AddLimitError(secondLimit, entity, 80);
            AddLimitError(thirdLimit, entity, 70);
            _stringSimilarityService.Clear();
        }

        private void AddLimitError(IEnumerable<CompareString> issues, ContinuingEducationAndExchangeStudent entity, int limit)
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
                    var list = new List<ErrorRow<ContinuingEducationAndExchangeStudent>>();
                    list.Add(ErrorRow<ContinuingEducationAndExchangeStudent>.FromEntity(entity).AddErrors(errorList));
                    _stringSimilarityList.Add(limit.ToString(), list);
                }
                else
                {
                    _stringSimilarityList[limit.ToString()].Add(ErrorRow<ContinuingEducationAndExchangeStudent>.FromEntity(entity).AddErrors(errorList));
                }
            }
        }
    }
}
