using IP_Web.DataAccess.IP;
using IP_Web.Domain.System;
using IP_Web.Service.Base.BaseModel;
using IP_Web.Service.System.Interface;
using IP_Web.Service.System.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IP_Web.ReportBase.ExecuteResult;
using System.Linq.Expressions;

namespace IP_Web.Service.System
{
    public class SysUserGroupMatchService : ServiceBase<SysUserGroupMatchViewModel, SYS_B_USER_GROUP_MATCH, SysUserGroupMatch, SYS_B_USER_GROUP_MATCH_LOG>, ISysUserGroupMatchService
    {
        public SysUserGroupMatchService()
            : this(new SysUserGroupMatch(),new SysUserGroupMatchLog())
        {

        }
        public SysUserGroupMatchService(SysUserGroupMatch usergroupmatch, SysUserGroupMatchLog usergroupmatchlog)
            : base(usergroupmatch, usergroupmatchlog)
        { }

        public override IResult Validation(SysUserGroupMatchViewModel entity)
        {
            Result result = new Result();
            result.Success = true;
            return result;
        }

        public override List<SysUserGroupMatchViewModel> GetAll(Expression<Func<SYS_B_USER_GROUP_MATCH, bool>> whereCondition)
        {
            //         var Lambdajoin = Service.GetAll(MasterFieldExpression(key)).Join(user, //第一個參數為 要加入的資料來源
            //c => c.USER_KEY,//主表要join的值
            //s => s.USER_KEY,//次表要join的值
            //(c, s) => new SysUserGroupMatchViewModel// (c,s)代表將資料集合起來
            // {
            //    USER_KEY = c.USER_KEY,
            //    USER_NAME = s.USER_NAME
            //}).OrderBy(cs => cs.ID).Where(cs => cs.ClassName == "一年級");//排序及查詢條件
            //Lambdajoin.Dump();
            SysUser user = new SysUser();
            var Lambdajoin = Entity.GetQueryable().Where(whereCondition).Join(user.GetQueryable(), c => c.USER_KEY, s => s.USER_KEY, (c, s) => new SysUserGroupMatchViewModel// (c,s)代表將資料集合起來
            {
                RPT_SEQ = c.RPT_SEQ,
                USER_GROUP_MATCH_KEY = c.USER_GROUP_MATCH_KEY,
                USER_GROUP_MATCH_SERIAL_KEY = c.USER_GROUP_MATCH_SERIAL_KEY,
                USER_KEY = c.USER_KEY,
                USER_NAME = s.USER_NAME,
                USER_ID = s.USER_ID,
                JOB_TITLE = s.JOB_TITLE
            });
            
            return Lambdajoin.ToList();
        }

		public override string[] ExportStatisticalDefinition(bool IsAuthenticated)
		{
			throw new NotImplementedException();
		}

		public override string[] ExportSheetHeader(bool IsAuthenticated)
		{
			throw new NotImplementedException();
		}

		public override string[] ExportSheetColumn(bool IsAuthenticated)
		{
			throw new NotImplementedException();
		}

		public override string ExportSheetFormName(bool IsAuthenticated)
		{
			throw new NotImplementedException();
		}
	}
}
