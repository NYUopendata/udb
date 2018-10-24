using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.Entity;
using System.Linq;
using System.Net.Mail;

namespace WijmoMvcQuery.Models
{
    public class ResultModel
    {
        public SYS_B_UNIVERSITY University { get; set; }
        public List<SYS_B_UNIVERSITY_DETAIL> UniversityDetail { get; set; }
        public List<SYS_B_UNIVERSITY_AREA> UniversityArea { get; set; }
        public List<ManagerView> UniManager { get; set; }
        public List<ManagerView> ColManager { get; set; }
        public List<ManagerView> DepManager { get; set; }
        public List<DepartmentView> Department { get; set; }
        //學校單位聯絡資訊
        public List<UnitView> UNIT { get; set; }
        public List<TeacherView> Teacher { get; set; }
    }

    public class ContactUs
    {
        public string Name { get; set; }
        public string JobTitle { get; set; }

        //[Required, ValidateEmail(ErrorMessage = "電子郵件格式錯誤")]
        public string Email { get; set; }

        public string Subject { get; set; }
        public string Message { get; set; }
        public string FileName { get; set; }
        public string Account { get; set; }
        public string PassWord { get; set; }
    }

    public interface IEmailNotification
    {
        string To { get; }
        string Subject { get; }
        string Body { get; }
        string ContactBody { get; }
        string Email { get; }
        ContactUs _view { get; set; }
    }

    public interface INotificationService
    {
        void Notify();

        void Send(string Type);
    }

    public class EmailNotification : IEmailNotification
    {
        public ContactUs _view { get; set; }

        public EmailNotification(ContactUs view)
        {
            _view = view;
        }

        public string To
        {
            get { return ConfigurationManager.AppSettings["ContactFormTo"]; }
        }

        public string Body { get { return _view.Message; } }

        public string Subject
        {
            get { return _view.Subject; }
        }

        public string ContactBody { get { return string.Format("{0}", _view.Message); } }

        public string Email
        {
            get { return _view.Email; }
        }
    }

    public class NotificationException : Exception
    {
        private string _TestMessage;
        public string TestMessage { get { return _TestMessage; } set { _TestMessage = value; } }

        public NotificationException(string Message)
        {
            _TestMessage = Message;
        }
    }

    public class EmailNotificationService : INotificationService
    {
        private readonly IEmailNotification _emailNotification;

        public EmailNotificationService(IEmailNotification emailNotification)
        {
            _emailNotification = emailNotification;
        }

        public void Notify()
        {
            using (var mail = new MailMessage())
            {
                mail.To.Add(_emailNotification.To);
                mail.From = new MailAddress(_emailNotification.To);
                mail.Subject = _emailNotification.Subject;
                mail.Body = _emailNotification.ContactBody;
                mail.IsBodyHtml = true;

                try
                {
                    SmtpClient smtpClient = new SmtpClient("webmail.yuntech.edu.tw");
                    smtpClient.Send(mail);
                }
                catch (SmtpException ex)
                {
                    throw new NotificationException(ex.Message);
                }
            }
        }

        public void Send(string Type)
        {
            using (var mail = new MailMessage())
            {
                string Body = string.Empty;
                try
                {
                    switch (Type)
                    {
                        case "Contact":
                            Body = _emailNotification.ContactBody;
                            EmailNotificationService.SendTemplatedEmail(_emailNotification.Email,
                       _emailNotification.To, _emailNotification.Subject, Body, _emailNotification);
                            break;
                    }
                }
                catch (SmtpException ex)
                {
                    throw new NotificationException(ex.Message);
                }
            }
        }

        public static void SendTemplatedEmail(string from, string to, string subject, string Body, IEmailNotification Data)
        {
            MailMessage mm = new MailMessage(from, to);
            mm.Subject = subject;
            mm.Body = Body;
            if (mm.Body != "")
            {
                mm.IsBodyHtml = true;
                SmtpClient smtpClient = new SmtpClient("webmail.yuntech.edu.tw");
                smtpClient.Send(mm);
            }
        }

        public static string GetEmailBody(string templatePath)
        {
            System.Net.WebClient objWebClient = new System.Net.WebClient();
            byte[] aRequestedHTML = null;
            string strRequestedHTML = null;
            aRequestedHTML = objWebClient.DownloadData(templatePath);
            System.Text.UTF8Encoding objUTF8 = new System.Text.UTF8Encoding();
            strRequestedHTML = objUTF8.GetString(aRequestedHTML);
            return strRequestedHTML;
        }
    }

    public class LayoutModel
    {
        /// <summary>
        /// 是否為ajax查詢頁面
        /// </summary>
        public bool isAjaxResultForm { get; set; }

        /// <summary>
        /// 查詢頁面條件
        /// </summary>
        public Dictionary<string, FormFilter> FormFilter { get; set; }

        /// <summary>
        /// 查詢條件資料來源
        /// </summary>
        public Dictionary<string, QueryItem> QueryItem { get; set; }

        /// <summary>
        /// 查詢條件其他資料來源
        /// </summary>
        public Dictionary<string, DbSet> OtherData { get; set; }

        public ResultModel DisplayData { get; set; }

        /// <summary>
        /// Query ajax js Function name
        /// </summary>
        public string QueryFunction { get; set; }

        /// <summary>
        /// 資料模組
        /// </summary>
        public string DataModel { get; set; }

        /// <summary>
        /// 呈現頁面
        /// </summary>
        public string DisplayView { get; set; }

        /// <summary>
        /// 結果頁
        /// </summary>
        public string ResultView { get; set; }

        /// <summary>
        /// 呈現查詢結果
        /// </summary>
        public IEnumerable<BaseTable> DisplayResult { get; set; }

        /// <summary>
        /// 查詢結果筆數
        /// </summary>
        public int TotalResultCount { get; set; }
    }

    public class QueryService
    {
        public LayoutModel layout { get; set; }

        private BaseForm QueryForm { get; set; }

        public QueryService()
        {
            layout = new LayoutModel();
        }

        public void Initial(string ModelName)
        {
            switch (ModelName.ToUpper())
            {
                case "TEACHERQUERY":
                    QueryForm = new TeacherQuery();
                    break;

                case "COMPLEXQUERY":
                    QueryForm = new ComplexQuery();
                    break;

                case "SIMPLEQUERY":
                    QueryForm = new SimpleQuery();
                    break;

                case "DISCIPLINE":
                    QueryForm = new Discipline();
                    break;

                case "AREA":
                    QueryForm = new Area();
                    break;

                case "UNIVERSITYLIST":
                    QueryForm = new UniversityList();
                    break;

                case "INDEX":
                    QueryForm = new Index();
                    break;
            }
            //QueryForm = Activator.CreateInstance(Type.GetType(string.Format("WijmoMvcQuery.Models.{0}", ModelName))) as BaseForm;
            layout.isAjaxResultForm = QueryForm.isAjaxResultForm;
            layout.FormFilter = QueryForm.Formfilter;
            layout.QueryItem = QueryForm.QueryConditionList;
            layout.OtherData = QueryForm.OtherData;
            layout.DataModel = QueryForm.DisplayModel;
            layout.DisplayView = QueryForm.DisplayView;
            layout.ResultView = QueryForm.ResultView;
            layout.QueryFunction = QueryForm.QueryFunction;
        }

        public void Process(FilterCollection Filter, int Pagesize, int Page)
        {
            QueryForm.Filters = Filter;
            QueryForm.DataFilter(Pagesize, Page);
            QueryForm.DataPager(Pagesize, Page);
            layout.DisplayResult = QueryForm.DisplayResult;
            layout.TotalResultCount = QueryForm.TotalResult.AsParallel().ToList().Count();
        }
    }
}