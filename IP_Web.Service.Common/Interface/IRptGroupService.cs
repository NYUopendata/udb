using IP_Web.DataAccess.IP;
using IP_Web.ReportBase.ExecuteResult;
using IP_Web.Service.BaseInterface;
using System.Linq;

namespace IP_Web.Service.Common.Interface
{
    public interface IRptGroupService
    {
        IResult Create(SBR_REPORT_GROUP instance);

        IResult Update(SBR_REPORT_GROUP instance);

        IResult Delete(string SeqID);

        bool IsExists(string SeqID);

        SBR_REPORT_GROUP GetBySeqID(string SeqID);

        IQueryable<SBR_REPORT_GROUP> GetAll();
    }
}