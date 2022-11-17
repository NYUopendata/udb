using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.Ulist
{
    public class UlistDataTable
    {
        public static DataTable University()
        {
            DataTable obj = new DataTable();
            obj.TableName = "SYS_B_UNIVERSITY";
            obj.Columns.Add("UNIVERSITY_KEY");
            obj.Columns.Add("UNIVERSITY_SERIAL_KEY", typeof(int));
            obj.Columns.Add("RPT_MST_KEY");
            obj.Columns.Add("CUSTOMIEZ_UNIVERSITY_ID");
            obj.Columns.Add("UNIVERSITY_ID");
            obj.Columns.Add("UNIVERSITY_TYPE");
            obj.Columns.Add("UNIVERSITY_KIND");
            obj.Columns.Add("UNIVERSITY_SORT");
            obj.Columns.Add("IMPORT_TYPE");
            obj.Columns.Add("UNIVERSITY_NAME");
            obj.Columns.Add("SHORT_NAME");
            obj.Columns.Add("ENGLISH_NAME");
            obj.Columns.Add("WEB_ADDRESS");
            obj.Columns.Add("COMMENT");
            obj.Columns.Add("ACTIVE");
            obj.Columns.Add("TRX_DATE");
            obj.Columns.Add("TRX_USER_KEY");
            obj.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
            return obj;
        }

        public static DataTable UniversityDetial()
        {
            DataTable obj = new DataTable();
            obj.TableName = "SYS_B_UNIVERSITY_DETAIL";
            obj.Columns.Add("DETAIL_KEY");
            obj.Columns.Add("DETAIL_SERIAL_KEY", typeof(int));
            obj.Columns.Add("UNIVERSITY_KEY");
            obj.Columns.Add("MODFIY_TYPE");
            obj.Columns.Add("DATE");
            obj.Columns.Add("COMMENT");
            obj.Columns.Add("ACTIVE");
            obj.Columns.Add("TRX_DATE");
            obj.Columns.Add("TRX_USER_KEY");
            obj.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
            DataColumn dc = obj.Columns.Add("RPT_SEQ", typeof(int));
            dc.AutoIncrement = true;
            return obj;
        }

        public static DataTable UniversityArea()
        {
            DataTable obj = new DataTable();
            obj.TableName = "SYS_B_UNIVERSITY_AREA";
            obj.Columns.Add("UNIVERSITY_AREA_KEY");
            obj.Columns.Add("UNIVERSITY_AREA_SERIAL_KEY", typeof(int));
            obj.Columns.Add("UNIVERSITY_KEY");
            obj.Columns.Add("AREA_NAME");
            obj.Columns.Add("UNIVERSITY_TYPE");
            obj.Columns.Add("ADDRESS_NUMBER");
            obj.Columns.Add("ADDRESS");
            obj.Columns.Add("AREA_PHONE_NUMBER");
            obj.Columns.Add("PHONE");
            obj.Columns.Add("WEB_ADDRESS");
            obj.Columns.Add("AREA_FAX_NUMBER");
            obj.Columns.Add("FAX");
            obj.Columns.Add("EXTENSION");
            obj.Columns.Add("COUNTY_ID");
            obj.Columns.Add("COL_OF_LEETER");
            obj.Columns.Add("ACTIVE");
            obj.Columns.Add("TRX_DATE");
            obj.Columns.Add("TRX_USER_KEY");
            obj.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
            DataColumn dc = obj.Columns.Add("RPT_SEQ", typeof(int));
            dc.AutoIncrement = true;
            obj.Columns.Add("THIRD_DISTRICT");
            return obj;
        }

        public static DataTable UniversityTeacher()
        {
            DataTable obj = new DataTable();
            obj.TableName = "SYS_B_UNI_TEA";
            obj.Columns.Add("UNI_TEA_KEY");
            obj.Columns.Add("UNI_TEA_SERIAL_KEY", typeof(int));
            obj.Columns.Add("UNIVERSITY_KEY");
            obj.Columns.Add("TEACHER_KEY");
            obj.Columns.Add("REGULAR");
            obj.Columns.Add("ACTIVE");
            obj.Columns.Add("TRX_DATE");
            obj.Columns.Add("TRX_USER_KEY");
            obj.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
            DataColumn dc = obj.Columns.Add("RPT_SEQ", typeof(int));
            dc.AutoIncrement = true;
            return obj;
        }

        public static DataTable Unit()
        {
            DataTable obj = new DataTable();
            obj.TableName = "SYS_B_UNIT";
            DataColumn dc = obj.Columns.Add("RPT_SEQ", typeof(int));
            dc.AutoIncrement = true;
            obj.Columns.Add("UNIT_KEY");
            obj.Columns.Add("UNIT_SERIAL_KEY", typeof(int));
            obj.Columns.Add("UNIVERSITY_KEY");
            obj.Columns.Add("CUSTOMIEZ_UNIT_ID");
            obj.Columns.Add("UNIT_NAME");
            obj.Columns.Add("UNIT_TYPE");
            obj.Columns.Add("E_MAIL");
            obj.Columns.Add("AREA_FAX_NUMBER");
            obj.Columns.Add("FAX");
            obj.Columns.Add("AREA_PHONE_NUMBER");
            obj.Columns.Add("PHONE");
            obj.Columns.Add("EXTENSION");
            obj.Columns.Add("WEB_ADDRESS");
            obj.Columns.Add("INDEPENDENT_ENGAGE");
            obj.Columns.Add("INDEPENDENT_RESEARCH");
            obj.Columns.Add("ACTIVE");
            obj.Columns.Add("TRX_DATE");
            obj.Columns.Add("TRX_USER_KEY");
            obj.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));

            return obj;
        }

        public static DataTable College()
        {
            DataTable obj = new DataTable();
            obj.TableName = "SYS_B_COLLEGE";
            obj.Columns.Add("COLLEGE_KEY");
            obj.Columns.Add("COLLEGE_SERIAL_KEY", typeof(int));
            obj.Columns.Add("UNIVERSITY_KEY");
            obj.Columns.Add("CUSTOMIEZ_COLLEGE_ID");
            obj.Columns.Add("COLLEGE_NAME");
            obj.Columns.Add("ACTIVE");
            obj.Columns.Add("TRX_DATE");
            obj.Columns.Add("TRX_USER_KEY");
            obj.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
            DataColumn dc = obj.Columns.Add("RPT_SEQ", typeof(int));
            dc.AutoIncrement = true;
            return obj;
        }

        public static DataTable ErrorCollege()
        {
            DataTable obj = new DataTable();
            obj.TableName = "SYS_B_COLLEGE_WRONG";
            obj.Columns.Add("COLLEGE_KEY");
            obj.Columns.Add("COLLEGE_SERIAL_KEY", typeof(int));
            obj.Columns.Add("DATA_SOURCE");
            obj.Columns.Add("CUSTOMIEZ_UNIVERSITY_ID");
            obj.Columns.Add("CUSTOMIEZ_COLLEGE_ID");
            obj.Columns.Add("COLLEGE_NAME");
            obj.Columns.Add("ACTIVE");
            obj.Columns.Add("TRX_DATE");
            obj.Columns.Add("TRX_USER_KEY");
            obj.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
            DataColumn dc = obj.Columns.Add("RPT_SEQ", typeof(int));
            dc.AutoIncrement = true;
            return obj;
        }

        public static DataTable CollegeTeacher()
        {
            DataTable obj = new DataTable();
            obj.TableName = "SYS_B_COL_TEA";
            obj.Columns.Add("COL_TEA_KEY");
            obj.Columns.Add("COL_TEA_SERIAL_KEY", typeof(int));
            obj.Columns.Add("COLLEGE_KEY");
            obj.Columns.Add("TEACHER_KEY");
            obj.Columns.Add("REGULAR");
            obj.Columns.Add("ACTIVE");
            obj.Columns.Add("TRX_DATE");
            obj.Columns.Add("TRX_USER_KEY");
            obj.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
            DataColumn dc = obj.Columns.Add("RPT_SEQ", typeof(int));
            dc.AutoIncrement = true;
            return obj;
        }

        public static DataTable CollegeGroup()
        {
            DataTable obj = new DataTable();
            obj.TableName = "SYS_B_COLLEGE_GROUP";
            obj.Columns.Add("COLLEGE_GROUP_KEY");
            obj.Columns.Add("COLLEGE_GROUP_SERIAL_KEY", typeof(int));
            obj.Columns.Add("COLLEGE_KEY");
            obj.Columns.Add("DEPARTMENT_KEY");
            obj.Columns.Add("ACTIVE");
            obj.Columns.Add("TRX_DATE");
            obj.Columns.Add("TRX_USER_KEY");
            obj.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
            DataColumn dc = obj.Columns.Add("RPT_SEQ", typeof(int));
            dc.AutoIncrement = true;
            return obj;
        }

        public static DataTable Department()
        {
            DataTable obj = new DataTable();
            obj.TableName = "SYS_B_DEPARTMENT";
            obj.Columns.Add("DEPARTMENT_KEY", typeof(string));
            obj.Columns.Add("DEPARTMENT_SERIAL_KEY", typeof(int));
            obj.Columns.Add("RPT_MST_KEY", typeof(string));
            obj.Columns.Add("CUSTOMIEZ_DEPARTMENT_ID", typeof(string));
            obj.Columns.Add("DEPARTMENT_ID", typeof(string));
            obj.Columns.Add("DEPARTMENT_NAME", typeof(string));
            obj.Columns.Add("E_MAIL", typeof(string));
            obj.Columns.Add("AREA_FAX_NUMBER", typeof(string));
            obj.Columns.Add("FAX", typeof(string));
            obj.Columns.Add("AREA_PHONE_NUMBER", typeof(string));
            obj.Columns.Add("PHONE", typeof(string));
            obj.Columns.Add("EXTENSION", typeof(string));
            obj.Columns.Add("WEB_ADDRESS", typeof(string));
            obj.Columns.Add("IMPORT_TYPE", typeof(string));
            obj.Columns.Add("ACTIVE", typeof(string));
            obj.Columns.Add("TRX_DATE", typeof(string));
            obj.Columns.Add("TRX_USER_KEY", typeof(string));
            obj.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
            DataColumn dc = obj.Columns.Add("RPT_SEQ", typeof(int));
            dc.AutoIncrement = true;
            obj.Columns.Add("ISCED_ID");
            return obj;
        }

        public static DataTable ErrorDepartment()
        {
            DataTable obj = new DataTable();
            obj.TableName = "SYS_B_DEPARTMENT_WRONG";
            obj.Columns.Add("DEPARTMENT_KEY");
            obj.Columns.Add("DEPARTMENT_SERIAL_KEY", typeof(int));
            obj.Columns.Add("DATA_SOURCE");
            obj.Columns.Add("CUSTOMIEZ_UNIVERSITY_ID");
            obj.Columns.Add("CUSTOMIEZ_COLLEGE_ID");
            obj.Columns.Add("CUSTOMIEZ_DEPARTMENT_ID");
            obj.Columns.Add("DEPARTMENT_ID");
            obj.Columns.Add("DEPARTMENT_NAME");
            obj.Columns.Add("E_MAIL");
            obj.Columns.Add("AREA_FAX_NUMBER");
            obj.Columns.Add("FAX");
            obj.Columns.Add("AREA_PHONE_NUMBER");
            obj.Columns.Add("PHONE");
            obj.Columns.Add("EXTENSION");
            obj.Columns.Add("WEB_ADDRESS");
            obj.Columns.Add("ACTIVE");
            obj.Columns.Add("TRX_DATE");
            obj.Columns.Add("TRX_USER_KEY");
            obj.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
            DataColumn dc = obj.Columns.Add("RPT_SEQ", typeof(int));
            dc.AutoIncrement = true;
            return obj;
        }

        public static DataTable ErrorSchoolSystem()
        {
            DataTable obj = new DataTable();
            obj.TableName = "SYS_B_DEP_DET_WRONG";
            obj.Columns.Add("DET_WRONG_KEY");
            obj.Columns.Add("DET_WRONG_SERIAL_KEY", typeof(int));
            obj.Columns.Add("DATA_SOURCE");
            obj.Columns.Add("CUSTOMIEZ_UNIVERSITY_ID");
            
            obj.Columns.Add("CUSTOMIEZ_COLLEGE_ID");
            
            obj.Columns.Add("CUSTOMIEZ_DEPARTMENT_ID");
            
            obj.Columns.Add("DEP_DET_ID");
            obj.Columns.Add("DEP_CLASS_NAME");
            obj.Columns.Add("DEP_DET_NAME");
            obj.Columns.Add("STATUS");
            obj.Columns.Add("DEGREE", typeof(int));
            obj.Columns.Add("TOTAL_CLASS", typeof(int));
            obj.Columns.Add("MAX_REQUIRED_CREDIT", typeof(decimal));
            obj.Columns.Add("REQUIRED_CREDIT", typeof(decimal));
            obj.Columns.Add("MAX_REQUIRED_YEAR", typeof(decimal));
            obj.Columns.Add("REQUIRED_YEAR", typeof(decimal));
            obj.Columns.Add("COMMENT");
            obj.Columns.Add("ACTIVE");
            obj.Columns.Add("TRX_DATE");
            obj.Columns.Add("TRX_USER_KEY");
            obj.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
            DataColumn dc = obj.Columns.Add("RPT_SEQ", typeof(int));
            dc.AutoIncrement = true;
            obj.Columns.Add("UniversityName");
            obj.Columns.Add("CollegeName");
            obj.Columns.Add("DepartmentName");

            return obj;
        }

        public static DataTable SchoolSystem()
        {
            DataTable obj = new DataTable();
            obj.TableName = "SYS_B_DEP_DET";
            obj.Columns.Add("DEP_DET_KEY");
            obj.Columns.Add("DEP_DET_SERIAL_KEY", typeof(int));
            obj.Columns.Add("CUSTOMIEZ_SYSTEM_ID");
            obj.Columns.Add("DEPARTMENT_KEY");
            obj.Columns.Add("DEP_DET_ID");
            obj.Columns.Add("DEP_CLASS_NAME");
            obj.Columns.Add("DEP_DET_NAME");
            obj.Columns.Add("STATUS");
            obj.Columns.Add("DEGREE", typeof(int));
            obj.Columns.Add("TOTAL_CLASS", typeof(int));
            obj.Columns.Add("MAX_REQUIRED_CREDIT", typeof(decimal));
            obj.Columns.Add("REQUIRED_CREDIT", typeof(decimal));
            obj.Columns.Add("MAX_REQUIRED_YEAR", typeof(decimal));
            obj.Columns.Add("REQUIRED_YEAR", typeof(decimal));
            obj.Columns.Add("COMMENT");
            obj.Columns.Add("ACTIVE");
            obj.Columns.Add("TRX_DATE");
            obj.Columns.Add("TRX_USER_KEY");
            obj.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
            DataColumn dc = obj.Columns.Add("RPT_SEQ", typeof(int));
            obj.Columns.Add("additional");
            obj.Columns.Add("schoolsystemtype");
            dc.AutoIncrement = true;
            return obj;
        }

        public static DataTable DepartmentTeacher()
        {
            DataTable obj = new DataTable();
            obj.TableName = "SYS_B_DEP_TEA";
            obj.Columns.Add("DEP_TEA_KEY");
            obj.Columns.Add("DEP_TEA_SERIAL_KEY", typeof(int));
            obj.Columns.Add("DEPARTMENT_KEY");
            obj.Columns.Add("TEACHER_KEY");
            obj.Columns.Add("REGULAR");
            obj.Columns.Add("ACTIVE");
            obj.Columns.Add("TRX_DATE");
            obj.Columns.Add("TRX_USER_KEY");
            obj.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
            DataColumn dc = obj.Columns.Add("RPT_SEQ", typeof(int));
            dc.AutoIncrement = true;
            return obj;
        }

        public static DataTable Teacher()
        {
            DataTable obj = new DataTable();
            obj.TableName = "SYS_B_TEACHER";
            obj.Columns.Add("TEACHER_KEY");
            obj.Columns.Add("TEACHER_SERIAL_KEY", typeof(int));
            obj.Columns.Add("RPT_MST_KEY");
            obj.Columns.Add("CUSTOMIEZ_TEACHER_ID").MaxLength=200;
            obj.Columns.Add("TEACHER_TYPE").MaxLength=12;
            obj.Columns.Add("TEACHER_NAME", typeof(string)).MaxLength=80;
            obj.Columns.Add("JOB_TITLE", typeof(string)).MaxLength=40;
            obj.Columns.Add("RANK", typeof(string)).MaxLength=40;
            obj.Columns.Add("ORGAN", typeof(string)).MaxLength=100;
            obj.Columns.Add("EXPERTISE", typeof(string)).MaxLength=450;
            obj.Columns.Add("EDUCATION_SCHOOL", typeof(string)).MaxLength=200;
            obj.Columns.Add("EDUCATION_DEPARTMENT", typeof(string)).MaxLength=200;
            obj.Columns.Add("EDUCATION_RANK", typeof(string)).MaxLength=25;
            obj.Columns.Add("OFFICE", typeof(string)).MaxLength=100;
            obj.Columns.Add("AREA_PHONE_NUMBER", typeof(string)).MaxLength=6;
            obj.Columns.Add("PHONE", typeof(string)).MaxLength=100;
            obj.Columns.Add("EXTENSION", typeof(string)).MaxLength=100;
            obj.Columns.Add("AREA_FAX_NUMBER", typeof(string)).MaxLength=6;
            obj.Columns.Add("FAX", typeof(string)).MaxLength=100;
            obj.Columns.Add("EMAIL", typeof(string)).MaxLength=100;
            obj.Columns.Add("TRANSFER", typeof(string)).MaxLength=100;
            obj.Columns.Add("IMPORT_TYPE", typeof(string)).MaxLength=10;
            obj.Columns.Add("ACTIVE");
            obj.Columns.Add("TRX_DATE");
            obj.Columns.Add("TRX_USER_KEY");
            obj.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
            DataColumn dc = obj.Columns.Add("RPT_SEQ", typeof(int));
            dc.AutoIncrement = true;
            obj.Columns.Add("GENDER").MaxLength=12;
            obj.Columns.Add("EMPLOYED_STATE").MaxLength=20;
            obj.Columns.Add("IS_AGENT").MaxLength=1;
            obj.Columns.Add("AGENT_NAME").MaxLength=80;
            return obj;
        }

        public static DataTable ErrorTeacher()
        {
            DataTable obj = new DataTable();
            obj.TableName = "SYS_B_TEACHER_WRONG";
            obj.Columns.Add("TEACHER_WRONG_KEY");
            obj.Columns.Add("TEACHER_WRONG_SERIAL_KEY", typeof(int));
            obj.Columns.Add("RPT_MST_KEY");
            obj.Columns.Add("DATA_SOURCE");
            obj.Columns.Add("CUSTOMIEZ_UNIVERSITY_ID");
            obj.Columns.Add("CUSTOMIEZ_COLLEGE_ID", typeof(string));
            obj.Columns.Add("CUSTOMIEZ_DEPARTMENT_ID", typeof(string));
            obj.Columns.Add("CUSTOMIEZ_TEACHER_ID", typeof(string));
            obj.Columns.Add("TEACHER_TYPE", typeof(string));
            obj.Columns.Add("TEACHER_NAME", typeof(string));
            obj.Columns.Add("JOB_TITLE", typeof(string));
            obj.Columns.Add("RANK", typeof(string));
            obj.Columns.Add("ORGAN", typeof(string));
            obj.Columns.Add("EXPERTISE", typeof(string));
            obj.Columns.Add("EDUCATION_SCHOOL", typeof(string));
            obj.Columns.Add("EDUCATION_DEPARTMENT", typeof(string));
            obj.Columns.Add("EDUCATION_RANK", typeof(string));
            obj.Columns.Add("OFFICE", typeof(string));
            obj.Columns.Add("AREA_PHONE_NUMBER", typeof(string));
            obj.Columns.Add("PHONE", typeof(string));
            obj.Columns.Add("EXTENSION", typeof(string));
            obj.Columns.Add("AREA_FAX_NUMBER", typeof(string));
            obj.Columns.Add("FAX", typeof(string));
            obj.Columns.Add("EMAIL", typeof(string));
            obj.Columns.Add("TRANSFER", typeof(string));
            obj.Columns.Add("COMMENT", typeof(string));
            obj.Columns.Add("ACTIVE");
            obj.Columns.Add("TRX_DATE");
            obj.Columns.Add("TRX_USER_KEY");
            obj.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
            obj.Columns.Add("GENDER");
            obj.Columns.Add("EMPLOYED_STATE");
            DataColumn dc = obj.Columns.Add("RPT_SEQ", typeof(int));
            dc.AutoIncrement = true;
            obj.Columns.Add("CUSTOMIEZ_COLLEGE_NAME");
            obj.Columns.Add("CUSTOMIEZ_DEPARTMENT_NAME");
            obj.Columns.Add("CUSTOMIEZ_UNIT_ID");
            obj.Columns.Add("CUSTOMIEZ_UNIT_NAME");
            return obj;
        }

        public static DataTable ErrorMessage()
        {
            DataTable obj = new DataTable();
            obj.TableName = "SBR_IMPORT_ERROR";
            DataColumn dc = obj.Columns.Add("RPT_SEQ", typeof(int));
            dc.AutoIncrement = true;
            obj.Columns.Add("IMPORT_ERROR_KEY");
            obj.Columns.Add("IMPORT_ERROR_SERIAL_KEY", typeof(int));
            obj.Columns.Add("UNIVERSITY_KEY");
            obj.Columns.Add("TABLE_NAME");
            obj.Columns.Add("DATA_KEY");
            obj.Columns.Add("ERROR_DATA_FORM");
            obj.Columns.Add("ERROR_DATA_KIND");
            obj.Columns.Add("COMMENT");
            obj.Columns.Add("ACTIVE");
            obj.Columns.Add("TRX_DATE");
            obj.Columns.Add("TRX_USER_KEY");
            obj.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
            return obj;
        }
    }
}