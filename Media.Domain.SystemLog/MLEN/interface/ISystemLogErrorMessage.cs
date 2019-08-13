using IP_Web.Domain.Repository.Interface;
using MediaLiteracyBackend.DataAccess.MLEN.Record;

namespace Media.Domain.SystemLog.MLEN.Interface
{
    public interface ISystemLogErrorMessage : IReadOnlyRepository<S_Log_Error>
    {
    }
}