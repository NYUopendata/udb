using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Common.Interface
{
    public interface IMapFrom<T>
    {
        void Generate();
    }
}