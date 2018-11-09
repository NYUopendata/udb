using IP_Web.DataAccess.IP;
using IP_Web.Domain.System;
using IP_Web.Service.Base.BaseModel;
using IP_Web.Service.System.Interface;
using IP_Web.Service.System.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IP_Web.ReportBase.ExecuteResult;

namespace IP_Web.Service.System
{
    public class SysSequenceService : ServiceBase<SysSequenceModel, SYS_SEQ, SysSequence>, ISysSequenceService
    {
        public SysSequenceService()
            : this(new SysSequence())
        {

        }
        public SysSequenceService(SysSequence sysseq)
            : base(sysseq)
        { }

        private string GetHexKey(int int10)
        {
            string rStr = string.Format("{0:X}", int10);
            return rStr.PadLeft(12, '0');
        }

        private int GetSysKey(string sID)
        {
            int int10;
            SysSequenceModel seq = GetSingle(x => x.ID.Equals(sID));
            int10 = Convert.ToInt32(seq.NOW_VALUE) + 1;
            seq.NOW_VALUE = int10;
            Update(seq);
            return int10;
        }

        public string GetSysDateTime()
        {
            string date = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
            return date;
        }

        public string GetsysKey(string SeqID)
        {
            string Key = GetHexKey(GetSysKey(SeqID));
            return Key;
        }

        public string[] GetsysKey(string SeqID, int Count)
        {

            List<string> Keys = new List<string>();
            SysSequenceModel seq = GetSingle(x => x.ID.Equals(SeqID));
            int int10 = Convert.ToInt32(seq.NOW_VALUE);
            for (int i = 0; i < Count; i++)
            {
                int10 = int10 + 1;
                Keys.Add(GetHexKey(int10));
            }
            seq.NOW_VALUE = int10;
            Update(seq);
            return Keys.ToArray();
        }

        public override IResult Validation(SysSequenceModel entity)
        {
            Result result = new Result();
            result.Success = true;
            return result;
        }

		public override string[] ExportStatisticalDefinition(bool IsAuthenticated)
		{
			throw new NotImplementedException();
		}

		public override string[] ExportSheetHeader(bool IsAuthenticated)
		{
			throw new NotImplementedException();
		}

		public override string[] ExportSheetColumn(bool IsAuthenticated)
		{
			throw new NotImplementedException();
		}

		public override string ExportSheetFormName(bool IsAuthenticated)
		{
			throw new NotImplementedException();
		}
	}
}
