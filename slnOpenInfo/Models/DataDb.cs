using OpenData.Models.ViewModel;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;

namespace OpenData.Models
{
    public class ProjectEntities :DbContext
    {
        #region === 連結資料庫 ===

        //連結Webconfig的TEST connection string
        public ProjectEntities()
            : base("OpenInfo")
        {
            this.Configuration.AutoDetectChangesEnabled = false;
        }

        #endregion
      
        #region === Get functions ===

        private static string GetHexKey(int int10)
        {
            string rStr = String.Format("{0:X}", int10);

            return rStr.PadLeft(12, '0');
        }

        private static int GetSysKey(string sID)
        {
            //string SeqID;
            //ProjectEntities db = new ProjectEntities();

            int int10 = 1;
            //SYS_SEQ seq = db.Seq.Where(p => p.ID.Equals("SEQ_RPT")).SingleOrDefault();

            //int10 = Convert.ToInt32(seq.NOW_VALUE) + 1;

            //seq.NOW_VALUE = int10;

            //db.Entry(seq).State = EntityState.Modified;

            //db.SaveChanges();

            return int10;
        }

        //取得[目前時間]
        public static string GetSysDateTime()
        {
            string sCur_Time = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");

            return sCur_Time;
        }

        public static string GetsysKey(string SeqID)
        {
            string Key = GetHexKey(GetSysKey(SeqID));

            return Key;

        }

        #endregion

        #region === 基本檔 ===

        //[設立別]基本檔
        public DbSet<Tbl_B_University_Kind> Tbl_B_Uni_Kind { get; set; }

        //[學校類別]基本檔
        public DbSet<Tbl_B_University_Type> Tbl_B_Uni_Type { get; set; }

        //[學校名稱]基本檔
        public DbSet<Tbl_B_University_Name> Tbl_B_Uni_Name { get; set; }

        //[等級和學制]
        public DbSet<Tbl_B_Grade_System> Tbl_B_Grade_System { get; set; }

        //[公告]
        public DbSet<SYS_NOTICE_BOARD> NOTICE { get; set; }

        //[註冊率類別]
        public DbSet<Tbl_B_Reg_Type> Tbl_B_Reg_Type { get; set; }

        //學制 for Stu17
        public DbSet<Tbl_B_SysName_Name_For_Stu17> Tbl_B_SysName_Name_For_Stu17 { get; set; }

        //[領域、學門、學類]
        public DbSet<SYS_DEP_CODE> SYS_DEP_CODE { get; set; }


        //public DbSet<SYS_B_UNIVERSITY> SCHOOL { get; set; }
        //public DbSet<SYS_B_DEPARTMENT> DEPARTMENT { get; set; }
        //public DbSet<SYS_DEP_CODE> SYS_DEP_CODE { get; set; }

        ////舊版-待刪除
        //public DbSet<UNIVERSITY_LIST> UNIVERSITY { get; set; }

        //public DbSet<Tbl_B_University_List_2> Tbl_B_Uni_List { get; set; }        

        //public DbSet<SYS_RPT_USER> User { get; set; }
        ////public DbSet<SSYS_COMBOBOX_LIST_TYPE> ComboBoxType { get; set; }
        ////public DbSet<SSYS_COMBOBOX_LIST> ComboBoxList { get; set; }
        //public DbSet<SYS_SEQ> Seq { get; set; }
        //public DbSet<SSYS_RPT_LIST> RPT_LSIT { get; set; }
        //public DbSet<SYS_DEP_CODE> SYS_DEP_CODE { get; set; }
        //public DbSet<tbl_Grade_System_Basis> tbl_Grade_System_Basis { get; set; }

        #endregion

        #region === 教學面 ===

        //Tbl_Student_01:TableSchema.cs定義
        //Student_01:匿名
        public DbSet<Tbl_Student_01> Student_01 { get; set; }

        public DbSet<Tbl_Student_02> Student_02 { get; set; }
        public DbSet<Tbl_Student_03> Student_03 { get; set; }
        public DbSet<Tbl_Student_04> Student_04 { get; set; }
        public DbSet<Tbl_Student_05> Student_05 { get; set; }
        public DbSet<Tbl_Student_06> Student_06 { get; set; }
        public DbSet<Tbl_Student_07> Student_07 { get; set; }
        public DbSet<Tbl_Student_08> Student_08 { get; set; }
        public DbSet<Tbl_Student_09> Student_09 { get; set; }
        public DbSet<Tbl_Student_10> Student_10 { get; set; }
        public DbSet<Tbl_Student_11> Student_11 { get; set; }
        public DbSet<Tbl_Student_12> Student_12 { get; set; }
        public DbSet<Tbl_Student_13> Student_13 { get; set; }
        public DbSet<Tbl_Student_14> Student_14 { get; set; }
        public DbSet<Tbl_Student_15_1> Student_15_1 { get; set; }
        public DbSet<Tbl_Student_15_2> Student_15_2 { get; set; }
        public DbSet<Tbl_Student_16> Student_16 { get; set; }
        public DbSet<Tbl_Student_17> Student_17 { get; set; }

        public DbSet<Tbl_Student_17_1> Student_17_1 { get; set; }
        public DbSet<Tbl_Student_17_2> Student_17_2 { get; set; }

        public DbSet<Tbl_Student_19_1> Student_19_1 { get; set; }
        public DbSet<Tbl_Student_19_2> Student_19_2 { get; set; }

        //下一步:SelectModel.cs

        #endregion

        #region === 學務面 ===

        public DbSet<Tbl_School_01> School_01 { get; set; }
        public DbSet<Tbl_School_02> School_02 { get; set; }
        public DbSet<Tbl_School_03> School_03 { get; set; }
        public DbSet<Tbl_School_04> School_04 { get; set; }
        public DbSet<Tbl_School_05> School_05 { get; set; }
        public DbSet<Tbl_School_06> School_06 { get; set; }  
        
        #endregion

        #region === 財務面 ===

        //公立-財務相關比率
        public DbSet<Tbl_Finance_02_1> Finance_02_1 { get; set; }

        //私立-財務相關比率(舊格式,會計處說不使用)
        //public DbSet<Tbl_Finance_02_2> Finance_02_2 { get; set; }

        public DbSet<Tbl_Finance_02_2_1> Finance_02_2_1 { get; set; }
        public DbSet<Tbl_Finance_02_2_2> Finance_02_2_2 { get; set; }
        public DbSet<Tbl_Finance_02_2_3> Finance_02_2_3 { get; set; }
        public DbSet<Tbl_Finance_02_2_4> Finance_02_2_4 { get; set; }


        public DbSet<Tbl_Finance_04_1_1> Finance_04_1_1 { get; set; }
        public DbSet<Tbl_Finance_04_1_2> Finance_04_1_2 { get; set; }

        public DbSet<Tbl_Finance_04_2_1> Finance_04_2_1 { get; set; }
        public DbSet<Tbl_Finance_04_2_2> Finance_04_2_2 { get; set; }

        #endregion

        #region == new 學生類 ==
        public DbSet<New_Tbl_Student_03_1> New_Student_03_1 { get; set; }
        public DbSet<New_Tbl_Student_03_2> New_Student_03_2 { get; set; }
        public DbSet<New_Tbl_Student_03_3> New_Student_03_3 { get; set; }
        public DbSet<New_Tbl_Student_03_4> New_Student_03_4 { get; set; }

        public DbSet<New_Tbl_Student_04> New_Student_04 { get; set; }
        public DbSet<New_Tbl_Student_08> New_Student_08 { get; set; }
        public DbSet<New_Tbl_Student_09> New_Student_09 { get; set; }

        //---------上方要重新命名-------------        
        public DbSet<New_Tbl_Student_05> New_Student_05 { get; set; }
        public DbSet<New_Tbl_Student_06> New_Student_06 { get; set; }
        public DbSet<New_Tbl_Student_10> New_Student_10 { get; set; }
        public DbSet<New_Tbl_Student_11> New_Student_11 { get; set; }
        #endregion

        #region == new 教職類 ==
        public DbSet<New_Tbl_Teacher_01_1> New_Teacher_01_1 { get; set; }
               
        public DbSet<New_Tbl_Teacher_01_2> New_Teacher_01_2 { get; set; }

        public DbSet<New_Tbl_Teacher_02_1> New_Teacher_02_1 { get; set; }

        public DbSet<New_Tbl_Teacher_02_2> New_Teacher_02_2 { get; set; }

        public DbSet<New_Tbl_Teacher_04_1> New_Teacher_04_1 { get; set; }

        public DbSet<New_Tbl_Teacher_04_2> New_Teacher_04_2 { get; set; }

        #endregion

        #region ==new 校務類==
        public DbSet<New_Tbl_School_09> New_School_09 { get; set; }
        public DbSet<New_Tbl_School_10> New_School_10 { get; set; }
        public DbSet<New_Tbl_School_11> New_School_11 { get; set; }
        #endregion

        #region ==new 研究類==
        public DbSet<New_Tbl_Survey_01> New_Survey_01 { get; set; }
        public DbSet<New_Tbl_Survey_02> New_Survey_02 { get; set; }
        public DbSet<New_Tbl_Survey_03> New_Survey_03 { get; set; }
        public DbSet<New_Tbl_Survey_04> New_Survey_04 { get; set; }
        public DbSet<New_Tbl_Survey_05> New_Survey_05 { get; set; }
        #endregion

    }

    public class HeipEntities : DbContext
    {
        #region === 連結資料庫 ===

        //連結Webconfig的TEST connection string
        public HeipEntities()
            : base("IP_Conn")
        {
            //this.Configuration.AutoDetectChangesEnabled = true;
            //調用SaveChange()時，追蹤異動狀態
            this.Configuration.AutoDetectChangesEnabled = false;
            //產生Proxy object，用來處理關聯式資料消極式載入 Lazy Loading
            this.Configuration.ProxyCreationEnabled = false;
            //消極式載入
            this.Configuration.LazyLoadingEnabled = false;
        }

        #endregion
                
        //[領域、學門、學類]
        public DbSet<SYS_DEP_CODE> SYS_DEP_CODE { get; set; }
        //[下拉清單]
        public DbSet<SSYS_COMBOBOX_LIST> SSYS_COMBOBOX_LIST { get; set; }
        //學制清單
        public DbSet<SYS_QUERY_EDU_SYSTEM> EDU_SYSTEM_NAME { get; set; }
        //學校清單
        public DbSet<SBRD_UNIVERSITY_MTL> UNIVERSITY_LIST { get; set; }
        //地區
        //public DbSet<SSYS_COMBOBOX_LIST> Area_LIST { get; set; }
        //縣市
        //public DbSet<SSYS_COMBOBOX_LIST> City_LIST { get; set; }        
    }

    public class BrowseViewModels
    {
        //[公告]
        public IQueryable<SYS_NOTICE_BOARD> NOTICE { get; set; }
        public IQueryable<IP_Web.DataAccess.Heip.SSYS_COMBOBOX_LIST> SSYS_COMBOBOX_LIST { get; set; }
        public IQueryable<IP_Web.DataAccess.Heip.SSYS_COMBOBOX_LIST> Area_LIST { get; set; }
        public IQueryable<IP_Web.DataAccess.Heip.SSYS_COMBOBOX_LIST> City_LIST { get; set; }
        public IQueryable<HeipEduSystemViewModel> EDU_SYSTEM_NAME { get; set; }
        public IQueryable<IP_Web.DataAccess.Heip.SYS_B_UNIVERSITY> UNIVERSITY_LIST { get; set; }
        public IQueryable<SYS_DEP_CODE> SYS_DEP_CODE { get; set; }
        public IQueryable<QUERY_DEP_Area_View> SYS_DEP_Area { get; set; }
        public IQueryable<QUERY_DEP_Dis_View> SYS_DEP_Dis { get; set; }

        public string xxx { get; set; }

        public BrowseViewModels()
        {
            //Area = new Dictionary<string, string>();
            //Area.Add("N", "北部");
            //Area.Add("M", "中部");
            //Area.Add("S", "南部");
            //Area.Add("E", "東部");
            //Area.Add("O", "離島");
        }
    }
}