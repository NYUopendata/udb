using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;
using System.Web;

namespace C1MvcQueryCheck.Models
{
    public class DataAcsessLayer
    {
    }

    //public interface IRepository
    //{
    //}

    //public interface IRepository<T> : IRepository, IDisposable
    //    where T : class, new() 
    //{
    //    T Add(T item);

    //    T Get(object id);

    //    T Get(Expression<Func<T, bool>> predicate);

    //    IQueryable<T> GetAll();

    //    IQueryable<T> GetAll(Expression<Func<T, bool>> predicate);

    //    void Update(T item);

    //    void Delete(T item);
    //}

    //public class DbContextModule : IHttpModule
    //{
    //    public void Init(HttpApplication context)
    //    {
    //        context.BeginRequest += context_BeginRequest;
    //        context.EndRequest += context_EndRequest;
    //    }

    //    public void Dispose()
    //    {
    //    }

    //    private void context_BeginRequest(object sender, EventArgs e)
    //    {
    //        HttpApplication application = (HttpApplication)sender;
    //        HttpContext httpContext = application.Context;

    //        httpContext.Items.Add(Repository, new ProjectEntities());
    //    }

    //    private void context_EndRequest(object sender, EventArgs e)
    //    {
    //        HttpApplication application = (HttpApplication)sender;
    //        HttpContext httpContext = application.Context;

    //        var entities = (ProjectEntities)httpContext.Items[Repository.ContextKey];

    //        entities.Dispose();
    //        entities = null;

    //        application.Context.Items.Remove(Repository.ContextKey);
    //    }
    //}

    //public abstract class Repository<T> : IRepository<T> where T : class, new()
    //{
    //    protected Repository()
    //    {
    //        if (HttpContext.Current == null)
    //        {
    //            throw new Exception("Cannot create repository - current HttpContext is null.");
    //        }

    //        _entities = (ProjectEntities)HttpContext.Current.Items[Repository.ContextKey];

    //        if (_entities == null)
    //        {
    //            throw new Exception("Cannot create repository - no DBContext in the current HttpContext.");
    //        }
    //    }

    //    private ProjectEntities _entities;

    //    public T Add(T item)
    //    {
    //        _entities.Set<T>().Add(item);
    //        _entities.SaveChanges();

    //        return item;
    //    }

    //    public T Get(object id)
    //    {
    //        return _entities.Set<T>().Find(id);
    //    }

    //    public T Get(Expression<Func<T, bool>> predicate)
    //    {
    //        return _entities.Set<T>().AsQueryable().FirstOrDefault(predicate);
    //    }

    //    public IQueryable<T> GetAll()
    //    {
    //        return _entities.Set<T>().AsQueryable();
    //    }

    //    public IQueryable<T> GetAll(Expression<Func<T, bool>> predicate)
    //    {
    //        return _entities.Set<T>().AsQueryable().Where(predicate);
    //    }

    //    public void Update(T item)
    //    {
    //        _entities.Entry(item).State = EntityState.Modified;
    //        _entities.SaveChanges();
    //    }

    //    public void Delete(T item)
    //    {
    //        _entities.Set<T>().Remove(item);
    //        _entities.SaveChanges();
    //    }

    //    public void Dispose()
    //    {
    //        this.Dispose();
    //    }
    //}

}