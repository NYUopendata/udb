using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Service.Interface
{
    public interface IMemoryReadOnlyService<TViewModel>
    {
        IEnumerable<TViewModel> GetAllbyMemory(string itemName);
    }
}