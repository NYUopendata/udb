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
using System.Configuration;
using IP_Web.Domain.ReportBase;
using IP_Web.Service.ReportBase;
using System.Security.Cryptography;
using IP_Web.DataAccess.IP;
using Infrastructure.DataAccess.Context;
using IP_Web.DataAccess.Repository.DbContextFactory;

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



        public IResult AddtDownloadlog(string userId, string userIp, string fileName)
        {
          
            DownloadLogViewModel downloadViewModel = new DownloadLogViewModel();
            ReportDisplayService reportDisplay = new ReportDisplayService("OpenDataHistorical");

            var historicalData = reportDisplay.GetAll().Where(x => x.REPORT_ID.Contains(fileName.Split('.')[0])).FirstOrDefault();

            DownloadLogService downloadService = new DownloadLogService();

         

            bool isTesting = Convert.ToBoolean(ConfigurationSettings.AppSettings["TestingStage"]);

            if (isTesting)
                downloadViewModel.SYSTEM_NAME = "OpenInfoTest";
            else
                downloadViewModel.SYSTEM_NAME = "OpenInfo";

            if (userId.Contains("Historical"))
            {
                downloadViewModel.EVENT_NAME = historicalData.REPORT_NAME;
                downloadViewModel.EVENT_ID = historicalData.REPORT_ID;
            }
             
            else
                downloadViewModel.EVENT_NAME = fileName;

            downloadViewModel.TRX_DATE = HEIPEntities.GetSysDateTime();
            downloadViewModel.DOWNLOAD_LOG_KEY = HEIPEntities.GetsysKey("SEQ_RPT");           
            downloadViewModel.USER_ID = userId;
            downloadViewModel.IP_ADR = userIp;
            downloadViewModel.DOWNLOAD_LOG_SERIAL_KEY = 1;
            downloadViewModel.ACTION = "Download";
            downloadViewModel.TRX_USER_KEY = "AP";
            downloadViewModel.TRX_USER_SERIAL_KEY = 1;     
            downloadViewModel.ACTIVE = "Y";
                     


            return downloadService.Add(downloadViewModel);
        }
    }
}