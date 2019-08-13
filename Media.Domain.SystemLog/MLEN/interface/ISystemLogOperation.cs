using IP_Web.Domain.Repository.Interface;
using MediaLiteracyBackend.DataAccess.MLEN.Record;

namespace Media.Domain.SystemLog.MLEN.Interface
{
    public interface ISystemLogOperation : IReadOnlyRepository<S_Operation_Log>
    {
    }
}