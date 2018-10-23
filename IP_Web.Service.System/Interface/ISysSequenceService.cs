using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Service.System.Interface
{
    public interface ISysSequenceService
    {
        string GetSysDateTime();
        string GetsysKey(string SeqID);
        string[] GetsysKey(string SeqID, int Count);
    }
}
