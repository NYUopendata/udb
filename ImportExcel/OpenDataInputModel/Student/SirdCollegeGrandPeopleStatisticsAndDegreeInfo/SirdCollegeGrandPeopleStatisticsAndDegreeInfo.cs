using ImportExcel.OpenDataInputModel.Student.SirdCollegeGrandPeopleStatisticsAndDegreeInfo;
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

namespace ImportExcel.OpenDataInputModel.Student
{
    public class CollegeGrantedGraduatesDegreeStatistics
    {
        public IEnumerable<SirdCollegeGrandPeopleStatisticsAndDegreeInfoImportModel> Rows => _rows.AsReadOnly();

        private readonly List<SirdCollegeGrandPeopleStatisticsAndDegreeInfoImportModel> _rows;

        public IEnumerable<EducationDegreeReadModel> EdcationDegrees => _educationDegrees.AsReadOnly();

        private readonly List<EducationDegreeReadModel> _educationDegrees;

        public IEnumerable<ErrorRow> Errors => _errors.AsReadOnly();

        private readonly List<ErrorRow> _errors;

        public CollegeGrantedGraduatesDegreeStatistics()
        {
            _rows = new List<SirdCollegeGrandPeopleStatisticsAndDegreeInfoImportModel>();
            _errors = new List<ErrorRow>();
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
            string degree = $"{entity.ChinieseName.Value}-{entity.EnglishName.Value.ToLower()}-{entity.EnglishShortName?.Value.ToLower()??""}";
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
                    _errors.Add(ErrorRow.FromEntity(entity).AddError(matchError));
                }
            }
        }

        private bool IsExist(SirdCollegeGrandPeopleStatisticsAndDegreeInfoImportModel entity)
        {
            if (Rows.Any(x => x.University.Equals(entity.University)
              && x.COLLEGE_NAME.Equals(entity.COLLEGE_NAME)
              && x.ISCED_ID.Equals(entity.ISCED_ID)
              && x.DEPARTMENT_NAME.Equals(entity.DEPARTMENT_NAME)
              && x.EduSystem.Equals(entity.EduSystem)
              && x.DEPARTMENT_GROUP.Equals(entity.DEPARTMENT_GROUP)
              && x.ChinieseName.Equals(entity.ChinieseName)
              && x.EnglishName.Equals(entity.EnglishName)))
            {
                _errors.Add(
                    ErrorRow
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
                _errors.Add(ErrorRow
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
                if (!ValidateTool.ValidateDegreeChinese(error.Data.ChinieseName.Value))
                    error.AddError(ValidationResult.CreateNew(nameof(DegreeChineseName), "學位中文名稱未通過亂碼、多餘符號檢核"));
                if (!ValidateTool.ValidateDegreeEnglish(error.Data.EnglishName.Value))
                    error.AddError(ValidationResult.CreateNew(nameof(DegreeEnglishName), "英文名稱名稱未通過亂碼、多餘符號檢核"));
                 if (error.Data.EnglishShortName !=null)
                {
                    if(!ValidateTool.ValidateDegreeEnglish(error.Data.EnglishShortName.Value))
                    {
                        error.AddError(ValidationResult.CreateNew(nameof(DegreeEnglsihShortName), "英文簡稱名稱未通過亂碼、多餘符號檢核"));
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
                    ws.GetRow(dataRowIndex).CreateCell(dataColumnIndex).SetCellValue(value.ToString());
                    dataColumnIndex++;
                }
                string error = data.Errors.Select(x=>x.Message).Aggregate((current, next)=>$"{current}，{next}");
                ws.GetRow(dataRowIndex).CreateCell(dataColumnIndex).SetCellValue(error);
                dataRowIndex++;
            }
            FileStream file = new FileStream($@"e:\{dataSource}-學2-3. 畢業授予學位之中英文名稱及人數表-以「系(所)」統計問題.xlsx", FileMode.Create);//產生檔案
            wb.Write(file);
            file.Close();
        }
    }

    public class ErrorRow
    {
        public SirdCollegeGrandPeopleStatisticsAndDegreeInfoImportModel Data { get; private set; }

        public IEnumerable<ValidationResult> Errors => _errors.AsReadOnly();

        private readonly List<ValidationResult> _errors;
        internal ErrorRow(SirdCollegeGrandPeopleStatisticsAndDegreeInfoImportModel entity)
        {
            Data = entity;
            _errors = new List<ValidationResult>();
        }

        public static ErrorRow FromEntity(SirdCollegeGrandPeopleStatisticsAndDegreeInfoImportModel entity)
            => new ErrorRow(entity);
        public ErrorRow AddErrors(IEnumerable<ValidationResult> errors)
        {
            _errors.AddRange(errors);
            return this;
        }
        public ErrorRow AddError(ValidationResult error)
        {
            _errors.Add(error);
            return this;
        }
    }


    public class SirdCollegeGrandPeopleStatisticsAndDegreeInfoImportModel
    {
        public int RPT_SEQ;
        public int RowIndex { get; set; }
        public int ACADEMIC_YEAR;
        public University University;
        public string COLLEGE_NAME;
        public string ISCED_ID;
        public string DEPARTMENT_NAME;
        public string DEPARTMENT_GROUP;
        public EduSustem EduSystem;
        public DegreeChineseName ChinieseName;
        public DegreeEnglishName EnglishName;
        public DegreeEnglsihShortName EnglishShortName;
        public int GRADUATION_MALE_COUNT;
        public int GRADUATION_FEMALE_COUNT;
        public string HAVE_DATA;
        public string ACTIVE;
        public string TRX_DATE;
        public string TRX_USER_KEY;
        public string TRX_USER_SERIAL_KEY;
        public string DATA_SOURCE;

        public IEnumerable<ValidationResult> Errors => _errors.AsReadOnly();

        private readonly List<ValidationResult> _errors;

        public SirdCollegeGrandPeopleStatisticsAndDegreeInfoImportModel()
        {
            _errors = new List<ValidationResult>();
        }

        public void Validate()
        {
            _errors.AddRange(University.Validate());
            if (ChinieseName == null)
                _errors.Add( ValidationResult.CreateNew(nameof(ChinieseName), "學位中文名稱空白"));
            else
                _errors.AddRange(ChinieseName.Validate());
            if(EnglishName ==null)
            {
                _errors.Add(ValidationResult.CreateNew(nameof(EnglishName), "學位英文名稱空白"));
            }
            else
            {
                _errors.AddRange(EnglishName.Validate());
            }
            if(EnglishShortName == null)
            {
                _errors.Add(ValidationResult.CreateNew(nameof(EnglishShortName), "學位英文簡稱空白"));
            }
            else
            {
                _errors.AddRange(EnglishShortName.Validate());
            }
            if(CheckOtherCharacter(DEPARTMENT_GROUP))
                _errors.Add(ValidationResult.CreateNew(nameof(DEPARTMENT_GROUP), "學籍分組含有其他字元"));
        }

        private bool CheckOtherCharacter(string value)
        {
            string pattern = @"^[\dA-Za-z]+$";
            if (Regex.IsMatch(value, pattern))
                return true;
            return false;
        }

        public IEnumerable<object> GetValue()
        {
            yield return ACADEMIC_YEAR;
            yield return University.BuildType;
            yield return University.EducationSystem;
            yield return University.Id;
            yield return University.Name;
            yield return COLLEGE_NAME;
            yield return ISCED_ID;
            yield return DEPARTMENT_NAME;
            yield return this.EduSystem.Name;
            yield return this.DEPARTMENT_GROUP;
            yield return ChinieseName.Value;
            yield return EnglishName.Value;
            yield return EnglishShortName?.Value??"";
            yield return this.GRADUATION_MALE_COUNT;
            yield return this.GRADUATION_FEMALE_COUNT;
        }
    }
}