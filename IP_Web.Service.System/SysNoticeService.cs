using IP_Web.DataAccess.IP;
using IP_Web.Domain.System;
using IP_Web.Service.System.Interface;
using IP_Web.Service.System.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using IP_Web.Domain.Service.Report;
using Infrastructure.Helper.Result.Interface;
using Infrastructure.Helper.Result;

namespace IP_Web.Service.System
{
    public class SysNoticeService : ServiceBase<SysNoticeViewModel, SYS_B_NOTICE, SysNotice, SYS_B_NOTICE_LOG>, ISysNoticeService
    {
        public SysNoticeService()
            : this(new SysNotice(), new SysNoticeLog())
        {
        }

        public SysNoticeService(SysNotice obj, SysNoticeLog log)
            : base(obj, log)
        { }

        public List<SysNoticeViewModel> GetSysNoticeList()
        {
            var query = GetAll().Where(x => x.WEB_SITE.ToUpper().Contains("OPENDATA")).OrderByDescending(x => x.RPT_SEQ).AsQueryable().ToList();
            return query;
        }

        public override IResult Validation(SysNoticeViewModel entity)
        {
            Result result = new Result();
            result.Success = true;
            return result;
        }

        public List<SysNoticeViewModel> GetSysNoticeList(string NoticeKey)
        {
            var sysNoticeList = GetAll().Where(x => x.NOTICE_KEY == NoticeKey).ToList();
            return sysNoticeList;
        }
    }
}