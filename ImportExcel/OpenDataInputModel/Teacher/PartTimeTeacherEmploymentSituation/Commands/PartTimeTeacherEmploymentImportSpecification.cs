using ImportExcel.OpenDataInputModel.Teacher.PartTimeTeacherEmploymentSituation.Dto;
using Infrastructure.Helper.Validation;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace ImportExcel.OpenDataInputModel.Teacher.PartTimeTeacherEmploymentSituation.Commands
{
    public class PartTimeTeacherEmploymentImportSpecification
    {
        private static readonly Regex SemesterPattern = new Regex("^(上|下|1|2)$", RegexOptions.Compiled);
        private static readonly Regex UniversityIdPattern = new Regex("^\\d{4}$", RegexOptions.Compiled);
        private static readonly Regex CountPattern = new Regex("^\\d+$", RegexOptions.Compiled);

        public ValidationResult IsSatisfiedBy(IList<PartTimeTeacherEmploymentDto> dtos)
        {
            var result = new ValidationResult();
            if (dtos == null)
            {
                result.Add("匯入資料不可為空");
                return result;
            }

            int rowIndex = 1;
            foreach (var dto in dtos)
            {
                ValidateRequired(result, dto?.Year, "學年度", rowIndex);
                ValidateRequired(result, dto?.Semester, "學期", rowIndex);
                ValidateRequired(result, dto?.UniversityId, "學校代碼", rowIndex);
                ValidateRequired(result, dto?.HasMainJob, "兼任教師類別", rowIndex);

                if (!string.IsNullOrWhiteSpace(dto?.Semester) && !SemesterPattern.IsMatch(dto.Semester))
                    result.Add($"第{rowIndex}列 學期格式錯誤，應為：上、下、1、2");

                if (!string.IsNullOrWhiteSpace(dto?.UniversityId) && !UniversityIdPattern.IsMatch(dto.UniversityId))
                    result.Add($"第{rowIndex}列 學校代碼格式錯誤，應為 4 位數字");

                foreach (var field in GetNumericFields(dto))
                {
                    if (!CountPattern.IsMatch(field.Value ?? string.Empty))
                        result.Add($"第{rowIndex}列 {field.Name} 格式錯誤，應為非負整數");
                }

                rowIndex++;
            }

            return result;
        }

        private static void ValidateRequired(ValidationResult result, string value, string fieldName, int rowIndex)
        {
            if (string.IsNullOrWhiteSpace(value))
                result.Add($"第{rowIndex}列 {fieldName} 為必填欄位");
        }

        private static IEnumerable<(string Name, string Value)> GetNumericFields(PartTimeTeacherEmploymentDto dto)
        {
            return new (string Name, string Value)[]
            {
                ("前一學期兼任教師聘任人數(A)", dto?.PreviousSemesterCount),
                ("當學期兼任教師聘任人數再聘(B)", dto?.CurrentRepeatCount),
                ("當學期兼任教師聘任人數新聘(C)", dto?.CurrentNewCount),
                ("當學期兼任教師聘任人數不再續聘", dto?.NoRehire_Total),
                ("僅規劃單一學期開課", dto?.NoRehire_Reason01),
                ("課程調整無開課需求", dto?.NoRehire_Reason02),
                ("兼任教師專業與課程不符", dto?.NoRehire_Reason03),
                ("原開設課程改由專任教師授課", dto?.NoRehire_Reason04),
                ("原開設課程改由其他兼任教師授課", dto?.NoRehire_Reason05),
                ("轉任校內專任教師", dto?.NoRehire_Reason06),
                ("轉任校內其他職務", dto?.NoRehire_Reason07),
                ("無繼續任教意願", dto?.NoRehire_Reason08),
                ("教學滿意度不佳", dto?.NoRehire_Reason09),
                ("因學生選課人數未達開課標準", dto?.NoRehire_Reason10),
                ("轉任其他單位專任職務", dto?.NoRehire_Reason11),
                ("兼任教師本職機關未同意授課", dto?.NoRehire_Reason12),
                ("未能配合課程安排時間", dto?.NoRehire_Reason13),
                ("兼任教師個人健康因素", dto?.NoRehire_Reason14),
                ("兼任教師個人生涯規劃", dto?.NoRehire_Reason15),
                ("經學校聘任程序審議後，未通過聘任", dto?.NoRehire_Reason16),
                ("死亡", dto?.NoRehire_Reason17),
                ("其他因素", dto?.NoRehire_Reason18)
            };
        }
    }
}
