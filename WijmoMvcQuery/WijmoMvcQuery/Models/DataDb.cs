using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

namespace WijmoMvcQuery.Models
{
    public class QueryEntities : DbContext
    {
        public QueryEntities()
            : base("name=IP_Conn")
        {
            //Database.SetInitializer<QueryEntities>(new CreateDatabaseIfNotExists<QueryEntities>());
            this.Configuration.AutoDetectChangesEnabled = true;
        }

        private static string GetHexKey(int int10)
        {
            string rStr = String.Format("{0:X}", int10);
            return rStr.PadLeft(12, '0');
        }

        private static int GetSysKey(string sID)
        {
            string SeqID;
            QueryEntities db = new QueryEntities();
            int int10;
            SYS_SEQ seq = db.Seq.Where(p => p.ID.Equals("SEQ_RPT")).SingleOrDefault();
            int10 = Convert.ToInt32(seq.NOW_VALUE) + 1;
            seq.NOW_VALUE = int10;
            db.Entry(seq).State = EntityState.Modified;
            db.SaveChanges();
            return int10;
        }

        public static string GetSysDateTime()
        {
            string date = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
            return date;
        }

        public static string GetsysKey(string SeqID)
        {
            string Key = GetHexKey(GetSysKey(SeqID));
            return Key;
        }

        public DbSet<SYS_SEQ> Seq { get; set; }

        /// <summary>
        /// 公告
        /// </summary>
        public DbSet<SYS_B_NOTICE> NoticeList { get; set; }

        /// <summary>
        /// 下拉式清單
        /// </summary>
        public DbSet<SSYS_COMBOBOX_LIST> ComboBoxList { get; set; }

        /// <summary>
        /// 統計處學門學類分類
        /// </summary>
        //public DbSet<SYS_DEP_CODE> DepCodeList { get; set; }
        public DbSet<STAT_ISCED> DepCodeList { get; set; }

        public DbSet<SYS_SYSTEM_DET> SystemDet { get; set; }

        public DbSet<SYS_QUERY_EDU_SYSTEM> QueryEduSystem { get; set; }

        /// <summary>
        /// 資料蒐集時間
        /// </summary>
        public DbSet<SYS_B_PERIOD> SYS_B_PERIOD { get; set; }
        /// <summary>
        /// 學校
        /// </summary>
        public DbSet<SYS_B_UNIVERSITY> University { get; set; }

        /// <summary>
        /// 校區
        /// </summary>
        public DbSet<SYS_B_UNIVERSITY_AREA> University_Area { get; set; }

        /// <summary>
        /// 沿革
        /// </summary>
        public DbSet<SYS_B_UNIVERSITY_DETAIL> University_Detial { get; set; }

        /// <summary>
        /// 學院
        /// </summary>
        public DbSet<SYS_B_COLLEGE> College { get; set; }

        /// <summary>
        /// 學系群組
        /// </summary>
        public DbSet<SYS_B_COLLEGE_GROUP> College_Group { get; set; }

        /// <summary>
        /// 學系
        /// </summary>
        public DbSet<SYS_B_DEPARTMENT> Department { get; set; }

        /// <summary>
        /// 學制
        /// </summary>
        public DbSet<SYS_B_DEP_DET> Department_Det { get; set; }

        /// <summary>
        /// 教師學術專長資料表
        /// </summary>
        public DbSet<SYS_RPT_TEACHER_QUERY> Teacher { get; set; }

        /// <summary>
        /// 下載記錄
        /// </summary>
        public DbSet<SYS_DOWNLOAD_LOG> DownloadLog { get; set; }

        /// <summary>
        /// IP明細記錄
        /// </summary>
        public DbSet<SYS_DOWNLOAD_DETAIL_LOG> DetailLog { get; set; }

        public IEnumerable<SYS_RPT_TEACHER_QUERY> TeahcerList { get { return _TeahcerList(); } }

        private IEnumerable<SYS_RPT_TEACHER_QUERY> _TeahcerList()
        {
            List<SYS_RPT_TEACHER_QUERY> objdata = this.Database.SqlQuery<SYS_RPT_TEACHER_QUERY>(string.Format("SELECT * FROM SYS_RPT_TEACHER_QUERY ")).ToList();

            return objdata;
        }
    }
}