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


        public List<HistoricalReportViewModel> HistoricalReportList()
        {
            List<HistoricalReportViewModel> reulstData = new List<HistoricalReportViewModel>();

            reulstData.Add(new HistoricalReportViewModel { RPT_ID = "Student_RPT_01", RPT_NAME = "學生類：1.學生數" });
            reulstData.Add(new HistoricalReportViewModel { RPT_ID = "Student_RPT_02", RPT_NAME = "學生類：2.畢業生數" });
            reulstData.Add(new HistoricalReportViewModel { RPT_ID = "Student_RPT_03", RPT_NAME = "學生類：3.學士班以下延修生數" });
            reulstData.Add(new HistoricalReportViewModel { RPT_ID = "Student_RPT_04", RPT_NAME = "學生類：4.外國學生數" });
            reulstData.Add(new HistoricalReportViewModel { RPT_ID = "Student_RPT_05", RPT_NAME = "學生類：5.僑生、港澳生數" });
            reulstData.Add(new HistoricalReportViewModel { RPT_ID = "Student_RPT_06", RPT_NAME = "學生類：6.大陸學位生數" });
            reulstData.Add(new HistoricalReportViewModel { RPT_ID = "Student_RPT_07", RPT_NAME = "學生類：7.本國學生出國進修交流" });
            reulstData.Add(new HistoricalReportViewModel { RPT_ID = "Student_RPT_08", RPT_NAME = "學生類：8.修讀校際選課人次" });
            reulstData.Add(new HistoricalReportViewModel { RPT_ID = "Student_RPT_09", RPT_NAME = "學生類：9.修讀輔系人次" });
            reulstData.Add(new HistoricalReportViewModel { RPT_ID = "Student_RPT_10", RPT_NAME = "學生類：10.修讀雙主修人次" });
            reulstData.Add(new HistoricalReportViewModel { RPT_ID = "Student_RPT_11", RPT_NAME = "學生類：11.學校建立跨國學位合作（雙聯學制）之校數" });
            reulstData.Add(new HistoricalReportViewModel { RPT_ID = "Student_RPT_14", RPT_NAME = "學生類：12.生師比" });
            reulstData.Add(new HistoricalReportViewModel { RPT_ID = "Student_RPT_17_1", RPT_NAME = "學生類：13-1.註冊率" });
            reulstData.Add(new HistoricalReportViewModel { RPT_ID = "Student_RPT_17_2", RPT_NAME = "學生類：13-2.註冊率" });
            reulstData.Add(new HistoricalReportViewModel { RPT_ID = "School_RPT_05", RPT_NAME = "學生類：14.休學人數" });
            reulstData.Add(new HistoricalReportViewModel { RPT_ID = "School_RPT_06", RPT_NAME = "學生類：15.退學人數" });
            reulstData.Add(new HistoricalReportViewModel { RPT_ID = "Student_RPT_18_1", RPT_NAME = "學生類：16-1.課程資訊-一般大學" });
            reulstData.Add(new HistoricalReportViewModel { RPT_ID = "Student_RPT_18_2", RPT_NAME = "學生類：16-2.課程資訊-技專校院" });
            reulstData.Add(new HistoricalReportViewModel { RPT_ID = "Student_RPT_19", RPT_NAME = "學生類：17.畢業生流向與薪資概況" });
            
            reulstData.Add(new HistoricalReportViewModel { RPT_ID = "Student_RPT_15_1", RPT_NAME = "教職類：1-1.專任教師數" });
            reulstData.Add(new HistoricalReportViewModel { RPT_ID = "Student_RPT_15_2", RPT_NAME = "教職類：1-2.專任教師數增減比率" });
            reulstData.Add(new HistoricalReportViewModel { RPT_ID = "Student_RPT_16", RPT_NAME = "教職類：2.外籍專任教師數" });

            reulstData.Add(new HistoricalReportViewModel { RPT_ID = "School_RPT_01", RPT_NAME = "校務類：1.學生宿舍床位數" });
            reulstData.Add(new HistoricalReportViewModel { RPT_ID = "School_RPT_02", RPT_NAME = "校務類：2.學雜費收費基準" });
            reulstData.Add(new HistoricalReportViewModel { RPT_ID = "School_RPT_03", RPT_NAME = "校務類：3.弱勢學生助學計畫助學金學生數" });
            reulstData.Add(new HistoricalReportViewModel { RPT_ID = "School_RPT_04", RPT_NAME = "校務類：4.學雜費減免人數" });
            reulstData.Add(new HistoricalReportViewModel { RPT_ID = "School_RPT_12", RPT_NAME = "校務類：5.圖書館統計" });
            reulstData.Add(new HistoricalReportViewModel { RPT_ID = "School_RPT_13", RPT_NAME = "校務類：6.校舍及校地面積" });

            reulstData.Add(new HistoricalReportViewModel { RPT_ID = "Finance_RPT_01_1", RPT_NAME = "財務類：1-1.公立各校財務報表公告網址" });
            reulstData.Add(new HistoricalReportViewModel { RPT_ID = "Finance_RPT_01_2", RPT_NAME = "校務類：1-2.私立各校財務報表公告網址" });
            reulstData.Add(new HistoricalReportViewModel { RPT_ID = "Finance_RPT_02_1", RPT_NAME = "財務類：2-1.公立學校財務相關比率" });
            reulstData.Add(new HistoricalReportViewModel { RPT_ID = "Finance_RPT_02_2_1", RPT_NAME = "校務類：2-2-1.私立學校財務相關比率" });
            reulstData.Add(new HistoricalReportViewModel { RPT_ID = "Finance_RPT_02_2_2", RPT_NAME = "財務類：2-2-2.私立學校各項收入情形" });
            reulstData.Add(new HistoricalReportViewModel { RPT_ID = "Finance_RPT_02_2_3", RPT_NAME = "校務類：2-2-3.私立學校各項經常支出情形" });
            reulstData.Add(new HistoricalReportViewModel { RPT_ID = "Finance_RPT_02_2_4", RPT_NAME = "財務類：2-2-4.私立學校各項資本支出情形" });
            reulstData.Add(new HistoricalReportViewModel { RPT_ID = "Finance_RPT_03_1", RPT_NAME = "校務類：3-1.公立各校採購案件公告網址" });
            reulstData.Add(new HistoricalReportViewModel { RPT_ID = "Finance_RPT_03_2", RPT_NAME = "校務類：3-2.私立各校採購案件公告網址" });
            reulstData.Add(new HistoricalReportViewModel { RPT_ID = "Finance_RPT_04_1_1", RPT_NAME = "校務類：4-1-1.查核公立各校財務狀況之結果" });
            reulstData.Add(new HistoricalReportViewModel { RPT_ID = "Finance_RPT_04_1_2", RPT_NAME = "財務類：4-1-2.查核公立各校財務狀況結果及追蹤辦理情形" });
            reulstData.Add(new HistoricalReportViewModel { RPT_ID = "Finance_RPT_04_2_1", RPT_NAME = "校務類：4-2-1.委託會計師查核私立各校財務狀況之結果" });
            reulstData.Add(new HistoricalReportViewModel { RPT_ID = "Finance_RPT_04_2_2", RPT_NAME = "財務類：4-2-2.委託會計師查核私立各校財務狀況結果及追蹤辦理情形" });

            return reulstData;
        }

        public IResult AddtDownloadlog(string userid, string userip, string RptName,string ControllerName)
        {
            DownloadLogViewModel downloadViewModel = new DownloadLogViewModel();
            DownloadLogService downloadService = new DownloadLogService();
            bool isTesting = Convert.ToBoolean(ConfigurationSettings.AppSettings["TestingStage"]);

            if (isTesting)
                downloadViewModel.SYSTEM_NAME = "OpenInfoTest";
            else
                downloadViewModel.SYSTEM_NAME = "OpenInfo";

            if (userid.Contains("Historical"))
            {
                downloadViewModel.RPT_NAME = HistoricalReportList().Where(x => x.RPT_ID.Contains(RptName.Split('.')[0])).Select(x => x.RPT_NAME).FirstOrDefault();
                downloadViewModel.RPT_CLASS = RptName.Split('_')[0];
            }
            else
                downloadViewModel.RPT_NAME = RptName;

            downloadViewModel.TRX_DATE = HEIPEntities.GetSysDateTime();
            downloadViewModel.DOWNLOAD_LOG_KEY = HEIPEntities.GetsysKey("SEQ_RPT");           
            downloadViewModel.USER_ID = userid;
            downloadViewModel.IP_ADR = userip;
            downloadViewModel.DOWNLOAD_LOG_SERIAL_KEY = 1;
            downloadViewModel.ACTION = "Download";
            downloadViewModel.TRX_USER_KEY = "AP";
            downloadViewModel.TRX_USER_SERIAL_KEY = 1;     
            downloadViewModel.ACTIVE = "Y";
            downloadViewModel.CONTROLLER_NAME = ControllerName.Split('.')[1];
           

            return downloadService.Add(downloadViewModel);
        }
    }
}