using ImportExcel.OpenDataInputModel;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Text.RegularExpressions;

namespace ImportExcel
{
    
    public class Public
    {
        public static string GetUniversityKey(string universityId)
        {
            string Key = string.Empty;
            string SQL = $@"SELECT UNIVERSITY_KEY,UNIVERSITY_NAME
FROM SYS_B_UNIVERSITY WHERE RIGHT('00'+CAST(UNIVERSITY_ID AS VARCHAR),4)='{universityId}'";
            DataTable dt = Agent_Conn.ActiveucClient.GetDataReader(SQL, "");
            if (dt.Rows.Count > 0)
                Key = dt.Rows[0]["UNIVERSITY_KEY"].ToString().Trim();
            return Key;
        }

        public static UniversityInfoReadModel GetUniversityInfo(string id)
        {
            string sql = $@"select 
                                sl.DATA_NAME as build_type,
                                sl1.DATA_NAME as universtiy_type,
                                u.UNIVERSITY_KEY as university_key,
                                u.UNIVERSITY_ID as university_id,
                                u.UNIVERSITY_NAME as universtity_name,
                                u.is_old as is_old
                                from SYS_B_UNIVERSITY u
                                left join SSYS_COMBOBOX_LIST sl on u.UNIVERSITY_KIND=sl.DATA_ID and sl.DATA_TYPE='build_type'
                                left join SSYS_COMBOBOX_LIST sl1 on u.UNIVERSITY_TYPE=sl1.DATA_ID and sl1.DATA_TYPE='university_type'
                                where u.UNIVERSITY_ID='{id}'";
            DataTable dt = Agent_Conn.ActiveucClient.GetDataReader(sql, "");
           
            if (dt.Rows.Count > 0)
            {
                return  new UniversityInfoReadModel(
                     dt.Rows[0]["build_type"].ToString().Trim(),
                      dt.Rows[0]["universtiy_type"].ToString().Trim(),
                      dt.Rows[0]["university_key"].ToString().Trim(),
                       dt.Rows[0]["university_id"].ToString().Trim(),
                        dt.Rows[0]["universtity_name"].ToString().Trim(),
                        dt.Rows[0]["is_old"].ToString().Trim()
                    );
            }
            return null;
        }

        public static DataTable GetUniversity()
        {
            string SQL = $@"SELECT UNIVERSITY_ID,UNIVERSITY_KEY,UNIVERSITY_NAME FROM SYS_B_UNIVERSITY";
            DataTable dt = Agent_Conn.ActiveucClient.GetDataReader(SQL, "");
            return dt;
        }

        public static string GetUniversityKeybyCustomiezUniversityId(string CustomiezUniversityId)
        {
            string Key = string.Empty;
            string SQL = string.Format(@"SELECT UNIVERSITY_KEY,UNIVERSITY_NAME
FROM SYS_B_UNIVERSITY WHERE CUSTOMIEZ_UNIVERSITY_ID='{0}'", CustomiezUniversityId);
            DataTable dt = Agent_Conn.ActiveucClient.GetDataReader(SQL, "");
            if (dt.Rows.Count > 0)
                Key = dt.Rows[0]["UNIVERSITY_KEY"].ToString().Trim();
            return Key;
        }

        public static string GetUniversityIDbyName(string Name)
        {
            string name = string.Empty;
            string SQL = string.Format(@"SELECT UNIVERSITY_ID
FROM SYS_B_UNIVERSITY WHERE UNIVERSITY_NAME='{0}'", Name);
            DataTable dt = Agent_Conn.ActiveucClient.GetDataReader(SQL, "");
            if (dt.Rows.Count > 0)
                name = dt.Rows[0]["UNIVERSITY_ID"].ToString().Trim();
            return name;
        }

        public static string GetTechUniversityID(string id)
        {
            string Key = string.Empty;
            string SQL = string.Format(@"SELECT * FROM U_CODE WHERE U_CODE='{0}'", id);
            DataTable dt = Agent_Conn.ActiveucClient.GetDataReader(SQL, "");
            if (dt.Rows.Count > 0)
                Key = dt.Rows[0]["S_CODE"].ToString().Trim();
            return Key.PadLeft(4, '0');
        }

        public static string GetHeipEduSystemIdByName(string Name)
        {
            string key = string.Empty;
            string SQL = string.Format(@"SELECT HEIP_EDU_SYSTEM FROM SYS_HEIP_EDU_SYSTEM SD
WHERE  SD.HEIP_EDU_SYSTEM_NAME='{0}'", Name);
            DataTable dt = Agent_Conn.ActiveucClient.GetDataReader(SQL, "");
            if (dt.Rows.Count > 0)
                key = dt.Rows[0]["HEIP_EDU_SYSTEM"].ToString().Trim();
            return key;
        }

        public static string GetSchoolSystembyID(string Detid)
        {
            string key = string.Empty;
            string SQL = string.Format(@"SELECT * FROM SYS_SYSTEM_DET SD
WHERE  SD.SCHOOL_SYSTEM='{0}'", Detid);
            DataTable dt = Agent_Conn.ActiveucClient.GetDataReader(SQL, "");
            if (dt.Rows.Count > 0)
                key = dt.Rows[0]["SYSTEM_DET_KEY"].ToString().Trim();
            return key;
        }

        public static StatEduSystem GetStatSchoolSystembyID(string Detid)
        {
            StatEduSystem eduSystem = new StatEduSystem();
            string SQL = string.Format(@"SELECT * FROM SYS_SYSTEM_DET SD
WHERE  SD.SCHOOL_SYSTEM='{0}'", Detid);
            DataTable dt = Agent_Conn.ActiveucClient.GetDataReader(SQL, "");
            if (dt.Rows.Count > 0)
            {
                eduSystem.Dns = dt.Rows[0]["DNS"].ToString().Trim();
                eduSystem.Level = dt.Rows[0]["LV"].ToString().Trim();
            }
            return eduSystem;
        }

        public static StatEduSystem GetStatSchoolSystembyName(string DetName)
        {
            StatEduSystem eduSystem = new StatEduSystem();
            string SQL = string.Format(@"SELECT * FROM SYS_SYSTEM_DET SD
WHERE  SD.SYSTEM_NAME='{0}'", DetName);
            DataTable dt = Agent_Conn.ActiveucClient.GetDataReader(SQL, "");
            if (dt.Rows.Count > 0)
            {
                eduSystem.Dns = dt.Rows[0]["DNS"].ToString().Trim();
                eduSystem.Level = dt.Rows[0]["LV"].ToString().Trim();
            }
            return eduSystem;
        }

        public static string GetSchoolSystembyDataBaseCode(string DataBaseCode)
        {
            string key = string.Empty;
            string SQL = string.Format(@"SELECT * FROM SYS_SYSTEM_DET SD
WHERE  SD.DATABASE_DATA_CODE='{0}'", DataBaseCode);
            DataTable dt = Agent_Conn.ActiveucClient.GetDataReader(SQL, "");
            if (dt.Rows.Count > 0)
                key = dt.Rows[0]["SYSTEM_DET_KEY"].ToString().Trim();
            return key;
        }

        public static string GetSchoolSystembyName(string DetName)
        {
            string key = string.Empty;
            string SQL = string.Format(@"SELECT * FROM SYS_SYSTEM_DET SD
WHERE  SD.SYSTEM_NAME='{0}'", DetName);
            DataTable dt = Agent_Conn.ActiveucClient.GetDataReader(SQL, "");
            if (dt.Rows.Count > 0)
                key = dt.Rows[0]["SYSTEM_DET_KEY"].ToString().Trim();
            return key;
        }

        public static EduSystemInfo GetEduSystembyId(string id)
        {
            string SQL = string.Format(@"SELECT * FROM SYS_SYSTEM_DET SD
WHERE  SD.SCHOOL_SYSTEM='{0}'", id);
            DataTable dt = Agent_Conn.ActiveucClient.GetDataReader(SQL, "");
            if (dt.Rows.Count > 0)
            {
                return new EduSystemInfo(
                    dt.Rows[0]["SYSTEM_DET_KEY"].ToString().Trim(),
                    dt.Rows[0]["SCHOOL_SYSTEM"].ToString(),
                     dt.Rows[0]["SYSTEM_NAME"].ToString()
                    );
            }
            return null;
        }

        public static EduSystemInfo GetEduSystembyName(string DetName)
        {
            string SQL = string.Format(@"SELECT * FROM SYS_SYSTEM_DET SD
WHERE  SD.SYSTEM_NAME='{0}'", DetName);
            DataTable dt = Agent_Conn.ActiveucClient.GetDataReader(SQL, "");
            if (dt.Rows.Count > 0)
            {
                return new EduSystemInfo(
                    dt.Rows[0]["SYSTEM_DET_KEY"].ToString().Trim(),
                    dt.Rows[0]["SCHOOL_SYSTEM"].ToString(),
                     dt.Rows[0]["SYSTEM_NAME"].ToString()
                    ) ;
            }
            return null;
        }

        public static string GetDegree(string schoolsystem)
        {
            string key = string.Empty;
            string Sql = string.Format(@"SELECT * FROM SYS_SYSTEM_DET WHERE SCHOOL_SYSTEM='{0}'", schoolsystem);
            DataTable dt = Agent_Conn.ActiveucClient.GetDataReader(Sql, "");
            if (dt.Rows.Count > 0)
                key = dt.Rows[0]["DATA_ID"].ToString();
            return key;
        }

        public static string GetCombolist(string Dataid, string DataType)
        {
            string key = string.Empty;
            string sql = string.Format("SELECT * FROM SSYS_COMBOBOX_LIST WHERE DATA_ID='{0}' AND DATA_TYPE='{1}'", Dataid, DataType);
            DataTable dt = Agent_Conn.ActiveucClient.GetDataReader(sql, "");
            if (dt.Rows.Count > 0)
                key = dt.Rows[0][""].ToString();
            return key;
        }

        public static string GetCombolist_DataID(string DataName, string DataType)
        {
            string ID = string.Empty;
            string sql = string.Format("SELECT * FROM SSYS_COMBOBOX_LIST WHERE DATA_NAME='{0}' AND DATA_TYPE='{1}'", DataName, DataType);
            DataTable dt = Agent_Conn.ActiveucClient.GetDataReader(sql, "");
            if (dt.Rows.Count > 0)
                ID = dt.Rows[0]["DATA_ID"].ToString();
            return ID;
        }

        public static string GetRptMstKey(string Year, string Semester)
        {
            string MstKey = string.Empty;
            string MstSql = string.Format(@"SELECT * FROM SYS_RPT_MST WHERE ACTIVE='Y' AND YEAR='{0}' AND SEMESTER='{1}'", Year, Semester);
            DataTable Mstdt = Agent_Conn.ActiveucClient.GetDataReader(MstSql, "");
            if (Mstdt.Rows.Count > 0)
                MstKey = Mstdt.Rows[0]["RPT_MST_KEY"].ToString();
            return MstKey;
        }

        public static string Hedb_Department_ID_Transfer(string Department_ID)
        {
            string Static_ID = string.Empty;
            string MstSql = string.Format(@"SELECT STATIC_DEPARTMENT_ID FROM HEDB_DEPARTMENT_TRANSFER  WHERE  DEPARTMENT_ID='{0}'", Department_ID);
            DataTable Mstdt = Agent_Conn.ActiveucClient.GetDataReader(MstSql, "");
            if (Mstdt.Rows.Count > 0)
                Static_ID = Mstdt.Rows[0]["STATIC_DEPARTMENT_ID"].ToString();
            return Static_ID;
        }

        public static string GetNationid(string Name)
        {
            string key = string.Empty;
            string Sql = string.Format(@"SELECT * FROM SYS_NATION WHERE NAME='{0}'", Name);
            DataTable dt = Agent_Conn.ActiveucClient.GetDataReader(Sql, "");
            if (dt.Rows.Count > 0)
                key = dt.Rows[0]["NATION_ID"].ToString();
            return key;
        }

        public static string GetGive_Gegree(string Name)
        {
            string key = string.Empty;
            string Sql = string.Format(@"SELECT * FROM SSYS_COMBOBOX_LIST WHERE DATA_TYPE='GIVE_GEGREE' AND DATA_NAME='{0}'", Name);
            DataTable dt = Agent_Conn.ActiveucClient.GetDataReader(Sql, "");
            if (dt.Rows.Count > 0)
                key = dt.Rows[0]["DATA_ID"].ToString();
            return key;
        }

        public static string GetCountID(string Name)
        {
            string key = string.Empty;
            string Sql = string.Format(@"SELECT * FROM SSYS_COMBOBOX_LIST WHERE DATA_TYPE='CITY' AND DATA_NAME='{0}'", Name);
            DataTable dt = Agent_Conn.ActiveucClient.GetDataReader(Sql, "");
            if (dt.Rows.Count > 0)
                key = dt.Rows[0]["DATA_ID"].ToString();
            return key;
        }

        public static string GetDisciplineName(string DepartmentID)
        {
            string key = string.Empty;
            string Sql = string.Format(@" SELECT DISCIPLINE_NAME FROM SYS_DEP_CODE WHERE DISCIPLINE_ID='{0}'", DepartmentID.Substring(0, 2));
            DataTable dt = Agent_Conn.ActiveucClient.GetDataReader(Sql, "");
            if (dt.Rows.Count > 0)
                key = dt.Rows[0]["DISCIPLINE_NAME"].ToString();
            return key;
        }

        /// <summary>
        /// 取得字串中的數字，僅特例提供匯入統計處代碼
        /// </summary>
        /// <param name="msg">統計處標準分類</param>
        /// <param name="intStr">統計處標準分類代碼</param>
        public static void getStrInt(string msg, out string intStr)
        {
            intStr = Regex.Replace(msg, "[A-Za-z0-9]", "");
        }

        public enum ForeignIdenity
        {
            Foreign, Overseas, Hk, China
        }

        /// <summary>
        /// 語言別
        /// </summary>
        public enum Language
        {
            C, E, CE, O
        }

        /// <summary>
        /// 聘任情形
        /// </summary>
        public enum AppointmentStatus
        {
            Rehire, Newhire
        }

        /// <summary>
        /// 教學屬性
        /// </summary>
        public enum TeacherSubjectClassification
        {
            Art, Design, Sports, Other
        }

        /// <summary>
        /// 編制內、編制外
        /// </summary>
        public enum InOut
        {
            IN, OUT
        }

        /// <summary>
        /// 是否
        /// </summary>
        public enum YN
        {
            Y, N
        }

        /// <summary>
        /// 專兼任
        /// </summary>
        public enum RegularTeacher
        {
            Full, Part
        }

        /// <summary>
        /// 性別
        /// </summary>
        public enum Gender
        {
            Male, Female
        }

        /// <summary>
        /// 國際標準學科分類類別
        /// </summary>
        public enum ISCED_FiledType
        {
            Broad,
            Narrow,
            Detailed,
            MoreDetailed,
        }

        /// <summary>
        /// 取得字串中的學門分類名稱，僅特例提供匯入統計處代碼
        /// </summary>
        /// <param name="msg">統計處標準分類</param>
        /// <param name="intStr">統計處標準分類名稱</param>
        public static string getStrStatTreeNodeName(string msg, out string Code)
        {
            Code = msg.Replace(Regex.Replace(msg, "領域|學門|學類|細學類", ""), "");
            string transferCode = string.Empty;
            switch (Code)
            {
                case "領域":
                    transferCode = ISCED_FiledType.Broad.ToString();
                    break;

                case "學門":
                    transferCode = ISCED_FiledType.Narrow.ToString();
                    break;

                case "學類":
                    transferCode = ISCED_FiledType.Detailed.ToString();
                    break;

                case "細學類":
                    transferCode = ISCED_FiledType.MoreDetailed.ToString();
                    break;
            }
            return transferCode;
        }

        public static int ASC(string S)
        {
            int N = Convert.ToInt32(S[0]);
            return N;
        }

        public static int ASC(char C)
        {
            int N = Convert.ToInt32(C);
            return N;
        }

        public static bool IsNatural_Number(string str)
        {
            Regex reg = new Regex(@"^[0-9]+$");
            return reg.IsMatch(str);
        }

        public static bool IsEnglish(string str)
        {
            Regex reg = new Regex(@"^.[A-Za-z]+$");
            return reg.IsMatch(str);
        }

        public static string TransFerHierarchyID(string code)
        {
            string level = string.Empty;
            string ChildNode = string.Empty;
            //if(code.Substring(0,1).Equals("0"))
            //    code.Remove(0,1);
            List<string> strArray = new List<string>();
            string Root = code.Substring(0, 2).ToString();
            if (code.Length > 2)
                ChildNode = code.Substring(2, code.Length - 2);
            if (IsNatural_Number(Root))
                strArray.Add(int.Parse(Root).ToString());
            IEnumerator numberArray = ChildNode.GetEnumerator();
            while (numberArray.MoveNext())
            {
                strArray.Add(int.Parse(numberArray.Current.ToString()).ToString());
            }
            level = string.Join("/", strArray);
            return string.Format("/{0}/", level);
        }
    }
}