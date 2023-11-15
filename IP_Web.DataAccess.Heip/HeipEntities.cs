using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.DataAccess.Heip
{
    public partial class HEIPEntities 
    {
        public HEIPEntities(bool SetConfiguration) : base("name=HEIPEntities")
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
            HEIPEntities db = new HEIPEntities();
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
            HEIPEntities db = new HEIPEntities();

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
}
