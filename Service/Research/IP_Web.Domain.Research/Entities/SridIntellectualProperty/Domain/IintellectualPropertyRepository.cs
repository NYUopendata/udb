using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IP_Web.DataAccess.Heip;

namespace IP_Web.Domain.Research.Entities.SridIntellectualProperty.Domain
{
    public interface IintellectualPropertyRepository : IP_Web.Domain.Research.Kernal.IRepository<IntellectualPropertyOperation>
    {
        IntellectualPropertyOperation Add(IntellectualPropertyOperation order);

        void Update(IntellectualPropertyOperation order);

        Task<IntellectualPropertyOperation> GetAsync(int orderId);
    }
}
