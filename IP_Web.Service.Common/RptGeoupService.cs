using AutoMapper;
using IP_Web.DataAccess.IP;
using IP_Web.DataAccess.Repository.Interface;
using IP_Web.DataAccess.Repository.Repository;
using IP_Web.Service.BaseInterface;
using IP_Web.Service.BaseModel;
using IP_Web.Service.Common.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

namespace IP_Web.Service.Common
{


    //public abstract class ServiceBase<T> : LoggerBase, IService<T> 
    // T table Name
    //M Model class
    // E repository type class of table

    public interface ServiceAction
    {
        void AddNew(string Parameter);

    }
    //public class RptGeoupService : IRptGroupService
    //{
    //    private readonly IBaseRepository<SBR_REPORT_GROUP> _repository;

    //    public RptGeoupService(IBaseRepository<SBR_REPORT_GROUP> respository)
    //    {
    //        _repository = respository;
    //    }

    //    public IResult Create(DataAccess.IP.SBR_REPORT_GROUP instance)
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

    //    public IResult Update(DataAccess.IP.SBR_REPORT_GROUP instance)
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
    //        if (this._repository.Find(x => x.REPORT_GROUP_KEY == SeqID) == null)
    //            return false;
    //        else
    //            return true;
    //    }

    //    public DataAccess.IP.SBR_REPORT_GROUP GetBySeqID(string SeqID)
    //    {
    //        return this._repository.Find(x => x.REPORT_GROUP_KEY == SeqID);
    //    }

    //    public IQueryable<SBR_REPORT_GROUP> GetAll()
    //    {
    //        //var Log = this._AplTblLogService.GetAll().AsQueryable().AsNoTracking()
    //        //        .Where(x => x.LABOR_ID == LABORID).OrderByDescending(x => x.TRANDATE).AsEnumerable()
    //        //        .Select(x => new CLA01Web.Models.ViewModels.AplTblViewModel.AplTblLogModel()
    //        //        {
    //        //            RGSTN = x.RGSTN,
    //        //            USER_ID = x.USER_ID,
    //        //            REASON = x.REASON,
    //        //            TRANTYPE = x.TRANTYPE,
    //        //            RECNO = x.RECNO,
    //        //            TRANDATE = Share.ConvertFromADtoDateTW(x.TRANDATE.ToShortDateString()) + "　" + x.TRANDATE.ToLongTimeString()
    //        //        }).ToList();
    //        //var RptGroup = this._repository.GetAll()
    //        //    .Select(x => new RptTblViewModel()
    //        //    {
    //        //        REPORT_GROUP_KEY = x.REPORT_GROUP_KEY,
    //        //        GROUP_ID = x.GROUP_ID,
    //        //        GROUP_NAME = x.GROUP_NAME,
    //        //        GROUP_DESC = x.GROUP_DESC,
    //        //        GROUP_SEQ=x.GROUP_SEQ,
    //        //        TRX_DATE = x.TRX_DATE,
    //        //        USER_NAME = ""
    //        //    }).ToList();
    //        return this._repository.Select().AsQueryable<SBR_REPORT_GROUP>();
    //    }
    //}
}