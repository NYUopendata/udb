using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace OpenData.Models.ViewEngine
{
    public class ReportBaseViewEngine : RazorViewEngine
    {
        private static readonly string[] NewPartialViewFormats =
        {
				"~/Views/Report/{0}.cshtml",
				"~/Views/Report/SystemAuthority/{0}.cshtml",
				"~/Views/Report/SystemLog/{0}.cshtml",
				"~/Views/Report/SystemSetting/{0}.cshtml",
				"~/Views/Report/SystemMaintainance/{0}.cshtml"

				//"~/Views/Report//{1}/{0}.cshtml",
    //            "~/Views/Report/Shared/{0}.cshtml",
    //            "~/Views/Report/Student//{1}/{0}.cshtml",
    //            "~/Views/Report/Student/{0}.cshtml",
    //            "~/Views/Report/Student/Card/{0}.cshtml",
    //            "~/Views/Report/Teacher//{1}/{0}.cshtml",
    //            "~/Views/Report/Teacher/{0}.cshtml",
    //            "~/Views/Report/Teacher/Card/{0}.cshtml",
    //            "~/Views/Report/School//{1}/{0}.cshtml",
    //            "~/Views/Report/School/{0}.cshtml",
    //            "~/Views/Report/School/Card/{0}.cshtml",
    //            "~/Views/Report/Research//{1}/{0}.cshtml",
    //            "~/Views/Report/Research/{0}.cshtml",
    //            "~/Views/Report/Research/Card/{0}.cshtml",
    //            "~/Views/Report/Finance//{1}/{0}.cshtml",
    //            "~/Views/Report/Finance/{0}.cshtml",
    //            "~/Views/Report/Finance/Card/{0}.cshtml",
    //            "~/Areas/Backend/Views/ReportBase//{1}/{0}.cshtml",
    //            "~/Areas/Backend/Views/ReportBase/Shared/{0}.cshtml",
    //            "~/Areas/Backend/Views/System//{1}/{0}.cshtml",
    //            "~/Areas/Backend/Views/System/Shared/{0}.cshtml",
    //           "~/Areas/Backend/Views/ReportBaseSet//{1}/{0}.cshtml",
    //            "~/Areas/Backend/Views/ReportBaseSet/Shared/{0}.cshtml",
    //            "~/Areas/Backend/Views/Verification//{1}/{0}.cshtml",
    //            "~/Areas/Backend/Views/Verification/Shared/{0}.cshtml"
            };

        public ReportBaseViewEngine()
        {
            base.PartialViewLocationFormats = base.PartialViewLocationFormats.Union(NewPartialViewFormats).ToArray();
            base.AreaPartialViewLocationFormats = base.AreaPartialViewLocationFormats.Union(NewPartialViewFormats).ToArray();
            base.AreaViewLocationFormats = base.AreaViewLocationFormats.Union(NewPartialViewFormats).ToArray();
            base.AreaMasterLocationFormats = base.AreaMasterLocationFormats.Union(NewPartialViewFormats).ToArray();
            base.ViewLocationFormats = base.ViewLocationFormats.Union(NewPartialViewFormats).ToArray();
        }

    }
}