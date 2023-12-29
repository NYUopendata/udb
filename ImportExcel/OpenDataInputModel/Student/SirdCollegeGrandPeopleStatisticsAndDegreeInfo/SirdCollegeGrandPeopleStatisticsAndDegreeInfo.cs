using ImportExcel.OpenDataInputModel.Shared;
using ImportExcel.OpenDataInputModel.Student.SirdCollegeGrandPeopleStatisticsAndDegreeInfo;
using ImportExcel.Queries;
using ImportExcel.Registry;
using ImportExcel.Tool;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Unity;

namespace ImportExcel.OpenDataInputModel.Student
{
    public class CollegeGrantedGraduatesDegreeStatistics
    {
        public IEnumerable<SirdCollegeGrandPeopleStatisticsAndDegreeInfoImportModel> Rows => _rows.AsReadOnly();

        private readonly List<SirdCollegeGrandPeopleStatisticsAndDegreeInfoImportModel> _rows;

        public IEnumerable<EducationDegreeReadModel> EducationDegrees => _educationDegrees.AsReadOnly();

        private readonly List<EducationDegreeReadModel> _educationDegrees;

        public IEnumerable<ErrorRow<SirdCollegeGrandPeopleStatisticsAndDegreeInfoImportModel>> Errors => _errors.AsReadOnly();

        private readonly List<ErrorRow<SirdCollegeGrandPeopleStatisticsAndDegreeInfoImportModel>> _errors;
        
        public CollegeGrantedGraduatesDegreeStatistics()
        {
            _rows = new List<SirdCollegeGrandPeopleStatisticsAndDegreeInfoImportModel>();
            _errors = new List<ErrorRow<SirdCollegeGrandPeopleStatisticsAndDegreeInfoImportModel>>();
            _educationDegrees = new List<EducationDegreeReadModel>();
            LoadEducationDegrees();
        }

        private void LoadEducationDegrees()
        {
            string SQL = $@"select * from education_degree_list";
            DataTable dt = Agent_Conn.ActiveucClient.GetDataReader(SQL, "");
            foreach(DataRow row in dt.Rows)
            {
                _educationDegrees.Add(new EducationDegreeReadModel(
                    int.Parse(row["id"].ToString()),
                    row["degree_chinese_name"].ToString(),
                    row["degree_english_name"].ToString().ToLower(),
                    row["degree_english_short_name"].ToString().ToLower())
                    );
            }
        }

        private void CheckEducationDegree(SirdCollegeGrandPeopleStatisticsAndDegreeInfoImportModel entity)
        {
            string degree = $"{entity.ChineseName.Value}-{entity.EnglishName.Value.ToLower()}-{entity.EnglishShortName.Value?.ToLower()??""}";
            if (!_educationDegrees.Any(x=>x.CombineValue.Equals(degree)))
            {
                Console.WriteLine($"{degree}");
                var matchError = ValidationResult.CreateNew(nameof(entity), $"驗證清單查無此授予學位組合");
                var existsEntity =_errors.Where(x => x.Data.RowIndex == entity.RowIndex).FirstOrDefault();
                if(existsEntity != null)
                {
                    existsEntity.AddError(matchError);
                }
                else
                {
                    _errors.Add(ErrorRow<SirdCollegeGrandPeopleStatisticsAndDegreeInfoImportModel>.FromEntity(entity).AddError(matchError));
                }
            }
        }

        private bool IsExist(SirdCollegeGrandPeopleStatisticsAndDegreeInfoImportModel entity)
        {
            if (Rows.Any(x => x.University.Equals(entity.University)
              && x.Unit.College.Equals(entity.Unit.College)
              && x.Unit.ISCED.Equals(entity.Unit.ISCED)
              && x.Unit.Name.Equals(entity.Unit.Name)
              && x.EducationSystem.Equals(entity.EducationSystem)
              && x.Unit.Group.Equals(entity.Unit.Group)
              && x.ChineseName.Equals(entity.ChineseName)
              && x.EnglishName.Equals(entity.EnglishName)))
            {
                _errors.Add(
                    ErrorRow<SirdCollegeGrandPeopleStatisticsAndDegreeInfoImportModel>
                        .FromEntity(entity)
                        .AddError(ValidationResult.CreateNew(nameof(entity), "重覆資料列"))
                    );
                return true;
            }
            return false;
        }

        public void AddRow(SirdCollegeGrandPeopleStatisticsAndDegreeInfoImportModel entity)
        {
            entity.Validate();
            if (entity.Errors.Count()>0)
            {
                _errors.Add(ErrorRow<SirdCollegeGrandPeopleStatisticsAndDegreeInfoImportModel>
                        .FromEntity(entity)
                        .AddErrors(entity.Errors)
                      );
            }
            CheckEducationDegree(entity);
            if (!IsExist(entity))
            {
                _rows.Add(entity);
            }
                
        }

        public void Validate()
        {
            //學位中文名稱/英文名稱/英文簡稱未通過亂碼、多餘符號檢核
            foreach (var error in _errors)
            {
                if (!ValidateTool.ValidateDegreeChinese(error.Data.ChineseName.Value))
                    error.AddError(ValidationResult.CreateNew(nameof(DegreeChineseName), "學位中文名稱未通過亂碼、多餘符號檢核"));
                if (!ValidateTool.ValidateDegreeEnglish(error.Data.EnglishName.Value))
                    error.AddError(ValidationResult.CreateNew(nameof(DegreeEnglishName), "英文名稱名稱未通過亂碼、多餘符號檢核"));
                 if (error.Data.EnglishShortName !=null)
                {
                    if(!ValidateTool.ValidateDegreeEnglish(error.Data.EnglishShortName.Value))
                    {
                        error.AddError(ValidationResult.CreateNew(nameof(DegreeEnglishShortName), "英文簡稱名稱未通過亂碼、多餘符號檢核"));
                    }

                }
            }
        }

        public void  CreateExcelFile()
        {
            //建立Excel 2003檔案

            ////建立Excel 2007檔案
            IWorkbook wb = new XSSFWorkbook();
            ISheet ws = wb.CreateSheet("Class");
            string[] headers = { "學年度", "設立別","學校類別","學校代碼","學校名稱","學院名稱","學系代碼","學系名稱","學制班別","學籍分組","畢業授予學位中文名稱","畢業授予學位英文名稱","畢業授予學位英文簡稱","男","女","原因"};
            ws.CreateRow(0);
            int headerColumnIndex = 0;
            foreach(var header in headers)
            {
                ws.GetRow(0).CreateCell(headerColumnIndex).SetCellValue(header);
                headerColumnIndex++;
            }
            int dataRowIndex = 1;
            string dataSource = _errors.FirstOrDefault().Data.University.EducationSystem;
            foreach (var data in _errors)
            {
                ws.CreateRow(dataRowIndex);
                int dataColumnIndex = 0;
                foreach (var value in data.Data.GetValue())
                {
                    ws.GetRow(dataRowIndex).CreateCell(dataColumnIndex).SetCellValue(value==null? "" : value.ToString());
                    dataColumnIndex++;
                }
                string error = data.Errors.Select(x=>x.Message).Aggregate((current, next)=>$"{current}，{next}");
                ws.GetRow(dataRowIndex).CreateCell(dataColumnIndex).SetCellValue(error);
                dataRowIndex++;
            }
            FileStream file = new FileStream($@"e:\{dataSource}-學2-3.畢業授予學位之中英文名稱及人數表-以「系(所)」統計問題.xlsx", FileMode.Create);//產生檔案
            wb.Write(file);
            file.Close();
        }
    }

    public class SirdCollegeGrandPeopleStatisticsAndDegreeInfoImportModel
    {
        public int RowIndex { get; private set; }
        public AcademicYear Year {get;private set;}
        public UniversityInfo University { get; private set; }
        public AcademicUnit Unit { get; private set; }
        public EduSystem EducationSystem { get; private set; }
        public DegreeChineseName ChineseName { get; private set; }
        public DegreeEnglishName EnglishName { get; private set; }
        public DegreeEnglishShortName EnglishShortName { get; private set; }
        public Male MaleCount { get; private set; }
        public Female FemaleCount { get; private set; }
        public string HAVE_DATA;
        public string ACTIVE;
        public string TRX_DATE;
        public string TRX_USER_KEY;
        public string TRX_USER_SERIAL_KEY;
        public string DATA_SOURCE;

        public IEnumerable<ValidationResult> Errors => _errors.AsReadOnly();

        private readonly List<ValidationResult> _errors;
        private readonly IUniversityQueryService _universityQueryService;

        public SirdCollegeGrandPeopleStatisticsAndDegreeInfoImportModel(int index)
        {
            RowIndex = index;
            Year = AcademicYear.NoYear();
            University = UniversityInfo.NoUniversity();
            Unit = AcademicUnit.NoUnit();
            EducationSystem = EduSystem.NoEduSystem();
            ChineseName = DegreeChineseName.NoName();
            EnglishName = DegreeEnglishName.NoName();
            EnglishShortName = DegreeEnglishShortName.NoName();
            MaleCount = Male.NoNumber();
            FemaleCount = Female.NoNumber();
            _errors = new List<ValidationResult>();
            _universityQueryService = UnityConfig.Container.Resolve<IUniversityQueryService>();
        }

        public static SirdCollegeGrandPeopleStatisticsAndDegreeInfoImportModel NewRow(int index)
            =>new SirdCollegeGrandPeopleStatisticsAndDegreeInfoImportModel(index);

        public SirdCollegeGrandPeopleStatisticsAndDegreeInfoImportModel UpdateYear(string year)
        {
            Year = AcademicYear.FromValue(year);
            return this;
        }

        public SirdCollegeGrandPeopleStatisticsAndDegreeInfoImportModel UpdateUniversity(string id)
        {
            University = UniversityInfo.FromString(id, _universityQueryService);
            return this;
        }

        public SirdCollegeGrandPeopleStatisticsAndDegreeInfoImportModel UpdateEducationSystemById(string id)
        {
            EducationSystem = EduSystem.FromId(id,EduSystemQuerySerivce.ActiveService);
            return this;
        }

        public SirdCollegeGrandPeopleStatisticsAndDegreeInfoImportModel UpdateEducationSystemByName(string name)
        {
            EducationSystem = EduSystem.FromName(name, EduSystemQuerySerivce.ActiveService);
            return this;
        }

        public SirdCollegeGrandPeopleStatisticsAndDegreeInfoImportModel UpdateMale(string value)
        {
            MaleCount = Male.Create(Count.Parse(value));
            return this;
        }

        public SirdCollegeGrandPeopleStatisticsAndDegreeInfoImportModel UpdateFemale(string value)
        {
            FemaleCount = Female.Create(Count.Parse(value));
            return this;
        }

        public void Validate()
        {
            _errors.AddRange(Year.Validate());
            _errors.AddRange(University.Validate());
            _errors.AddRange(Unit.Validate());
            _errors.AddRange(ChineseName.Validate());
            _errors.AddRange(EnglishName.Validate());
            _errors.AddRange(EnglishShortName.Validate());
            _errors.AddRange(MaleCount.Validate());
            _errors.AddRange(FemaleCount.Validate());
        }

        public IEnumerable<object> GetValue()
        {
            yield return Year.Value;
            yield return University.BuildType;
            yield return University.EducationSystem;
            yield return University.Id;
            yield return University.Name;
            yield return Unit.College;
            yield return Unit.ISCED;
            yield return Unit.Name;
            yield return this.EducationSystem.Name;
            yield return this.Unit.Group;
            yield return ChineseName.Value;
            yield return EnglishName.Value;
            yield return EnglishShortName.Value?.ToString()??"";
            yield return MaleCount.Value;
            yield return FemaleCount.Value;
        }
    }
}