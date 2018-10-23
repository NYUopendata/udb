using AutoMapper;
using IP_Web.DataAccess.IP;
using IP_Web.Domain.Common.Interface;
using IP_Web.Service.Base.BaseInterface;
using IP_Web.Service.Common.Interface;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Linq.Expressions;

namespace IP_Web.Service.Common
{
    //public abstract class Service<T> : IService<T> where T : class
    //{
    //    public IRepository<T, string> _repository;

    //    public Service(IRepository<T, string> respository)
    //    {
    //        _repository = respository;
    //    }

    //    public IResult Create(T instance)
    //    {
    //        if (instance == null)
    //        {
    //            throw new ArgumentException();
    //        }

    //        IResult result = new Result(false);

    //        try
    //        {
    //            this._repository.Create(instance);
    //            result.Success = true;
    //        }
    //        catch (Exception ex)
    //        {
    //            result.Exception = ex;
    //        }

    //        return result;
    //    }

    //    public IResult Update(T instance)
    //    {
    //        if (instance == null)
    //        {
    //            throw new ArgumentException();
    //        }

    //        IResult result = new Result(false);

    //        try
    //        {
    //            this._repository.Update(instance);
    //            result.Success = true;
    //        }
    //        catch (Exception ex)
    //        {
    //            result.Exception = ex;
    //        }
    //        return result;
    //    }

    //    public IResult Delete(string SeqID)
    //    {
    //        IResult result = new Result(false);

    //        if (!this.IsExists(SeqID))
    //        {
    //            result.Messages = "找不到資料";
    //        }

    //        try
    //        {
    //            var instance = this.GetBySeqID(SeqID);
    //            this._repository.Delete(instance);
    //            result.Success = true;
    //        }
    //        catch (Exception ex)
    //        {
    //            result.Exception = ex;
    //        }
    //        return result;
    //    }

    //    public bool IsExists(string SeqID)
    //    {
    //        if (this.GetBySeqID(SeqID) == null)
    //            return false;
    //        else
    //            return true;
    //    }

    //    public T GetBySeqID(string SeqID)
    //    {
    //        return this._repository.Get(SeqID);
    //    }

    //    public IQueryable<T> GetAll()
    //    {
    //        return this._repository.GetAll();
    //    }
    //}
    //public interface IMappingEngine
    //{
    //    Func<T1, T2> Map<T1, T2>();
    //}

    //public class MapProjection<T1>
    //{
    //    private readonly IEnumerable<T1> list;
    //    private readonly IMappingEngine engine;

    //    internal MapProjection(IEnumerable<T1> list, IMappingEngine engine)
    //    { this.list = list; this.engine = engine; }

    //    public IEnumerable<T2> To<T2>()
    //    {
    //        return list.Select(engine.Map<T1, T2>());
    //    }
    //}

    public interface IViewModel
    {
    }

    //public class NoticeViewModel : IViewFactory
    //{
    //    public IList<TView> CreateView<TView>()
    //    {
    //        throw new NotImplementedException();
    //    }

    //    public TView CreateView<TInput, TView>(TInput input)
    //    {
    //        throw new NotImplementedException();
    //    }

    //    public Type GetViewType()
    //    {
    //        throw new NotImplementedException();
    //    }

    //    public string GetServiceName()
    //    {
    //        throw new NotImplementedException();
    //    }
    //}

    //public abstract class Service<T> : IService<T>
    //{
    //    private readonly IRepository<T> _repository;

    //    public Service(IRepository<T> respository)
    //    {
    //        _repository = respository;
    //    }

    //    public IResult Create(T instance)
    //    {
    //        throw new NotImplementedException();
    //    }

    //    public IResult Update(T instance)
    //    {
    //        throw new NotImplementedException();
    //    }

    //    public IResult Delete(string SeqID)
    //    {
    //        IResult result = new Result(false);

    //        if (!this.IsExists(SeqID))
    //        {
    //            result.Messages = "找不到資料";
    //        }

    //        try
    //        {
    //            var instance = this.GetBySeqID(SeqID);
    //            this._repository.Delete(instance);
    //            result.Success = true;
    //        }
    //        catch (Exception ex)
    //        {
    //            result.Exception = ex;
    //        }
    //        return result;
    //    }

    //    public bool IsExists(string SeqID)
    //    {
    //        return this._repository.GetAll().Any(x => x.NOTICE_KEY == SeqID);
    //    }

    //    public T GetBySeqID(string SeqID)
    //    {
    //        return this._repository.Get(x => x.NOTICE_KEY == SeqID);
    //    }

    //    public IQueryable<T> GetAll()
    //    {
    //        return this._repository.GetAll();
    //    }
    //}

    //public class TestService:Service<SBR_REPORT_GROUP>
    //{
    //}

    //abstract class ItemBase { }
    //class AskItem : ItemBase { }
    //class BlogItem : ItemBase { }
    //class ProvderA : ProviderBase<AskItem>
    //{
    //}
    //class ProvderB : ProviderBase<BlogItem>
    //{
    //    public override BlogItem Get()
    //    {
    //        throw new NotImplementedException();
    //    }
    //}
    //abstract class ProviderBase<T> where T : ItemBase
    //{
    //    public abstract T Get();
    //}
}