using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;

namespace WijmoMvcQuery.Models
{
    /// <summary>
    /// 首頁
    /// </summary>
    public class Index : BaseForm
    {
        public Index()
            : base()
        {
            isAjaxResultForm = false;
            base.OtherData.Add("NOTICE", db.NoticeList);
            base.OtherData.Add("AREA", db.ComboBoxList);
            base.OtherData.Add("DEP_CODE", db.DepCodeList);
            CreateFilter("radio", "qSearch", "", "QUERYITEM", "SIMPLEQUERY");
            CreateQueryFilter("text", "qSearch", "KeyWord", "KeyWord", "keyword_value");
            base.DisplayView = "Index";
            base.DisplayModel = "Index";
        }
    }

    /// <summary>
    /// 地區瀏覽
    /// </summary>
    public class Area : BaseForm
    {
        public Area()
            : base()
        {
            isAjaxResultForm = false;
            CreateFilter("", "", "", "CITY", "CITY");
            CreateFilter("", "", "", "AREA", "AREA");
            base.DisplayView = "Area";
            base.ResultView = "_AreaGrid";
            base.DisplayModel = "Area";
        }

        public override void DataFilter(int PageSize, int Page)
        {
            string areaSql = @"SELECT U.UNIVERSITY_KEY AS University_Key
,U.UNIVERSITY_ID AS University_Id
,U.UNIVERSITY_NAME AS University_Name
,SL1.DATA_NAME AS University_Kind
,SL2.DATA_NAME AS University_Type
,UA.ADDRESS AS Address
,U.WEB_ADDRESS AS Web_Address
FROM SYS_B_UNIVERSITY U
JOIN SYS_B_PERIOD RM ON U.RPT_MST_KEY = RM.period_key
JOIN SSYS_COMBOBOX_LIST SL1 ON SL1.DATA_ID = U.UNIVERSITY_KIND AND SL1.DATA_TYPE = 'BUILD_TYPE'
JOIN SSYS_COMBOBOX_LIST SL2 ON SL2.DATA_ID = U.UNIVERSITY_TYPE AND SL2.DATA_TYPE = 'UNIVERSITY_TYPE'
JOIN SYS_B_UNIVERSITY_AREA UA ON U.UNIVERSITY_KEY=UA.UNIVERSITY_KEY AND UA.UNIVERSITY_TYPE='0' --AND UA.COL_OF_LEETER='Y'
WHERE U.IMPORT_TYPE = 'SECOND' AND YEAR= '106' AND U.ACTIVE = 'Y' AND UA.COUNTY_ID LIKE @COUNTY_ID
ORDER BY SL1.SORTING_CODE,SL2.SORTING_CODE,UNIVERSITY_ID";

            List<NormalView> Result = db.Database.SqlQuery<NormalView>(areaSql, new SqlParameter("@COUNTY_ID", string.Format("{0}%", Filters.Area))).ToList();
            //Result = Result.Where(r => r.County.Contains(Filters.Area)).Select(x => new NormalView
            //{
            //    University_Key = x.University_Key,
            //    University_Id = x.University_Id,
            //    University_Name = x.University_Name,
            //    University_Kind = x.University_Kind,
            //    University_Type = x.University_Type,
            //    Address = x.Address,
            //    Web_Address = x.Web_Address
            //}).ToList();
            TotalResult = Result.AsEnumerable();
            base.DataFilter(PageSize, Page);
        }

        public override void SortFilter()
        {
            IEnumerable<NormalView> obj = TotalResult as IEnumerable<NormalView>;
            TotalResult = obj.Distinct().OrderBy(r => r.University_Id).AsEnumerable();
            base.SortFilter();
        }
    }

    /// <summary>
    /// 分佈圖
    /// </summary>
    public class UniversityList : BaseForm
    {
        public UniversityList()
            : base()
        {
            isAjaxResultForm = false;
            base.DisplayView = "UniversityList";
            base.ResultView = "_UniversityListGrid";
            base.DisplayModel = "UniversityList";
        }

        public override void DataFilter(int PageSize, int Page)
        {
            List<NormalView> Result = (from u in db.University
                                       join s in db.ComboBoxList.Where(c => c.DATA_TYPE == "BUILD_TYPE") on u.UNIVERSITY_KIND equals s.DATA_ID
                                       join s1 in db.ComboBoxList.Where(c => c.DATA_TYPE == "UNIVERSITY_TYPE") on u.UNIVERSITY_TYPE equals s1.DATA_ID
                                       //join ua in db.University_Area.Where(ua => ua.UNIVERSITY_TYPE == "0" && ua.COL_OF_LEETER == "Y") on u.UNIVERSITY_KEY equals ua.UNIVERSITY_KEY
                                       join ua in db.University_Area.Where(ua => ua.UNIVERSITY_TYPE == "0" ) on u.UNIVERSITY_KEY equals ua.UNIVERSITY_KEY
                                       join s2 in db.ComboBoxList.Where(c => c.DATA_TYPE == "CITY") on ua.COUNTY_ID equals s2.DATA_ID
                                       join p in db.SYS_B_PERIOD on u.RPT_MST_KEY equals p.PERIOD_KEY
                                       where (ua.COUNTY_ID.Contains(Filters.Area) && u.IMPORT_TYPE == "SECOND" && p.YEAR == "106" && u.ACTIVE == "Y")
                                       select new NormalView
                                       {
                                           University_Key = u.UNIVERSITY_KEY,
                                           University_Id = u.UNIVERSITY_ID,
                                           University_Name = u.UNIVERSITY_NAME,
                                           University_Kind = s.DATA_NAME,
                                           University_Type = s1.DATA_NAME,
                                           County = s2.DATA_NAME,
                                           Address = ua.ADDRESS,
                                           Web_Address = u.WEB_ADDRESS
                                       }).ToList();
            TotalResult = Result.AsEnumerable();
            base.DataFilter(PageSize, Page);
        }
    }

    /// <summary>
    /// 學門瀏覽
    /// </summary>
    public class Discipline : BaseForm
    {
        public Discipline()
            : base()
        {
            isAjaxResultForm = false;
            base.OtherData.Add("DEP_CODE", db.DepCodeList);
            base.DisplayView = "Discipline";
            base.ResultView = "_DisciplineGrid";
            base.DisplayModel = "Discipline";
        }

        public override void DataFilter(int PageSize, int Page)
        {
            string strSql = @"SELECT  *
FROM
(
SELECT DISTINCT S1.SORTING_CODE as SORTING_CODE1, S2.SORTING_CODE as SORTING_CODE2
, SYS_B_UNIVERSITY.UNIVERSITY_KEY AS University_Key,SYS_B_UNIVERSITY.UNIVERSITY_ID AS University_Id
, UNIVERSITY_NAME AS University_Name, SYS_B_COLLEGE.COLLEGE_KEY, COLLEGE_NAME AS CollegeName,
SYS_B_DEPARTMENT.DEPARTMENT_KEY AS Department_Key, SYS_B_DEPARTMENT.DEPARTMENT_NAME AS Department_Name
, stuff ((
SELECT '、' + QE.QUERY_EDU_SYSTEM
FROM SYS_B_DEP_DET S
LEFT JOIN SYS_SYSTEM_DET D ON S.DEP_DET_ID=D.SYSTEM_DET_KEY
LEFT JOIN SYS_QUERY_EDU_SYSTEM QE ON D.SCHOOL_SYSTEM=QE.BASIC_EDU_SYSTEM
WHERE S.DEPARTMENT_KEY = SYS_B_DEPARTMENT.DEPARTMENT_KEY AND S.STATUS='Y'
ORDER BY QE.SORING_CODE
FOR XML PATH('')),1,1,'') AS Department_Det
,SYS_B_UNIVERSITY.WEB_ADDRESS AS Web_Address
FROM SYS_B_UNIVERSITY
JOIN SYS_B_PERIOD RM ON SYS_B_UNIVERSITY.RPT_MST_KEY = RM.period_key
JOIN SYS_B_UNIVERSITY_AREA ON SYS_B_UNIVERSITY.UNIVERSITY_KEY = SYS_B_UNIVERSITY_AREA.UNIVERSITY_KEY
JOIN SYS_B_COLLEGE ON SYS_B_UNIVERSITY.UNIVERSITY_KEY = SYS_B_COLLEGE.UNIVERSITY_KEY
JOIN SYS_B_COLLEGE_GROUP ON SYS_B_COLLEGE.COLLEGE_KEY = SYS_B_COLLEGE_GROUP.COLLEGE_KEY
JOIN SYS_B_DEPARTMENT ON SYS_B_COLLEGE_GROUP.DEPARTMENT_KEY = SYS_B_DEPARTMENT.DEPARTMENT_KEY
--JOIN SYS_B_DEP_DET ON SYS_B_DEPARTMENT.DEPARTMENT_KEY = SYS_B_DEP_DET.DEPARTMENT_KEY
--JOIN SYS_SYSTEM_DET on SYS_B_DEP_DET.DEP_DET_ID = SYS_SYSTEM_DET.SYSTEM_DET_KEY
JOIN SSYS_COMBOBOX_LIST S1 ON SYS_B_UNIVERSITY.UNIVERSITY_KIND=S1.DATA_ID AND S1.DATA_TYPE='BUILD_TYPE'
JOIN SSYS_COMBOBOX_LIST S2 ON SYS_B_UNIVERSITY.UNIVERSITY_TYPE=S2.DATA_ID AND S2.DATA_TYPE='UNIVERSITY_TYPE'
WHERE
SYS_B_DEPARTMENT.ISCED_ID  LIKE @DEPARTMENT_ID  AND
--AND SYS_B_UNIVERSITY.ACTIVE = 'Y' AND SYS_B_UNIVERSITY.UNIVERSITY_TYPE <> 'Tra'
-- AND SYS_B_UNIVERSITY_AREA.ACTIVE = 'Y' AND SYS_B_COLLEGE.ACTIVE = 'Y' AND SYS_B_COLLEGE_GROUP.ACTIVE = 'Y'
-- AND SYS_B_DEPARTMENT.ACTIVE = 'Y'
SYS_B_UNIVERSITY.IMPORT_TYPE = 'SECOND' and YEAR = '106' AND SYS_B_UNIVERSITY.ACTIVE = 'Y'
)b
where Department_Det is not null
ORDER BY SORTING_CODE1, SORTING_CODE2";
            List<NormalView> Result = db.Database.SqlQuery<NormalView>(strSql, new SqlParameter("@DEPARTMENT_ID", string.Format("{0}%", Filters.DepartmentId))).ToList();
            TotalResult = Result.AsEnumerable();
            base.DataFilter(PageSize, Page);
        }

        public override void SortFilter()
        {
            IEnumerable<NormalView> obj = TotalResult as IEnumerable<NormalView>;
            TotalResult = obj.Distinct().OrderBy(r => r.University_Id).OrderBy(r => r.Department_Id).AsEnumerable();
            base.SortFilter();
        }
    }

    /// <summary>
    /// 學校查詢
    /// </summary>
    public class SimpleQuery : BaseForm
    {
        public SimpleQuery()
            : base()
        {
            isAjaxResultForm = false;
            CreateFilter("radio", "qSearch", "", "QUERYITEM", "SIMPLEQUERY");
            CreateQueryFilter("text", "qSearch", "KeyWord", "KeyWord", "keyword_value");
            base.DisplayView = "SimpleQuery";
            base.ResultView = "_SimpleQueryGrid";
            base.DisplayModel = "SimpleQuery";
        }

        public override void DataFilter(int PageSize, int Page)
        {
            List<NormalView> Result = new List<NormalView>();
            List<string> keywordlist = new List<string>();
            if (!string.IsNullOrEmpty(Filters.KeyWord))
            {
                Filters.KeyWord = Filters.KeyWord.Trim();
                for (int i = 0; i < Filters.KeyWord.Length; i++)
                {
                    char[] chs = Filters.KeyWord.ToCharArray();
                    keywordlist.Add(chs[i].ToString());
                }
            }
            //Result = Result.Where(t => Filters.UNIVERSITY_TYPE.Any(x => x == t.University_Type_Id)).ToList();
            switch (Filters.QUERYITEM)
            {
                case "UNINAME":
                    string unisql = @"SELECT DISTINCT U.UNIVERSITY_KIND AS University_Kind_Id
,U.UNIVERSITY_TYPE AS University_Type_Id
,SL1.DATA_NAME AS University_Kind
,SL2.DATA_NAME AS University_Type
,U.UNIVERSITY_KEY AS University_Key
,U.UNIVERSITY_ID AS University_Id
,U.UNIVERSITY_NAME AS UNIVERSITY_NAME
,U.WEB_ADDRESS AS Web_Address
,SL1.SORTING_CODE
,SL2.SORTING_CODE
FROM SYS_B_UNIVERSITY U
JOIN SYS_B_PERIOD RM ON U.RPT_MST_KEY = RM.period_key
JOIN SSYS_COMBOBOX_LIST SL1 ON SL1.DATA_ID = U.UNIVERSITY_KIND AND SL1.DATA_TYPE = 'BUILD_TYPE'
JOIN SSYS_COMBOBOX_LIST SL2 ON SL2.DATA_ID = U.UNIVERSITY_TYPE AND SL2.DATA_TYPE = 'UNIVERSITY_TYPE'
WHERE RM.YEAR = '106' AND U.IMPORT_TYPE = 'SECOND' AND U.ACTIVE = 'Y'
ORDER BY SL1.SORTING_CODE,SL2.SORTING_CODE,U.UNIVERSITY_ID";
                    Result = db.Database.SqlQuery<NormalView>(unisql).ToList();
                    foreach (string obj in keywordlist)
                    {
                        Result = Result.Where(u => u.University_Name.Contains(obj.Trim())).ToList();
                    }
                    break;

                case "DEPNAME":
                    string detsql = @"SELECT DISTINCT U.UNIVERSITY_KIND AS University_Kind_Id
,U.UNIVERSITY_TYPE AS University_Type_Id
,SL1.DATA_NAME AS University_Kind
,SL2.DATA_NAME AS University_Type
,U.UNIVERSITY_KEY AS University_Key
,U.UNIVERSITY_ID AS University_Id
,U.UNIVERSITY_NAME AS UNIVERSITY_NAME
,C.COLLEGE_NAME AS CollegeName
,D.DEPARTMENT_KEY AS DEPARTMENT_KEY
,D.DEPARTMENT_ID AS Department_Id
,D.DEPARTMENT_NAME AS Department_Name
,U.WEB_ADDRESS AS Web_Address
,SL1.SORTING_CODE
,SL2.SORTING_CODE
FROM SYS_B_UNIVERSITY U
JOIN SYS_B_PERIOD RM ON U.RPT_MST_KEY = RM.period_key
JOIN SSYS_COMBOBOX_LIST SL1 ON SL1.DATA_ID = U.UNIVERSITY_KIND AND SL1.DATA_TYPE = 'BUILD_TYPE'
JOIN SSYS_COMBOBOX_LIST SL2 ON SL2.DATA_ID = U.UNIVERSITY_TYPE AND SL2.DATA_TYPE = 'UNIVERSITY_TYPE'
JOIN SYS_B_COLLEGE C ON U.UNIVERSITY_KEY=C.UNIVERSITY_KEY
JOIN SYS_B_COLLEGE_GROUP CG ON C.COLLEGE_KEY=CG.COLLEGE_KEY
JOIN SYS_B_DEPARTMENT D ON CG.DEPARTMENT_KEY=D.DEPARTMENT_KEY
JOIN SYS_B_DEP_DET DD ON D.DEPARTMENT_KEY=DD.DEPARTMENT_KEY AND DD.STATUS='Y'
JOIN SYS_SYSTEM_DET SD ON DD.DEP_DET_ID=SD.SYSTEM_DET_KEY
WHERE RM.YEAR = '106' AND U.IMPORT_TYPE = 'SECOND' AND U.ACTIVE = 'Y' AND D.DEPARTMENT_NAME LIKE @DEPARTMENT_NAME
ORDER BY SL1.SORTING_CODE,SL2.SORTING_CODE,U.UNIVERSITY_ID,D.DEPARTMENT_ID";
                    Result = db.Database.SqlQuery<NormalView>(detsql, new SqlParameter("@DEPARTMENT_NAME", string.Format("%{0}%", string.Join("%", keywordlist)))).ToList();
                    break;
            }
            TotalResult = Result.AsEnumerable();
            base.DataFilter(PageSize, Page);
        }
    }

    /// <summary>
    /// 進階查詢
    /// </summary>
    public class ComplexQuery : BaseForm
    {
        public ComplexQuery()
            : base()
        {
            isAjaxResultForm = true;
            CreateFilter("select", "select", "Area", "地區", "AREA");
            CreateFilter("select", "select", "CITY", "縣市別", "CITY");
            CreateFilter("checkbox", "tSearch", "BUILD_TYPE", "公私立", "BUILD_TYPE");
            CreateFilter("checkbox", "tSearch", "UNIVERSITY_TYPE", "體制", "UNIVERSITY_TYPE");
            CreateFilter("text", "tSearch", "UNIVERSITY_NAME", "學校名稱", "UNIVERSITY_NAME");
            CreateFilter("text", "tSearch", "COLLEGE_NAME", "學院名稱", "COLLEGE_NAME");
            base.OtherData.Add("學門/學類", db.DepCodeList);
            CreateFilter("tree", "DEP_CODE", "DEP_CODE", "學門/學類", "DEP_CODE");
            CreateFilter("text", "tSearch", "DEPARTMENT_NAME", "系所名稱", "DEPARTMENT_NAME");
            CreateFilter("select", "select", "LEVEL", "學位", "LEVEL");
            base.QueryFunction = "ComplexQuery()";
            base.DisplayView = "ComplexQuery";
            base.ResultView = "_ComplexQueryGrid";
            base.DisplayModel = "ComplexQuery";
        }

        public override void DataFilter(int PageSize, int Page)
        {
            List<NormalView> Result = new List<NormalView>();
            List<SqlParameter> plist = new List<SqlParameter>();
            List<string> where = new List<string>();
            if (!string.IsNullOrEmpty(Filters.COLLEGE_NAME) || !string.IsNullOrEmpty(Filters.DEPARTMENT_NAME) || !string.IsNullOrEmpty(Filters.LEVEL) || Filters.DEP_CODE != null)
            {
                
                if (!string.IsNullOrEmpty(Filters.Area))
                {
                    plist.Add(new SqlParameter("@Area", string.Format("{0}%", Filters.Area)));
                    where.Add("UA.COUNTY_ID LIKE @Area");
                }
                //Result = Result.Where(x => x.Area.Contains(Filters.Area)).ToList();
                if (!string.IsNullOrEmpty(Filters.CITY))
                {
                    plist.Add(new SqlParameter("@CITY", Filters.CITY));
                    where.Add("UA.COUNTY_ID=@CITY");
                }
                //Result = Result.Where(x => x.Area.Contains(Filters.CITY)).ToList();
                if (Filters.BUILD_TYPE != null)
                {
                    List<string> objlist = new List<string>();
                    int i = 1;
                    foreach (string build in Filters.BUILD_TYPE)
                    {
                        string para = string.Format("@BUILD_TYPE{0}", i);
                        plist.Add(new SqlParameter(para, string.Format("{0}", build)));
                        objlist.Add(para);
                        i++;
                    }

                    where.Add(string.Format("U.UNIVERSITY_KIND IN ({0})", string.Join(",", objlist)));
                }
                //Result = Result.Where(t => Filters.BUILD_TYPE.Any(x => x == t.University_Kind_Id.ToUpper())).ToList();
                if (Filters.UNIVERSITY_TYPE != null)
                {
                    List<string> objlist = new List<string>();
                    int i = 1;
                    foreach (string build in Filters.UNIVERSITY_TYPE)
                    {
                        string para = string.Format("@UNIVERSITY_TYPE{0}", i);
                        plist.Add(new SqlParameter(para, string.Format("{0}", build)));
                        objlist.Add(para);
                        i++;
                    }

                    where.Add(string.Format("U.UNIVERSITY_TYPE IN ({0})", string.Join(",", objlist)));
                }
                //Result = Result.Where(t => Filters.UNIVERSITY_TYPE.Any(x => x == t.University_Type_Id)).ToList();
                if (!string.IsNullOrEmpty(Filters.UNIVERSITY_NAME))
                {
                    string keyword = string.Empty;
                    List<string> list = new List<string>();
                    for (int i = 0; i < Filters.UNIVERSITY_NAME.Length; i++)
                    {
                        char[] chs = Filters.UNIVERSITY_NAME.ToCharArray();
                        list.Add(chs[i].ToString());
                    }
                    keyword = string.Join("%", list.ToArray());

                    plist.Add(new SqlParameter("@UNIVERSITY_NAME", string.Format("%{0}%", keyword)));
                    where.Add("U.UNIVERSITY_NAME LIKE @UNIVERSITY_NAME");
                }
                //Result = Result.Where(x => x.University_Name.Contains(Filters.UNIVERSITY_NAME.Trim())).ToList();
                if (!string.IsNullOrEmpty(Filters.COLLEGE_NAME))
                {
                    string keyword = string.Empty;
                    List<string> list = new List<string>();
                    for (int i = 0; i < Filters.COLLEGE_NAME.Length; i++)
                    {
                        char[] chs = Filters.COLLEGE_NAME.ToCharArray();
                        list.Add(chs[i].ToString());
                    }
                    keyword = string.Join("%", list.ToArray());

                    plist.Add(new SqlParameter("@COLLEGE_NAME", string.Format("%{0}%", keyword)));
                    where.Add("C.COLLEGE_NAME LIKE @COLLEGE_NAME");
                }
                //Result = Result.Where(x => x.CollegeName.Contains(Filters.COLLEGE_NAME.Trim())).ToList();
                if (!string.IsNullOrEmpty(Filters.DEPARTMENT_NAME))
                {
                    string keyword = string.Empty;
                    List<string> list = new List<string>();
                    for (int i = 0; i < Filters.DEPARTMENT_NAME.Length; i++)
                    {
                        char[] chs = Filters.DEPARTMENT_NAME.ToCharArray();
                        list.Add(chs[i].ToString());
                    }
                    keyword = string.Join("%", list.ToArray());

                    plist.Add(new SqlParameter("@DEPARTMENT_NAME", string.Format("%{0}%", keyword)));
                    where.Add("D.DEPARTMENT_NAME LIKE @DEPARTMENT_NAME");
                }
                //Result = Result.Where(x => x.Department_Name.Contains("兒")).ToList();
                if (Filters.DEP_CODE != null)
                {
                    List<string> objlist = new List<string>();
                    int i = 1;
                    foreach (string build in Filters.DEP_CODE)
                    {
                        string para = string.Format("@DEP_CODE{0}", i);
                        plist.Add(new SqlParameter(para, string.Format("{0}", build)));
                        objlist.Add(para);
                        i++;
                    }

                    where.Add(string.Format("SI.ISCED_ID IN ({0})", string.Join(",", objlist)));
                }
                //Result = Result.Where(t => Filters.DEP_CODE.Any(x => x == t.Department_Id.Substring(0, 4))).ToList();
                if (!string.IsNullOrEmpty(Filters.LEVEL))
                {
                    plist.Add(new SqlParameter("@LEVEL", string.Format("{0}", Filters.LEVEL)));
                    where.Add("SD.DATA_ID = @LEVEL");
                }
                //Result = Result.Where(x => x.Level == Filters.LEVEL).ToList();
                string strwhere = "WHERE U.IMPORT_TYPE = 'SECOND' AND RM.YEAR = '106' AND U.ACTIVE = 'Y' ";
                if (where.Count > 0)
                    strwhere += " AND " + string.Join(" AND ", where);
                string SQL = string.Format(@"SELECT DISTINCT U.UNIVERSITY_KIND AS University_Kind_Id
,U.UNIVERSITY_TYPE AS University_Type_Id
,SL1.DATA_NAME AS University_Kind
,SL2.DATA_NAME AS University_Type
,U.UNIVERSITY_KEY AS University_Key
,U.UNIVERSITY_ID AS University_Id
,U.UNIVERSITY_NAME AS UNIVERSITY_NAME
,UA.COUNTY_ID AS Area
,C.COLLEGE_NAME AS CollegeName
,D.DEPARTMENT_KEY AS DEPARTMENT_KEY
,D.DEPARTMENT_ID AS Department_Id
,D.DEPARTMENT_NAME AS Department_Name
,U.WEB_ADDRESS AS Web_Address
,SL1.SORTING_CODE
,SL2.SORTING_CODE
FROM SYS_B_UNIVERSITY U
JOIN SYS_B_PERIOD RM ON U.RPT_MST_KEY = RM.period_key
JOIN SSYS_COMBOBOX_LIST SL1 ON SL1.DATA_ID = U.UNIVERSITY_KIND AND SL1.DATA_TYPE = 'BUILD_TYPE'
JOIN SSYS_COMBOBOX_LIST SL2 ON SL2.DATA_ID = U.UNIVERSITY_TYPE AND SL2.DATA_TYPE = 'UNIVERSITY_TYPE'
JOIN SYS_B_UNIVERSITY_AREA UA ON U.UNIVERSITY_KEY= UA.UNIVERSITY_KEY AND UA.UNIVERSITY_TYPE='0' --AND UA.COL_OF_LEETER='Y'
JOIN SYS_B_COLLEGE C ON U.UNIVERSITY_KEY=C.UNIVERSITY_KEY
JOIN SYS_B_COLLEGE_GROUP CG ON C.COLLEGE_KEY=CG.COLLEGE_KEY
JOIN SYS_B_DEPARTMENT D ON CG.DEPARTMENT_KEY=D.DEPARTMENT_KEY
JOIN SYS_B_DEP_DET DD ON D.DEPARTMENT_KEY=DD.DEPARTMENT_KEY AND DD.STATUS='Y'
JOIN SYS_SYSTEM_DET SD ON DD.DEP_DET_ID=SD.SYSTEM_DET_KEY
JOIN SYS_DEP_CODE_DET DCD ON DCD.DEPARTMENT_ID=D.DEPARTMENT_ID
JOIN SYS_DEP_CODE DC ON DCD.DEP_CODE_KEY=DC.DEP_CODE_KEY
JOIN STAT_ISCED SI ON SI.ISCED_ID = SUBSTRING(D.ISCED_ID,0,5)
{0}
ORDER BY SL1.SORTING_CODE,SL2.SORTING_CODE,U.UNIVERSITY_ID,D.DEPARTMENT_ID", strwhere);
                Result = db.Database.SqlQuery<NormalView>(SQL, plist.ToArray()).ToList();
                //Result=(from u in db.University
                //    join s in db.ComboBoxList.Where(c => c.DATA_TYPE == "BUILD_TYPE") on u.UNIVERSITY_KIND equals s.DATA_ID
                //    join s1 in db.ComboBoxList.Where(c => c.DATA_TYPE == "UNIVERSITY_TYPE") on u.UNIVERSITY_TYPE equals s1.DATA_ID
                //    join ua in db.University_Area.Where(ua=>ua.COL_OF_LEETER=="Y") on u.UNIVERSITY_KEY equals ua.UNIVERSITY_KEY
                //    join c in db.College on u.UNIVERSITY_KEY equals c.UNIVERSITY_KEY
                //    join cg in db.College_Group on c.COLLEGE_KEY equals cg.COLLEGE_KEY
                //    join d in db.Department on cg.DEPARTMENT_KEY equals d.DEPARTMENT_KEY
                //    join dd in db.Department_Det.Where(x => x.STATUS == "Y")  on d.DEPARTMENT_KEY equals dd.DEPARTMENT_KEY
                //    join sd in db.SystemDet on dd.DEP_DET_ID equals sd.SYSTEM_DET_KEY
                //        select new NormalView
                //        {
                //            University_Kind_Id=u.UNIVERSITY_KIND,
                //            University_Type_Id=u.UNIVERSITY_TYPE,
                //            University_Kind = s.DATA_NAME,
                //            University_Type = s1.DATA_NAME,
                //            University_Key = u.UNIVERSITY_KEY,
                //            University_Id = u.UNIVERSITY_ID,
                //            University_Name = u.UNIVERSITY_NAME,
                //            Area=ua.COUNTY_ID,
                //            CollegeName=c.COLLEGE_NAME,
                //            Department_Key=d.DEPARTMENT_KEY,
                //            Department_Id=d.DEPARTMENT_ID,
                //            Department_Name=d.DEPARTMENT_NAME,
                //            Level=sd.DATA_ID,
                //            Web_Address = u.WEB_ADDRESS
                //        }).Distinct().OrderBy(x=>x.University_Id).ThenBy(x=>x.Department_Id).ToList();
            }
            else
            {
                
                if (!string.IsNullOrEmpty(Filters.UNIVERSITY_NAME))
                {
                    string keyword = string.Empty;
                    List<string> list = new List<string>();
                    for (int i = 0; i < Filters.UNIVERSITY_NAME.Length; i++)
                    {
                        char[] chs = Filters.UNIVERSITY_NAME.ToCharArray();
                        list.Add(chs[i].ToString());
                    }
                    keyword = string.Join("%", list.ToArray());

                    plist.Add(new SqlParameter("@UNIVERSITY_NAME", string.Format("%{0}%", keyword)));
                    where.Add("U.UNIVERSITY_NAME LIKE @UNIVERSITY_NAME");
                }
                if (!string.IsNullOrEmpty(Filters.Area))
                {
                    plist.Add(new SqlParameter("@Area", string.Format("{0}%", Filters.Area)));
                    where.Add("UA.COUNTY_ID LIKE @Area");
                }
                //Result = Result.Where(x => x.Area.Contains(Filters.Area)).ToList();
                if (!string.IsNullOrEmpty(Filters.CITY))
                {
                    plist.Add(new SqlParameter("@CITY", Filters.CITY));
                    where.Add("UA.COUNTY_ID=@CITY");
                }
                //Result = Result.Where(x => x.Area.Contains(Filters.CITY)).ToList();
                if (Filters.BUILD_TYPE != null)
                {
                    List<string> objlist = new List<string>();
                    int i = 1;
                    foreach (string build in Filters.BUILD_TYPE)
                    {
                        string para = string.Format("@BUILD_TYPE{0}", i);
                        plist.Add(new SqlParameter(para, string.Format("{0}", build)));
                        objlist.Add(para);
                        i++;
                    }

                    where.Add(string.Format("U.UNIVERSITY_KIND IN ({0})", string.Join(",", objlist)));
                }
                //Result = Result.Where(t => Filters.BUILD_TYPE.Any(x => x == t.University_Kind_Id.ToUpper())).ToList();
                if (Filters.UNIVERSITY_TYPE != null)
                {
                    List<string> objlist = new List<string>();
                    int i = 1;
                    foreach (string build in Filters.UNIVERSITY_TYPE)
                    {
                        string para = string.Format("@UNIVERSITY_TYPE{0}", i);
                        plist.Add(new SqlParameter(para, string.Format("{0}", build)));
                        objlist.Add(para);
                        i++;
                    }

                    where.Add(string.Format("U.UNIVERSITY_TYPE IN ({0})", string.Join(",", objlist)));
                }
                string strwhere = "WHERE U.IMPORT_TYPE = 'SECOND' AND RM.YEAR = '106' AND U.ACTIVE = 'Y' ";
                if (where.Count > 0)
                    strwhere += " AND " + string.Join(" AND ", where);
                string UNISQL = string.Format(@"SELECT DISTINCT U.UNIVERSITY_KIND AS University_Kind_Id
,U.UNIVERSITY_TYPE AS University_Type_Id
,SL1.DATA_NAME AS University_Kind
,SL2.DATA_NAME AS University_Type
,U.UNIVERSITY_KEY AS University_Key
,U.UNIVERSITY_ID AS University_Id
,U.UNIVERSITY_NAME AS UNIVERSITY_NAME
--,UA.COUNTY_ID AS Area
,U.WEB_ADDRESS AS Web_Address
,SL1.SORTING_CODE
,SL2.SORTING_CODE
FROM SYS_B_UNIVERSITY U
JOIN SYS_B_PERIOD RM ON U.RPT_MST_KEY = RM.period_key
JOIN SSYS_COMBOBOX_LIST SL1 ON SL1.DATA_ID = U.UNIVERSITY_KIND AND SL1.DATA_TYPE = 'BUILD_TYPE'
JOIN SSYS_COMBOBOX_LIST SL2 ON SL2.DATA_ID = U.UNIVERSITY_TYPE AND SL2.DATA_TYPE = 'UNIVERSITY_TYPE'
JOIN SYS_B_UNIVERSITY_AREA UA ON U.UNIVERSITY_KEY= UA.UNIVERSITY_KEY AND UA.UNIVERSITY_TYPE='0' --AND UA.COL_OF_LEETER='Y'
{0}
ORDER BY SL1.SORTING_CODE,SL2.SORTING_CODE,U.UNIVERSITY_ID", strwhere);
                Result = db.Database.SqlQuery<NormalView>(UNISQL, plist.ToArray()).ToList();
                //if (!string.IsNullOrEmpty(Filters.UNIVERSITY_NAME))
                //    Result = Result.Where(x => x.University_Name.Contains(Filters.UNIVERSITY_NAME)).ToList();
                //if (!string.IsNullOrEmpty(Filters.Area))
                //    Result = Result.Where(x => x.Area.Contains(Filters.Area)).ToList();
                //if (!string.IsNullOrEmpty(Filters.CITY))
                //    Result = Result.Where(x => x.Area.Contains(Filters.CITY)).ToList();
                //if (Filters.BUILD_TYPE != null)
                //    Result = Result.Where(t => Filters.BUILD_TYPE.Any(x => x == t.University_Kind_Id)).ToList();
                //if (Filters.UNIVERSITY_TYPE != null)
                //    Result = Result.Where(t => Filters.UNIVERSITY_TYPE.Any(x => x == t.University_Type_Id)).ToList();
            }
            //Result = Result.GroupBy(x => new { x.University_Kind, x.University_Type, x.University_Key, x.University_Name, x.Department_Key, x.Department_Name, x.Web_Address }).Select(grp => grp.First()).ToList();

            //Result = Result
            //    .Select(x => new NormalView
            //{
            //    University_Kind = x.University_Kind,
            //    University_Type = x.University_Type,
            //    University_Key = x.University_Key,
            //    University_Name = x.University_Name,
            //    Department_Key = x.Department_Key,
            //    Department_Name = x.Department_Name,
            //    Web_Address = x.Web_Address
            //}).ToList();
            TotalResult = Result;
            base.DataFilter(PageSize, Page);
        }
    }

    /// <summary>
    /// 教師查詢
    /// </summary>
    public class TeacherQuery : BaseForm
    {
        public TeacherQuery()
            : base()
        {
            isAjaxResultForm = true;
            CreateFilter("checkbox", "BUILD_TYPE", "BUILD_TYPE", "公私立", "BUILD_TYPE");
            CreateOtherFilter("checkbox", "UNIVERSITY_TYPE", "UNIVERSITY_TYPE", "體制", "SSYS_COMBOBOX_LIST", "WHERE DATA_TYPE='UNIVERSITY_TYPE' AND DATA_ID NOT IN ('Mil') ORDER BY SORTING_CODE ", "DATA_NAME", "DATA_ID");            
            base.OtherData.Add("學校名稱", db.University);
            CreateFilter("mutiselect", "UNIVERSITY", "UNIVERSITY", "學校名稱", "UNIVERSITY");
            base.OtherData.Add("學門/學類", db.DepCodeList);
            CreateFilter("tree", "DEP_CODE", "DEP_CODE", "學門/學類", "DEP_CODE");
            CreateFilter("checkbox", "WORK_TYPE", "WORK_TYPE", "專兼任", "WORK_TYPE");
            CreateFilter("checkbox", "RANK", "RANK", "聘書職級", "RANK");
            CreateFilter("text", "TeacherName", "TeacherName", "教師姓名", "TeacherName");
            base.QueryFunction = "TeacherQuery()";
            base.DisplayView = "ComplexQuery";
            base.ResultView = "_TeacherQueryGrid";
            base.DisplayModel = "TeacherQuery";
        }

        public override void DataFilter(int PageSize, int Page)
        {
            List<SqlParameter> plist = new List<SqlParameter>();
            List<string> where = new List<string>();

            string condition = string.Empty;
            List<string> obj = new List<string>();
            if (Filters.BUILD_TYPE != null)
            {
                List<string> objlist = new List<string>();
                int i = 1;
                foreach (string build in Filters.BUILD_TYPE)
                {
                    string para = string.Format("@BUILD_TYPE{0}", i);
                    plist.Add(new SqlParameter(para, string.Format("{0}", build)));
                    objlist.Add(para);
                    i++;
                }

                where.Add(string.Format("UKIND IN ({0})", string.Join(",", objlist)));
            }

            if (Filters.UNIVERSITY_TYPE != null)
            {
                List<string> objlist = new List<string>();
                int i = 1;
                foreach (string build in Filters.UNIVERSITY_TYPE)
                {
                    string para = string.Format("@UNIVERSITY_TYPE{0}", i);
                    plist.Add(new SqlParameter(para, string.Format("{0}", build)));
                    objlist.Add(para);
                    i++;
                }

                where.Add(string.Format("UTYPE IN ({0})", string.Join(",", objlist)));
            }

            if (Filters.UNIVERSITY != null)
            {
                List<string> objlist = new List<string>();
                int i = 1;
                foreach (string build in Filters.UNIVERSITY)
                {
                    string para = string.Format("@UNIVERSITY_ID{0}", i);
                    plist.Add(new SqlParameter(para, string.Format("{0}", build)));
                    objlist.Add(para);
                    i++;
                }

                where.Add(string.Format("UNIVERSITY_ID IN ({0})", string.Join(",", objlist)));
            }
            if (Filters.DEP_CODE != null)
            {
                List<string> objlist = new List<string>();
                int i = 1;
                foreach (string build in Filters.DEP_CODE)
                {
                    string para = string.Format("@DEPARTMENT_ID{0}", i);
                    plist.Add(new SqlParameter(para, string.Format("{0}", build)));
                    objlist.Add(para);
                    i++;
                }

                where.Add(string.Format("DEPARTMENT_ID IN ({0})", string.Join(",", objlist)));
            }

            if (Filters.WORK_TYPE != null)
            {
                List<string> objlist = new List<string>();
                int i = 1;
                foreach (string build in Filters.WORK_TYPE)
                {
                    string para = string.Format("@POSITION{0}", i);
                    plist.Add(new SqlParameter(para, string.Format("{0}", build)));
                    objlist.Add(para);
                    i++;
                }

                where.Add(string.Format("POSITION IN ({0})", string.Join(",", objlist)));
            }
            if (Filters.RANK != null)
            {
                List<string> objlist = new List<string>();
                int i = 1;
                foreach (string build in Filters.RANK)
                {
                    string para = string.Format("@RANKNO{0}", i);
                    plist.Add(new SqlParameter(para, string.Format("{0}", build)));
                    objlist.Add(para);
                    i++;
                }

                where.Add(string.Format("RANKNO IN ({0})", string.Join(",", objlist)));
            }

            string totalwhere = string.Empty;
            if (where.Count > 0)
                totalwhere = string.Join(" AND ", where);

            if (!string.IsNullOrEmpty(Filters.TeacherName))
            {
                string keyword = string.Empty;
                List<string> list = new List<string>();
                for (int i = 0; i < Filters.TeacherName.Length; i++)
                {
                    char[] chs = Filters.TeacherName.ToCharArray();
                    list.Add(chs[i].ToString());
                }
                keyword = string.Join("%", list.ToArray());

                if (string.IsNullOrEmpty(totalwhere))
                {
                    totalwhere = string.Format("TEACHER_NAME LIKE @TEACHER_NAME");
                    plist.Add(new SqlParameter("@TEACHER_NAME", string.Format("%{0}%", keyword)));
                }
                else
                {
                    totalwhere = totalwhere + " AND " + string.Format("TEACHER_NAME LIKE @TEACHER_NAME");
                    plist.Add(new SqlParameter("@TEACHER_NAME", string.Format("%{0}%", keyword)));
                }
            }
            if (!string.IsNullOrEmpty(totalwhere))
                totalwhere = " WHERE " + totalwhere + " AND YEAR = 106 AND SYS_RPT_TEACHER_QUERY.ACTIVE = 'Y'";
            else
                totalwhere = " WHERE YEAR = 106 AND SYS_RPT_TEACHER_QUERY.ACTIVE = 'Y'";
            List<SYS_RPT_TEACHER_QUERY> Result = db.Database.SqlQuery<SYS_RPT_TEACHER_QUERY>(string.Format(@"SELECT * FROM SYS_RPT_TEACHER_QUERY 
JOIN SSYS_COMBOBOX_LIST SL1 ON SL1.DATA_ID = SYS_RPT_TEACHER_QUERY.UKIND AND SL1.DATA_TYPE = 'BUILD_TYPE'
JOIN SSYS_COMBOBOX_LIST SL2 ON SL2.DATA_ID = SYS_RPT_TEACHER_QUERY.UTYPE AND SL2.DATA_TYPE = 'UNIVERSITY_TYPE'
{0} 
ORDER BY SL1.SORTING_CODE,SL2.SORTING_CODE,UNIVERSITY_ID,DEPARTMENT_ID", totalwhere), plist.ToArray()).ToList();

            //IEnumerable<SYS_RPT_TEACHER_QUERY> Result = db.Teacher.SqlQuery(string.Format("SELECT * FROM SYS_RPT_TEACHER_QUERY ", "")).AsNoTracking().AsParallel().ToList();
            //if (Filters.BUILD_TYPE != null)
            //    Result = Result.Where(t => Filters.BUILD_TYPE.Any(x => x == t.UKIND.ToUpper()));
            //if (Filters.UNIVERSITY_TYPE != null)
            //    Result = Result.Where(t => Filters.UNIVERSITY_TYPE.Any(x => x == t.UTYPE));
            //if (Filters.UNIVERSITY != null)
            //    Result = Result.Where(t => Filters.UNIVERSITY.Any(x => x == t.UNIVERSITY_ID));
            //if (Filters.DEP_CODE != null)
            //    Result = Result.Where(t => Filters.DEP_CODE.Any(x => x == t.DEPARTMENT_ID));
            //if (Filters.WORK_TYPE != null)
            //    Result = Result.Where(t => Filters.WORK_TYPE.Any(x => x == t.POSITION));
            //if (Filters.RANK != null)
            //    Result = Result.Where(t => Filters.RANK.Any(x => x == t.RANKNO));
            //if (!string.IsNullOrEmpty(Filters.TeacherName))
            //    Result = Result.Where(t => t.DEPARTMENT_ID.Contains(Filters.TeacherName));
            TotalResult = Result;
            base.DataFilter(PageSize, Page);
        }
    }

    /// <summary>
    /// 詳細資料
    /// </summary>
    public class UniversityDetail : BaseForm
    {
        public UniversityDetail()
            : base()
        {
            isAjaxResultForm = false;
            base.DisplayView = "UniversityDetail";
            base.ResultView = "";
            base.DisplayModel = "UniversityDetail";
        }

        public override void DataFilter(int PageSize, int Page)
        {
        }
    }
}