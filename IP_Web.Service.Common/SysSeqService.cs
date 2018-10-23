using IP_Web.DataAccess.IP;
using IP_Web.DataAccess.Repository.Interface;
using System;
using System.Collections.Generic;

namespace IP_Web.Service.Common
{
    public class SysSeqService
    {
        private readonly IBaseRepository<SYS_SEQ> _repository;

        public SysSeqService(IBaseRepository<SYS_SEQ> respository)
        {
            _repository = respository;
        }

        private string GetHexKey(int int10)
        {
            string rStr = string.Format("{0:X}", int10);
            return rStr.PadLeft(12, '0');
        }

        private int GetSysKey(string sID)
        {
            int int10;
            SYS_SEQ seq = _repository.Find(x => x.ID.Equals(sID));
            int10 = Convert.ToInt32(seq.NOW_VALUE) + 1;
            seq.NOW_VALUE = int10;
            _repository.Update(seq);
            return int10;
        }

        public string GetsysKey(string SeqID)
        {
            string Key = GetHexKey(GetSysKey(SeqID));
            return Key;
        }

        public string[] GetsysKey(string SeqID, int Count)
        {
            List<string> Keys = new List<string>();
            SYS_SEQ seq = _repository.Find(x => x.ID.Equals(SeqID));
            int int10 = Convert.ToInt32(seq.NOW_VALUE);
            for (int i = 0; i < Count; i++)
            {
                int10 = int10 + 1;
                Keys.Add(GetHexKey(int10));
            }
            seq.NOW_VALUE = int10;
            _repository.Update(seq);
            return Keys.ToArray();
        }
    }
}