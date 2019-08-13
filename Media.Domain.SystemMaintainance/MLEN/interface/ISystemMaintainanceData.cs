using IP_Web.Domain.Repository.Interface;
using MediaLiteracyBackend.DataAccess.MLEN;

namespace Media.Domain.SystemMaintainance.MLEN.Interface
{
    public interface ISystemMaintainanceData : IReadOnlyRepository<B_Project_Data>
    {
    }
}