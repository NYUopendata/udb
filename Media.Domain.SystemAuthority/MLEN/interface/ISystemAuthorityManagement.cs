using IP_Web.Domain.Repository.Interface;
using IP_Web.DataAccess.Repository.Interface;
using MediaLiteracyBackend.DataAccess.MLEN;

namespace Media.Domain.SystemAuthority.MLEN.Interface
{
    public interface ISystemAuthorityManagement : IReadOnlyRepository<B_User_Data>
    {
    }
}