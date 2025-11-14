using ImportExcel.Queries.ErrorExport;
using ImportExcel.UlistInputModel.Domain;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.Queries
{
    public class UlistErrorQueries
    {
        private const int _year = 114;
        private const string _trxDate = "2025/11/06";

        private string GetDataSource(string universityType) => universityType.Replace("'", "") == "Tech" ? "tvedb" : "hedb";

        public IEnumerable<ErrorUniversityViewModel> GetUniversity()
        {
            var _universityList = new List<ErrorUniversityViewModel>();
            string sql = $@"select u.UNIVERSITY_KEY,u.UNIVERSITY_TYPE,u.UNIVERSITY_ID,u.UNIVERSITY_NAME
from SYS_B_UNIVERSITY u
left
join SYS_B_PERIOD p on u.RPT_MST_KEY = p.PERIOD_KEY
where p.YEAR = {_year} and u.IMPORT_TYPE = 'FIRST'
order by u.UNIVERSITY_ID";
            DataTable dt = Agent_Conn.ActiveucClient.GetDataReader(sql, "");
            foreach (DataRow dr in dt.Rows)
            {
                _universityList.Add(ErrorUniversityViewModel.FromValue(
                    dr["UNIVERSITY_KEY"].ToString().Trim(),
                    dr["UNIVERSITY_TYPE"].ToString().Trim(),
                    dr["UNIVERSITY_ID"].ToString().Trim(),
                    dr["UNIVERSITY_NAME"].ToString().Trim()));
            }
            return _universityList;
        }

        public ExpertiseErrorList GetExpertiseError(string universityKey, string universityType)
        {
            var sourceTableName = universityType == "Tech" ? "表1-1教師基本資料表" : "教1.專兼任教師明細表";
            var _expertiseErrorList = new ExpertiseErrorList();
            var sql = $@"SELECT
P.YEAR as 學年度,
u.CUSTOMIEZ_UNIVERSITY_ID as 校庫學校唯一識別碼,
U.UNIVERSITY_ID as 學校代碼,
U.UNIVERSITY_NAME as 學校名稱,
UNIT_NAME as 單位名稱,
T.CUSTOMIEZ_TEACHER_ID as 校庫教師唯一識別碼,
T.TEACHER_NAME as 教師姓名,
T.EXPERTISE as 學術專長,
SL1.DATA_NAME as 錯誤欄位,
SN.DATA_ID as 錯誤原因代碼,
SN.DATA_NAME as 錯誤原因名稱,
QCTE.COMMENT as 備註,
UR.USER_NAME as 檢核人員,
qcte.TRX_DATE as 檢核時間
FROM QC_TEACHER_EXPERTISE QCT
LEFT JOIN SYS_B_PERIOD P ON QCT.PERIOD_KEY=P.PERIOD_KEY
LEFT JOIN SYS_B_UNIVERSITY U ON QCT.UNIVERSITY_KEY=U.UNIVERSITY_KEY
LEFT JOIN SYS_B_TEACHER T ON QCT.TEACHER_KEY=T.TEACHER_KEY
LEFT JOIN QCT_EXPERTISE_ERROR QCTE ON QCT.TEACHER_KEY=QCTE.TEACHER_KEY
INNER JOIN SYS_B_USER UR ON QCTE.TRX_USER_KEY=UR.USER_KEY
LEFT JOIN SSYS_COMBOBOX_LIST SN ON SN.DATA_ID = QCTE.ERROR_ID AND DATA_TYPE = 'SKILL_ERROR_CODE'
LEFT JOIN SSYS_COMBOBOX_LIST SL1 ON SL1.DATA_ID = QCTE.ERROR_COLUMN AND SL1.DATA_TYPE = 'CHECK_COLUMN'
WHERE P.YEAR={_year} AND QCTE.ERROR_ID !='A' and u.UNIVERSITY_KEY='{universityKey}'
ORDER BY U.UNIVERSITY_ID";
            DataTable dt = Agent_Conn.ActiveucClient.GetDataReader(sql, "");
            foreach (DataRow dr in dt.Rows)
            {
                _expertiseErrorList.AddError(new ExpertiseErrorViewModel()
                {
                    Year = dr["學年度"].ToString().Trim(),
                    SourceId = dr["校庫學校唯一識別碼"].ToString().Trim(),
                    UniversityId = dr["學校代碼"].ToString().Trim(),
                    UniversityName = dr["學校名稱"].ToString().Trim(),
                    Unit = dr["單位名稱"].ToString().Trim(),
                    TeacherKey = dr["校庫教師唯一識別碼"].ToString().Trim(),
                    TeacherName = dr["教師姓名"].ToString().Trim(),
                    Expertise = dr["學術專長"].ToString().Trim(),
                    ErrorColumn = dr["錯誤欄位"].ToString().Trim(),
                    ErrorCode = dr["錯誤原因代碼"].ToString().Trim(),
                    Reason = dr["錯誤原因名稱"].ToString().Trim(),
                    Comment = dr["備註"].ToString().Trim(),
                    VerifyBy = dr["檢核人員"].ToString().Trim(),
                    VerifiedDate = dr["檢核時間"].ToString().Trim(),
                    SourceTable = sourceTableName
                }); ;
            }
            return _expertiseErrorList;
        }

        public CanNotImportManager GetCanNotImportManager(string universityKey, string universityType)
        {
            var sourceTableName = universityType.Contains("Tech") ? "表13-6.學校系所資料" : "職6.學校「系、所、學位學程、特殊專班、境外專班行政單位及各類中心」聯絡資料表";
            var _canNotImportList = new CanNotImportManager();
            var sql = $@"SELECT DISTINCT
RM.YEAR AS 學年度
,U.UNIVERSITY_ID AS 學校統計處代碼
,TW.CUSTOMIEZ_UNIVERSITY_ID AS 校庫學校唯一識別碼
,U.UNIVERSITY_NAME AS 學校名稱
,TW.CUSTOMIEZ_COLLEGE_ID AS 校庫學院唯一識別碼
,case when TW.CUSTOMIEZ_COLLEGE_NAME='' then tw.ORGAN else TW.CUSTOMIEZ_COLLEGE_NAME end  AS 學院名稱
,TW.CUSTOMIEZ_DEPARTMENT_ID AS 校庫單位唯一識別碼
,TW.CUSTOMIEZ_DEPARTMENT_NAME AS 學系名稱
,TW.CUSTOMIEZ_TEACHER_ID AS 校庫學術主管唯一識別碼
,TEACHER_NAME AS 教師名稱
,JOB_TITLE AS 職稱
,AREA_PHONE_NUMBER AS 電話區碼
,PHONE AS 電話號碼
,EXTENSION AS 分機號碼
,AREA_FAX_NUMBER AS 傳真區碼
,FAX AS 傳真號碼
,EMAIL AS 公務電子郵件信箱
,case when TW.CUSTOMIEZ_DEPARTMENT_ID='' then '學系資料無此學院' else '學系資料無此學系' end As 錯誤原因
,TW.TRX_DATE
FROM
SYS_B_TEACHER_WRONG TW
JOIN SYS_B_UNIVERSITY U ON TW.CUSTOMIEZ_UNIVERSITY_ID = U.CUSTOMIEZ_UNIVERSITY_ID
JOIN SYS_B_PERIOD RM ON U.RPT_MST_KEY = RM.period_key
WHERE  TEACHER_TYPE = 'Manager' AND U.IMPORT_TYPE = 'FIRST'
AND RM.YEAR = '{_year}' and tw.TRX_DATE>'{_trxDate}'
and u.university_type in ({universityType})  AND DATA_SOURCE = '{GetDataSource(universityType)}'  --and u.UNIVERSITY_KEY='{universityKey}'
ORDER BY RM.YEAR,U.UNIVERSITY_ID,TW.CUSTOMIEZ_COLLEGE_ID,TW.CUSTOMIEZ_DEPARTMENT_ID,TW.CUSTOMIEZ_TEACHER_ID";
            DataTable dt = Agent_Conn.ActiveucClient.GetDataReader(sql, "");
            foreach (DataRow dr in dt.Rows)
            {
                _canNotImportList.AddError(new CanNotImportManagerViewModel()
                {
                    Year = dr["學年度"].ToString().Trim(),
                    UniversityId = dr["學校統計處代碼"].ToString().Trim(),
                    SourceId = dr["校庫學校唯一識別碼"].ToString().Trim(),
                    UniversityName = dr["學校名稱"].ToString().Trim(),
                    CollegeId = dr["校庫學院唯一識別碼"].ToString().Trim(),
                    CollegeName = dr["學院名稱"].ToString().Trim(),
                    DepartmentId = dr["校庫單位唯一識別碼"].ToString().Trim(),
                    DepartmentName = dr["學系名稱"].ToString().Trim(),
                    TeacherName = dr["教師名稱"].ToString().Trim(),
                    JobTitle = dr["職稱"].ToString().Trim(),
                    AreaPhoneNumber = dr["電話區碼"].ToString().Trim(),
                    PhoneNumber = dr["電話號碼"].ToString().Trim(),
                    Extension = dr["分機號碼"].ToString().Trim(),
                    AreaFax = dr["傳真區碼"].ToString().Trim(),
                    Fax = dr["傳真號碼"].ToString().Trim(),
                    Email = dr["公務電子郵件信箱"].ToString().Trim(),
                    Comment = dr["錯誤原因"].ToString().Trim(),
                    SourceTable = sourceTableName
                });
            }
            return _canNotImportList;
        }

        public CanNotImportEduSystem GetCanNotImportEduSystem(string universityKey, string universityType)
        {
            //var dataSource = universityType == "Tech" ? "tvedb" : "hedb";
            var sourceTableName = universityType.Contains("Tech") ? "表13-6.學校系所資料" : "職6.學校「系、所、學位學程、特殊專班、境外專班行政單位及各類中心」聯絡資料表";
            var _canNotImportList = new CanNotImportEduSystem();
            var sql = $@"SELECT
TW.CUSTOMIEZ_UNIVERSITY_ID AS  校庫學校唯一識別碼,
tw.UniversityName as 學校名稱,
TW.CUSTOMIEZ_COLLEGE_ID AS 校庫學院唯一識別碼
,tw.CollegeName as 學院名稱
,TW.CUSTOMIEZ_DEPARTMENT_ID AS 校庫學系唯一識別碼
,tw.DepartmentName as 學系名稱
,tw.DEP_CLASS_NAME
,sd.SCHOOL_SYSTEM
,TW.DEP_DET_NAME AS 學制名稱
,sd.DATA_ID
,TW.REQUIRED_CREDIT AS 畢業學分
,TW.REQUIRED_YEAR AS 一般修業年限
,TW.MAX_REQUIRED_YEAR AS 最高修業年限
,tw.STATUS as 學制狀態
,TW.COMMENT as 錯誤原因
FROM SYS_B_DEP_DET_WRONG TW
join SYS_SYSTEM_DET sd on sd.SYSTEM_DET_KEY=tw.DEP_DET_ID
JOIN SYS_B_UNIVERSITY U ON TW.CUSTOMIEZ_UNIVERSITY_ID = U.CUSTOMIEZ_UNIVERSITY_ID
WHERE
TW.DATA_SOURCE = '{GetDataSource(universityType)}' AND
TW.TRX_DATE>'{_trxDate}'  AND  STATUS = 'Y'
-- AND u.UNIVERSITY_KEY='{universityKey}'";
            DataTable dt = Agent_Conn.ActiveucClient.GetDataReader(sql, "");
            foreach (DataRow dr in dt.Rows)
            {
                _canNotImportList.AddError(new CanNotImportEduSystemViewModel()
                {
                    SourceId = dr["校庫學校唯一識別碼"].ToString().Trim(),
                    UniversityName = dr["學校名稱"].ToString().Trim(),
                    CollegeId = dr["校庫學院唯一識別碼"].ToString().Trim(),
                    CollegeName = dr["學院名稱"].ToString().Trim(),
                    DepartmentId = dr["校庫學系唯一識別碼"].ToString().Trim(),
                    DepartmentName = dr["學系名稱"].ToString().Trim(),
                    Class = dr["DEP_CLASS_NAME"].ToString().Trim(),
                    EduSystemId = dr["SCHOOL_SYSTEM"].ToString().Trim(),
                    EduSystemName = dr["學制名稱"].ToString().Trim(),
                    Level = dr["DATA_ID"].ToString().Trim(),
                    GraduateCredit = dr["畢業學分"].ToString().Trim(),
                    RequireYear = dr["一般修業年限"].ToString().Trim(),
                    MaxRequireYear = dr["最高修業年限"].ToString().Trim(),
                    Status = dr["學制狀態"].ToString().Trim(),
                    Reason = dr["錯誤原因"].ToString().Trim() + "請確認學系資料",
                    SourceTable = sourceTableName
                });
            }
            return _canNotImportList;
        }

        public CanNotImportDepartment GetCanNotImportDepartment(string universityKey, string universityType)
        {
            return null;
        }

        public CanNotImportTeacher GetCanNotImportTeacher(string universityKey, string universityType)
        {
            //var dataSource = universityType == "Tech" ? "tvedb" : "hedb";
            var sourceTableName = universityType.Contains("Tech") ? "表13-6.學校系所資料" : "職6.學校「系、所、學位學程、特殊專班、境外專班行政單位及各類中心」聯絡資料表";
            var _canNotImportList = new CanNotImportTeacher();
            var sql = $@"SELECT DISTINCT
--RM.YEAR AS 學年度,
U.CUSTOMIEZ_UNIVERSITY_ID as 校庫學校唯一識別碼
,U.UNIVERSITY_ID AS 學校統計處代碼
,U.UNIVERSITY_NAME AS 學校名稱
,TW.CUSTOMIEZ_COLLEGE_ID AS 校庫學院唯一識別碼
,case when TW.CUSTOMIEZ_COLLEGE_NAME='' then tw.ORGAN else TW.CUSTOMIEZ_COLLEGE_NAME end AS 學院名稱
,TW.CUSTOMIEZ_DEPARTMENT_ID AS 校庫學系唯一識別碼
,case when TW.CUSTOMIEZ_DEPARTMENT_ID !='' then TW.ORGAN else TW.CUSTOMIEZ_DEPARTMENT_NAME end AS 學系名稱
,TW.CUSTOMIEZ_TEACHER_ID AS 校庫教師唯一識別碼
,TEACHER_NAME AS 教師名稱
,case when tw.GENDER='male' then '男' else
	case when tw.GENDER='female' then '女'  else '-'
	end
end as 性別
,RANK AS 聘書職級
,tw.TRANSFER as 借調
,EDUCATION_RANK AS 最高學歷
,EXPERTISE AS 學術專長及研究
,'學系資料無此學院/學系'  AS 錯誤原因
,tw.trx_date
FROM
SYS_B_TEACHER_WRONG TW
JOIN SYS_B_UNIVERSITY U ON TW.CUSTOMIEZ_UNIVERSITY_ID = U.CUSTOMIEZ_UNIVERSITY_ID
join SYS_B_PERIOD p on u.RPT_MST_KEY=p.PERIOD_KEY
WHERE  TEACHER_TYPE = 'Teacher'
AND tw.TRX_DATE>'{_trxDate}'
AND DATA_SOURCE = '{GetDataSource(universityType)}'
AND p.YEAR = '{_year}'
AND U.IMPORT_TYPE = 'FIRST'
-- and u.UNIVERSITY_KEY='{universityKey}'
ORDER BY U.UNIVERSITY_ID,TW.CUSTOMIEZ_DEPARTMENT_ID,RANK ";
            DataTable dt = Agent_Conn.ActiveucClient.GetDataReader(sql, "");
            foreach (DataRow dr in dt.Rows)
            {
                _canNotImportList.AddError(new CanNotImportTeacherViewModel()
                {
                    SourceId = dr["校庫學校唯一識別碼"].ToString().Trim(),
                    UniversityId = dr["學校統計處代碼"].ToString().Trim(),
                    UniversityName = dr["學校名稱"].ToString().Trim(),
                    CollegeId = dr["校庫學院唯一識別碼"].ToString().Trim(),
                    CollegeName = dr["學院名稱"].ToString().Trim(),
                    DepartmentId = dr["校庫學系唯一識別碼"].ToString().Trim(),
                    DepartmentName = dr["學系名稱"].ToString().Trim(),
                    TeacherSourceId = dr["校庫教師唯一識別碼"].ToString().Trim(),
                    TeacherName = dr["教師名稱"].ToString().Trim(),
                    Gender = dr["性別"].ToString().Trim(),
                    Rank = dr["聘書職級"].ToString().Trim(),
                    Transfer = dr["借調"].ToString().Trim(),
                    EducationRank = dr["最高學歷"].ToString().Trim(),
                    Expertise = dr["學術專長及研究"].ToString().Trim(),
                    Reason = dr["錯誤原因"].ToString().Trim(),
                    SourceTable = sourceTableName
                });
            }
            return _canNotImportList;
        }

        public DepartmentNotHaveManager GetDepartmentNotHaveManager(string universityKey, string universityType)
        {
            //var dataSource = universityType == "Tech" ? "tvedb" : "hedb";
            var sourceTableName = universityType.Contains("Tech") ? "表13-9校長、一級行政主管、學術主管及各類中心主管明細資料表" : "職2.校長、一級行政主管及學術主管明細資料表";
            var _canNotImportList = new DepartmentNotHaveManager();
            var sql = $@"SELECT DISTINCT
RM.YEAR as 學年度,
U.CUSTOMIEZ_UNIVERSITY_ID as 校庫學校唯一識別碼,
U.UNIVERSITY_NAME as 學校名稱,
C.CUSTOMIEZ_COLLEGE_ID as 校庫學院唯一識別碼,
C.COLLEGE_NAME as 學院名稱,
D.CUSTOMIEZ_DEPARTMENT_ID as 校庫學系唯一識別碼,
D.DEPARTMENT_ID as 學系代碼,
D.DEPARTMENT_NAME as 學系名稱
,IE.COMMENT as 錯誤原因
FROM SBR_IMPORT_ERROR IE
JOIN SYS_B_UNIVERSITY U ON U.UNIVERSITY_KEY = IE.UNIVERSITY_KEY
JOIN SYS_B_PERIOD RM ON U.RPT_MST_KEY = RM.PERIOD_KEY
JOIN SYS_B_COLLEGE C ON U.UNIVERSITY_KEY=C.UNIVERSITY_KEY
JOIN SYS_B_COLLEGE_GROUP CG ON C.COLLEGE_KEY=CG.COLLEGE_KEY
JOIN SYS_B_DEPARTMENT D ON CG.DEPARTMENT_KEY=D.DEPARTMENT_KEY
WHERE U.IMPORT_TYPE = 'FIRST' AND RM.YEAR = '{_year}' AND U.UNIVERSITY_TYPE IN ({universityType})
-- and u.UNIVERSITY_KEY='{universityKey}'
AND IE.TABLE_NAME='SYS_B_DEP_TEA' AND D.DEPARTMENT_KEY=IE.DATA_KEY
AND IE.ERROR_DATA_KIND='ERROR_DEP_M'
ORDER BY U.CUSTOMIEZ_UNIVERSITY_ID,C.CUSTOMIEZ_COLLEGE_ID,D.DEPARTMENT_ID";
            DataTable dt = Agent_Conn.ActiveucClient.GetDataReader(sql, "");
            foreach (DataRow dr in dt.Rows)
            {
                _canNotImportList.AddError(new DepartmentNotHaveManagerViewModel()
                {
                    sourceId = dr["校庫學校唯一識別碼"].ToString().Trim(),
                    UniversityName = dr["學校名稱"].ToString().Trim(),
                    CollegeId = dr["校庫學院唯一識別碼"].ToString().Trim(),
                    CollegeName = dr["學院名稱"].ToString().Trim(),
                    DepartmentSourceId = dr["校庫學系唯一識別碼"].ToString().Trim(),
                    DepartmentId = dr["學系代碼"].ToString().Trim(),
                    DepartmentName = dr["學系名稱"].ToString().Trim(),
                    Reason = dr["錯誤原因"].ToString().Trim(),
                    SourceTable = sourceTableName
                });
            }
            return _canNotImportList;
        }

        public DepartmentInfoError GetDepartmentInfoError(string universityKey, string universityType)
        {
            //var dataSource = universityType == "Tech" ? "tvedb" : "hedb";
            var sourceTableName = universityType == "Tech" ? "表13-6.學校系所資料" : "職6.學校「系、所、學位學程、特殊專班、境外專班行政單位及各類中心」聯絡資料表";
            var _canNotImportList = new DepartmentInfoError();
            var sql = $@"SELECT DISTINCT
U.CUSTOMIEZ_UNIVERSITY_ID AS 校庫學校唯一識別碼
,U.UNIVERSITY_NAME AS 學校名稱
,c.CUSTOMIEZ_COLLEGE_ID as 校庫學院唯一識別碼
,c.COLLEGE_NAME as 學院名稱
,d.CUSTOMIEZ_DEPARTMENT_ID AS 校庫學系唯一識別碼
,d.ISCED_ID as 學系代碼
,d.department_name as 學系名稱
,E_MAIL AS 電子郵件
,AREA_PHONE_NUMBER AS 電話區碼
,PHONE AS 電話號碼
,EXTENSION AS 分機號碼
,AREA_FAX_NUMBER AS 傳真區碼
,FAX AS 傳真號碼
,d.WEB_ADDRESS AS 學系網址
, stuff((
SELECT ', ' + IE.COMMENT FROM SBR_IMPORT_ERROR IE
WHERE TABLE_NAME = 'SYS_B_DEPARTMENT' and IE.DATA_KEY = d.DEPARTMENT_KEY FOR XML PATH('')),1,1,'') AS 錯誤原因
,IE.TRX_DATE
FROM SBR_IMPORT_ERROR IE
JOIN SYS_B_UNIVERSITY U ON U.UNIVERSITY_KEY = IE.UNIVERSITY_KEY --AND U.ACTIVE = 'N'
JOIN SYS_B_PERIOD RM ON U.RPT_MST_KEY = RM.period_key
JOIN SYS_B_DEPARTMENT d ON IE.DATA_KEY = d.DEPARTMENT_KEY
join SYS_B_COLLEGE_GROUP cg on d.DEPARTMENT_KEY=cg.DEPARTMENT_KEY
join SYS_B_COLLEGE c on cg.COLLEGE_KEY=c.COLLEGE_KEY
JOIN SSYS_COMBOBOX_LIST SL ON SL.DATA_ID = IE.ERROR_DATA_KIND AND SL.DATA_TYPE = 'ERROR_DATA_KIND'
WHERE
TABLE_NAME = 'SYS_B_DEPARTMENT'
AND U.IMPORT_TYPE = 'FIRST'
AND RM.YEAR = '{_year}'
and u.university_type ='{universityType}'
and u.UNIVERSITY_KEY='{universityKey}'
and d.WEB_ADDRESS not like '%無%'
ORDER BY U.CUSTOMIEZ_UNIVERSITY_ID,d.CUSTOMIEZ_DEPARTMENT_ID";
            DataTable dt = Agent_Conn.ActiveucClient.GetDataReader(sql, "");
            foreach (DataRow dr in dt.Rows)
            {
                _canNotImportList.AddError(new DepartmentInfoErrorViewModel()
                {
                    SourceId = dr["校庫學校唯一識別碼"].ToString().Trim(),
                    UniversityName = dr["學校名稱"].ToString().Trim(),
                    CollegeId = dr["校庫學院唯一識別碼"].ToString().Trim(),
                    CollegeName = dr["學院名稱"].ToString().Trim(),
                    DepartmentSourceId = dr["校庫學系唯一識別碼"].ToString().Trim(),
                    DepartmentId = dr["學系代碼"].ToString().Trim(),
                    DepartmentName = dr["學系名稱"].ToString().Trim(),
                    Email = dr["電子郵件"].ToString().Trim(),
                    AreaPhoneNumber = dr["電話區碼"].ToString().Trim(),
                    Phone = dr["電話號碼"].ToString().Trim(),
                    Extension = dr["分機號碼"].ToString().Trim(),
                    AreaFax = dr["傳真區碼"].ToString().Trim(),
                    Fax = dr["傳真號碼"].ToString().Trim(),
                    WebAddress = dr["學系網址"].ToString().Trim(),
                    Reason = dr["錯誤原因"].ToString().Trim(),
                    SourceTable = sourceTableName
                }); ;
            }
            return _canNotImportList;
        }

        public EduSystemInfoError GetEduSystemInfoError(string universityKey, string universityType)
        {
            //var dataSource = universityType == "Tech" ? "tvedb" : "hedb";
            var sourceTableName = universityType == "Tech" ? "表13-8.學校學制資料表" : "基本資料6.學校系、所、學位學程、特殊專班、境外專班等基本資料表";
            var _canNotImportList = new EduSystemInfoError();
            var sql = $@"SELECT DISTINCT
u.CUSTOMIEZ_UNIVERSITY_ID AS 校庫學校唯一識別碼
,U.UNIVERSITY_ID AS 學校代碼
,U.UNIVERSITY_NAME AS 學校名稱
,c.CUSTOMIEZ_COLLEGE_ID as 校庫學院唯一識別碼
,c.COLLEGE_NAME as 學院名稱
,d.CUSTOMIEZ_DEPARTMENT_ID as 校庫學系唯一識別碼
,d.ISCED_ID as 學系代碼
,d.department_name as 學系名稱
,DEP_CLASS_NAME AS 班別名稱
,DEP_DET_NAME AS 學制名稱
,ssd.DATA_ID
,REQUIRED_CREDIT AS 畢業學分
,REQUIRED_YEAR AS 一般修業年限
,MAX_REQUIRED_YEAR AS 最高修業年限
,sd.STATUS as 學制狀態
,sd.COMMENT as 補充說明
,'畢業學分或修業年限為0,且無補充說明' as 錯誤原因
--,IE.COMMENT AS 錯誤原因
,IE.TRX_DATE
FROM SBR_IMPORT_ERROR IE
JOIN SYS_B_UNIVERSITY U ON U.UNIVERSITY_KEY = IE.UNIVERSITY_KEY
JOIN SYS_B_PERIOD RM ON U.RPT_MST_KEY = RM.period_key
JOIN SYS_B_DEP_DET sd ON IE.DATA_KEY = sd.DEP_DET_KEY
join SYS_SYSTEM_DET ssd on sd.DEP_DET_ID=ssd.SYSTEM_DET_KEY
JOIN SYS_B_DEPARTMENT d ON d.DEPARTMENT_KEY = sd.DEPARTMENT_KEY
join SYS_B_COLLEGE_GROUP cg on d.DEPARTMENT_KEY=cg.DEPARTMENT_KEY
join SYS_B_COLLEGE c on cg.COLLEGE_KEY=c.COLLEGE_KEY
WHERE TABLE_NAME = 'SYS_B_DEP_DET'
AND U.IMPORT_TYPE = 'FIRST'
AND RM.YEAR = '{_year}'
AND sd.STATUS = 'Y'
and u.university_type ='{universityType}'
and u.UNIVERSITY_KEY='{universityKey}'
and sd.Additional not like '%不分系%'
and d.DEPARTMENT_NAME not like '%不分系%'
and sd.COMMENT not like '%不分系%'
ORDER BY U.UNIVERSITY_ID,d.CUSTOMIEZ_DEPARTMENT_ID";
            DataTable dt = Agent_Conn.ActiveucClient.GetDataReader(sql, "");
            foreach (DataRow dr in dt.Rows)
            {
                _canNotImportList.AddError(new EduSystemInfoErrorViewModel()
                {
                    UniversitySourceId = dr["校庫學校唯一識別碼"].ToString().Trim(),
                    UniversityId = dr["學校代碼"].ToString().Trim(),
                    UniversityName = dr["學校名稱"].ToString().Trim(),
                    CollegeId = dr["校庫學院唯一識別碼"].ToString().Trim(),
                    CollegeName = dr["學院名稱"].ToString().Trim(),
                    DepartmentSourceId = dr["校庫學系唯一識別碼"].ToString().Trim(),
                    DepartmentId = dr["學系代碼"].ToString().Trim(),
                    DepartmentName = dr["學系名稱"].ToString().Trim(),
                    Class = dr["班別名稱"].ToString().Trim(),
                    EdusystemName = dr["學制名稱"].ToString().Trim(),
                    Level = dr["DATA_ID"].ToString().Trim(),
                    GraduateCredit = dr["畢業學分"].ToString().Trim(),
                    RequireYear = dr["一般修業年限"].ToString().Trim(),
                    MaxRequireYear = dr["最高修業年限"].ToString().Trim(),
                    Status = dr["學制狀態"].ToString().Trim(),
                    Comment = dr["補充說明"].ToString().Trim(),
                    Reason = dr["錯誤原因"].ToString().Trim(),
                    SourceTable = sourceTableName
                }); ;
            }
            return _canNotImportList;
        }

        public AdminManagerInfoError GetAdminManagerInfoError(string universityKey, string universityType)
        {
            //var dataSource = universityType == "Tech" ? "tvedb" : "hedb";
            var sourceTableName = universityType == "Tech" ? "表13-9校長、一級行政主管、學術主管及各類中心主管明細資料表" : "職2.校長、一級行政主管及學術主管明細資料表";
            var _canNotImportList = new AdminManagerInfoError();
            var sql = $@"SELECT
U.CUSTOMIEZ_UNIVERSITY_ID AS 校庫學校唯一識別碼
,U.UNIVERSITY_ID AS 學校代碼
,U.UNIVERSITY_NAME AS 學校名稱
,SYS_B_TEACHER.CUSTOMIEZ_TEACHER_ID AS 校庫行政主管唯一識別碼
,SYS_B_TEACHER.TEACHER_NAME AS 教師姓名
,ORGAN AS 單位名稱
,JOB_TITLE AS 職稱
,SYS_B_TEACHER.AREA_PHONE_NUMBER AS 電話區碼
,SYS_B_TEACHER.PHONE AS 電話號碼
,SYS_B_TEACHER.EXTENSION AS 分機號碼
,SYS_B_TEACHER.AREA_FAX_NUMBER AS 傳真區碼
,SYS_B_TEACHER.FAX AS 傳真號碼
,SYS_B_TEACHER.EMAIL AS 公務電子郵件信箱
,IE.COMMENT AS 錯誤原因
,IE.TRX_DATE
FROM SBR_IMPORT_ERROR IE
JOIN SYS_B_UNIVERSITY U ON U.UNIVERSITY_KEY = IE.UNIVERSITY_KEY
JOIN SYS_B_PERIOD RM ON U.RPT_MST_KEY = RM.period_key
JOIN SYS_B_UNI_TEA DT ON DT.TEACHER_KEY = IE.DATA_KEY
JOIN SYS_B_TEACHER ON DT.TEACHER_KEY = SYS_B_TEACHER.TEACHER_KEY AND SYS_B_TEACHER.TEACHER_TYPE in ('Manager','V_President','President')
JOIN SSYS_COMBOBOX_LIST SL ON SL.DATA_ID = IE.ERROR_DATA_KIND AND SL.DATA_TYPE = 'ERROR_DATA_KIND'
WHERE TABLE_NAME = 'SYS_B_UNI_TEA'
AND U.IMPORT_TYPE = 'FIRST'
AND RM.YEAR = '{_year}'
and u.university_type='{universityType}'
and u.UNIVERSITY_KEY='{universityKey}'
ORDER BY U.CUSTOMIEZ_UNIVERSITY_ID,SYS_B_TEACHER.CUSTOMIEZ_TEACHER_ID";
            DataTable dt = Agent_Conn.ActiveucClient.GetDataReader(sql, "");
            foreach (DataRow dr in dt.Rows)
            {
                _canNotImportList.AddError(new AdminManagerInfoErrorViewModel()
                {
                    SourceId = dr["校庫學校唯一識別碼"].ToString().Trim(),
                    UniversityId = dr["學校代碼"].ToString().Trim(),
                    UniversityName = dr["學校名稱"].ToString().Trim(),
                    TeacherSourceId = dr["校庫行政主管唯一識別碼"].ToString().Trim(),
                    TeacherName = dr["教師姓名"].ToString().Trim(),
                    Unit = dr["單位名稱"].ToString().Trim(),
                    JobTitle = dr["職稱"].ToString().Trim(),
                    AreaPhone = dr["電話區碼"].ToString().Trim(),
                    Phone = dr["電話號碼"].ToString().Trim(),
                    Extension = dr["分機號碼"].ToString().Trim(),
                    AreaFax = dr["傳真區碼"].ToString().Trim(),
                    Fax = dr["傳真號碼"].ToString().Trim(),
                    Email = dr["公務電子郵件信箱"].ToString().Trim(),
                    Reason = dr["錯誤原因"].ToString().Trim(),
                    SourceTable = sourceTableName
                });
            }
            return _canNotImportList;
        }

        public CollegeNotHaveManager GetCollegeNotHaveManager(string universityKey, string universityType)
        {
            //var dataSource = universityType == "Tech" ? "tvedb" : "hedb";
            var sourceTableName = universityType.Contains("Tech") ? "表13-9校長、一級行政主管、學術主管及各類中心主管明細資料表" : "職2.校長、一級行政主管及學術主管明細資料表";
            var _canNotImportList = new CollegeNotHaveManager();
            var sql = $@"select
 U.CUSTOMIEZ_UNIVERSITY_ID AS 校庫學校唯一識別碼
, U.UNIVERSITY_ID AS 學校統計處代碼
,U.UNIVERSITY_NAME AS 學校名稱
,CUSTOMIEZ_COLLEGE_ID AS 校庫學院唯一識別碼
,COLLEGE_NAME AS 學院名稱
,IE.COMMENT AS 錯誤原因
,IE.TRX_DATE
from SBR_IMPORT_ERROR IE
JOIN SYS_B_UNIVERSITY U ON U.UNIVERSITY_KEY = IE.UNIVERSITY_KEY
JOIN SYS_B_PERIOD RM ON U.RPT_MST_KEY = RM.period_key
JOIN SYS_B_COLLEGE ON IE.DATA_KEY = SYS_B_COLLEGE.COLLEGE_KEY
WHERE TABLE_NAME = 'SYS_B_COL_TEA'
AND U.IMPORT_TYPE = 'FIRST'
AND RM.YEAR = '{_year}'
AND U.UNIVERSITY_TYPE  in ({universityType})
-- and u.UNIVERSITY_KEY='{universityKey}'
and ie.comment = '學院無任何學院主管' AND U.UNIVERSITY_SORT='Uni'";
            DataTable dt = Agent_Conn.ActiveucClient.GetDataReader(sql, "");
            foreach (DataRow dr in dt.Rows)
            {
                _canNotImportList.AddError(new CollegeNotHaveManagerViewModel()
                {
                    SourceId = dr["校庫學校唯一識別碼"].ToString().Trim(),
                    UniversityId = dr["學校統計處代碼"].ToString().Trim(),
                    UniversityName = dr["學校名稱"].ToString().Trim(),
                    CollegeId = dr["校庫學院唯一識別碼"].ToString().Trim(),
                    CollegeName = dr["學院名稱"].ToString().Trim(),
                    Reason = dr["錯誤原因"].ToString().Trim(),
                    SourceTable = sourceTableName
                });
            }
            return _canNotImportList;
        }

        public DepartmentManagerInfoError GetDepartmentManagerInfoError(string universityKey, string universityType)
        {
            //var dataSource = universityType == "Tech" ? "tvedb" : "hedb";
            var sourceTableName = universityType == "Tech" ? "表13-9校長、一級行政主管、學術主管及各類中心主管明細資料表" : "職2.校長、一級行政主管及學術主管明細資料表";
            var _canNotImportList = new DepartmentManagerInfoError();
            var sql = $@"SELECT DISTINCT
U.CUSTOMIEZ_UNIVERSITY_ID AS 校庫學校唯一識別碼
,U.UNIVERSITY_ID AS 學校統計處代碼
,U.UNIVERSITY_NAME AS 學校名稱
,SYS_B_DEPARTMENT.CUSTOMIEZ_DEPARTMENT_ID AS 校庫學系唯一識別碼
,SYS_B_DEPARTMENT.ISCED_ID as 單位代碼
,SYS_B_DEPARTMENT.department_name as 單位名稱
,SYS_B_TEACHER.CUSTOMIEZ_TEACHER_ID AS 校庫學術主管唯一識別碼
,SYS_B_TEACHER.TEACHER_NAME AS 教師姓名
,SYS_B_TEACHER.AREA_PHONE_NUMBER AS 電話區碼
,SYS_B_TEACHER.PHONE AS 電話號碼
,SYS_B_TEACHER.EXTENSION AS 分機號碼
,SYS_B_TEACHER.AREA_FAX_NUMBER AS 傳真區碼
,SYS_B_TEACHER.FAX AS 傳真號碼
,SYS_B_TEACHER.EMAIL AS 公務電子郵件信箱
,IE.COMMENT AS 錯誤原因
, IE.TRX_DATE
FROM SBR_IMPORT_ERROR IE
JOIN SYS_B_UNIVERSITY U ON U.UNIVERSITY_KEY = IE.UNIVERSITY_KEY
JOIN SYS_B_PERIOD RM ON U.RPT_MST_KEY = RM.period_key
JOIN SYS_B_DEP_TEA DT ON DT.TEACHER_KEY = IE.DATA_KEY
JOIN SYS_B_DEPARTMENT ON DT.DEPARTMENT_KEY = SYS_B_DEPARTMENT.DEPARTMENT_KEY
JOIN SYS_B_TEACHER ON DT.TEACHER_KEY = SYS_B_TEACHER.TEACHER_KEY AND SYS_B_TEACHER.TEACHER_TYPE='Manager'
JOIN SSYS_COMBOBOX_LIST SL ON SL.DATA_ID = IE.ERROR_DATA_KIND AND SL.DATA_TYPE = 'ERROR_DATA_KIND'
WHERE TABLE_NAME = 'SYS_B_DEP_TEA' AND U.IMPORT_TYPE = 'FIRST' AND RM.YEAR = '{_year}'
and u.university_type='{universityType}'
and  u.UNIVERSITY_KEY='{universityKey}'
";
            DataTable dt = Agent_Conn.ActiveucClient.GetDataReader(sql, "");
            foreach (DataRow dr in dt.Rows)
            {
                _canNotImportList.AddError(new DepartmentManagerInfoErrorViewModel()
                {
                    SourceId = dr["校庫學校唯一識別碼"].ToString().Trim(),
                    UniversityId = dr["學校統計處代碼"].ToString().Trim(),
                    UniversityName = dr["學校名稱"].ToString().Trim(),
                    DepartmentSourceId = dr["校庫學系唯一識別碼"].ToString().Trim(),
                    DepartmentId = dr["單位代碼"].ToString().Trim(),
                    DepartmentName = dr["單位名稱"].ToString().Trim(),
                    TeacherSourceId = dr["校庫學術主管唯一識別碼"].ToString().Trim(),
                    TeacherName = dr["教師姓名"].ToString().Trim(),
                    AreaPhone = dr["電話區碼"].ToString().Trim(),
                    Phone = dr["電話號碼"].ToString().Trim(),
                    Extension = dr["分機號碼"].ToString().Trim(),
                    AreaFax = dr["傳真區碼"].ToString().Trim(),
                    Fax = dr["傳真號碼"].ToString().Trim(),
                    Email = dr["公務電子郵件信箱"].ToString().Trim(),
                    Reason = dr["錯誤原因"].ToString().Trim(),
                    SourceTable = sourceTableName
                });
            }
            return _canNotImportList;
        }

        public UnitTeacherInfoError GetUnitTeacherInfoError(string universityKey, string universityType)
        {
            //var dataSource = universityType == "Tech" ? "tvedb" : "hedb";
            var sourceTableName = universityType == "Tech" ? "表1-1教師基本資料表" : "教1.專兼任教師明細表";
            var _canNotImportList = new UnitTeacherInfoError();
            var sql = $@"SELECT DISTINCT
U.CUSTOMIEZ_UNIVERSITY_ID AS 校庫學校唯一識別碼
,U.UNIVERSITY_ID AS 學校統計處代碼
,U.UNIVERSITY_NAME AS 學校名稱
,SYS_B_TEACHER.CUSTOMIEZ_TEACHER_ID AS 校庫教師唯一識別碼
,SYS_B_TEACHER.TEACHER_NAME AS 教師姓名
,ORGAN AS 單位名稱
,RANK AS 聘書職級
,EDUCATION_RANK AS 最高學歷
,EXPERTISE AS 學術專長及研究
,IE.COMMENT AS 錯誤原因
,IE.TRX_DATE
FROM SBR_IMPORT_ERROR IE
JOIN SYS_B_UNIVERSITY U ON U.UNIVERSITY_KEY = IE.UNIVERSITY_KEY
JOIN SYS_B_PERIOD RM ON U.RPT_MST_KEY = RM.period_key
JOIN SYS_B_UNI_TEA DT ON DT.TEACHER_KEY = IE.DATA_KEY
--JOIN SYS_B_DEPARTMENT ON DT.DEPARTMENT_KEY = SYS_B_DEPARTMENT.DEPARTMENT_KEY
JOIN SYS_B_TEACHER ON DT.TEACHER_KEY = SYS_B_TEACHER.TEACHER_KEY AND SYS_B_TEACHER.TEACHER_TYPE='TEACHER'
JOIN SSYS_COMBOBOX_LIST SL ON SL.DATA_ID = IE.ERROR_DATA_KIND AND SL.DATA_TYPE = 'ERROR_DATA_KIND'
WHERE TABLE_NAME = 'SYS_B_UNI_TEA' AND U.IMPORT_TYPE = 'FIRST'
AND RM.YEAR = '{_year}'
and u.university_type='{universityType}'
and  u.UNIVERSITY_KEY='{universityKey}'
ORDER BY U.CUSTOMIEZ_UNIVERSITY_ID
";
            DataTable dt = Agent_Conn.ActiveucClient.GetDataReader(sql, "");
            foreach (DataRow dr in dt.Rows)
            {
                _canNotImportList.AddError(new UnitTeacherInfoErrorViewModel()
                {
                    SourceId = dr["校庫學校唯一識別碼"].ToString().Trim(),
                    UniversityId = dr["學校統計處代碼"].ToString().Trim(),
                    UniversityName = dr["學校名稱"].ToString().Trim(),
                    TeacherSourceId = dr["校庫教師唯一識別碼"].ToString().Trim(),
                    TeacherName = dr["教師姓名"].ToString().Trim(),
                    Unit = dr["單位名稱"].ToString().Trim(),
                    Rank = dr["聘書職級"].ToString().Trim(),
                    Education = dr["最高學歷"].ToString().Trim(),
                    Expertise = dr["學術專長及研究"].ToString().Trim(),
                    Reason = dr["錯誤原因"].ToString().Trim(),
                    SourceTable = sourceTableName
                });
            }
            return _canNotImportList;
        }

        public DepartmentTeacherInfoError GetDepartmentTeacherInfoError(string universityKey, string universityType)
        {
            //var dataSource = universityType == "Tech" ? "tvedb" : "hedb";
            var sourceTableName = universityType == "Tech" ? "表1-1教師基本資料表" : "教1.專兼任教師明細表";
            var _canNotImportList = new DepartmentTeacherInfoError();
            var sql = $@"SELECT DISTINCT
U.CUSTOMIEZ_UNIVERSITY_ID AS 校庫學校唯一識別碼
,U.UNIVERSITY_ID AS 學校統計處代碼
,U.UNIVERSITY_NAME AS 學校名稱
,SYS_B_DEPARTMENT.CUSTOMIEZ_DEPARTMENT_ID AS 校庫學系唯一識別碼
,SYS_B_DEPARTMENT.DEPARTMENT_ID as 學系代碼
,SYS_B_DEPARTMENT.department_name as 單位名稱
,SYS_B_TEACHER.TEACHER_NAME AS 教師姓名
,RANK as 聘書職級
,EXPERTISE as 學術專長
,EDUCATION_RANK as 最高畢業學歷學位
,IE.COMMENT AS 錯誤原因
,IE.TRX_DATE
FROM SBR_IMPORT_ERROR IE
JOIN SYS_B_UNIVERSITY U ON U.UNIVERSITY_KEY = IE.UNIVERSITY_KEY
JOIN SYS_B_PERIOD RM ON U.RPT_MST_KEY = RM.period_key
JOIN SYS_B_DEP_TEA DT ON DT.TEACHER_KEY = IE.DATA_KEY
JOIN SYS_B_DEPARTMENT ON DT.DEPARTMENT_KEY = SYS_B_DEPARTMENT.DEPARTMENT_KEY
JOIN SYS_B_TEACHER ON DT.TEACHER_KEY = SYS_B_TEACHER.TEACHER_KEY AND SYS_B_TEACHER.TEACHER_TYPE='TEACHER'
JOIN SSYS_COMBOBOX_LIST SL ON SL.DATA_ID = IE.ERROR_DATA_KIND AND SL.DATA_TYPE = 'ERROR_DATA_KIND'
WHERE TABLE_NAME = 'SYS_B_DEP_TEA' AND U.IMPORT_TYPE = 'FIRST' AND RM.YEAR = '{_year}'
and u.university_type='{universityType}'
and  u.UNIVERSITY_KEY='{universityKey}'
ORDER BY U.CUSTOMIEZ_UNIVERSITY_ID,SYS_B_DEPARTMENT.CUSTOMIEZ_DEPARTMENT_ID
";
            DataTable dt = Agent_Conn.ActiveucClient.GetDataReader(sql, "");
            foreach (DataRow dr in dt.Rows)
            {
                _canNotImportList.AddError(new DepartmentTeacherInfoErrorViewModel()
                {
                    SourceId = dr["校庫學校唯一識別碼"].ToString().Trim(),
                    UniversityId = dr["學校統計處代碼"].ToString().Trim(),
                    UniversityName = dr["學校名稱"].ToString().Trim(),
                    DepartmentSourceId = dr["校庫學系唯一識別碼"].ToString().Trim(),
                    DepartmentId = dr["學系代碼"].ToString().Trim(),
                    DepartmentName = dr["單位名稱"].ToString().Trim(),
                    TeacherName = dr["教師姓名"].ToString().Trim(),
                    Rank = dr["聘書職級"].ToString().Trim(),
                    Expertise = dr["學術專長"].ToString().Trim(),
                    Education = dr["最高畢業學歷學位"].ToString().Trim(),
                    Reason = dr["錯誤原因"].ToString().Trim(),
                    SourceTable = sourceTableName
                }); ;
            }
            return _canNotImportList;
        }

        public UnitInfoError GetUnitInfoError(string universityKey, string universityType)
        {
            //var dataSource = universityType == "Tech" ? "tvedb" : "hedb";
            var sourceTableName = universityType == @"Tech" ? "表13-4.學校行政單位及各類中心基本資料表" : "基本資料7.行政單位及各類中心基本資料表、職6.學校「系、所、學位學程、特殊專班、境外專班行政單位及各類中心」聯絡資料表";
            var _canNotImportList = new UnitInfoError();
            var sql = $@"SELECT DISTINCT
U.CUSTOMIEZ_UNIVERSITY_ID AS 校庫學校唯一識別碼
,u.UNIVERSITY_ID as 學校代碼
,U.UNIVERSITY_NAME AS 學校名稱
,A.CUSTOMIEZ_UNIT_ID AS 校庫單位唯一識別碼
,A.UNIT_NAME AS 單位名稱
,A.UNIT_TYPE AS 單位類型
,AREA_PHONE_NUMBER AS 電話區碼
,A.PHONE AS 電話號碼
,A.EXTENSION AS 分機號碼
,A.AREA_FAX_NUMBER AS 傳真區碼
,A.FAX AS 傳真號碼
,E_MAIL AS 電子郵件
,A.WEB_ADDRESS AS 單位網址
,INDEPENDENT_ENGAGE AS 是否獨立聘任教師
,INDEPENDENT_RESEARCH AS 是否有獨立研究成效者
, stuff((
SELECT ', ' + IE.COMMENT FROM SBR_IMPORT_ERROR IE
WHERE IE.UNIVERSITY_KEY = A.UNIVERSITY_KEY AND IE.DATA_KEY = A.UNIT_KEY FOR XML PATH('')),1,1,'') AS 錯誤原因
,IE.TRX_DATE
FROM SBR_IMPORT_ERROR IE
JOIN SYS_B_UNIT A ON ie.data_KEY=A.unit_key
JOIN SYS_B_UNIVERSITY U ON U.UNIVERSITY_KEY = IE.UNIVERSITY_KEY --and u.active = 'n'
JOIN SYS_B_PERIOD RM ON U.RPT_MST_KEY = RM.period_key
WHERE TABLE_NAME = 'SYS_B_UNIT' AND U.IMPORT_TYPE = 'FIRST' AND RM.YEAR = '{_year}'
and u.university_type='{universityType}'
and  u.UNIVERSITY_KEY='{universityKey}'
and a.WEB_ADDRESS!='本單位無專門網址'
";
            DataTable dt = Agent_Conn.ActiveucClient.GetDataReader(sql, "");
            foreach (DataRow dr in dt.Rows)
            {
                _canNotImportList.AddError(new UnitInfoErrorViewModel()
                {
                    SourceId = dr["校庫學校唯一識別碼"].ToString().Trim(),
                    UniversityId = dr["學校代碼"].ToString().Trim(),
                    UniversityName = dr["學校名稱"].ToString().Trim(),
                    UnitSourceId = dr["校庫單位唯一識別碼"].ToString().Trim(),
                    UnitName = dr["單位名稱"].ToString().Trim(),
                    UnitType = dr["單位類型"].ToString().Trim(),
                    AreaPhone = dr["電話區碼"].ToString().Trim(),
                    Phone = dr["電話號碼"].ToString().Trim(),
                    Extension = dr["分機號碼"].ToString().Trim(),
                    AreaFax = dr["傳真區碼"].ToString().Trim(),
                    Fax = dr["傳真號碼"].ToString().Trim(),
                    Email = dr["電子郵件"].ToString().Trim(),
                    WebAddress = dr["單位網址"].ToString().Trim(),
                    IndependentEngage = dr["是否獨立聘任教師"].ToString().Trim(),
                    IndependentResearch = dr["是否有獨立研究成效者"].ToString().Trim(),
                    Reason = dr["錯誤原因"].ToString().Trim(),
                    SourceTable = sourceTableName
                });
            }
            return _canNotImportList;
        }

        public DepartmentWebAddressError GetDepartmentWebAddress(string universityKey, string universityType)
        {
            //var dataSource = universityType == "Tech" ? "tvedb" : "hedb";
            var sourceTableName = universityType == "Tech" ? "表13-6.學校系所資料" : "職6.學校「系、所、學位學程、特殊專班、境外專班行政單位及各類中心」聯絡資料表";
            var _departmentWebAddress = new DepartmentWebAddressError();
            var sql = $@"select distinct dwr.UniversityId,u.UNIVERSITY_ID,u.UNIVERSITY_NAME
,dwr.CollegeId
,dwr.CollegeName
,dwr.DepartmentSourceId
,dwr.DepartmentId
,dwr.DepartmentName
,dwr.WebAddress
,dwr.IsAccess
,'無效連結' as Reason
from DepartmentWebAddressError dwr
left join SYS_B_UNIVERSITY u on dwr.UniversiName=u.UNIVERSITY_NAME
left join SYS_B_PERIOD p on u.RPT_MST_KEY=p.PERIOD_KEY
where p.YEAR={_year} and u.IMPORT_TYPE='first' and u.UNIVERSITY_KEY='{universityKey}' and IsAccess='False'";
            DataTable dt = Agent_Conn.ActiveucClient.GetDataReader(sql, "");
            foreach (DataRow dr in dt.Rows)
            {
                _departmentWebAddress.AddError(new DepartmentWebAddressViewModel()
                {
                    SourceId = dr["UniversityId"].ToString().Trim(),
                    UniversityId = dr["UNIVERSITY_ID"].ToString().Trim(),
                    UniversityName = dr["UNIVERSITY_NAME"].ToString().Trim(),
                    CollegeId = dr["CollegeId"].ToString().Trim(),
                    CollegeName = dr["CollegeName"].ToString().Trim(),
                    DepartmentSourceId = dr["DepartmentSourceId"].ToString().Trim(),
                    DepartmentId = dr["DepartmentId"].ToString().Trim(),
                    DepartmentName = dr["DepartmentName"].ToString().Trim(),
                    WebAddress = dr["WebAddress"].ToString().Trim(),
                    IsAccess = dr["IsAccess"].ToString().Trim(),
                    Reason = dr["Reason"].ToString().Trim(),
                    SourceTable = sourceTableName,
                });
            }
            return _departmentWebAddress;
        }

        public UnitWebAddressError GetUnitWebAddressError(string universityKey, string universityType)
        {
            //var dataSource = universityType == "Tech" ? "tvedb" : "hedb";
            var sourceTableName = universityType == @"Tech" ? "表13-4.學校行政單位及各類中心基本資料表" : "基本資料7.行政單位及各類中心基本資料表、職6.學校「系、所、學位學程、特殊專班、境外專班行政單位及各類中心」聯絡資料表";
            var _unitWebAddressError = new UnitWebAddressError();
            var sql = $@"select distinct uwr.UniversityId,u.UNIVERSITY_ID,u.UNIVERSITY_NAME
,uwr.unitId
,uwr.Unitname
,uwr.WebAddress
,uwr.IsAccess
,'無效連結' as Reason
from UnitWebAddressError uwr
left join SYS_B_UNIVERSITY u on uwr.UniversityName=u.UNIVERSITY_NAME
left join SYS_B_PERIOD p on u.RPT_MST_KEY=p.PERIOD_KEY
where p.YEAR={_year} and u.IMPORT_TYPE='first' and u.UNIVERSITY_KEY='{universityKey}' and IsAccess='False'";
            DataTable dt = Agent_Conn.ActiveucClient.GetDataReader(sql, "");
            foreach (DataRow dr in dt.Rows)
            {
                _unitWebAddressError.AddError(new UnitWebAddressErrorViewModel()
                {
                    SourceId = dr["UniversityId"].ToString().Trim(),
                    UniversityId = dr["UNIVERSITY_ID"].ToString().Trim(),
                    UniversityName = dr["UNIVERSITY_NAME"].ToString().Trim(),
                    UnitId = dr["unitId"].ToString().Trim(),
                    UnitName = dr["Unitname"].ToString().Trim(),
                    WebAddress = dr["WebAddress"].ToString().Trim(),
                    IsAccess = dr["IsAccess"].ToString().Trim(),
                    Reason = dr["Reason"].ToString().Trim(),
                    SourceTable = sourceTableName,
                });
            }
            return _unitWebAddressError;
        }

        public UniversityWebAddressError GetUniversityWebAddressError(string universityKey, string universityType)
        {
            //var dataSource = universityType == "Tech" ? "tvedb" : "hedb";
            var sourceTableName = universityType == @"Tech" ? "表13-1.學校基本資料表" : "基本資料1.學校基本資料表";
            var _unitWebAddressError = new UniversityWebAddressError();
            var sql = $@"select distinct uwr.UniversityId,u.UNIVERSITY_ID,u.UNIVERSITY_NAME
,uwr.WebAddress
,uwr.IsAccess
,'無效連結' as Reason
from UniversityWebAddressError uwr
left join SYS_B_UNIVERSITY u on uwr.UniversityName=u.UNIVERSITY_NAME
left join SYS_B_PERIOD p on u.RPT_MST_KEY=p.PERIOD_KEY
where p.YEAR={_year} and u.IMPORT_TYPE='first'
and u.UNIVERSITY_KEY='{universityKey}' and IsAccess='False'";
            DataTable dt = Agent_Conn.ActiveucClient.GetDataReader(sql, "");
            foreach (DataRow dr in dt.Rows)
            {
                _unitWebAddressError.AddError(new UniversityWebAddressErrorViewModel()
                {
                    SourceId = dr["UniversityId"].ToString().Trim(),
                    UniversityId = dr["UNIVERSITY_ID"].ToString().Trim(),
                    UniversityName = dr["UNIVERSITY_NAME"].ToString().Trim(),
                    WebAddress = dr["WebAddress"].ToString().Trim(),
                    IsAccess = dr["IsAccess"].ToString().Trim(),
                    Reason = dr["Reason"].ToString().Trim(),
                    SourceTable = sourceTableName,
                });
            }
            return _unitWebAddressError;
        }
    }
}