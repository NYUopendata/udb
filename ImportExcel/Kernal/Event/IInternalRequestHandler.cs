using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.Kernal.Event
{
    public interface IInternalRequestHandler
    {
        void Handle(object @event);
    }
}
