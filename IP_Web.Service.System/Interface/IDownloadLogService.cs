using IP_Web.Domain.Service.Interface;
using IP_Web.DataAccess.Heip;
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
    public interface IDownloadLogService : IService<DownloadLogViewModel, SYS_DOWNLOAD_LOG, IDownloadLog>
    {
        List<DownloadLogViewModel> GetDownloadList();

        List<DownloadLogViewModel> GetDownloadCountList(string report);

        IResult AddtDownloadlog(string userId, string userIp,string hostip,string eventid, string fileName);
    }
}