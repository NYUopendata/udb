using IP_Web.Domain.Service.Report;
using IP_Web.DataAccess.Heip;
using IP_Web.Domain.System;
using IP_Web.Service.System.Interface;
using IP_Web.Service.System.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using Infrastructure.Helper.Result;
using Infrastructure.Helper.Result.Interface;

namespace IP_Web.Service.System
{
    public class DownloadLogService : ServiceBase<DownloadLogViewModel, SYS_DOWNLOAD_LOG, DownloadLog>, IDownloadLogService
    {
        public DownloadLogService()
            : this(new DownloadLog())
        {
        }

        public DownloadLogService(DownloadLog downloadLog)
            : base(downloadLog)
        { }

        public List<DownloadLogViewModel> GetDownloadCountList(string report)
        {
            throw new NotImplementedException();
        }

        public List<DownloadLogViewModel> GetDownloadList()
        {
            List<DownloadLogViewModel> query = GetAll().ToList();
            return query;
        }

        public override IResult Validation(DownloadLogViewModel entity)
        {
            Result result = new Result();
            result.Success = true;
            return result;
        }

        public IResult AddtDownloadlog(string userid, string userip, string RptName)
        {
            DownloadLogViewModel downloadViewModel = new DownloadLogViewModel();
            DownloadLogService downloadService = new DownloadLogService();

            downloadViewModel.TRX_DATE = HEIPEntities.GetSysDateTime();
            downloadViewModel.DOWNLOAD_LOG_KEY = HEIPEntities.GetsysKey("SEQ_RPT");
            downloadViewModel.RPT_NAME = RptName;
            downloadViewModel.USER_ID = userid;
            downloadViewModel.IP_ADR = userip;
            downloadViewModel.DOWNLOAD_LOG_SERIAL_KEY = 1;
            downloadViewModel.ACTION = "Download";
            downloadViewModel.TRX_USER_KEY = "AP";
            downloadViewModel.TRX_USER_SERIAL_KEY = 1;
            downloadViewModel.SYSTEM_NAME = "OpenInfo";
            downloadViewModel.ACTIVE = "Y";

            return downloadService.Add(downloadViewModel);
        }
    }
}