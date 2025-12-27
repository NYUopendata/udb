using ImportExcel.Queries.OpenData;
using IP_Web.DataAccess.IP;
using IP_Web.Domain.System;
using IP_Web.Service.System;
using NPOI.SS.UserModel;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ImportExcel.Ulist
{
    public partial class FrmOpendataUserNotification : BaseForm, ImportAction
    {
        public FrmOpendataUserNotification()
        {
            InitializeComponent();
        }

        public DataTable Data()
        {
            throw new NotImplementedException();
        }

        public bool ProcessSummary()
        {
            UniversityContactQueryService contact = new UniversityContactQueryService();
            SysUserService userService = new SysUserService(new SysUser(), new SysUserLog());
            var lists = contact.UniversityList;
            
            foreach (var user in lists)
            {
                var notOpen = user.UniversityName.Contains("空中") is false;
                var notTest = user.UniversityName.Contains("測試") is false;
                if (notOpen  || notTest )
                {
                    userService.PermissionReset(user.Id, "auto", "auto");
                    userService.SendPasswordMail(user.Id);
                    //if (user.Id == "PrivateTest")
                    //    userService.SendPasswordMail(user.Id);
                }
            }
            return true;
        }

        public void SqlExecute(DataTable data)
        {
            throw new NotImplementedException();
        }

        public bool StudentImport(ISheet Sheet, ref DataTable dt)
        {
            throw new NotImplementedException();
        }
    }
}