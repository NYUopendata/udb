using ImportExcel.OpenDataInputModel.Shared;
using System.Collections.Generic;
using System.Data;

namespace ImportExcel.OpenDataInputModel.Teacher.PartTimeTeacherEmploymentSituation.Entity
{
    public class PartTimeTeacherEmployment
    {
        public Period Period { get; private set; }
        public UniversityInfo University { get; private set; }
        public string HasMainJob { get; private set; }
        public string DataSource { get; private set; }

        private readonly List<EmploymentSituation> _situations;

        public IEnumerable<EmploymentSituation> Situations => _situations.AsReadOnly();

        public PartTimeTeacherEmployment(Period period, UniversityInfo university, string hasMainJob, string dataSource)
        {
            Period = period;
            University = university;
            HasMainJob = hasMainJob;
            DataSource = dataSource;
            _situations = new List<EmploymentSituation>();
        }

        public void AddSituation(string employmentType, string reason, Count count)
        {
            _situations.Add(EmploymentSituation.Create(employmentType, reason, count));
        }

        public DataTable ToDataTable(string[] sequenceKeys, string trxDate = null)
        {
            var table = CreateSchemaTable();
            int keyIndex = 0;
            foreach (var situation in _situations)
            {
                var row = table.NewRow();
                row["EMPLOYMENT_SITUATION_KEY"] = sequenceKeys[keyIndex];
                row["EMPLOYMENT_SITUATION_SERIAL_KEY"] = 1;
                row["PERIOD_KEY"] = Period?.Key;
                row["DATA_SOURCE"] = DataSource;
                row["UNIVERSITY_KEY"] = University?.Key;
                row["HAS_MAIN_JOB"] = HasMainJob;
                row["EMPLOYMENT_TYPE"] = situation.EmploymentType;
                row["REASON"] = situation.Reason;
                row["COUNT"] = situation.Count.Value;
                row["HAVE_DATA"] = "Y";
                row["ACTIVE"] = "N";
                row["TRX_DATE"] = trxDate ?? string.Empty;
                row["TRX_USER_KEY"] = "Robot";
                row["TRX_USER_SERIAL_KEY"] = 1;
                table.Rows.Add(row);
                keyIndex++;
            }

            return table;
        }

        private static DataTable CreateSchemaTable()
        {
            DataTable obj = new DataTable();
            DataColumn dc = obj.Columns.Add("RptSeq", typeof(int));
            dc.AutoIncrement = true;
            obj.Columns.Add("EMPLOYMENT_SITUATION_KEY");
            obj.Columns.Add("EMPLOYMENT_SITUATION_SERIAL_KEY", typeof(int));
            obj.Columns.Add("PERIOD_KEY");
            obj.Columns.Add("DATA_SOURCE");
            obj.Columns.Add("UNIVERSITY_KEY");
            obj.Columns.Add("HAS_MAIN_JOB");
            obj.Columns.Add("EMPLOYMENT_TYPE");
            obj.Columns.Add("REASON");
            obj.Columns.Add("COUNT", typeof(int));
            obj.Columns.Add("HAVE_DATA");
            obj.Columns.Add("ACTIVE");
            obj.Columns.Add("TRX_DATE");
            obj.Columns.Add("TRX_USER_KEY");
            obj.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
            return obj;
        }
    }

    public class EmploymentSituation
    {
        public string EmploymentType { get; private set; }
        public string Reason { get; private set; }
        public Count Count { get; private set; }

        private EmploymentSituation(string employmentType, string reason, Count count)
        {
            EmploymentType = employmentType;
            Reason = reason;
            Count = count;
        }

        public static EmploymentSituation Create(string employmentType, string reason, Count count)
        {
            var mappedReason = MapReason(reason);
            return new EmploymentSituation(employmentType, mappedReason, count);
        }

        private static string MapReason(string reason)
        {
            switch (reason?.Trim())
            {
                case "無":
                case "N/A":
                case "NONE":
                    return "NONE";
                case "僅規劃單一學期開課":
                    return "SINGLE_SEMESTER";
                case "課程調整無開課需求":
                    return "NO_CLASS";
                case "兼任教師專業與課程不符":
                    return "CLASS_NOT_MATCH";
                case "原開設課程改由專任教師授課":
                    return "REGULAR_TEACHER_TEACH";
                case "原開設課程改由其他兼任教師授課":
                    return "ADJUNCT_TEACHER_TEACH";
                case "轉任校內專任教師":
                    return "TRANSFER_REGULAR_TEACHER";
                case "轉任校內其他職務":
                    return "TRANSFER_OTHER_POST";
                case "無繼續任教意願":
                    return "UNWILLING";
                case "教學滿意度不佳":
                    return "POOR_SATISFACTION";
                case "因學生選課人數未達開課標準":
                    return "NOT_ENOUGH";
                case "轉任其他單位專任職務":
                    return "TRANSFER_OTHER_UNIT";
                case "兼任教師本職機關未同意授課":
                    return "NOT_AGREE_TEACH";
                case "未能配合課程安排時間":
                    return "NOT_ARRANGE_TIME";
                case "兼任教師個人健康因素":
                    return "HEALTH";
                case "兼任教師個人生涯規劃":
                    return "CAREER_PLANNING";
                case "經學校聘任程序審議後，未通過聘任":
                    return "NOT_RENEW";
                case "死亡":
                    return "DEATH";
                case "其他因素":
                    return "OTHER";
                default:
                    return "UNKNOWN";
            }
        }
    }
}
