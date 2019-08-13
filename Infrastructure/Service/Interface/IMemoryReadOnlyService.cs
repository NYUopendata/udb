using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Service.Interface
{
    public interface IMemoryReadOnlyService<TViewModel>
    {
        IEnumerable<TViewModel> GetAllbyMemory(string itemName);
    }
}