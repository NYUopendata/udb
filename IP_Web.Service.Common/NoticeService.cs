using IP_Web.DataAccess.IP;
using IP_Web.DataAccess.Repository.Interface;
using IP_Web.Domain.Common.ViewModel;
using IP_Web.Service.Base.BaseInterface;
using IP_Web.Service.Base.BaseModel;
using IP_Web.Service.Common.Interface;
using System.Collections.Generic;

namespace IP_Web.Service.Common
{
    //public class NoticeService : IService<SYS_B_NOTICE>
    //{
    //    private readonly IRepository<SYS_B_NOTICE,string> _repository;

    //    public NoticeService(IRepository<SYS_B_NOTICE, string> respository)
    //    {
    //        _repository = respository;
    //    }

    //    public DataAccess.IP.Interface.IResult Create(SYS_B_NOTICE instance)
    //    {
    //        throw new NotImplementedException();
    //    }

    //    public DataAccess.IP.Interface.IResult Update(SYS_B_NOTICE instance)
    //    {
    //        throw new NotImplementedException();
    //    }

    //    public DataAccess.IP.Interface.IResult Delete(string SeqID)
    //    {
    //        throw new NotImplementedException();
    //    }

    //    public bool IsExists(string SeqID)
    //    {
    //        throw new NotImplementedException();
    //    }

    //    public SYS_B_NOTICE GetBySeqID(string SeqID)
    //    {
    //        return this._repository.Get(x => x.NOTICE_KEY == SeqID);
    //    }

    //    public IQueryable<SYS_B_NOTICE> GetAll()
    //    {
    //        return this._repository.GetAll();
    //    }
    //}

    //public class OrdersByClientViewModel
    //{
    //    private SYS_B_NOTICE Client { get; set; } //instead of ClientView, in simple project EF Client class could be used
    //    private IEnumerable<SYS_B_NOTICE> Orders { get; set; }
    //}

    //public class NoticeService : Service<SYS_B_NOTICE>, IFormService
    //{
    //    public NoticeService(IRepository<SYS_B_NOTICE, string> respository)
    //        : base(respository)
    //    {
    //        base._repository = respository;
    //    }

    //    public SYS_B_NOTICE GetByClient(string id)
    //    {
    //        return base._repository.Get(id);
    //    }
    //}

    public class NoticeService : BaseService<SYS_B_NOTICE, NoticeViewModel>
    {
        public NoticeService(IBaseRepository<SYS_B_NOTICE> respository)
            : base(respository)
        {
            base.Repository = respository;
            base.ServiceName = "Notice";
        }
    }

    public abstract class AbstractSite
    {
        public int Id { get; set; }
    }

    public class TESTNoticeService : AbstractSite
    {
        public int Number { get; set; }
    }

    public class AbstractSiteManager : BaseService<SYS_B_NOTICE>
    {
        public AbstractSiteManager(IBaseRepository<SYS_B_NOTICE> respository)
            : base(respository)
        {
            base.Repository = respository;
        }

        public override object GenerateDataList()
        {
            return base.Repository.Select();
        }
    }
}