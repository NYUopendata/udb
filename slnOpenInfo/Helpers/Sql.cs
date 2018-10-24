using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using OpenData.Models;
using System.Data;

namespace OpenData.Helpers
{
    public class Sql
    {
        public DataTable openInfo(string str_Table)
        {
            string str_sqlGroup = "Year, University_Kind ,University_Type,University_ID,University_Name,Department_ID,Department_Name,System_Name,SEQ";
            string str_sqlOrderBy = "Year,University_Kind,University_Type,University_ID,Department_ID,SEQ";
            string str_sqlSelect = "";
            string str_sqlSelect_Overseas = "";
            string str_sqlSelect_HK = "";
            string str_Sql = "";

            if (str_Table.IndexOf("Stu") != -1)
            {
                if (str_Table == "Tbl_Student_01" || str_Table == "Tbl_Student_02" || str_Table == "Tbl_Student_03" || str_Table == "Tbl_Student_04")
                {
                    str_sqlSelect = str_sqlGroup + ",sum(Male) as Male, sum(Female)as Female,sum(Total_Count)as Total_Count";
                }
                if (str_Table == "Tbl_Student_05")
                {
                    str_sqlSelect_Overseas = "sum(Overseas_Male) as Overseas_Male, sum(Overseas_Female) as Overseas_Female,sum(Overseas_Total_Count) as Overseas_Total_Count";
                    str_sqlSelect_HK = "sum(HK_Male) as HK_Male, sum(HK_Female) as HK_Female,sum(HK_Total_Count) as HK_Total_Count";
                    str_sqlSelect = str_sqlGroup + "," + str_sqlSelect_Overseas + "," + str_sqlSelect_HK;
                }
                if (str_Table == "Tbl_Student_06")
                {
                    str_sqlSelect = str_sqlGroup + ",sum(China_Male) as China_Male, sum(China_Female)as China_Female,sum(China_Total_Count)as China_Total_Count";
                }

            }
            else if (str_Table.IndexOf("Sch") != -1)
            {

            }
            else if (str_Table.IndexOf("Fin") != -1)
            {

            }

            str_Sql = "select " + str_sqlSelect + " from " + str_Table + " group by " + str_sqlGroup + " order by " + str_sqlOrderBy;
                        
            DB db = new DB();

            //sql傳入obj_sql 處理對應語句           
            Sql obj_Sql = new Sql();
            //sql回傳table存入dtData
            DataTable dtDate= db.TableData(str_Sql).Tables[0];

            return dtDate;
        }

        public DataTable Get_TableData(string Table_Name,string Sql_Where,string Sql_OrderBy,string Sql_GroupBY)
        {
           
            string str_Sql = "select " + "*" + " from " + Table_Name + " group by " + Sql_GroupBY + " order by " + Sql_OrderBy;
                      

            DB db = new DB();

            //sql傳入obj_sql 處理對應語句           
            Sql obj_Sql = new Sql();
            //sql回傳table存入dtData
            DataTable dtDate = db.TableData(str_Sql).Tables[0];

            return dtDate;
        }

        public DataTable Get_TableData(string str_sql)
        {
            //string str_Sql = "select " + "*" + " from " + Table_Name + " group by " + Sql_GroupBY + " order by " + Sql_OrderBy;
            DB db = new DB();

            //sql傳入obj_sql 處理對應語句           
            Sql obj_Sql = new Sql();
            //sql回傳table存入dtData
            DataTable dtDate = db.TableData(str_sql).Tables[0];

            return dtDate;
        }

        public string RptName(string str_Table)
        {

            DB db = new DB();
            string str_Sql = "select * from Tbl_B_Rpt_List";
            string result = "表格名稱";
            string tableName = "";
            DataTable dtDate = db.TableData(str_Sql).Tables[0];
            foreach(DataRow dr in dtDate.Rows)
            {
                tableName = dr["RPT_ID"].ToString();
                if (str_Table == tableName)
                {
                    result = dr["RPT_Name"].ToString();
                    return result;
                }
            }
            return result;

        }

        public DataTable openInfoLinQ(string str_Table)
        {           

            ProjectEntities db = new ProjectEntities();
            DataTable dtData = new DataTable();

            ////-----------------------------STUDENT-----------------------------------///
            #region Student_01
            if (str_Table == "Tbl_Student_01")
            {
                IEnumerable<Tbl_Student_01> Student_01 = db.Student_01;
                Student_01 = (from P in Student_01
                              
                              group P by new
                              {
                                  P.Year,
                                  P.University_Kind,
                                  P.University_Type,
                                  P.University_ID,
                                  P.University_Name,
                                  P.Department_ID,
                                  P.Department_Name,
                                  P.System_Name,
                                  P.SEQ
                              } into X
                              select new
                              {
                                  Year = X.Key.Year,
                                  University_Kind = X.Key.University_Kind,
                                  University_Type = X.Key.University_Type,
                                  University_ID = X.Key.University_ID,
                                  University_Name = X.Key.University_Name,
                                  Department_ID = X.Key.Department_ID,
                                  Department_Name = X.Key.Department_Name,
                                  System_Name = X.Key.System_Name,
                                  Male = X.Sum(P => P.Male),
                                  Female = X.Sum(P => P.Female),
                                  Total_Count = X.Sum(P => P.Total_Count),
                                  SEQ = X.Key.SEQ
                                  
                              }).ToList().Select(X => new Tbl_Student_01
                              {
                                  Year = X.Year,
                                  University_Kind = X.University_Kind,
                                  University_Type = X.University_Type,
                                  University_ID = X.University_ID,
                                  University_Name = X.University_Name,
                                  Department_ID = X.Department_ID,
                                  Department_Name = X.Department_Name,
                                  System_Name = X.System_Name,
                                  Male = X.Male,
                                  Female = X.Female,
                                  Total_Count = X.Total_Count,
                                  SEQ = X.SEQ
                              }).OrderBy(P => P.Year)
                                   .ThenBy(P => P.University_Kind)
                                   .ThenBy(P => P.University_Type)
                                   .ThenBy(P => P.University_ID)
                                   .ThenBy(P => P.Department_ID)
                                   .ThenBy(P => P.SEQ);
                //Student_01 = (from A in db.Student_01
                //                  // where sCode == A.Code.ToString()
                //              select A);
                dtData = Student_01.AsDataTable();
            }
         
            #endregion
            #region Student_02
            if (str_Table== "Tbl_Student_02")
            {
                IEnumerable<Tbl_Student_02> Student_02 = db.Student_02;
                Student_02 = (from P in Student_02
                              group P by new { P.Year, P.University_Kind, P.University_Type, P.University_ID, P.University_Name, P.Department_ID, P.Department_Name, P.System_Name, P.SEQ } into X
                              select new
                              {
                                  Year = X.Key.Year,
                                  University_Kind = X.Key.University_Kind,
                                  University_Type = X.Key.University_Type,
                                  University_ID = X.Key.University_ID,
                                  University_Name = X.Key.University_Name,
                                  Department_ID = X.Key.Department_ID,
                                  Department_Name = X.Key.Department_Name,
                                  System_Name = X.Key.System_Name,
                                  Male = X.Sum(P => P.Male),
                                  Female = X.Sum(P => P.Female),
                                  Total_Count = X.Sum(P => P.Total_Count),
                                  SEQ = X.Key.SEQ
                              }).ToList().Select(X => new Tbl_Student_02
                              {
                                  Year = X.Year,
                                  University_Kind = X.University_Kind,
                                  University_Type = X.University_Type,
                                  University_ID = X.University_ID,
                                  University_Name = X.University_Name,
                                  Department_ID = X.Department_ID,
                                  Department_Name = X.Department_Name,
                                  System_Name = X.System_Name,
                                  Male = X.Male,
                                  Female = X.Female,
                                  Total_Count = X.Total_Count,
                                  SEQ = X.SEQ
                              }).OrderBy(P => P.Year)
                                  .ThenBy(P => P.University_Kind)
                                  .ThenBy(P => P.University_Type)
                                  .ThenBy(P => P.University_ID)
                                  .ThenBy(P => P.Department_ID)
                                  .ThenBy(P => P.SEQ);

                dtData = Student_02.AsDataTable();
            }
            #endregion
            #region Student_03
            if (str_Table == "Tbl_Student_03")
            {
                IEnumerable<Tbl_Student_03> Student_03 = db.Student_03;
                Student_03 = (from P in Student_03
                              group P by new { P.Year, P.University_Kind, P.University_Type, P.University_ID, P.University_Name, P.Department_ID, P.Department_Name, P.System_Name, P.SEQ } into X
                              select new
                              {
                                  Year = X.Key.Year,
                                  University_Kind = X.Key.University_Kind,
                                  University_Type = X.Key.University_Type,
                                  University_ID = X.Key.University_ID,
                                  University_Name = X.Key.University_Name,
                                  Department_ID = X.Key.Department_ID,
                                  Department_Name = X.Key.Department_Name,
                                  System_Name = X.Key.System_Name,
                                  Male = X.Sum(P => P.Male),
                                  Female = X.Sum(P => P.Female),
                                  Total_Count = X.Sum(P => P.Total_Count),
                                  SEQ = X.Key.SEQ
                              }).ToList().Select(X => new Tbl_Student_03
                              {
                                  Year = X.Year,
                                  University_Kind = X.University_Kind,
                                  University_Type = X.University_Type,
                                  University_ID = X.University_ID,
                                  University_Name = X.University_Name,
                                  Department_ID = X.Department_ID,
                                  Department_Name = X.Department_Name,
                                  System_Name = X.System_Name,
                                  Male = X.Male,
                                  Female = X.Female,
                                  Total_Count = X.Total_Count,
                                  SEQ = X.SEQ
                              }).OrderBy(P => P.Year)
                              .ThenBy(P => P.University_Kind)
                              .ThenBy(P => P.University_Type)
                              .ThenBy(P => P.University_ID)
                              .ThenBy(P => P.Department_ID)
                              .ThenBy(P => P.SEQ);
                dtData = Student_03.AsDataTable();
            }
            #endregion
            #region Student_04
            if (str_Table == "Tbl_Student_04")
            {
                IEnumerable<Tbl_Student_04> Student_04 = db.Student_04;
                Student_04 = (from P in Student_04
                              group P by new { P.Year, P.University_Kind, P.University_Type, P.University_ID, P.University_Name, P.Department_ID, P.Department_Name, P.System_Name, P.SEQ } into X
                              select new
                              {
                                  Year = X.Key.Year,
                                  University_Kind = X.Key.University_Kind,
                                  University_Type = X.Key.University_Type,
                                  University_ID = X.Key.University_ID,
                                  University_Name = X.Key.University_Name,
                                  Department_ID = X.Key.Department_ID,
                                  Department_Name = X.Key.Department_Name,
                                  System_Name = X.Key.System_Name,
                                  Male = X.Sum(P => P.Male),
                                  Female = X.Sum(P => P.Female),
                                  Total_Count = X.Sum(P => P.Total_Count),
                                  SEQ = X.Key.SEQ
                              }).ToList().Select(X => new Tbl_Student_04
                              {
                                  Year = X.Year,
                                  University_Kind = X.University_Kind,
                                  University_Type = X.University_Type,
                                  University_ID = X.University_ID,
                                  University_Name = X.University_Name,
                                  Department_ID = X.Department_ID,
                                  Department_Name = X.Department_Name,
                                  System_Name = X.System_Name,
                                  Male = X.Male,
                                  Female = X.Female,
                                  Total_Count = X.Total_Count,
                                  SEQ = X.SEQ
                              }).OrderBy(P => P.Year)
                              .ThenBy(P => P.University_Kind)
                              .ThenBy(P => P.University_Type)
                              .ThenBy(P => P.University_ID)
                              .ThenBy(P => P.Department_ID)
                              .ThenBy(P => P.SEQ);
                dtData = Student_04.AsDataTable();
            }
            #endregion
            #region Student_05
            if (str_Table == "Tbl_Student_05")
            {
                IEnumerable<Tbl_Student_05> Student_05 = db.Student_05;

                Student_05 = (from P in Student_05
                              group P by new { P.Year, P.University_Kind, P.University_Type, P.University_ID, P.University_Name, P.Department_ID, P.Department_Name, P.System_Name, P.SEQ } into X
                              select new
                              {
                                  Year = X.Key.Year,
                                  University_Kind = X.Key.University_Kind,
                                  University_Type = X.Key.University_Type,
                                  University_ID = X.Key.University_ID,
                                  University_Name = X.Key.University_Name,
                                  Department_ID = X.Key.Department_ID,
                                  Department_Name = X.Key.Department_Name,
                                  System_Name = X.Key.System_Name,
                                  Overseas_Male = X.Sum(P => P.Overseas_Male),
                                  Overseas_Female = X.Sum(P => P.Overseas_Female),
                                  Overseas_Total_Count = X.Sum(P => P.Overseas_Total_Count),
                                  HK_Male = X.Sum(P => P.HK_Male),
                                  HK_Female = X.Sum(P => P.HK_Female),
                                  HK_Total_Count = X.Sum(P => P.HK_Total_Count),
                                  SEQ = X.Key.SEQ
                              }).ToList().Select(X => new Tbl_Student_05
                              {
                                  Year = X.Year,
                                  University_Kind = X.University_Kind,
                                  University_Type = X.University_Type,
                                  University_ID = X.University_ID,
                                  University_Name = X.University_Name,
                                  Department_ID = X.Department_ID,
                                  Department_Name = X.Department_Name,
                                  System_Name = X.System_Name,
                                  Overseas_Male = X.Overseas_Male,
                                  Overseas_Female = X.Overseas_Female,
                                  Overseas_Total_Count = X.Overseas_Total_Count,
                                  HK_Male = X.HK_Male,
                                  HK_Female = X.HK_Female,
                                  HK_Total_Count = X.HK_Total_Count,
                                  SEQ = X.SEQ
                              }).OrderBy(P => P.Year)
                              .ThenBy(P => P.University_Kind)
                              .ThenBy(P => P.University_Type)
                              .ThenBy(P => P.University_ID)
                              .ThenBy(P => P.Department_ID)
                              .ThenBy(P => P.SEQ);

                dtData = Student_05.AsDataTable();
            }
            #endregion
            #region Student_06
            if (str_Table == "Tbl_Student_06")
            {
                IEnumerable<Tbl_Student_06> Student_06 = db.Student_06;
                Student_06 = (from P in Student_06
                              group P by new { P.Year, P.University_Kind, P.University_Type, P.University_ID, P.University_Name, P.Department_ID, P.Department_Name, P.System_Name, P.SEQ } into X
                              select new
                              {
                                  Year = X.Key.Year,
                                  University_Kind = X.Key.University_Kind,
                                  University_Type = X.Key.University_Type,
                                  University_ID = X.Key.University_ID,
                                  University_Name = X.Key.University_Name,
                                  Department_ID = X.Key.Department_ID,
                                  Department_Name = X.Key.Department_Name,
                                  System_Name = X.Key.System_Name,
                                  China_Male = X.Sum(P => P.China_Male),
                                  China_Female = X.Sum(P => P.China_Female),
                                  China_Total_Count = X.Sum(P => P.China_Total_Count),
                                  SEQ = X.Key.SEQ
                              }).ToList().Select(X => new Tbl_Student_06
                              {
                                  Year = X.Year,
                                  University_Kind = X.University_Kind,
                                  University_Type = X.University_Type,
                                  University_ID = X.University_ID,
                                  University_Name = X.University_Name,
                                  Department_ID = X.Department_ID,
                                  Department_Name = X.Department_Name,
                                  System_Name = X.System_Name,
                                  China_Male = X.China_Male,
                                  China_Female = X.China_Female,
                                  China_Total_Count = X.China_Total_Count,
                                  SEQ = X.SEQ
                              }).OrderBy(P => P.Year)
                              .ThenBy(P => P.University_Kind)
                              .ThenBy(P => P.University_Type)
                              .ThenBy(P => P.University_ID)
                              .ThenBy(P => P.Department_ID)
                              .ThenBy(P => P.SEQ);

                dtData = Student_06.AsDataTable();
            }
            #endregion
            #region Student_07
            if (str_Table == "Tbl_Student_07")
            {
                IEnumerable<Tbl_Student_07> Student_07 = db.Student_07;
                Student_07 = (from A in db.Student_07
                              join B in db.Tbl_B_Uni_Name
                                on A.University_ID equals B.Old_Uni_ID
                              //where sYear.Contains(A.Year.ToString())
                              //    & sUniversity_ID.Contains(B.New_Uni_ID)
                              //    & sDepartment_Name.Contains(A.Department_Name)
                              //    & A.Total_Count > 0
                              select A
                               ).OrderBy(P => P.Year)
                                .ThenBy(P => P.Semester)
                                .ThenBy(P => P.University_Kind)
                                .ThenBy(P => P.University_Type)
                                .ThenBy(P => P.University_ID)
                                .ThenBy(P => P.Department_ID)
                                .ThenBy(P => P.SEQ)
                                .ThenBy(P => P.Area);
                dtData = Student_07.AsDataTable();
            }
            #endregion
            #region Student_08
            if (str_Table == "Tbl_Student_08")
            {
                IEnumerable<Tbl_Student_08> Student_08 = db.Student_08;
                Student_08 = (from A in db.Student_08
                              join B in db.Tbl_B_Uni_Name
                                on A.University_ID equals B.Old_Uni_ID
                              //where sYear.Contains(A.Year.ToString())
                              //    & sUniversity_ID.Contains(B.New_Uni_ID)
                              //    & sDepartment_Name.Contains(A.Department_Name)
                              select A
                          ).OrderBy(P => P.Year)
                           .ThenBy(P => P.Semester)
                           .ThenBy(P => P.University_Kind)
                           .ThenBy(P => P.University_Type)
                           .ThenBy(P => P.University_ID)
                           .ThenBy(P => P.Department_ID)
                           .ThenBy(P => P.SEQ);
                dtData = Student_08.AsDataTable();
            }
            #endregion
            #region Student_09
            if (str_Table == "Tbl_Student_09")
            {
                IEnumerable<Tbl_Student_09> Student_09 = db.Student_09;               
                    Student_09 = (from A in db.Student_09
                                  join B in db.Tbl_B_Uni_Name
                                    on A.University_ID equals B.Old_Uni_ID
                                  //where sYear.Contains(A.Year.ToString())
                                  //    & sUniversity_ID.Contains(B.New_Uni_ID)
                                  //    & sDepartment_Name.Contains(A.Department_Name)
                                  select A
                         ).OrderBy(P => P.Year)
                          .ThenBy(P => P.Semester)
                          .ThenBy(P => P.University_Kind)
                          .ThenBy(P => P.University_Type)
                          .ThenBy(P => P.University_ID)
                          .ThenBy(P => P.Department_ID)
                          .ThenBy(P => P.SEQ);
                    dtData = Student_09.AsDataTable();
            }
            #endregion
            #region Student_10
            if (str_Table == "Tbl_Student_10")
            {
                IEnumerable<Tbl_Student_10> Student_10 = db.Student_10;
                Student_10 = (from A in db.Student_10
                              join B in db.Tbl_B_Uni_Name
                                on A.University_ID equals B.Old_Uni_ID
                              //where sYear.Contains(A.Year.ToString())
                              //    & sUniversity_ID.Contains(B.New_Uni_ID)
                              //    & sDepartment_Name.Contains(A.Department_Name)
                              select A
                                    ).OrderBy(P => P.Year)
                                     .ThenBy(P => P.Semester)
                                     .ThenBy(P => P.University_Kind)
                                     .ThenBy(P => P.University_Type)
                                     .ThenBy(P => P.University_ID)
                                     .ThenBy(P => P.Department_ID)
                                     .ThenBy(P => P.SEQ);
                dtData = Student_10.AsDataTable();
            }
            #endregion
            #region Student_11
            if (str_Table == "Tbl_Student_11")
            {
                IEnumerable<Tbl_Student_11> Student_11 = db.Student_11;
                Student_11 = (from A in db.Student_11
                              join B in db.Tbl_B_Uni_Name
                                on A.University_ID equals B.Old_Uni_ID
                              //where sYear.Contains(A.Year.ToString())
                              //    & sUniversity_ID.Contains(B.New_Uni_ID)
                              select A
                                 ).OrderBy(P => P.Year)
                                  .ThenBy(P => P.University_Kind)
                                  .ThenBy(P => P.University_Type)
                                  .ThenBy(P => P.University_ID);
                dtData = Student_11.AsDataTable();
            }
            #endregion
            #region Student_12
            if (str_Table == "Tbl_Student_12")
            {
                IEnumerable<Tbl_Student_12> Student_12 = db.Student_12;
                Student_12 = (from A in db.Student_12
                              join B in db.Tbl_B_Uni_Name
                                on A.University_ID equals B.Old_Uni_ID
                              //where sYear.Contains(A.Year.ToString())
                              //    & sUniversity_ID.Contains(B.New_Uni_ID)
                              select A
                                   ).OrderBy(P => P.Year)
                                    .ThenBy(P => P.University_Kind)
                                    .ThenBy(P => P.University_Type)
                                    .ThenBy(P => P.University_ID);
                dtData = Student_12.AsDataTable();
            }
            #endregion
            #region Student_13
            if (str_Table == "Tbl_Student_13")
            {
                IEnumerable<Tbl_Student_13> Student_13 = db.Student_13;
                Student_13 = (from A in db.Student_13
                              join B in db.Tbl_B_Uni_Name
                                on A.University_ID equals B.Old_Uni_ID
                              //where sYear.Contains(A.Year.ToString())
                              //    & sUniversity_ID.Contains(B.New_Uni_ID)
                              select A
                                               ).OrderBy(P => P.Year)
                                                .ThenBy(P => P.University_Kind)
                                                .ThenBy(P => P.University_Type)
                                                .ThenBy(P => P.University_ID);
                dtData = Student_13.AsDataTable();
            }
            #endregion
            #region Student_14
            if (str_Table == "Tbl_Student_14")
            {
                IEnumerable<Tbl_Student_14> Student_14 = db.Student_14;
                Student_14 = (from A in db.Student_14
                              join B in db.Tbl_B_Uni_Name
                                on A.University_ID equals B.Old_Uni_ID
                              //where sYear.Contains(A.Year.ToString())
                              //    & sUniversity_ID.Contains(B.New_Uni_ID)
                              select A
                                  ).OrderBy(P => P.Year)
                                   .ThenBy(P => P.University_Kind)
                                   .ThenBy(P => P.University_Type)
                                   .ThenBy(P => P.University_ID);
                dtData = Student_14.AsDataTable();
            }
            #endregion
            #region Student_15_1
            if (str_Table == "Tbl_Student_15_1")
            {
                IEnumerable<Tbl_Student_15_1> Student_15_1 = db.Student_15_1;
                Student_15_1 = (from A in db.Student_15_1
                                join B in db.Tbl_B_Uni_Name
                                  on A.University_ID equals B.Old_Uni_ID
                                //where sYear.Contains(A.Year.ToString())
                                //    & sUniversity_ID.Contains(B.New_Uni_ID)
                                //    & sDepartment_Name.Contains(A.Department_Name)
                                select A
                               ).OrderBy(P => P.Year)
                                .ThenBy(P => P.University_Kind)
                                .ThenBy(P => P.University_Type)
                                .ThenBy(P => P.University_ID)
                                .ThenBy(P => P.Department_ID);
                dtData = Student_15_1.AsDataTable();
            }
            #endregion
            #region Student_15_2
            if (str_Table == "Tbl_Student_15_2")
            {
                IEnumerable<Tbl_Student_15_2> Student_15_2 = db.Student_15_2;
                Student_15_2 = (from A in db.Student_15_2
                                join B in db.Tbl_B_Uni_Name
                                  on A.University_ID equals B.Old_Uni_ID
                                //where (sYear.Contains(A.Year.ToString()) || A.Year == iMaxYear)
                                //    & sUniversity_ID.Contains(B.New_Uni_ID)
                                select A
                                ).OrderBy(P => P.University_Kind)
                                 .ThenBy(P => P.University_Type)
                                 .ThenBy(P => P.University_ID)
                                 .ThenByDescending(P => P.Year);
                dtData = Student_15_2.AsDataTable();
            }
            #endregion
            #region Student_16
            if (str_Table == "Tbl_Student_16")
            {
                IEnumerable<Tbl_Student_16> Student_16 = db.Student_16;
                Student_16 = (from A in db.Student_16
                              join B in db.Tbl_B_Uni_Name
                                on A.University_ID equals B.Old_Uni_ID
                              //where sYear.Contains(A.Year.ToString())
                              //    & sUniversity_ID.Contains(B.New_Uni_ID)
                              //    & sDepartment_Name.Contains(A.Department_Name)
                              select A
                                ).OrderBy(P => P.Year)
                                .ThenBy(P => P.University_Kind)
                                .ThenBy(P => P.University_Type)
                                .ThenBy(P => P.University_ID)
                                .ThenBy(P => P.Department_ID);
                dtData = Student_16.AsDataTable();
            }
            #endregion
            #region Student_17
            if (str_Table == "Tbl_Student_17")
            {
                IEnumerable<Tbl_Student_17> Student_17 = db.Student_17;
                Student_17 = (from P in Student_17
                              group P by new { P.Year, P.University_Kind, P.University_Type, P.University_ID, P.University_Name, P.Department_ID, P.Department_Name, P.System_Name, P.SEQ } into X
                              select new
                              {
                                  Year = X.Key.Year,
                                  University_Kind = X.Key.University_Kind,
                                  University_Type = X.Key.University_Type,
                                  University_ID = X.Key.University_ID,
                                  University_Name = X.Key.University_Name,
                                  Department_ID = X.Key.Department_ID,
                                  Department_Name = X.Key.Department_Name,
                                  System_Name = X.Key.System_Name,
                                  Percent = X.Sum(P => P.Percent),
                                  SEQ = X.Key.SEQ
                              }).ToList().Select(X => new Tbl_Student_17
                              {
                                  Year = X.Year,
                                  University_Kind = X.University_Kind,
                                  University_Type = X.University_Type,
                                  University_ID = X.University_ID,
                                  University_Name = X.University_Name,
                                  Department_ID = X.Department_ID,
                                  Department_Name = X.Department_Name,
                                  System_Name = X.System_Name,
                                  Percent = X.Percent,
                                  SEQ = X.SEQ
                              }).OrderBy(P => P.Year)
                                 .ThenBy(P => P.University_Kind)
                                 .ThenBy(P => P.University_Type)
                                 .ThenBy(P => P.University_ID)
                                 .ThenBy(P => P.Department_ID)
                                 .ThenBy(P => P.SEQ);
                dtData = Student_17.AsDataTable();
            }
            #endregion
            #region Student_17_1
            if (str_Table == "Tbl_Student_17_1")
            {
                IEnumerable<Tbl_Student_17_1> Student_17_1 = db.Student_17_1;
                Student_17_1 = (from A in db.Student_17_1
                                join B in db.Tbl_B_Uni_Name
                                  on A.University_ID equals B.Old_Uni_ID
                                //where sYear.Contains(A.Year.ToString())
                                //    & sUniversity_ID.Contains(B.New_Uni_ID)
                                //    & sDepartment_Name.Contains(A.Department_Name)
                                //    & sStu17_Static_DNS.Contains(A.Static_DNS)
                                //    & sStu17_System_Name.Contains(A.Static_Level)
                                select A)
                                   .OrderBy(P => P.Year)
                                   .ThenBy(P => P.University_Kind)
                                   .ThenBy(P => P.University_Type)
                                   .ThenBy(P => P.University_ID)
                                   .ThenBy(P => P.SEQ)
                                   .ThenBy(P => P.Department_ID);
                dtData = Student_17_1.AsDataTable();
            }
            #endregion
            #region Student_17_2
            if (str_Table == "Tbl_Student_17_2")
            {
                IEnumerable<Tbl_Student_17_2> Student_17_2 = db.Student_17_2;
                Student_17_2 = (from A in db.Student_17_2
                                join B in db.Tbl_B_Uni_Name
                                  on A.University_ID equals B.Old_Uni_ID
                                //where sYear.Contains(A.Year.ToString())
                                //    & sUniversity_ID.Contains(B.New_Uni_ID)
                                //    & sStu17_Static_DNS.Contains(A.Static_DNS)
                                //    & sStu17_System_Name.Contains(A.Static_Level)
                                select A)
                                   .OrderBy(P => P.Year)
                                   .ThenBy(P => P.University_Kind)
                                   .ThenBy(P => P.University_Type)
                                   .ThenBy(P => P.University_ID)
                                   .ThenBy(P => P.SEQ);
                dtData = Student_17_2.AsDataTable();
            }
            #endregion
            //19無範本檔
            //#region Student_19_2
            //if (str_Table == "Tbl_Student_19")
            //{
            //    IEnumerable<Tbl_Student_19_2> Student_19_2 = db.Student_19_2;

            //    Student_19_2 = (from A in db.Student_19_2
            //                    join B in db.Tbl_B_Uni_Name
            //                      on A.University_ID equals B.Old_Uni_ID
            //                    //where sYear.Contains(A.Year.ToString())
            //                    //    & sUniversity_ID.Contains(B.New_Uni_ID)
            //                    select A
            //                   ).OrderBy(P => P.Year)
            //                    .ThenBy(P => P.Salary_Year)
            //                    .ThenBy(P => P.University_Kind)
            //                    .ThenBy(P => P.University_Type)
            //                    .ThenBy(P => P.University_ID)
            //                    .ThenBy(P => P.Grade_ID)
            //                    .ThenBy(P => P.System_ID);
            //    dtData = Student_19_2.AsDataTable();
            //}
            //#endregion

            ////------------------------------SCHOOL----------------------------------///
            #region School_01
            if (str_Table == "Tbl_School_01")
            {
                IEnumerable<Tbl_School_01> School_01 = db.School_01;

                School_01 = (from A in db.School_01
                             join B in db.Tbl_B_Uni_Name
                               on A.University_ID equals B.Old_Uni_ID
                             //where sYear.Contains(A.Year.ToString())
                             //    & sUniversity_ID.Contains(B.New_Uni_ID)
                             select A
                             ).OrderBy(P => P.Year)
                                 .ThenBy(P => P.University_Kind)
                                 .ThenBy(P => P.University_Type)
                                 .ThenBy(P => P.University_ID);
                dtData = School_01.AsDataTable();
            }
            #endregion
            #region School_02
            if (str_Table == "Tbl_School_02")
            {
                IEnumerable<Tbl_School_02> School_02 = db.School_02;

                School_02 = (from A in db.School_02
                             join B in db.Tbl_B_Uni_Name
                               on A.University_ID equals B.Old_Uni_ID
                             //where sYear.Contains(A.Year.ToString())
                             //    & sUniversity_ID.Contains(B.New_Uni_ID)
                             select A
                                ).OrderBy(P => P.Year)
                                 .ThenBy(P => P.University_Kind)
                                 .ThenBy(P => P.University_Type)
                                 .ThenBy(P => P.University_ID);
                dtData = School_02.AsDataTable();
            }
            #endregion
            #region School_03
            if (str_Table == "Tbl_School_03")
            {
                IEnumerable<Tbl_School_03> School_03 = db.School_03;

                School_03 = (from A in db.School_03
                             join B in db.Tbl_B_Uni_Name
                               on A.University_ID equals B.Old_Uni_ID
                             //where sYear.Contains(A.Year.ToString())
                             //    & sUniversity_ID.Contains(B.New_Uni_ID)
                             select A
                               ).OrderBy(P => P.Year)
                                .ThenBy(P => P.University_Kind)
                                .ThenBy(P => P.University_Type)
                                .ThenBy(P => P.University_ID);
                dtData = School_03.AsDataTable();
            }
            #endregion
            #region School_04
            if (str_Table == "Tbl_School_04")
            {
                IEnumerable<Tbl_School_04> School_04 = db.School_04;

                School_04 = (from A in db.School_04
                             join B in db.Tbl_B_Uni_Name
                               on A.University_ID equals B.Old_Uni_ID
                             //where sYear.Contains(A.Year.ToString())
                             //    & sUniversity_ID.Contains(B.New_Uni_ID)
                             select A
                                ).OrderBy(P => P.Year)
                                 .ThenBy(P => P.Semester)
                                 .ThenBy(P => P.University_Kind)
                                 .ThenBy(P => P.University_Type)
                                 .ThenBy(P => P.University_ID);
                dtData = School_04.AsDataTable();
            }
            #endregion
            #region School_05
            if (str_Table == "Tbl_School_05")
            {
                IEnumerable<Tbl_School_05> School_05 = db.School_05;

                School_05 = (from P in School_05
                             group P by new { P.Year, P.Semester, P.University_Kind, P.University_Type, P.University_ID, P.University_Name, P.System_Name, P.SEQ } into X
                             select new
                             {
                                 Year = X.Key.Year,
                                 Semester = X.Key.Semester,
                                 University_Kind = X.Key.University_Kind,
                                 University_Type = X.Key.University_Type,
                                 University_ID = X.Key.University_ID,
                                 University_Name = X.Key.University_Name,
                                 System_Name = X.Key.System_Name,
                                 Student_Total = X.Sum(P => P.Student_Total),
                                 REST_NEW_Male = X.Sum(P => P.REST_NEW_Male),
                                 REST_NEW_Female = X.Sum(P => P.REST_NEW_Female),
                                 REST_NEW_Total = X.Sum(P => P.REST_NEW_Total),
                                 REST_END_Male = X.Sum(P => P.REST_END_Male),
                                 REST_END_Female = X.Sum(P => P.REST_END_Female),
                                 REST_END_Total = X.Sum(P => P.REST_END_Total),
                                 SEQ = X.Key.SEQ
                             }).ToList().Select(X => new Tbl_School_05
                             {
                                 Year = X.Year,
                                 Semester = X.Semester,
                                 University_Kind = X.University_Kind,
                                 University_Type = X.University_Type,
                                 University_ID = X.University_ID,
                                 University_Name = X.University_Name,
                                 System_Name = X.System_Name,
                                 Student_Total = X.Student_Total,
                                 REST_NEW_Male = X.REST_NEW_Male,
                                 REST_NEW_Female = X.REST_NEW_Female,
                                 REST_NEW_Total = X.REST_NEW_Total,
                                 NEW_PERCENT = X.REST_NEW_Total.ToString() == "0" || X.Student_Total.ToString() == "0" ? 0 : Math.Round((decimal.Parse(X.REST_NEW_Total.ToString()) / decimal.Parse(X.Student_Total.ToString())) * 100, 2),
                                 REST_END_Male = X.REST_END_Male,
                                 REST_END_Female = X.REST_END_Female,
                                 REST_END_Total = X.REST_END_Total,
                                 END_PERCENT = X.REST_END_Total.ToString() == "0" || X.Student_Total.ToString() == "0" ? 0 : Math.Round((decimal.Parse(X.REST_END_Total.ToString()) / decimal.Parse(X.Student_Total.ToString())) * 100, 2),
                                 SEQ = X.SEQ

                             }).OrderBy(P => P.Year)
                                 .ThenBy(P => P.Semester)
                                 .ThenBy(P => P.University_Kind)
                                 .ThenBy(P => P.University_Type)
                                 .ThenBy(P => P.University_ID)
                                 .ThenBy(P => P.SEQ);
                dtData = School_05.AsDataTable();
            }
            #endregion
            #region School_06
            if (str_Table == "Tbl_School_06")
            {
                IEnumerable<Tbl_School_06> School_06 = db.School_06;

                School_06 = (from P in School_06
                             group P by new { P.Year, P.Semester, P.University_Kind, P.University_Type, P.University_ID, P.University_Name, P.System_Name, P.SEQ } into X
                             select new
                             {
                                 Year = X.Key.Year,
                                 Semester = X.Key.Semester,
                                 University_Kind = X.Key.University_Kind,
                                 University_Type = X.Key.University_Type,
                                 University_ID = X.Key.University_ID,
                                 University_Name = X.Key.University_Name,
                                 System_Name = X.Key.System_Name,
                                 Student_Total = X.Sum(P => P.Student_Total),
                                 LEAVE_Male = X.Sum(P => P.LEAVE_Male),
                                 LEAVE_Female = X.Sum(P => P.LEAVE_Female),
                                 LEAVE_Total = X.Sum(P => P.LEAVE_Total),
                                 SEQ = X.Key.SEQ
                             }).ToList().Select(X => new Tbl_School_06
                             {
                                 Year = X.Year,
                                 Semester = X.Semester,
                                 University_Kind = X.University_Kind,
                                 University_Type = X.University_Type,
                                 University_ID = X.University_ID,
                                 University_Name = X.University_Name,
                                 System_Name = X.System_Name,
                                 Student_Total = X.Student_Total,
                                 LEAVE_Male = X.LEAVE_Male,
                                 LEAVE_Female = X.LEAVE_Female,
                                 LEAVE_Total = X.LEAVE_Total,

                                 Percent = X.LEAVE_Total.ToString() == "0" || X.Student_Total.ToString() == "0" ? 0 : Math.Round((decimal.Parse(X.LEAVE_Total.ToString()) / decimal.Parse(X.Student_Total.ToString())) * 100, 2),
                                 SEQ = X.SEQ
                             }).OrderBy(P => P.Year)
                                  .ThenBy(P => P.Semester)
                                  .ThenBy(P => P.University_Kind)
                                  .ThenBy(P => P.University_Type)
                                  .ThenBy(P => P.University_ID)
                                  .ThenBy(P => P.SEQ);
                dtData = School_06.AsDataTable();
            }
            #endregion

            ////------------------------------Finance----------------------------------///
            #region Finance_02_1
            if (str_Table == "Tbl_Finance_02_1")
            {
                IEnumerable<Tbl_Finance_02_1> Finance_02_1 = db.Finance_02_1;

                Finance_02_1 = (from A in db.Finance_02_1
                                join B in db.Tbl_B_Uni_Name
                                  on A.University_ID equals B.Old_Uni_ID
                                //where sYear.Contains(A.Year.ToString())
                                //    & sUniversity_ID.Contains(B.New_Uni_ID)
                                select A
                                   ).OrderBy(P => P.Year)
                                    .ThenBy(P => P.University_Kind)
                                    .ThenBy(P => P.University_Type)
                                    .ThenBy(P => P.University_ID);
                dtData = Finance_02_1.AsDataTable();
            }
            #endregion
            #region Finance_02_2_1
            if (str_Table == "Tbl_Finance_02_2_1")
            {
                IEnumerable<Tbl_Finance_02_2_1> Finance_02_2_1 = db.Finance_02_2_1;

                Finance_02_2_1 = (from A in db.Finance_02_2_1
                                  join B in db.Tbl_B_Uni_Name
                                    on A.University_ID equals B.Old_Uni_ID
                                  //where sYear.Contains(A.Year.ToString())
                                  //    & sUniversity_ID.Contains(B.New_Uni_ID)
                                  select A
                            ).OrderBy(P => P.Year)
                             .ThenBy(P => P.University_Kind)
                             .ThenBy(P => P.University_Type)
                             .ThenBy(P => P.University_ID);
                dtData = Finance_02_2_1.AsDataTable();
            }
            #endregion
            #region Finance_02_2_2
            if (str_Table == "Tbl_Finance_02_2_2")
            {
                IEnumerable<Tbl_Finance_02_2_2> Finance_02_2_2 = db.Finance_02_2_2;

                Finance_02_2_2 = (from A in db.Finance_02_2_2
                                  join B in db.Tbl_B_Uni_Name
                                    on A.University_ID equals B.Old_Uni_ID
                                  //where sYear.Contains(A.Year.ToString())
                                  //    & sUniversity_ID.Contains(B.New_Uni_ID)
                                  select A
                                   ).OrderBy(P => P.Year)
                                    .ThenBy(P => P.University_Kind)
                                    .ThenBy(P => P.University_Type)
                                    .ThenBy(P => P.University_ID);
                dtData = Finance_02_2_2.AsDataTable();
            }
            #endregion
            #region Finance_02_2_3
            if (str_Table == "Tbl_Finance_02_2_3")
            {
                IEnumerable<Tbl_Finance_02_2_3> Finance_02_2_3 = db.Finance_02_2_3;

                Finance_02_2_3 = (from A in db.Finance_02_2_3
                                  join B in db.Tbl_B_Uni_Name
                                    on A.University_ID equals B.Old_Uni_ID
                                  //where sYear.Contains(A.Year.ToString())
                                  //    & sUniversity_ID.Contains(B.New_Uni_ID)
                                  select A
                                    ).OrderBy(P => P.Year)
                                     .ThenBy(P => P.University_Kind)
                                     .ThenBy(P => P.University_Type)
                                     .ThenBy(P => P.University_ID);
                dtData = Finance_02_2_3.AsDataTable();
            }
            #endregion
            #region Finance_02_2_4
            if (str_Table == "Tbl_Finance_02_2_4")
            {
                IEnumerable<Tbl_Finance_02_2_4> Finance_02_2_4 = db.Finance_02_2_4;
                Finance_02_2_4 = (from A in db.Finance_02_2_4
                                  join B in db.Tbl_B_Uni_Name
                                    on A.University_ID equals B.Old_Uni_ID
                                  //where sYear.Contains(A.Year.ToString())
                                  //    & sUniversity_ID.Contains(B.New_Uni_ID)
                                  select A
                                                  ).OrderBy(P => P.Year)
                                                   .ThenBy(P => P.University_Kind)
                                                   .ThenBy(P => P.University_Type)
                                                   .ThenBy(P => P.University_ID);
                dtData = Finance_02_2_4.AsDataTable();
            }
            #endregion
            #region Finance_04_1_1
            if (str_Table == "Tbl_Finance_04_1_1")
            {
                IEnumerable<Tbl_Finance_04_1_1> Finance_04_1_1 = db.Finance_04_1_1;
                Finance_04_1_1 = (from A in db.Finance_04_1_1
                                  join B in db.Tbl_B_Uni_Name
                                    on A.University_ID equals B.Old_Uni_ID
                                  //where sYear.Contains(A.Year.ToString())
                                  //    & sUniversity_ID.Contains(B.New_Uni_ID)
                                  select A
                                      ).OrderBy(P => P.Year)
                                       .ThenBy(P => P.University_Kind)
                                       .ThenBy(P => P.University_Type)
                                       .ThenBy(P => P.University_ID);
                dtData = Finance_04_1_1.AsDataTable();
            }
            #endregion
            #region Finance_04_1_2
            if (str_Table == "Tbl_Finance_04_1_2")
            {
                IEnumerable<Tbl_Finance_04_1_2> Finance_04_1_2 = db.Finance_04_1_2;
                Finance_04_1_2 = (from A in db.Finance_04_1_2
                                  join B in db.Tbl_B_Uni_Name
                                    on A.University_ID equals B.Old_Uni_ID
                                  //where sYear.Contains(A.Year.ToString())
                                  //    & sUniversity_ID.Contains(B.New_Uni_ID)
                                  select A
                                         ).OrderBy(P => P.Year)
                                          .ThenBy(P => P.University_Kind)
                                          .ThenBy(P => P.University_Type)
                                          .ThenBy(P => P.University_ID);
                dtData = Finance_04_1_2.AsDataTable();
            }
            #endregion
            #region Finance_04_2_1
            if (str_Table == "Tbl_Finance_04_2_1")
            {
                IEnumerable<Tbl_Finance_04_2_1> Finance_04_2_1 = db.Finance_04_2_1;
                Finance_04_2_1 = (from A in db.Finance_04_2_1
                                  join B in db.Tbl_B_Uni_Name
                                    on A.University_ID equals B.Old_Uni_ID
                                  //where sYear.Contains(A.Year.ToString())
                                  //    & sUniversity_ID.Contains(B.New_Uni_ID)
                                  select A
                                        ).OrderBy(P => P.Year)
                                         .ThenBy(P => P.University_Kind)
                                         .ThenBy(P => P.University_Type)
                                         .ThenBy(P => P.University_ID);
                dtData = Finance_04_2_1.AsDataTable();
            }
            #endregion
            #region Finance_04_2_2
            if (str_Table == "Tbl_Finance_04_2_2")
            {
                IEnumerable<Tbl_Finance_04_2_2> Finance_04_2_2 = db.Finance_04_2_2;
                Finance_04_2_2 = (from A in db.Finance_04_2_2
                                  join B in db.Tbl_B_Uni_Name
                                    on A.University_ID equals B.Old_Uni_ID
                                  //where sYear.Contains(A.Year.ToString())
                                  //    & sUniversity_ID.Contains(B.New_Uni_ID)
                                  select A
                                        ).OrderBy(P => P.Year)
                                         .ThenBy(P => P.University_Kind)
                                         .ThenBy(P => P.University_Type)
                                         .ThenBy(P => P.University_ID);
                dtData = Finance_04_2_2.AsDataTable();
            }
            #endregion

            //#region Student_03
            //if (str_Table == "Tbl_Student_03")
            //{
            //    IEnumerable<Tbl_Student_03> Student_03 = db.Student_03;
            //    dtData = Student_03.AsDataTable();
            //}
            //#endregion

            //var list =new List<string>() { Student_01,Student_02}
            //Student_02.Where(U => U.Year == Year)
            // Student_01.AsDataTable();


            return dtData;
        }
    }
}