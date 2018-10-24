using OpenData.Models.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;

namespace OpenData.Controllers
{
	public class ErrorController : Controller
	{
		public ActionResult ErrorPage(int status, Exception error)
		{
			//Response.StatusCode = 將狀態碼傳給View. 
			Response.TrySkipIisCustomErrors = true;
			Response.StatusCode = GetStatusCode(error);

			//Response.StatusCode = status;
			ErrorModel model = new ErrorModel();
			model.StatusCode = Response.StatusCode;
			//自動導到Shared/Error.cshtml
			return View("Error", model);
		}

		public ActionResult Index()
		{
			ErrorModel model = new ErrorModel();
			model.StatusCode = 404;
			return View("Error", model);
		}

		private int GetStatusCode(Exception exception)
		{
			var httpException = exception as HttpException;
			return httpException != null ? httpException.GetHttpCode() : (int)HttpStatusCode.InternalServerError;
		}

		protected override void Dispose(bool disposing)
		{
			base.Dispose(disposing);
		}
	}
}