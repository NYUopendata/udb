using IP_Web.Domain.Service.Interface;
using IP_Web.DataAccess.IP;
using IP_Web.Domain.System.Interface;
using IP_Web.Service.System.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Service.System.Interface
{
    public interface ISysNoticeService : IService<SysNoticeViewModel, SYS_B_NOTICE, ISysNotice>
    {
        List<SysNoticeViewModel> GetSysNoticeList();

        List<SysNoticeViewModel> GetSysNoticeList(string NoticeKey);
    }
}