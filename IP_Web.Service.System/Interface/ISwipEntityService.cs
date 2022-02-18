using IP_Web.Domain.Service.Interface;
using IP_Web.DataAccess.IP;
using IP_Web.Domain.System.Interface;
using IP_Web.Service.System.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Infrastructure.Helper.Result.Interface;

namespace IP_Web.Service.System.Interface
{
    public interface ISwipEntityService : IService<SwipEntityViewModel, SWIP_ENTITY, ISwipEntity>
    {
        IResult ValidateFinished(string entityKey,string approvedUser,string trxDate, string cilentIP, string clientName);
    }
}