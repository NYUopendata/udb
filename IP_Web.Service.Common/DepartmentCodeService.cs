using AutoMapper;
using IP_Web.DataAccess.IP;
using IP_Web.DataAccess.Repository.Interface;
using IP_Web.DataAccess.Repository.Repository;
using IP_Web.Domain.Common.ViewModel;
using IP_Web.Service.Base.BaseModel;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Service.Common
{
    public class DepartmentCodeService : BaseService<SYS_DEP_CODE, DepartmentCodeViewModel>
    {
        public DepartmentCodeService(IBaseRepository<SYS_DEP_CODE> respository)
            : base(respository)
        {
            base.Repository = respository;
            base.ServiceName = "DepartmentCode";
        }

        public override IList<SYS_DEP_CODE> Select(System.Linq.Expressions.Expression<Func<SYS_DEP_CODE, bool>> predicate = null, System.Linq.Expressions.Expression<Func<SYS_DEP_CODE, string>> orderBy = null, string includeProperties = "")
        {
            return base.Select(a => a.CLASS_ID != "9999",a=>a.CLASS_ID);
        }
    }

    public interface IBusiness
    {
        InvestmentReturn GetReturn();
    }

    public interface ISerializer
    {
        string Serialize<T>(T deserialized);

        T Deserialize<T>(string serialized); // <out T>
    }

    public class JsonSerializer : ISerializer
    {
        public string Serialize<T>(T deserialized)
        {
            return JsonConvert.SerializeObject(deserialized);
        }

        public T Deserialize<T>(string serialized)
        {
            return JsonConvert.DeserializeObject<T>(serialized);
        }
    }

    public interface IRetailBusiness : IBusiness
    {
        double GrossRevenue { get; set; }
    }

    public abstract class InvestmentReturn
    {
        public double ProfitElement { get; set; }

        public abstract double GetInvestmentProfit();

        public double CalculateBaseProfit()
        {
            return 2;
        }
    }

    public abstract class InvestmentReturn<T> : InvestmentReturn where T : IBusiness
    {
        public T Business { get; set; }
    }

    public class RetailInvestment : InvestmentReturn<IRetailBusiness>
    {
        // this won't compile; see **Variation** below for resolution to this problem...
        //public RetailInvestmentReturn(IRetailBusiness retail)
        //{
        //    Business = retail;
        //}

        public override double GetInvestmentProfit()
        {
            ProfitElement = Business.GrossRevenue;
            return CalculateBaseProfit();
        }
    }

    public abstract class EntityBaseClass
    {
    }

    public abstract class BusinessBaseClass<T> : EntityBaseClass, IBusiness where T : InvestmentReturn, new()
    {
        public virtual InvestmentReturn GetReturn()
        {
            return new T();
        }
    }

    public class BookShop : BusinessBaseClass<RetailInvestment>, IRetailBusiness
    {
        public double GrossRevenue { get; set; }

        public BookShop(double grossRevenue)
        {
            GrossRevenue = grossRevenue;
        }

        // commented because not inheriting from EntityBaseClass directly
        // public InvestmentReturn GetReturn()
        // {
        //     return new RetailInvestmentReturn(this);
        // }
    }

    //public interface NoticeRetailBusiness : IBusinessService
    //{
    //    IList<SYS_B_NOTICE> GenerateDataList();
    //}
}