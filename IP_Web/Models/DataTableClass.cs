using System.Collections.Generic;

//自訂class，以便轉換DataTable的資料格式
public class UniversityClass
{
    private string _UNIVERSITY_KEY;
    private string _UNIVERSITY_ID;
    private string _UNIVERSITY_NAME;
    private string _UNIVERSITY_AREA_KEY;
    private string _UNIVERSITY_KIND;
    private string _UNIVERSITY_TYPE;
    private string _AREA_NAME;
    private string _COLLEGE_KEY;
    private string _COLLEGE_NAME;
    private string _DEPARTMENT_KEY;
    private string _DEPARTMENT_NAME;
    private string _DEP_DET_KEY;
    private string _DEP_DET_NAME;
    private string _TOTAL_CLASS;
    private string _REQUIRED_CREDIT;
    private string _REQUIRED_YEAR_DEGREE;
    private string _PHONE;
    private string _ADDRESS;
    private string _FAX;
    private string _E_MAIL;
    private string _WEB_ADDRESS;

    public UniversityClass()
    {
    }

    public string UNIVERSITY_KEY
    {
        get { return _UNIVERSITY_KEY; }
        set { _UNIVERSITY_KEY = value; }
    }

    public string UNIVERSITY_ID
    {
        get { return _UNIVERSITY_ID; }
        set { _UNIVERSITY_ID = value; }
    }

    public string UNIVERSITY_NAME
    {
        get { return _UNIVERSITY_NAME; }
        set { _UNIVERSITY_NAME = value; }
    }

    public string UNIVERSITY_AREA_KEY
    {
        get { return _UNIVERSITY_AREA_KEY; }
        set { _UNIVERSITY_AREA_KEY = value; }
    }

    public string UNIVERSITY_KIND
    {
        get { return _UNIVERSITY_KIND; }
        set { _UNIVERSITY_KIND = value; }
    }

    public string UNIVERSITY_TYPE
    {
        get { return _UNIVERSITY_TYPE; }
        set { _UNIVERSITY_TYPE = value; }
    }

    public string AREA_NAME
    {
        get { return _AREA_NAME; }
        set { _AREA_NAME = value; }
    }

    public string COLLEGE_KEY
    {
        get { return _COLLEGE_KEY; }
        set { _COLLEGE_KEY = value; }
    }

    public string COLLEGE_NAME
    {
        get { return _COLLEGE_NAME; }
        set { _COLLEGE_NAME = value; }
    }

    public string DEPARTMENT_KEY
    {
        get { return _DEPARTMENT_KEY; }
        set { _DEPARTMENT_KEY = value; }
    }

    public string DEPARTMENT_NAME
    {
        get { return _DEPARTMENT_NAME; }
        set { _DEPARTMENT_NAME = value; }
    }

    public string DEP_DET_KEY
    {
        get { return _DEP_DET_KEY; }
        set { _DEP_DET_KEY = value; }
    }

    public string DEP_DET_NAME
    {
        get { return _DEP_DET_NAME; }
        set { _DEP_DET_NAME = value; }
    }

    public string TOTAL_CLASS
    {
        get { return _TOTAL_CLASS; }
        set { _TOTAL_CLASS = value; }
    }

    public string REQUIRED_CREDIT
    {
        get { return _REQUIRED_CREDIT; }
        set { _REQUIRED_CREDIT = value; }
    }

    public string REQUIRED_YEAR_DEGREE
    {
        get { return _REQUIRED_YEAR_DEGREE; }
        set { _REQUIRED_YEAR_DEGREE = value; }
    }

    public string PHONE
    {
        get { return _PHONE; }
        set { _PHONE = value; }
    }

    public string ADDRESS
    {
        get { return _ADDRESS; }
        set { _ADDRESS = value; }
    }

    public string FAX
    {
        get { return _FAX; }
        set { _FAX = value; }
    }

    public string E_MAIL
    {
        get { return _E_MAIL; }
        set { _E_MAIL = value; }
    }

    public string WEB_ADDRESS
    {
        get { return _WEB_ADDRESS; }
        set { _WEB_ADDRESS = value; }
    }
}

/*public class UniversityClass
{
    private string _UNIVERSITY_NAME;
    private string _DEPARTMENT_NAME;

    public UniversityClass() { }

    public string UNIVERSITY_NAME
    {
        get { return _UNIVERSITY_NAME; }
        set { _UNIVERSITY_NAME = value; }
    }

    public string DEPARTMENT_NAME
    {
        get { return _DEPARTMENT_NAME; }
        set { _DEPARTMENT_NAME = value; }
    }
}*/

public class CollegeClass
{
    private string _UNIVERSITY_KEY;
    private string _UNIVERSITY_NAME;
    private string _COLLEGE_KEY;
    private string _COLLEGE_NAME;
    private string _C_PHONE;
    private string _DEPARTMENT_KEY;
    private string _DEPARTMENT_NAME;
    private string _DEP_DET_NAME;
    private string _WEB_ADDRESS;
    private string _UNIVERSITY_KIND;
    private string _UNIVERSITY_TYPE;

    public CollegeClass()
    {
    }

    public string UNIVERSITY_KEY
    {
        get { return _UNIVERSITY_KEY; }
        set { _UNIVERSITY_KEY = value; }
    }

    public string UNIVERSITY_NAME
    {
        get { return _UNIVERSITY_NAME; }
        set { _UNIVERSITY_NAME = value; }
    }

    public string UNIVERSITY_KIND
    {
        get { return _UNIVERSITY_KIND; }
        set { _UNIVERSITY_KIND = value; }
    }

    public string UNIVERSITY_TYPE
    {
        get { return _UNIVERSITY_TYPE; }
        set { _UNIVERSITY_TYPE = value; }
    }

    public string COLLEGE_KEY
    {
        get { return _COLLEGE_KEY; }
        set { _COLLEGE_KEY = value; }
    }

    public string COLLEGE_NAME
    {
        get { return _COLLEGE_NAME; }
        set { _COLLEGE_NAME = value; }
    }

    public string C_PHONE
    {
        get { return _C_PHONE; }
        set { _C_PHONE = value; }
    }

    public string DEPARTMENT_KEY
    {
        get { return _DEPARTMENT_KEY; }
        set { _DEPARTMENT_KEY = value; }
    }

    public string DEPARTMENT_NAME
    {
        get { return _DEPARTMENT_NAME; }
        set { _DEPARTMENT_NAME = value; }
    }

    public string DEP_DET_NAME
    {
        get { return _DEP_DET_NAME; }
        set { _DEP_DET_NAME = value; }
    }

    public string WEB_ADDRESS
    {
        get { return _WEB_ADDRESS; }
        set { _WEB_ADDRESS = value; }
    }
}

//學校行政主管與老師
public class University_Management_Teacher
{
    //行政主管專用
    private string _ORGAN_JOB_TITLE;

    private string _TEACHER_NAME;
    private string _PHONE;
    private string _EXTENSION;
    private string _FAX;
    private string _E_MAIL;

    //系所老師專用
    private string _DEPARTMENT_NAME;

    private string _JOB_TITLE;
    private string _IS_REGULAR;
    private string _EDUCATION_RANK;
    private string _Expert_Office;
    private string _Phone_Email;

    public University_Management_Teacher()
    {
    }

    public string ORGAN_JOB_TITLE
    {
        get { return _ORGAN_JOB_TITLE; }
        set { _ORGAN_JOB_TITLE = value; }
    }

    public string TEACHER_NAME
    {
        get { return _TEACHER_NAME; }
        set { _TEACHER_NAME = value; }
    }

    public string PHONE
    {
        get { return _PHONE; }
        set { _PHONE = value; }
    }

    public string EXTENSION
    {
        get { return _EXTENSION; }
        set { _EXTENSION = value; }
    }

    public string FAX
    {
        get { return _FAX; }
        set { _FAX = value; }
    }

    public string EMAIL
    {
        get { return _E_MAIL; }
        set { _E_MAIL = value; }
    }

    public string DEPARTMENT_NAME
    {
        get { return _DEPARTMENT_NAME; }
        set { _DEPARTMENT_NAME = value; }
    }

    public string JOB_TITLE
    {
        get { return _JOB_TITLE; }
        set { _JOB_TITLE = value; }
    }

    public string IS_REGULAR
    {
        get { return _IS_REGULAR; }
        set { _IS_REGULAR = value; }
    }

    public string EDUCATION_RANK
    {
        get { return _EDUCATION_RANK; }
        set { _EDUCATION_RANK = value; }
    }

    public string Expert_Office
    {
        get { return _Expert_Office; }
        set { _Expert_Office = value; }
    }

    public string Phone_Email
    {
        get { return _Phone_Email; }
        set { _Phone_Email = value; }
    }
}

public class College_Management_Teacher
{
    public string COLLEGE_NAME { get; set; }
    public string DEPARTMENT_NAME { get; set; }
    public string DEP_DET_NAME { get; set; }
    public string JOB_TITLE { get; set; }
    public string TEACHER_NAME { get; set; }
    public string PHONE { get; set; }
    public string EXTENSION { get; set; }
    public string FAX { get; set; }
    public string EMAIL { get; set; }
}

//一覽表-教師查詢
public class TeacherQuery
{
    private string _UNIVERSITY_KIND;
    private string _UNIVERSITY_TYPE;
    private string _UNIVERSITY_NAME;
    private string _DEPARTMENT_NAME;
    private string _REGULAR;
    private string _RANK;
    private string _TEACHER_NAME;
    private string _EXPERTISE;
    private string _WEB_ADDRESS;

    public TeacherQuery()
    {
    }

    public string UNIVERSITY_KIND
    {
        get { return _UNIVERSITY_KIND; }
        set { _UNIVERSITY_KIND = value; }
    }

    public string UNIVERSITY_TYPE
    {
        get { return _UNIVERSITY_TYPE; }
        set { _UNIVERSITY_TYPE = value; }
    }

    public string UNIVERSITY_NAME
    {
        get { return _UNIVERSITY_NAME; }
        set { _UNIVERSITY_NAME = value; }
    }

    public string DEPARTMENT_NAME
    {
        get { return _DEPARTMENT_NAME; }
        set { _DEPARTMENT_NAME = value; }
    }

    public string REGULAR
    {
        get { return _REGULAR; }
        set { _REGULAR = value; }
    }

    public string RANK
    {
        get { return _RANK; }
        set { _RANK = value; }
    }

    public string TEACHER_NAME
    {
        get { return _TEACHER_NAME; }
        set { _TEACHER_NAME = value; }
    }

    public string EXPERTISE
    {
        get { return _EXPERTISE; }
        set { _EXPERTISE = value; }
    }

    public string WEB_ADDRESS
    {
        get { return _WEB_ADDRESS; }
        set { _WEB_ADDRESS = value; }
    }
}

//學校體系人數for chart
public class University_System_Chart
{
    private string _Area;
    private string _UNIVERSITY_NAME;
    private string _Male_Count;
    private string _Female_Count;
    private string _UNIVERSITY_KIND;
    private string _UNIVERSITY_TYPE;
    private string _DEP_DET_NAME;
    private string _TotalPeople;
    private string _TotalSchool;
    private string _MALE;
    private string _MALE_Percentage;
    private string _FEMALE;
    private string _FEMALE_Percentage;
    public string DEPARTMENT_NAME { get; set; }
    public string SYSTEM_NAME { get; set; }
    public int GRADE { get; set; }

    public University_System_Chart()
    {
    }

    public string Area
    {
        get { return _Area; }
        set { _Area = value; }
    }

    public string UNIVERSITY_NAME
    {
        get { return _UNIVERSITY_NAME; }
        set { _UNIVERSITY_NAME = value; }
    }

    public string Male_Count
    {
        get { return _Male_Count; }
        set { _Male_Count = value; }
    }

    public string Female_Count
    {
        get { return _Female_Count; }
        set { _Female_Count = value; }
    }

    public string UNIVERSITY_KIND
    {
        get { return _UNIVERSITY_KIND; }
        set { _UNIVERSITY_KIND = value; }
    }

    public string UNIVERSITY_TYPE
    {
        get { return _UNIVERSITY_TYPE; }
        set { _UNIVERSITY_TYPE = value; }
    }

    public string DEP_DET_NAME
    {
        get { return _DEP_DET_NAME; }
        set { _DEP_DET_NAME = value; }
    }

    public string TotalPeople
    {
        get { return _TotalPeople; }
        set { _TotalPeople = value; }
    }

    public string TotalSchool
    {
        get { return _TotalSchool; }
        set { _TotalSchool = value; }
    }

    public string MALE
    {
        get { return _MALE; }
        set { _MALE = value; }
    }

    public string MALE_Percentage
    {
        get { return _MALE_Percentage; }
        set { _MALE_Percentage = value; }
    }

    public string FEMALE
    {
        get { return _FEMALE; }
        set { _FEMALE = value; }
    }

    public string FEMALE_Percentage
    {
        get { return _FEMALE_Percentage; }
        set { _FEMALE_Percentage = value; }
    }
}

//學門
public class SYS_DEP_CODE
{
    private string _DISCIPLINE_NAME;
    private string _DISCIPLINE_ID;
    private string _CLASS_NAME;
    private string _CLASS_ID;
    private string _CITY;
    private string _CITY_ID;
    public int _COUNT;
    public string _COMMENT;

    public SYS_DEP_CODE()
    {
    }

    public string DISCIPLINE_NAME
    {
        get { return _DISCIPLINE_NAME; }
        set { _DISCIPLINE_NAME = value; }
    }

    public string DISCIPLINE_ID
    {
        get { return _DISCIPLINE_ID; }
        set { _DISCIPLINE_ID = value; }
    }

    public string CLASS_NAME
    {
        get { return _CLASS_NAME; }
        set { _CLASS_NAME = value; }
    }

    public string CLASS_ID
    {
        get { return _CLASS_ID; }
        set { _CLASS_ID = value; }
    }

    public string CITY
    {
        get { return _CITY; }
        set { _CITY = value; }
    }

    public string CITY_ID
    {
        get { return _CITY_ID; }
        set { _CITY_ID = value; }
    }

    public int COUNT
    {
        get { return _COUNT; }
        set { _COUNT = value; }
    }

    public string COMMENT
    {
        get { return _COMMENT; }
        set { _COMMENT = value; }
    }

    //public IEnumerator<SYS_DEP_CODE> GetEnumerator()
    //{
    //    return GetEnumerator();
    //}
}

public class EducationalSystem
{
    public string DEP_DET_NAME { get; set; }
    public string REQUIRED_CREDIT { get; set; }
    public string REQUIRED_YEAR { get; set; }
    public string DEGREE { get; set; }
    public string SYSTEM_TYPE { get; set; }
}

//查詢
public class Query
{
    public string UNIVERSITY_KEY { get; set; }
    public string UNIVERSITY_ID { get; set; }
    public string UNIVERSITY_NAME { get; set; }
    public string COLLEGE_KEY { get; set; }
    public string COLLEGE_NAME { get; set; }
    public string DEPARTMENT_KEY { get; set; }
    public string DEPARTMENT_NAME { get; set; }
    public string DEP_DET_NAME { get; set; }
}

public class City
{
    public string DATA_ID { get; set; }
    public string DATA_NAME { get; set; }
}

public class UniversityType
{
    public string DATA_ID { get; set; }
    public string DATA_NAME { get; set; }
}

public class Map
{
    public string UNIVERSITY_ID { get; set; }
    public string UNIVERSITY_KIND { get; set; }
    public string UNIVERSITY_KEY { get; set; }
    public string UNIVERSITY_TYPE { get; set; }
    public string UNIVERSITY_NAME { get; set; }
    public string CITY_NAME { get; set; }
    public string CITY_ID { get; set; }
    public string WEB_ADDRESS { get; set; }
}

//Class For 匯入表
public class Table
{
    private string _ACTIVE;
    private string _YEAR;
    private string _SEMESTER;
    private string _UNIVERSITY_ID;
    private string _UKIND;
    private string _UTYPE;
    private string _DID;
    private string _DID1;
    private string _DEP_DET_TYPE;
    private string _GRADE;
    private string _NATION;
    private string _Position;
    private string _Rank;
    private string _HKNATION;
    private string _STUDYTYPE;
    private string _Race;

    //學生身份類別
    private string _STATUS1;

    //洲別
    private string _State;

    //授予學位
    private string _DEGREE1;

    //來臺進修、交流期間
    private string _DateType;

    //實習場所
    private string _TAREA1;

    //證明文件
    private string _PROOFDATA;

    //性別
    private string _GENDER1;

    //是否為原住民
    private string _ISRACE;

    //統計處-等級別
    private string _STATIC_LV;

    //統計處-日夜別
    private string _STATIC_DNS;

    //類別("依就學辦法外國學生：Foreign 境外專班外國學生：Aborad 在臺雙聯學制外國學生：Domestic")
    private string _ABROAD_KIND;

    private string _EXAM_TYPE;

    private string _CLASS_ID;
    private string _HEIP_EDU_SYSTEM;
    private string _HEIP_EDU_SYSTEM_NAME;

    //通用型
    private string _FILTER1;

    private string _FILTER2;
    private string _FILTER3;
    private string _FILTER4;
    private string _FILTER5;

    private string _D_1_COUNT;
    private string _D_2_COUNT;
    private string _D_3_COUNT;
    private string _D_4_COUNT;
    private string _D_5_COUNT;
    private string _D_6_COUNT;
    private string _D_7_COUNT;
    private string _D_8_COUNT;
    private string _D_9_COUNT;
    private string _D_10_COUNT;
    private string _D_11_COUNT;
    private string _D_12_COUNT;
    private string _D_13_COUNT;
    private string _D_14_COUNT;
    private string _D_15_COUNT;
    private string _D_16_COUNT;
    private string _D_17_COUNT;
    private string _D_18_COUNT;
    private string _D_19_COUNT;
    private string _D_20_COUNT;
    private string _D_21_COUNT;
    private string _D_22_COUNT;
    private string _D_23_COUNT;
    private string _D_24_COUNT;
    private string _D_25_COUNT;
    private string _D_26_COUNT;
    private string _D_27_COUNT;
    private string _D_28_COUNT;
    private string _D_29_COUNT;
    private string _D_30_COUNT;
    private string _D_31_COUNT;
    private string _D_32_COUNT;
    private string _D_33_COUNT;
    private string _D_34_COUNT;
    private string _D_35_COUNT;
    private string _D_36_COUNT;
    private string _D_37_COUNT;
    private string _D_38_COUNT;
    private string _D_39_COUNT;
    private string _D_40_COUNT;
    private string _D_41_COUNT;

    public string KINDNAME { get; set; }
    public string TYPENAME { get; set; }
    public string U_NAME { get; set; }
    public string DISCIPLINE_ID { get; set; }
    public string DISCIPLINE_NAME { get; set; }

    public string CLASS_NAME { get; set; }
    public string DEPARTMENT_ID { get; set; }
    public string DEPARTMENT_NAME { get; set; }
    public string LEVEL { get; set; }

    public Table()
    {
    }

    public string ACTIVE
    {
        get { return _ACTIVE; }
        set { _ACTIVE = value; }
    }

    public string YEAR
    {
        get { return _YEAR; }
        set { _YEAR = value; }
    }

    public string SEMESTER
    {
        get { return _SEMESTER; }
        set { _SEMESTER = value; }
    }

    public string UNIVERSITY_ID
    {
        get { return _UNIVERSITY_ID; }
        set { _UNIVERSITY_ID = value; }
    }

    public string UKIND
    {
        get { return _UKIND; }
        set { _UKIND = value; }
    }

    public string UTYPE
    {
        get { return _UTYPE; }
        set { _UTYPE = value; }
    }

    public string DID
    {
        get { return _DID; }
        set { _DID = value; }
    }

    public string DID1
    {
        get { return _DID1; }
        set { _DID1 = value; }
    }

    public string DEP_DET_TYPE
    {
        get { return _DEP_DET_TYPE; }
        set { _DEP_DET_TYPE = value; }
    }

    public string NATION
    {
        get { return _NATION; }
        set { _NATION = value; }
    }

    public string STATUS1
    {
        get { return _STATUS1; }
        set { _STATUS1 = value; }
    }

    public string GRADE
    {
        get { return _GRADE; }
        set { _GRADE = value; }
    }

    public string Position
    {
        get { return _Position; }
        set { _Position = value; }
    }

    public string Rank
    {
        get { return _Rank; }
        set { _Rank = value; }
    }

    public string HKNATION
    {
        get { return _HKNATION; }
        set { _HKNATION = value; }
    }

    public string STUDYTYPE
    {
        get { return _STUDYTYPE; }
        set { _STUDYTYPE = value; }
    }

    public string Race
    {
        get { return _Race; }
        set { _Race = value; }
    }

    public string State
    {
        get { return _State; }
        set { _State = value; }
    }

    public string DEGREE1
    {
        get { return _DEGREE1; }
        set { _DEGREE1 = value; }
    }

    public string DateType
    {
        get { return _DateType; }
        set { _DateType = value; }
    }

    public string CLASS_ID
    {
        get { return _CLASS_ID; }
        set { _CLASS_ID = value; }
    }

    public string HEIP_EDU_SYSTEM
    {
        get { return _HEIP_EDU_SYSTEM; }
        set { _HEIP_EDU_SYSTEM = value; }
    }

    public string HEIP_EDU_SYSTEM_NAME
    {
        get { return _HEIP_EDU_SYSTEM_NAME; }
        set { _HEIP_EDU_SYSTEM_NAME = value; }
    }

    public string TAREA1
    {
        get { return _TAREA1; }
        set { _TAREA1 = value; }
    }

    public string PROOFDATA
    {
        get { return _PROOFDATA; }
        set { _PROOFDATA = value; }
    }

    public string GENDER1
    {
        get { return _GENDER1; }
        set { _GENDER1 = value; }
    }

    public string ISRACE
    {
        get { return _ISRACE; }
        set { _ISRACE = value; }
    }

    public string STATIC_DNS
    {
        get { return _STATIC_DNS; }
        set { _STATIC_DNS = value; }
    }

    public string STATIC_LV
    {
        get { return _STATIC_LV; }
        set { _STATIC_LV = value; }
    }

    public string EXAM_TYPE
    {
        get { return _EXAM_TYPE; }
        set { _EXAM_TYPE = value; }
    }

    public string FILTER1
    {
        get { return _FILTER1; }
        set { _FILTER1 = value; }
    }

    public string FILTER2
    {
        get { return _FILTER2; }
        set { _FILTER2 = value; }
    }

    public string FILTER3
    {
        get { return _FILTER3; }
        set { _FILTER3 = value; }
    }

    public string FILTER4
    {
        get { return _FILTER4; }
        set { _FILTER4 = value; }
    }

    public string FILTER5
    {
        get { return _FILTER5; }
        set { _FILTER5 = value; }
    }

    public string ABROAD_KIND
    {
        get { return _ABROAD_KIND; }
        set { _ABROAD_KIND = value; }
    }

    public string D_1_COUNT
    {
        get { return _D_1_COUNT; }
        set { _D_1_COUNT = value; }
    }

    public string D_2_COUNT
    {
        get { return _D_2_COUNT; }
        set { _D_2_COUNT = value; }
    }

    public string D_3_COUNT
    {
        get { return _D_3_COUNT; }
        set { _D_3_COUNT = value; }
    }

    public string D_4_COUNT
    {
        get { return _D_4_COUNT; }
        set { _D_4_COUNT = value; }
    }

    public string D_5_COUNT
    {
        get { return _D_5_COUNT; }
        set { _D_5_COUNT = value; }
    }

    public string D_6_COUNT
    {
        get { return _D_6_COUNT; }
        set { _D_6_COUNT = value; }
    }

    public string D_7_COUNT
    {
        get { return _D_7_COUNT; }
        set { _D_7_COUNT = value; }
    }

    public string D_8_COUNT
    {
        get { return _D_8_COUNT; }
        set { _D_8_COUNT = value; }
    }

    public string D_9_COUNT
    {
        get { return _D_9_COUNT; }
        set { _D_9_COUNT = value; }
    }

    public string D_10_COUNT
    {
        get { return _D_10_COUNT; }
        set { _D_10_COUNT = value; }
    }

    public string D_11_COUNT
    {
        get { return _D_11_COUNT; }
        set { _D_11_COUNT = value; }
    }

    public string D_12_COUNT
    {
        get { return _D_12_COUNT; }
        set { _D_12_COUNT = value; }
    }

    public string D_13_COUNT
    {
        get { return _D_13_COUNT; }
        set { _D_13_COUNT = value; }
    }

    public string D_14_COUNT
    {
        get { return _D_14_COUNT; }
        set { _D_14_COUNT = value; }
    }

    public string D_15_COUNT
    {
        get { return _D_15_COUNT; }
        set { _D_15_COUNT = value; }
    }

    public string D_16_COUNT
    {
        get { return _D_16_COUNT; }
        set { _D_16_COUNT = value; }
    }

    public string D_17_COUNT
    {
        get { return _D_17_COUNT; }
        set { _D_17_COUNT = value; }
    }

    public string D_18_COUNT
    {
        get { return _D_18_COUNT; }
        set { _D_18_COUNT = value; }
    }

    public string D_19_COUNT
    {
        get { return _D_19_COUNT; }
        set { _D_19_COUNT = value; }
    }

    public string D_20_COUNT
    {
        get { return _D_20_COUNT; }
        set { _D_20_COUNT = value; }
    }

    public string D_21_COUNT
    {
        get { return _D_21_COUNT; }
        set { _D_21_COUNT = value; }
    }

    public string D_22_COUNT
    {
        get { return _D_22_COUNT; }
        set { _D_22_COUNT = value; }
    }

    public string D_23_COUNT
    {
        get { return _D_23_COUNT; }
        set { _D_23_COUNT = value; }
    }

    public string D_24_COUNT
    {
        get { return _D_24_COUNT; }
        set { _D_24_COUNT = value; }
    }

    public string D_25_COUNT
    {
        get { return _D_25_COUNT; }
        set { _D_25_COUNT = value; }
    }

    public string D_26_COUNT
    {
        get { return _D_26_COUNT; }
        set { _D_26_COUNT = value; }
    }

    public string D_27_COUNT
    {
        get { return _D_27_COUNT; }
        set { _D_27_COUNT = value; }
    }

    public string D_28_COUNT
    {
        get { return _D_28_COUNT; }
        set { _D_28_COUNT = value; }
    }

    public string D_29_COUNT
    {
        get { return _D_29_COUNT; }
        set { _D_29_COUNT = value; }
    }

    public string D_30_COUNT
    {
        get { return _D_30_COUNT; }
        set { _D_30_COUNT = value; }
    }

    public string D_31_COUNT
    {
        get { return _D_31_COUNT; }
        set { _D_31_COUNT = value; }
    }

    public string D_32_COUNT
    {
        get { return _D_32_COUNT; }
        set { _D_32_COUNT = value; }
    }

    public string D_33_COUNT
    {
        get { return _D_33_COUNT; }
        set { _D_33_COUNT = value; }
    }

    public string D_34_COUNT
    {
        get { return _D_34_COUNT; }
        set { _D_34_COUNT = value; }
    }

    public string D_35_COUNT
    {
        get { return _D_35_COUNT; }
        set { _D_35_COUNT = value; }
    }

    public string D_36_COUNT
    {
        get { return _D_36_COUNT; }
        set { _D_36_COUNT = value; }
    }

    public string D_37_COUNT
    {
        get { return _D_37_COUNT; }
        set { _D_37_COUNT = value; }
    }

    public string D_38_COUNT
    {
        get { return _D_38_COUNT; }
        set { _D_38_COUNT = value; }
    }

    public string D_39_COUNT
    {
        get { return _D_39_COUNT; }
        set { _D_39_COUNT = value; }
    }

    public string D_40_COUNT
    {
        get { return _D_40_COUNT; }
        set { _D_40_COUNT = value; }
    }

    public string D_41_COUNT
    {
        get { return _D_41_COUNT; }
        set { _D_41_COUNT = value; }
    }
}

public class RssFeedItemModel
{
    public string Type { get; set; }
    public string title { get; set; }
    public string link { get; set; }
    public string description { get; set; }
    public string comments { get; set; }
    public string CustomContent { get; set; }
    public string pubDate { get; set; }
    public string source { get; set; }
}

public class Channel
{
    public string Title { get; set; }
    public string Link { get; set; }
    public string Description { get; set; }
    public IEnumerable<RssFeedItemModel> Items { get; set; }
}

public class StatisticsTable
{
    public string UNIVERSITY_KIND { get; set; }
    public string KIND { get; set; }
    public string SORT { get; set; }
    public string S_NAME { get; set; }
    public string UNIVERSITY_SORT { get; set; }
    public string COUNT { get; set; }
    public string SEQ { get; set; }
}

//Class For 圖表分析
public class ChartOutputFormat
{
    private string _ChartTitle;
    private string _YEAR;
    private string _SEMESTER;
    private string _UKIND;
    private string _UTYPE;
    private string _UNIVERSITY_ID;
    private string _SCHOOL;
    private string _SCHOOL_NAME;

    //存放圖的數據
    private double _COUNT;

    //存放統計表的數據
    private string _D_1_COUNT;

    private string _D_2_COUNT;
    private string _D_3_COUNT;
    private string _D_4_COUNT;
    private string _D_5_COUNT;
    private string _D_6_COUNT;
    private string _D_7_COUNT;

    //暫放
    private string _D_10_COUNT;

    private string _D_11_COUNT;
    private string _FILTER1;
    private string _LEVEL;
    private string _ACTIVE;

    public ChartOutputFormat()
    {
    }

    public string ChartTitle
    {
        get { return _ChartTitle; }
        set { _ChartTitle = value; }
    }

    public string ACTIVE
    {
        get { return _ACTIVE; }
        set { _ACTIVE = value; }
    }

    public string YEAR
    {
        get { return _YEAR; }
        set { _YEAR = value; }
    }

    public string SEMESTER
    {
        get { return _SEMESTER; }
        set { _SEMESTER = value; }
    }

    public string UKIND
    {
        get { return _UKIND; }
        set { _UKIND = value; }
    }

    public string UTYPE
    {
        get { return _UTYPE; }
        set { _UTYPE = value; }
    }

    public string UNIVERSITY_ID
    {
        get { return _UNIVERSITY_ID; }
        set { _UNIVERSITY_ID = value; }
    }

    public string SCHOOL
    {
        get { return _SCHOOL; }
        set { _SCHOOL = value; }
    }

    public string SCHOOL_NAME
    {
        get { return _SCHOOL_NAME; }
        set { _SCHOOL_NAME = value; }
    }

    public double COUNT
    {
        get { return _COUNT; }
        set { _COUNT = value; }
    }

    public string D_1_COUNT
    {
        get { return _D_1_COUNT; }
        set { _D_1_COUNT = value; }
    }

    public string D_2_COUNT
    {
        get { return _D_2_COUNT; }
        set { _D_2_COUNT = value; }
    }

    public string D_3_COUNT
    {
        get { return _D_3_COUNT; }
        set { _D_3_COUNT = value; }
    }

    public string D_4_COUNT
    {
        get { return _D_4_COUNT; }
        set { _D_4_COUNT = value; }
    }

    public string D_5_COUNT
    {
        get { return _D_5_COUNT; }
        set { _D_5_COUNT = value; }
    }

    public string D_6_COUNT
    {
        get { return _D_6_COUNT; }
        set { _D_6_COUNT = value; }
    }

    public string D_7_COUNT
    {
        get { return _D_7_COUNT; }
        set { _D_7_COUNT = value; }
    }

    public string D_10_COUNT
    {
        get { return _D_10_COUNT; }
        set { _D_10_COUNT = value; }
    }

    public string D_11_COUNT
    {
        get { return _D_11_COUNT; }
        set { _D_11_COUNT = value; }
    }

    public string FILTER1
    {
        get { return _FILTER1; }
        set { _FILTER1 = value; }
    }

    public string LEVEL
    {
        get { return _LEVEL; }
        set { _LEVEL = value; }
    }
}

//Class For 整合平台-公告欄(用於datatable轉iqueryable的格式依據)
public class NOTICE_BORAD
{
    private string _NOTICE_KEY;
    private string _NOTICE_TITLE;
    private string _NOTICE_CONTENT;
    private string _CUSTOM_CONTENT;

    public NOTICE_BORAD()
    {
    }

    public string NOTICE_KEY
    {
        get { return _NOTICE_KEY; }
        set { _NOTICE_KEY = value; }
    }

    public string NOTICE_TITLE
    {
        get { return _NOTICE_TITLE; }
        set { _NOTICE_TITLE = value; }
    }

    public string NOTICE_CONTENT
    {
        get { return _NOTICE_CONTENT; }
        set { _NOTICE_CONTENT = value; }
    }

    public string CUSTOM_CONTENT
    {
        get { return _CUSTOM_CONTENT; }
        set { _CUSTOM_CONTENT = value; }
    }
}