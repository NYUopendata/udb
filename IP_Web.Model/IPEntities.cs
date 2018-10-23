using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;

namespace IP_Web.DataAccess
{
    public partial class IPEntities
    {
        private static string GetHexKey(int int10)
        {
            string rStr = String.Format("{0:X}", int10);
            return rStr.PadLeft(12, '0');
        }

        private static int GetSysKey(string sID)
        {
            string SeqID;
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
}
