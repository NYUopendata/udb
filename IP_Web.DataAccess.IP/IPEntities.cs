using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.DataAccess.IP
{
    public partial class IPEntities
    {
        protected static IPEntities _Client;

        public static IPEntities CurrentClient
        {
            get
            {
                //if (cClient == null)
                //{
                _Client = new IPEntities();
                //}
                return _Client;
            }
        }

        public IPEntities(bool SetConfiguration) : base("name=IPEntities")
        {
            if (SetConfiguration)
            {
                //調用SaveChange()時，追蹤異動狀態
                this.Configuration.AutoDetectChangesEnabled = false;
                //產生Proxy object，用來處理關聯式資料消極式載入 Lazy Loading
                this.Configuration.ProxyCreationEnabled = false;
                //消極式載入
                this.Configuration.LazyLoadingEnabled = false;
            }
        }

        private static string GetHexKey(int int10)
        {
            string rStr = String.Format("{0:X}", int10);
            return rStr.PadLeft(12, '0');
        }

        private static int GetSysKey(string sID)
        {
            IPEntities db = new IPEntities();
            int int10;
            SYS_SEQ seq = db.SYS_SEQ.Where(p => p.ID.Equals(sID)).AsNoTracking().SingleOrDefault();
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

        public static string[] GetsysKey(string SeqID, int Count)
        {
            List<string> Keys = new List<string>();
            IPEntities db = new IPEntities();

            SYS_SEQ seq = db.SYS_SEQ.Where(p => p.ID.Equals(SeqID)).AsNoTracking().SingleOrDefault();
            int int10 = Convert.ToInt32(seq.NOW_VALUE);
            for (int i = 0; i < Count; i++)
            {
                int10 = int10 + 1;
                Keys.Add(GetHexKey(int10));
            }
            seq.NOW_VALUE = int10;
            db.Entry(seq).State = EntityState.Modified;
            db.SaveChanges();
            return Keys.ToArray();
        }
    }

    //public partial class SBR_REPORT_GROUP
    //{
    //    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    //    public int RPT_SEQ { get; set; }
    //}
}