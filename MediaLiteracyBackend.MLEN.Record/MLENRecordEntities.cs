using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MediaLiteracyBackend.DataAccess.MLEN
{
    public partial class MLENRecordEntities
	{
	 public partial class MLENRecord
		{
		public MLENRecord(bool SetConfiguration) : base("name=MLENRecordEntities")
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
	}
	}
}
