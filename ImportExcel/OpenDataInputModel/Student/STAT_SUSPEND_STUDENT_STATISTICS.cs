using NPOI.SS.UserModel;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel
{
    /// <summary>
    /// 統計處大專校院學生休學人數
    /// </summary>
    public class STAT_SUSPEND_STUDENT_STATISTICS : BaseInputModel
    {
        public STAT_SUSPEND_STUDENT_STATISTICS()
        {
            DetailFactor = new List<Factor>();
        }

        [Display(Name = "學年度")]
        public string YEAR;

        [Display(Name = "學期")]
        public string SEMESTER;

        [Display(Name = "識別碼")]
        public string SUSPEND_KEY;

        [Display(Name = "修改次數")]
        public int SUSPEND_SERIAL_KEY;

        [Display(Name = "總表識別碼")]
        public string RPT_MST_KEY;

        [Display(Name = "資料來源")]
        public string DATA_SOURCE;

        [Display(Name = "學校代碼")]
        public string UNIVERSITY_ID;

        [Display(Name = "學校識別碼")]
        public string UNIVERSITY_KEY;

        [Display(Name = "學系代碼")]
        public string DEPARTMENT_ID;

        [Display(Name = "學系名稱")]
        public string DEPARTMENT_NAME;

        [Display(Name = "等級別")]
        public string LEVEL;

        [Display(Name = "日夜別")]
        public string DNS;

        [Display(Name = "性別")]
        public string GENDER;

        [Display(Name = "班次")]
        public string CLASS;

        public List<Factor> DetailFactor;
    }

    public class Factor
    {
        public string KEY { get; }

        [Display(Name = "對象")]
        public string Applicants { get; }

        [Display(Name = "身份類別")]
        public string STUDENT_STATUS { get; }

        [Display(Name = "辦理休學期間")]
        public string TERM { get; }

        [Display(Name = "因素")]
        public string FACTOR { get; }

        [Display(Name = "人數")]
        public int COUNT { get; }

        internal Factor(string header, int count)
        {
            Applicants = GetApplicantType(header);
            STUDENT_STATUS = GetStudentStatus(header);
            TERM = GetTermId(header);
            switch (STUDENT_STATUS)
            {
                case "Normal":
                    FACTOR = "-";
                    break;

                case "Suspend":
                    FACTOR = GetNewRestFactorId(header);
                    break;

                case "DropOut":
                    FACTOR = GetNewLeaveFactorId(header);
                    break;
            }
            COUNT = count;
        }

        public static Factor FromString(string header, int count)
            => new Factor(header, count);

        private Dictionary<string, string> _applicantMap = new Dictionary<string, string>
        {
            {"自請" ,"StudentInitiatedSuspend"},
            {"勒令","UniversityOrderedSuspend" }
        };

        public string GetApplicantType(string headerValue)
        {
            var key = _applicantMap.Keys.FirstOrDefault(x => headerValue.Trim().Contains(x));
            return key != null ? _applicantMap[key] : "-";
        }

        /// <summary>
        /// 退學因素代碼
        /// 2023/12/07 修正,112年度開始,因素代碼改為L001~L015
        /// </summary>
        /// <param name="headerValue"></param>
        /// <returns></returns>
        public string GetLeaveFactorId(string headerValue)
        {
            string _FactorId = string.Empty;
            if (headerValue.Trim().Contains("因學業成績"))
                _FactorId = "001";
            if (headerValue.Trim().Contains("因操行成績"))
                _FactorId = "002";
            if (headerValue.Trim().Contains("因志趣不合"))
                _FactorId = "003";
            if (headerValue.Trim().Contains("因逾期未註冊"))
                _FactorId = "004";
            if (headerValue.Trim().Contains("因休學逾期未復學"))
                _FactorId = "005";
            if (headerValue.Trim().Contains("因懷孕"))
                _FactorId = "006";
            if (headerValue.Trim().Contains("因育嬰"))
                _FactorId = "007";
            if (headerValue.Trim().Contains("因病"))
                _FactorId = "011";
            if (headerValue.Trim().Contains("因工作需求"))
                _FactorId = "012";
            if (headerValue.Trim().Contains("其他(不含死亡)"))
                _FactorId = "008";
            if (headerValue.Trim().Contains("因經濟困難"))
                _FactorId = "013";
            if (headerValue.Trim().Contains("因生涯規劃"))
                _FactorId = "014";
            if (headerValue.Trim().Contains("因傷病"))
                _FactorId = "015";
            if (string.IsNullOrEmpty(_FactorId))
                _FactorId = "-";
            return _FactorId;
        }

        /// <summary>
        /// 休學因素代碼
        /// 2023/12/07 修正,112年度開始,因素代碼改為N001~N015
        /// </summary>
        /// <param name="headerValue"></param>
        /// <returns></returns>
        private Dictionary<string, string> _factorIdMap = new Dictionary<string, string>
        {
            { "因學業成績", "001" },
            { "因操行成績", "002" },
            { "因志趣不合", "003" },
            { "因逾期未註冊", "004" },
            { "因休學逾期未復學", "005" },
            { "因懷孕", "006" },
            { "因育嬰", "007" },
            { "因病", "011" },
            { "因工作需求", "012" },
            { "其他(不含死亡)", "008" },
            { "因經濟困難", "013" },
            { "因生涯規劃", "014" },
            { "因傷病", "015" }
        };

        private string GetFactorId(string headerValue)
        {
            var key = _factorIdMap.Keys.FirstOrDefault(x => headerValue.Trim().Contains(x));
            return key != null ? _factorIdMap[key] : "-";
        }

        private Dictionary<string, string> _restFactorMap = new Dictionary<string, string>
        {
            { "傷病", "N001" },
            { "經濟困難", "N002" },
            { "就讀學校、科系不符期待", "N003" },
            { "學業成績不佳", "N004" },
            { "工作", "N005" },
            { "懷孕", "N006" },
            { "育嬰", "N007" },
            { "兵役", "N008" },
            { "出國", "N009" },
            { "論文撰寫", "N010" },
            { "就學環境", "N011" },
            { "家務或家人照顧", "N012" },
            { "考試訓練", "N013" },
            { "其他", "N014" },
            { "違反校規", "N015" }
        };

        private Dictionary<string, string> _leaveFactorMap = new Dictionary<string, string>
        {
            { "就讀學校、科系不符期待", "L001" },
            { "懷孕", "L002" },
            { "育嬰", "L003" },
            { "傷病", "L004" },
            { "經濟困難", "L005" },
            { "工作", "L006" },
            { "其他(不含死亡)", "L007" },
            { "成績不佳或曠課時數過多", "L008" },
            { "操行成績低於標準", "L009" },
            { "逾期未註冊", "L010" },
            { "休學逾期未復學", "L011" },
            {"其他(不含開除學籍及死亡","L012"}
        };

        public string GetNewLeaveFactorId(string headerValue)
        {
            var key = _leaveFactorMap.Keys.FirstOrDefault(x => headerValue.Trim().Contains(x));
            return key != null ? _leaveFactorMap[key] : "-";
        }

        public string GetNewRestFactorId(string headerValue)
        {
            var key = _restFactorMap.Keys.FirstOrDefault(x => headerValue.Trim().Contains(x));
            return key != null ? _restFactorMap[key] : "-";
        }

        public string GetStudentStatus(string headerValue)
        {
            string _Status = string.Empty;
            if (headerValue.Trim().Contains("學生"))
                _Status = "Normal";
            if (headerValue.Trim().Contains("休學"))
                _Status = "Suspend";
            if (headerValue.Trim().Contains("退學"))
                _Status = "DropOut";
            if (string.IsNullOrEmpty(_Status))
                _Status = "-";
            return _Status;
        }

        public string GetTermId(string headerValue)
        {
            string _TermId = string.Empty;
            if (headerValue.Trim().Contains("學期內新辦理"))
                _TermId = "NEW";
            if (headerValue.Trim().Contains("至學期底"))
                _TermId = "TOTAL";
            if (string.IsNullOrEmpty(_TermId))
                _TermId = "-";
            return _TermId;
        }
    }
}