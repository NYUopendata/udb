using IP_Web.Domain.Service.Interface;
using IP_Web.Service.System.Interface;
using OpenData.ActionFilter;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace OpenData.Controllers.ReportBase
{
    [SessionExpireFilter]
    [CreateMenu]
    [ActionTimeAttribute]
    public abstract class MasterFormBaseController<TViewModel, TEntity, TRepository> : EditFormBaseController<TViewModel, TEntity, TRepository>
    where TEntity : class
    {
        public abstract bool IsDetialEditForm { get; }

        public MasterFormBaseController(IService<TViewModel, TEntity, TRepository> service, ISysSequenceService sysSeqService) :base(service, sysSeqService)
        {

        }
    }
}