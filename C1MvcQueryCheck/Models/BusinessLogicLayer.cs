using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Web;

namespace C1MvcQueryCheck.Models
{
    public class BusinessLogicLayer
    {
    }

    //public abstract class Logic<TRepository> where TRepository : class, IRepository, new()
    //{
    //    private static Expression<Func<TRepository>> _x = () => new TRepository();
    //    private static Func<TRepository> _compiled = _x.Compile();

    //    protected Logic()
    //    {
    //        Repository = _compiled();
    //    }

    //    protected internal TRepository Repository { get; private set; }
    //}

    //public class AdminLogic
    //{
    //    private readonly IRepository<SYS_EMPIRE_USER> _userRepository;

    //    public AdminLogic(IRepository<SYS_EMPIRE_USER> userRepository)
    //    {
    //        _userRepository = userRepository;
    //    }

    //}

    //public class AdminRepository : Repository<SYS_EMPIRE_USER>
    //{
    //    public SYS_EMPIRE_USER GetByUserID(string USER_ID)
    //    {
    //        return Get(x => x.USER_ID == USER_ID);
    //    }
    //}
}