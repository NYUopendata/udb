using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Helper.Logging.Interface
{
    public interface IRequestCorrelationIdentifier
    {
        string CorrelationID { get; }
    }
}