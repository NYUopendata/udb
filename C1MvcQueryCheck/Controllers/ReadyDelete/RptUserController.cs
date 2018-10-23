using C1MvcQueryCheck.Helpers;
using C1MvcQueryCheck.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace C1MvcQueryCheck.Controllers
{
    //[Authorize]
    //public class RptUserController : Controller
    //{
    //    private ProjectEntities db = new ProjectEntities();

    //    // GET: EmpireUser
    //    [Route]
    //    public async Task<ActionResult> Index()
    //    {
    //        int Page = 1;
    //        var User = db.User.OrderBy(a => a.USER_ID).Skip((Page - 1) * PagerExtension.PageSize).Take(PagerExtension.PageSize).ToList();
    //        IPPager customPager = new IPPager { PageIndex = 1, PageSize = PagerExtension.PageSize, ItemTotalCount = User.Count() };
    //        ViewData["customPager"] = customPager;
    //        ViewData["page"] = Page;
    //        ViewData["pageSize"] = PagerExtension.PageSize;
    //        return View(User);
    //    }

    //    public async Task<ActionResult> Details(string USER_KEY)
    //    {
    //        if (USER_KEY == null)
    //        {
    //            return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
    //        }
    //        SYS_B_USER person = await db.User.Where(p => p.USER_KEY.Equals(USER_KEY)).SingleAsync();
    //        if (person == null)
    //        {
    //            return HttpNotFound();
    //        }
    //        return View(person);
    //    }

    //    // GET: People/Create
    //    public ActionResult Create()
    //    {
    //        return View();
    //    }

    //    // GET: People/Edit/5
    //    public async Task<ActionResult> Edit(string USER_KEY)
    //    {
    //        if (USER_KEY == null)
    //        {
    //            return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
    //        }
    //        var person = await db.User
    //                    .Where(p => p.USER_KEY == USER_KEY)
    //                    .SingleAsync();


    //        if (person == null)
    //        {
    //            return HttpNotFound();
    //        }
    //        return View(person);
    //    }

    //    // POST: People/Edit/5
    //    // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
    //    // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
    //    [HttpPost]
    //    [ValidateAntiForgeryToken]
    //    public async Task<ActionResult> Edit([Bind(Include = "USER_KEY,USER_SERIAL_KEY,USER_ID,USER_NAME,JOB_TITLE,E_MAIL,TELEPHONE,PASSWORD,IP_ADR,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY")] SYS_B_USER user)
    //    {
    //        if (ModelState.IsValid)
    //        {
    //            db.Entry(user).State = EntityState.Modified;
                
    //            user.TRX_USER_KEY = UserExtended.GetUserKey(User);
    //            user.USER_SERIAL_KEY = user.USER_SERIAL_KEY + 1;
    //            user.TRX_DATE = ProjectEntities.GetSysDateTime();
    //            user.TRX_USER_SERIAL_KEY = user.TRX_USER_SERIAL_KEY + 1;
                
    //            await db.SaveChangesAsync();
    //            return RedirectToAction("Index");
    //        }
    //        return View(user);
    //    }

    //    [HttpPost]
    //    [ValidateAntiForgeryToken]
    //    public async Task<ActionResult> Create([Bind(Include = ",USER_ID,USER_NAME,JOB_TITLE,E_MAIL,TELEPHONE,EXTENSION,PASSWORD,IP_ADR")] SYS_B_USER user)
    //    {
    //        if (ModelState.IsValid)
    //        {
    //            user.USER_KEY = ProjectEntities.GetsysKey("SEQ_RPT");
    //            user.USER_SERIAL_KEY = 1;
    //            user.PASSWORD = Guid.NewGuid().ToString();
    //            user.FIRST_TIME = "N";
    //            user.ACTIVE = "Y";
    //            user.TRX_DATE = ProjectEntities.GetSysDateTime();
    //            user.TRX_USER_KEY = UserExtended.GetUserKey(User);
    //            user.TRX_USER_SERIAL_KEY = 1;
    //            db.User.Add(user);
    //            try
    //            {
    //                await db.SaveChangesAsync();
    //            }
    //            catch (DbUpdateConcurrencyException e)
    //            {
    //                string ErrorMsg = e.Message;
    //            }
    //            catch(Exception e){}

                
    //            return RedirectToAction("Index");
    //        }

    //        return View(user);
    //        //if (ModelState.IsValid)
    //        //{
    //        //    DataTable dtMaster;
    //        //    DataSet dsAdd = Client.ActiveucClient.GetDataSet(string.Format(@"SELECT * FROM SYS_EMPIRE_USER WHERE 1=1"));
    //        //    dtMaster = dsAdd.Tables[0];
    //        //    DataRow drNew = dtMaster.NewRow();
    //        //    drNew["USER_KEY"] = Client.ActiveucClient.GetSysKey("SEQ_RPT", 1)[0];
    //        //    drNew["USER_SERIAL_KEY"] = 1;
    //        //    drNew["USER_ID"] = user.USER_ID;
    //        //    drNew["USER_NAME"] = user.USER_NAME;
    //        //    drNew["LINE_ID"] = user.LINE_ID;
    //        //    drNew["PASSWORD"] = user.PASSWORD;
    //        //    drNew["ACTIVE"] = "Y";
    //        //    drNew["TRX_DATE"] = Client.ActiveucClient.GetSysDateTime();
    //        //    drNew["TRX_USER_KEY"] = "000000000001";
    //        //    drNew["TRX_USER_SERIAL_KEY"] = 1;
    //        //    dtMaster.Rows.Add(drNew);
    //        //    dtMaster.AcceptChanges();

    //        //    Client.ActiveucClient.UpdateDataSet(dsAdd);
    //        //    //Client.ActiveucClient.UpdateTransData();
    //        //    db.User.Add(user);
    //        //    db.SaveChanges();
    //        //    return RedirectToAction("Index");
    //        //}
    //        //if (Request.IsAjaxRequest())
    //        //{
    //        //    return RedirectToAction("Index");
    //        //}
    //        //else
    //        //{
    //        //    return RedirectToAction("Index");
    //        //}
    //        //return View(user);
    //    }

    //    // GET: People/Delete/5
    //    public async Task<ActionResult> Delete(string USER_KEY)
    //    {
    //        if (USER_KEY == null)
    //        {
    //            return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
    //        }

    //        SYS_B_USER user = await db.User.FindAsync(USER_KEY);
    //        if (user == null)
    //        {
    //            return HttpNotFound();
    //        }
    //        return View(user);
    //    }

    //    // POST: People/Delete/5
    //    [HttpPost, ActionName("Delete")]
    //    public async Task<ActionResult> DeleteConfirmed(string USER_KEY)
    //    {
    //        SYS_B_USER user = await db.User.FindAsync(USER_KEY);
    //        //db.Castle.RemoveRange(user.Castle);
    //        db.User.Remove(user);
    //        await db.SaveChangesAsync();
    //        return RedirectToAction("Index");
    //    }

    //    //public async Task<ActionResult> CastleIndex()
    //    //{
    //    //    return View(await db.Castle.ToListAsync());
    //    //}

    //    protected override void Dispose(bool disposing)
    //    {
    //        if (disposing)
    //        {
    //            db.Dispose();
    //        }
    //        base.Dispose(disposing);
    //    }
    //}
}