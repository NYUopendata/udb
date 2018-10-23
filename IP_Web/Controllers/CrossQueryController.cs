using IP_Web.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Web.Mvc;

namespace IP_Web.Controllers
{
    [CheckSessionFilterAttribute]
    [CreateMenu]
    public class CrossQueryController : BaseController
    {
        //
        // GET: /CrossQuery/
        //ConnDB objConn = new ConnDB();

        public ActionResult Index()
        {
            return View();
        }

        //預覽功能
        public ActionResult PreView(string[] Student, string[] Teacher)
        {
            DataSet AllTable = new DataSet();

            DbTable YearSemesterClass = new DbTable("YearSemester");
            AllTable.Tables.Add(YearSemesterClass.dbTable);

            DbTable UNIVERSITY = new DbTable("UNIVERSITY");
            AllTable.Tables.Add(UNIVERSITY.dbTable);

            if (Student != null && Student[0] != "")
            {
                for (int i = 0; i < Student.Length; i++)
                {
                    DbTable StudentClass = new DbTable(Student[i]);
                    AllTable.Tables.Add(StudentClass.dbTable);
                }
            }
            if (Teacher != null && Teacher[0] != "")
            {
                for (int i = 0; i < Teacher.Length; i++)
                {
                    DbTable TeacherClass = new DbTable(Teacher[i]);
                    AllTable.Tables.Add(TeacherClass.dbTable);
                }
            }

            DataTable allDataTable = ArrangeAllDataTable(AllTable);
            CrossQueryModels Model = new CrossQueryModels();
            Model.PagerResult = allDataTable;

            return PartialView("PreView_Table", Model);
        }

        //匯出功能
        public ActionResult ExportResult(string[] EngColumn, string[] ChgColumn)
        {
            string strSql = string.Empty;
            CrossColumnParameter Convert = new CrossColumnParameter();
            DataSet SqlDataTables = new DataSet();

            List<string> JoinTable = new List<string>();
            List<string> SelectItem = new List<string>();
            List<string> GroupbyElement = new List<string>();

            if (ChgColumn != null || ChgColumn[0] != "")
            {
                foreach (var item in ChgColumn)
                {
                    if (item.Contains("-"))
                    {
                        string[] TableColumn = item.Split('-');
                        JoinTable.Add(Convert.ReturnColumnName(TableColumn[0]));
                        if (TableColumn[0].Contains("學1"))
                        {
                            //SelectItem.Add("SUM(" + Convert.ReturnColumnName(TableColumn[0]) + "." + Convert.ReturnColumnName(TableColumn[1]) + ") AS '" + item + "'");
                            SelectItem.Add("SUM(" + Convert.ReturnColumnName(TableColumn[0]) + "." + Convert.ReturnColumnName(TableColumn[1]) + ") AS COUNT");
                        }
                        else if (TableColumn[0].Contains("教4"))
                        {
                            //SelectItem.Add("COUNT(" + Convert.ReturnColumnName(TableColumn[0]) + "." + Convert.ReturnColumnName(TableColumn[1]) + ") AS '" + item + "'");
                            SelectItem.Add("COUNT(" + Convert.ReturnColumnName(TableColumn[0]) + ".NAME" + ") AS NAME");
                        }
                        else
                        {
                            string tempdbTableName = Convert.ReturnColumnName(TableColumn[0]);
                            string tempdbTableColName = Convert.ReturnColumnName(TableColumn[1]);
                            string tempdbTableCol = tempdbTableName + "." + tempdbTableColName;
                            GroupbyElement.Add(tempdbTableCol);
                            //SelectItem.Add(tempdbTableCol + " AS '" + item + "'");
                            SelectItem.Add(tempdbTableCol);
                        }
                    }
                    else
                    {
                        JoinTable.Add("SYS_RPT_MST");
                        GroupbyElement.Add(Convert.ReturnColumnName(item));
                        //SelectItem.Add(Convert.ReturnColumnName(item) + " AS '" + item + "'");
                        SelectItem.Add(Convert.ReturnColumnName(item));
                    }
                }
            }

            JoinTable = DistinctArray(JoinTable);
            SelectItem = DistinctArray(SelectItem);

            List<IQueryable<CrossTableEntiy>> AllIQueryTable = new List<IQueryable<CrossTableEntiy>>();

            for (int i = 2; i < JoinTable.Count; i++)
            {
                string JoinFrom = string.Empty;
                JoinFrom = JoinTable[i] + " JOIN " + JoinTable[1] + " ON " + JoinTable[1] + ".UNIVERSITY_KEY = " + JoinTable[i] + ".UNIVERSITY_KEY "
                    + " JOIN " + JoinTable[0] + " ON " + JoinTable[0] + ".RPT_MST_KEY = " + JoinTable[i] + ".RPT_MST_KEY";

                string FinalselectItem = string.Empty;
                string FinalgroupBy = string.Empty;

                foreach (var item in SelectItem)
                {
                    if (item.Contains(JoinTable[0].ToString()))
                    {
                        FinalselectItem += ", " + item;
                    }
                    if (item.Contains(JoinTable[1].ToString()))
                    {
                        FinalselectItem += ", " + item;
                    }
                    if (item.Contains(JoinTable[i].ToString()))
                    {
                        FinalselectItem += ", " + item;
                    }
                }
                foreach (var item in GroupbyElement)
                {
                    if (item.Contains(JoinTable[0].ToString()))
                    {
                        FinalgroupBy += ", " + item;
                    }
                    if (item.Contains(JoinTable[1].ToString()))
                    {
                        FinalgroupBy += ", " + item;
                    }
                    if (item.Contains(JoinTable[i].ToString()))
                    {
                        FinalgroupBy += ", " + item;
                    }
                }

                if (!string.IsNullOrEmpty(FinalgroupBy))
                {
                    FinalgroupBy += ", SYS_B_UNIVERSITY.UNIVERSITY_ID";
                    FinalgroupBy = " Group by " + FinalgroupBy.Substring(1);
                }

                strSql = string.Format(@"SELECT {0} FROM {1} WHERE SYS_B_UNIVERSITY.UNIVERSITY_TYPE NOT IN ('Air') {2} ORDER BY YEAR, SEMESTER, SYS_B_UNIVERSITY.UNIVERSITY_TYPE, SYS_B_UNIVERSITY.UNIVERSITY_KIND DESC, SYS_B_UNIVERSITY.UNIVERSITY_ID", FinalselectItem.Substring(1), JoinFrom, FinalgroupBy);
                DataTable test1 = Client.ActiveucClient.GetDataReader(strSql);
                test1.TableName = i.ToString();
                SqlDataTables.Tables.Add(test1);

                IQueryable<CrossTableEntiy> result = QueryModelHelper<CrossTableEntiy>.GetQueryable(new CrossTableEntiy(), test1);
                AllIQueryTable.Add(result);
            }

            #region LINQ LEFT JOIN

            //CrossTableEntiy defaultPet = new CrossTableEntiy { UNIVERSITY_NAME = "NULL" };
            //var resultxxyy = from e1 in AllIQueryTable[0]
            //                 join s1 in AllIQueryTable[1]
            //                 on new
            //                 {
            //                     e1.YEAR,
            //                     e1.SEMESTER,
            //                     e1.UNIVERSITY_NAME,
            //                     e1.UNIVERSITY_TYPE,
            //                     e1.UNIVERSITY_KIND

            //                 } equals new
            //                     {
            //                         s1.YEAR,
            //                         s1.SEMESTER,
            //                         s1.UNIVERSITY_NAME,
            //                         s1.UNIVERSITY_TYPE,
            //                         s1.UNIVERSITY_KIND
            //                     } into subGrp
            //                 from s in subGrp.DefaultIfEmpty(defaultPet)
            //                 select
            //                 new

            //                 {
            //                     e1.YEAR,
            //                     e1.SEMESTER,
            //                     e1.UNIVERSITY_NAME,
            //                     e1.UNIVERSITY_TYPE,
            //                     e1.UNIVERSITY_KIND,
            //                     e1.COUNT,
            //                     s.NAME
            //                 };

            #endregion LINQ LEFT JOIN

            List<string> PrimaryColumn = new List<string>();
            PrimaryColumn.Add("YEAR");
            PrimaryColumn.Add("SEMESTER");
            PrimaryColumn.Add("UNIVERSITY_NAME");

            //DataTable inbal = myJoinMethod(SqlDataTables.Tables[0], SqlDataTables.Tables[1], PrimaryColumn);
            DataTable RTb = Recursion(SqlDataTables, PrimaryColumn);
            CrossQueryModels Model = new CrossQueryModels();
            Model.ExportResult = RTb;

            for (int i = 0; i < ChgColumn.Length; i++)
            {
                Model.ExportTitle.Add(ChgColumn[i]);
            }

            return PartialView("OutPut_Table", Model);
        }

        private DataTable Recursion(DataSet TargetSet, List<string> PrimaryColumn)
        {
            DataTable Result = TargetSet.Tables[0];

            if (TargetSet.Tables.Count > 1)
            {
                for (int i = 1; i < TargetSet.Tables.Count; i++)
                {
                    Result = myJoinMethod(Result, TargetSet.Tables[i], PrimaryColumn);
                }
            }

            return Result;
        }

        private DataTable myJoinMethod(DataTable LeftTable, DataTable RightTable, List<string> PrimaryColumn)
        {
            //first create the datatable columns
            DataSet mydataSet = new DataSet();
            mydataSet.Tables.Add("  ");
            DataTable myDataTable = mydataSet.Tables[0];

            //add left table columns
            DataColumn[] dcLeftTableColumns = new DataColumn[LeftTable.Columns.Count];
            LeftTable.Columns.CopyTo(dcLeftTableColumns, 0);

            foreach (DataColumn LeftTableColumn in dcLeftTableColumns)
            {
                if (!myDataTable.Columns.Contains(LeftTableColumn.ToString()))
                    myDataTable.Columns.Add(LeftTableColumn.ToString());
            }

            //now add right table columns
            DataColumn[] dcRightTableColumns = new DataColumn[RightTable.Columns.Count];
            RightTable.Columns.CopyTo(dcRightTableColumns, 0);

            foreach (DataColumn RightTableColumn in dcRightTableColumns)
            {
                if (!myDataTable.Columns.Contains(RightTableColumn.ToString()))
                {
                    myDataTable.Columns.Add(RightTableColumn.ToString());
                }
            }

            foreach (DataColumn Default in myDataTable.Columns)
            {
                Default.DefaultValue = 0;
            }

            //add left-table data to mytable
            foreach (DataRow LeftTableDataRows in LeftTable.Rows)
            {
                myDataTable.ImportRow(LeftTableDataRows);
            }

            foreach (DataRow rightTableDataRows in RightTable.Rows)
            {
                foreach (DataRow MyTableDataRows in myDataTable.Rows)
                {
                    if (IsSameRow(MyTableDataRows, rightTableDataRows, PrimaryColumn))
                    {
                        foreach (DataColumn dc in RightTable.Columns)
                        {
                            MyTableDataRows[dc.ColumnName.ToString().Trim()] =
                                rightTableDataRows[dc.ColumnName.ToString().Trim()].ToString();
                        }
                    }
                    //if (rightTableDataRows["YEAR"].ToString() == MyTableDataRows["YEAR"].ToString())
                    //{
                    //    if (rightTableDataRows["SEMESTER"].ToString() == MyTableDataRows["SEMESTER"].ToString())
                    //    {
                    //        if (rightTableDataRows["UNIVERSITY_NAME"].ToString() == MyTableDataRows["UNIVERSITY_NAME"].ToString())
                    //        {
                    //            foreach (DataColumn dc in RightTable.Columns)
                    //            {
                    //                MyTableDataRows[dc.ColumnName.ToString().Trim()] =
                    //                    rightTableDataRows[dc.ColumnName.ToString().Trim()].ToString();
                    //            }
                    //        }
                    //    }
                    //}
                }
            }
            return myDataTable;
        }

        private bool IsSameRow(DataRow Left, DataRow Right, List<string> PrimaryColumn)
        {
            foreach (var item in PrimaryColumn)
            {
                if (Left[item].ToString() != Right[item].ToString())
                {
                    return false;
                }
            }
            return true;
        }

        #region BackUp myJoinMEthod()

        //public DataTable myJoinMethod(DataTable LeftTable, DataTable RightTable,
        //    String LeftPrimaryColumn, String RightPrimaryColumn)
        //{
        //    //first create the datatable columns
        //    DataSet mydataSet = new DataSet();
        //    mydataSet.Tables.Add("  ");
        //    DataTable myDataTable = mydataSet.Tables[0];

        //    //add left table columns
        //    DataColumn[] dcLeftTableColumns = new DataColumn[LeftTable.Columns.Count];
        //    LeftTable.Columns.CopyTo(dcLeftTableColumns, 0);

        //    foreach (DataColumn LeftTableColumn in dcLeftTableColumns)
        //    {
        //        if (!myDataTable.Columns.Contains(LeftTableColumn.ToString()))
        //            myDataTable.Columns.Add(LeftTableColumn.ToString());
        //    }

        //    //now add right table columns
        //    DataColumn[] dcRightTableColumns = new DataColumn[RightTable.Columns.Count];
        //    RightTable.Columns.CopyTo(dcRightTableColumns, 0);

        //    foreach (DataColumn RightTableColumn in dcRightTableColumns)
        //    {
        //        if (!myDataTable.Columns.Contains(RightTableColumn.ToString()))
        //        {
        //            if (RightTableColumn.ToString() != RightPrimaryColumn)
        //                myDataTable.Columns.Add(RightTableColumn.ToString());
        //        }
        //    }

        //    //add left-table data to mytable
        //    foreach (DataRow LeftTableDataRows in LeftTable.Rows)
        //    {
        //        myDataTable.ImportRow(LeftTableDataRows);
        //    }

        //    ArrayList var = new ArrayList(); //this variable holds the id's which have joined

        //    ArrayList LeftTableIDs = new ArrayList();
        //    LeftTableIDs = this.DataSetToArrayList(2, LeftTable);

        //    //import righttable which having not equal Id's with lefttable
        //    foreach (DataRow rightTableDataRows in RightTable.Rows)
        //    {
        //        if (LeftTableIDs.Contains(rightTableDataRows[2]))
        //        {
        //            string wherecondition = "[" + myDataTable.Columns[LeftPrimaryColumn].ColumnName + "]='"
        //+ rightTableDataRows[RightPrimaryColumn].ToString() + "'";
        //            DataRow[] dr = myDataTable.Select(wherecondition);
        //            int iIndex = myDataTable.Rows.IndexOf(dr[0]);

        //            foreach (DataColumn dc in RightTable.Columns)
        //            {
        //                if (dc.Ordinal != 0)
        //                    myDataTable.Rows[iIndex][dc.ColumnName.ToString().Trim()] =
        //            rightTableDataRows[dc.ColumnName.ToString().Trim()].ToString();
        //            }
        //        }
        //        else
        //        {
        //            int count = myDataTable.Rows.Count;
        //            DataRow row = myDataTable.NewRow();
        //            row[0] = rightTableDataRows[0].ToString();
        //            myDataTable.Rows.Add(row);
        //            foreach (DataColumn dc in RightTable.Columns)
        //            {
        //                if (dc.Ordinal != 0)
        //                    myDataTable.Rows[count][dc.ColumnName.ToString().Trim()] =
        //            rightTableDataRows[dc.ColumnName.ToString().Trim()].ToString();
        //            }
        //        }
        //    }
        //    //var rows = myDataTable.Select("Last_Name is NULL");
        //    //foreach (var row in rows)
        //    //    row.Delete();

        //    return myDataTable;
        //}

        #endregion BackUp myJoinMEthod()

        //public ArrayList DataSetToArrayList(int ColumnIndex, DataTable dataTable)
        //{
        //    ArrayList output = new ArrayList();

        //    foreach (DataRow row in dataTable.Rows)
        //        output.Add(row[ColumnIndex]);

        //    return output;
        //}

        public class CrossTableEntiy
        {
            [DisplayName("年")]
            public string YEAR { get; set; }

            [DisplayName("學期")]
            public string SEMESTER { get; set; }

            [DisplayName("學校名稱")]
            public string UNIVERSITY_NAME { get; set; }

            [DisplayName("學校體系")]
            public string UNIVERSITY_TYPE { get; set; }

            [DisplayName("學校類別")]
            public string UNIVERSITY_KIND { get; set; }

            //[DisplayName("年級")]
            //public string GRADE { get; set; }
            //[DisplayName("性別")]
            //public string GENDER { get; set; }
            [DisplayName("人數")]
            public string COUNT { get; set; }

            [DisplayName("姓名")]
            public string NAME { get; set; }

            //[DisplayName("專兼任")]
            //public string POSITION { get; set; }
            //[DisplayName("聘書職級")]
            //public string CONTRACT_RANK { get; set; }
        }

        //刪除Arrary中重複的值
        private List<string> DistinctArray(List<string> Array)
        {
            List<string> DistinctArray = new List<string>();
            foreach (string i in Array)
            {
                if (!DistinctArray.Contains(i))
                {
                    DistinctArray.Add(i);
                }
            }
            return DistinctArray;
        }

        //合併各DbTable Class 中的 datable，用於頁面呈現
        public DataTable ArrangeAllDataTable(DataSet ds)
        {
            DataTable newDataTable = ds.Tables[0].Clone(); //创建新表 克隆以有表的架构。
            object[] objArray = new object[newDataTable.Columns.Count]; //定义与表列数相同的对象数组 存放表的一行的值。
            for (int i = 0; i < ds.Tables.Count; i++)
            {
                for (int j = 0; j < ds.Tables[i].Rows.Count; j++)
                {
                    ds.Tables[i].Rows[j].ItemArray.CopyTo(objArray, 0); //将表的一行的值存放数组中。
                    newDataTable.Rows.Add(objArray); //将数组的值添加到新表中。
                }
            }

            //newDataTable = newDataTable.DefaultView.ToTable(true, new string[] { "ChgName", "EngName" });

            return newDataTable; //返回新表。
        }

        public class DbTable
        {
            public DataTable dbTable { get; set; }
            public DataTable OriginDbTable { get; set; }
            private string EngtableName { get; set; }

            public DbTable(string Name)
            {
                EngtableName = Name;

                CrossColumnParameter Convert = new CrossColumnParameter();
                string SqlTableName = Convert.ReturnColumnName(Name);
                string strSql = string.Format(@"SELECT COLUMN_NAME
                                FROM INFORMATION_SCHEMA.COLUMNS
                                WHERE TABLE_NAME = '{0}'", SqlTableName);
                dbTable = Client.ActiveucClient.GetDataReader(strSql, Name);
                DataTable newdbTable = new DataTable();
                newdbTable.TableName = Name;
                newdbTable.Columns.Add("ChgName", typeof(string));
                newdbTable.Columns.Add("EngName", typeof(string));

                string ChgTableName = Convert.ReturnColumnName(SqlTableName);
                if (!string.IsNullOrEmpty(ChgTableName))
                {
                    ChgTableName += "-";
                }

                foreach (System.Data.DataRow row in dbTable.Rows)
                {
                    string ConvertItem = string.Empty;
                    if ((EngtableName.Contains("Student") || EngtableName.Contains("Teacher")) && row.ItemArray[0].ToString() == "SEMESTER")
                    {
                        ConvertItem = "";
                    }
                    else
                        ConvertItem = Convert.ReturnColumnName(row.ItemArray[0].ToString());

                    if (!string.IsNullOrEmpty(ConvertItem))
                    {
                        newdbTable.Rows.Add(row.ItemArray[0].ToString(), ChgTableName + ConvertItem);
                    }
                }
                dbTable = newdbTable;
            }
        }

        public class CrossQueryModels
        {
            public DataTable PagerResult { get; set; }
            public DataTable ExportResult { get; set; }
            public List<string> ExportTitle { get; set; }

            public CrossQueryModels()
            {
                ExportTitle = new List<string>();
            }
        }

        public class CrossColumnParameter
        {
            public Dictionary<string, string> ColumnNameList = new Dictionary<string, string>();
            public Dictionary<string, string> JoinTable = new Dictionary<string, string>();

            public CrossColumnParameter()
            {
                InitialColumnName();
            }

            private void InitialColumnName()
            {
                ColumnNameList.Add("YEAR", "年");
                ColumnNameList.Add("SEMESTER", "學期");
                ColumnNameList.Add("UNIVERSITY_KIND", "類型");
                ColumnNameList.Add("UNIVERSITY_TYPE", "體系");
                ColumnNameList.Add("UNIVERSITY_NAME", "名稱");

                //ColumnNameList.Add("GRADE", "年級");
                //ColumnNameList.Add("GENDER", "性別");
                ColumnNameList.Add("COUNT", "人數");
                //ColumnNameList.Add("POSITION", "專兼任");
                ColumnNameList.Add("NAME", "姓名");
                //ColumnNameList.Add("CONTRACT_RANK", "聘書職級");

                ColumnNameList.Add("YearSemester", "SYS_RPT_MST");
                ColumnNameList.Add("Student01", "SYS_RPT_STUDENT1");
                ColumnNameList.Add("SYS_RPT_STUDENT1", "學1");
                ColumnNameList.Add("Teacher01", "SYS_RPT_TEACHER1");
                ColumnNameList.Add("SYS_RPT_TEACHER1", "教4");
                ColumnNameList.Add("UNIVERSITY", "SYS_B_UNIVERSITY");
                ColumnNameList.Add("SYS_B_UNIVERSITY", "學校");

                ColumnNameList.Add("學校", "SYS_B_UNIVERSITY");
                ColumnNameList.Add("類型", "UNIVERSITY_KIND");
                ColumnNameList.Add("體系", "UNIVERSITY_TYPE");
                ColumnNameList.Add("名稱", "UNIVERSITY_NAME");
                ColumnNameList.Add("學1", "SYS_RPT_STUDENT1");
                ColumnNameList.Add("教4", "SYS_RPT_TEACHER1");
                ColumnNameList.Add("年", "SYS_RPT_MST.YEAR");
                ColumnNameList.Add("學期", "SYS_RPT_MST.SEMESTER");
                //ColumnNameList.Add("年級", "GRADE");
                //ColumnNameList.Add("性別", "GENDER");
                ColumnNameList.Add("人數", "COUNT");
                //ColumnNameList.Add("專兼任", "POSITION");
                ColumnNameList.Add("姓名", "NAME");
                //ColumnNameList.Add("聘書職級", "CONTRACT_RANK");
            }

            private void SqlJoinTableHelp()
            {
                JoinTable.Add("YEAR", "年");
                JoinTable.Add("SEMESTER", "學期");
                JoinTable.Add("UNIVERSITY_KIND", "類型");
                JoinTable.Add("UNIVERSITY_TYPE", "體系");
                JoinTable.Add("UNIVERSITY_NAME", "名稱");
            }

            public string ReturnColumnName(string key)
            {
                if (true == (ColumnNameList.ContainsKey(key)))
                {
                    return ColumnNameList[key];
                }
                else
                {
                    return "";
                }
            }

            private static CrossColumnParameter _ColumnParameter;

            public static CrossColumnParameter Parameters
            {
                get
                {
                    if (_ColumnParameter == null)
                    {
                        _ColumnParameter = new CrossColumnParameter();
                    }
                    return _ColumnParameter;
                }
            }
        }
    }
}