using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;

namespace C1MvcQueryCheck.Models
{
    public class ProjectEntities : DbContext
    {
        public ProjectEntities()
            : base("name=IP")
        {
             //調用SaveChange()時，追蹤異動狀態
            this.Configuration.AutoDetectChangesEnabled = false;
            //產生Proxy object，用來處理關聯式資料消極式載入 Lazy Loading
            this.Configuration.ProxyCreationEnabled = false;
            //消極式載入
            this.Configuration.LazyLoadingEnabled = false;
        }

        private static string GetHexKey(int int10)
        {
            string rStr = string.Format("{0:X}", int10);
            return rStr.PadLeft(12, '0');
        }

        private static int GetSysKey(string sID)
        {
            ProjectEntities db = new ProjectEntities();
            int int10;
            SYS_SEQ seq = db.Seq.Where(p => p.ID.Equals(sID)).AsNoTracking().SingleOrDefault();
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

        public static string[] GetsysKey(string SeqID ,int Count)
        {
            List<string> Keys = new List<string>();
            ProjectEntities db = new ProjectEntities();
            
            SYS_SEQ seq = db.Seq.Where(p => p.ID.Equals(SeqID)).AsNoTracking().SingleOrDefault();
            int int10=Convert.ToInt32(seq.NOW_VALUE);
            for (int i = 0; i < Count;i++ )
            {
                int10 = int10 + 1;
                Keys.Add(GetHexKey(int10));
            }
            seq.NOW_VALUE = int10;
            db.Entry(seq).State = EntityState.Modified;
            db.SaveChanges();
            return Keys.ToArray();
        }

        /// <summary>
        /// 序號
        /// </summary>
        public IDbSet<SYS_SEQ> Seq { get; set; }


        //public DbSet<SYS_B_PERIOD> RptMst { get; set; }
        //public DbSet<SYS_B_PERIOD_LOG> RptMstLog { get; set; }

        public DbSet<SYS_SYSTEM_DET> SystemDet { get; set; }
        public DbSet<SYS_SYSTEM_DET_LOG> SystemDetLog { get; set; }

        /// <summary>
        /// 使用者
        /// </summary>
        //public DbSet<SYS_B_USER> User { get; set; }

        /// <summary>
        /// 公告
        /// </summary>
        //public DbSet<SYS_B_NOTICE> NoticeList { get; set; }

        /// <summary>
        /// 群組設定
        /// </summary>
        //public DbSet<SYS_B_USER_GROUP> UserGroup { get; set; }

        /// <summary>
        /// 使用者對應群組
        /// </summary>
        //public DbSet<SYS_B_USER_USER_GROUP> GroupList { get; set; }

        /// <summary>
        /// 紙本錯誤清單
        /// </summary>
        public DbSet<SYS_PAPER_ERROR_LIST> PaperList { get; set; }

        /// <summary>
        /// 下拉式清單類型
        /// </summary>
        //public DbSet<SSYS_COMBOBOX_LIST_TYPE> ComboBoxType { get; set; }

        /// <summary>
        /// 下拉式清單
        /// </summary>
        //public DbSet<SSYS_COMBOBOX_LIST> ComboBoxList { get; set; }

        /// <summary>
        /// 下拉式清單
        /// </summary>
        public DbSet<SYS_EMPIRE_OFFICER_SKILL> CommanderSkill { get; set; }

        /// <summary>
        /// 錯誤清單
        /// </summary>
        public DbSet<SYS_B_ERROR_LIST> ErrorList { get; set; }

        /// <summary>
        /// 學校
        /// </summary>
        public DbSet<SYS_B_UNIVERSITY> UniversityList { get; set; }

        public DbSet<SYS_B_DEPARTMENT> DepartmentList { get; set; }
        /// <summary>
        /// 教師學術專長資料表
        /// </summary>
        public DbSet<SYS_RPT_TEACHER_QUERY> OriTeacherQuery { get; set; }

        public DbSet<SYS_RPT_LINK_QUERY> Links { get; set; }

        public DbSet<SYS_LINK_ERROR_LIST> ImportErrorList { get; set; }

        public DbSet<SYS_RPT_TEACHER_QUERY_TEMP> TeacherQuery { get; set; }

        public IEnumerable<SYS_RPT_TEACHER_QUERY> TeahcerList { get { return _TeahcerList(); } }

        private IEnumerable<SYS_RPT_TEACHER_QUERY> _TeahcerList()
        {
            List<SYS_RPT_TEACHER_QUERY> objdata = this.Database.SqlQuery<SYS_RPT_TEACHER_QUERY>(string.Format("SELECT * FROM SYS_RPT_TEACHER_QUERY ")).ToList();

            return objdata;
        }
    }

    interface ICacheService
    {
        T Get<T>(string Sql, string cacheID, Func<T> getItemCallback) where T : class;
    }

    public sealed class MemoryCache : ICacheService
    {
        private static readonly MemoryCache _MemoryCache = new MemoryCache();

        static MemoryCache()
        {
        }

        public static MemoryCache Cache
        {
            get
            {
                return _MemoryCache;
            }
        }

        public T Set<T>(string cacheID, Func<T> getItemCallback) where T : class
        {
            T item = HttpRuntime.Cache.Get(cacheID) as T;
            if (item == null)
            {
                item = getItemCallback();
                HttpContext.Current.Cache.Insert(cacheID, item);
            }
            return item;
        }

        public void Flush(string cacheID)
        {
            HttpContext.Current.Cache.Remove(cacheID);
        }

        public T Get<T>(string Sql, string cacheID, Func<T> getItemCallback) where T : class
        {
            if (string.IsNullOrEmpty(Sql) && string.IsNullOrEmpty(cacheID))
                return getItemCallback();
            HttpContext.Current.ClearError();
            T item = HttpContext.Current.Cache.Get(cacheID) as T;
            if (item == null)
            {
                item = getItemCallback();
                HttpContext.Current.Cache.Insert(cacheID, item);
            }
            return item;
        }
    }
}