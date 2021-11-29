using ImportExcel.OpenDataInputModel.Shared;
using ImportExcel.OpenDataInputModel.Student.Shared;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Teacher.MoePartTimeTeacherEmploymentStituation
{
    public class MoePartTimeTeacherEmploymentStituation
    {
        public string DataSource { get; set; }

        public string PeriodKey { get; set; }
        public string Year { get; set; }
        public string Semester { get; set; }
        public string UniversityId { get; set; }
        public string UniversityName { get; set; }
        public string UniversityKey { get; set; }
        public string HasMainJob { get; set; }

        public IEnumerable<EmploymentSitutation> Rows => _rows.AsReadOnly();

        private List<EmploymentSitutation> _rows;

        public MoePartTimeTeacherEmploymentStituation()
        {
            _rows = new List<EmploymentSitutation>();
        }
        public void AddEmploymentStituation(string situation, string reason, int count) => _rows.Add(EmploymentSitutation.FormValue(situation, reason, count));
    }

    public class EmploymentSitutation
    {
        public string Situation { get; set; }

        public string Reason { get; set; }

        public int Count { get; set; }

        internal EmploymentSitutation(string situation,string reason, int count)
        {
            Situation = situation;
            //僅規劃單一學期開課: SINGLE_SEMESTER
            //課程調整無開課需求:NO_CLASS
            //兼任教師專業與課程不符:CLASS_NOT_MATCH
            //原開設課程改由專任教師授課:REGULAR_TEACHER_TEACH
            //原開設課程改由其他兼任教師授課:ADJUNCT_TEACHER_TEACH
            //轉任校內專任教師:TRANSFER_REGULAR_TEACHER
            //轉任校內其他職務:TRANSFER_OTHER_POST
            //無繼續任教意願:UNWILLING
            //教學滿意度不佳:POOR_SATISFACTION
            //因學生選課人數未達開課標準:NOT_ENOUGH
            //轉任其他單位專任職務:TRANSFER_OTHER_UNIT
            //兼任教師本職機關未同意授課:NOT_AGREE_TEACH
            //未能配合課程安排時間:NOT_ARRANGE_TIME
            //兼任教師個人健康因素:HEALTH
            //兼任教師個人生涯規劃:CAREER_PLANNING
            //經學校聘任程序審議後，未通過聘任: NOT_RENEW
            //死亡:DEATH
            //其他因素:OTHER
            //無:NONE
            switch (reason)
            {
                case "僅規劃單一學期開課":
                    Reason = "SINGLE_SEMESTER";
                    break;
                case "課程調整無開課需求":
                    Reason = "NO_CLASS";
                    break;
                case "兼任教師專業與課程不符":
                    Reason = "CLASS_NOT_MATCH";
                    break;
                case "原開設課程改由專任教師授課":
                    Reason = "REGULAR_TEACHER_TEACH";
                    break;
                case "原開設課程改由其他兼任教師授課":
                    Reason = "ADJUNCT_TEACHER_TEACH";
                    break;
                case "轉任校內專任教師":
                    Reason = "TRANSFER_REGULAR_TEACHER";
                    break;
                case "轉任校內其他職務":
                    Reason = "TRANSFER_OTHER_POST";
                    break;
                case "無繼續任教意願":
                    Reason = "UNWILLING";
                    break;
                case "教學滿意度不佳":
                    Reason = "POOR_SATISFACTION";
                    break;
                case "因學生選課人數未達開課標準":
                    Reason = "NOT_ENOUGH";
                    break;
                case "轉任其他單位專任職務":
                    Reason = "TRANSFER_OTHER_UNIT";
                    break;
                case "兼任教師本職機關未同意授課":
                    Reason = "NOT_AGREE_TEACH";
                    break;
                case "未能配合課程安排時間":
                    Reason = "NOT_ARRANGE_TIME";
                    break;
                case "兼任教師個人健康因素":
                    Reason = "HEALTH";
                    break;
                case "兼任教師個人生涯規劃":
                    Reason = "CAREER_PLANNING";
                    break;
                case "經學校聘任程序審議後，未通過聘任":
                    Reason = "NOT_RENEW";
                    break;
                case "死亡":
                    Reason = "DEATH";
                    break;
                case "其他因素":
                    Reason = "OTHER";
                    break;
                case "無":
                    Reason = "NONE";
                    break;
            }
            Count = count;
        }

        public static EmploymentSitutation FormValue(string situation, string reason, int count) => new EmploymentSitutation(situation,  reason, count);
    }


}
