using Infrastructure.Helper.PageParameter;
using Infrastructure.Helper.Result;
using Infrastructure.Helper.Result.Interface;
using Infrastructure.WebExtension.Form;
using IP_Web.Domain.Entities.StatCard;
using IP_Web.Domain.Report.WebExtension;
using IP_Web.Domain.Report.WebExtension.Interface;
using IP_Web.Domain.Service.Interface;
using IP_Web.Domain.Student.ServiceLayer.ViewModel;
using IP_Web.Service.Report.Interface;
using Newtonsoft.Json.Linq;
using NSubstitute;
using OpenData.Controllers.ReportBase;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;
using Xunit;

namespace IP_Web.Domain.UnitTests.Controllers.ReportBase
{
    public class ReportBaseControllerJsonValidation_Spec
    {
        /// <summary>
        /// 測試目標：確認當 TourCard 收到 JSON 欄位型別不符的參數時，會回傳 BadRequest，且不呼叫統計卡服務。
        /// </summary>
        [Fact]
        public void TourCard_should_return_bad_request_when_parameter_has_invalid_json_types()
        {
            var statCardAppService = new FakeStatCardAppService();
            var controller = CreateController(statCardAppService);
            const string parameter = "{\"PageNumber\":\"A\",\"PageSize\":10}";

            var result = controller.TourCard("ignored", parameter);

            var statusCodeResult = Assert.IsType<HttpStatusCodeResult>(result);
            Assert.Equal((int)HttpStatusCode.BadRequest, statusCodeResult.StatusCode);
            Assert.Equal(0, statCardAppService.GetTourCardCallCount);
        }

        /// <summary>
        /// 測試目標：確認當 TourFilter 收到 JSON 欄位型別不符的參數時，會回傳 BadRequest，且不觸發底層查詢。
        /// </summary>
        [Fact]
        public void TourFilter_should_return_bad_request_when_parameter_has_invalid_json_types()
        {
            var readOnlyAppService = new FakeReadOnlyAppService();
            var controller = CreateController(new FakeStatCardAppService(), readOnlyAppService: readOnlyAppService);
            const string parameter = "{\"PageNumber\":\"A\",\"PageSize\":10}";

            var result = controller.TourFilter(parameter);

            var statusCodeResult = Assert.IsType<HttpStatusCodeResult>(result);
            Assert.Equal((int)HttpStatusCode.BadRequest, statusCodeResult.StatusCode);
            Assert.Equal(0, readOnlyAppService.GetAllCallCount);
        }

        /// <summary>
        /// 測試目標：確認當 Export 收到 JSON 欄位型別不符的參數時，會回傳 BadRequest 與參數格式錯誤訊息，且不觸發底層查詢。
        /// </summary>
        [Fact]
        public void Export_should_return_bad_request_json_when_parameter_has_invalid_json_types()
        {
            var readOnlyAppService = new FakeReadOnlyAppService();
            var response = Substitute.For<HttpResponseBase>();
            var controller = CreateController(new FakeStatCardAppService(), readOnlyAppService: readOnlyAppService, response: response);
            const string parameter = "{\"PageNumber\":\"A\",\"PageSize\":10}";

            var result = controller.Export("xlsx", parameter);

            var jsonResult = Assert.IsType<JsonResult>(result);
            var payload = JObject.FromObject(jsonResult.Data);
            response.Received().StatusCode = (int)HttpStatusCode.BadRequest;
            Assert.False(payload.Value<bool>("success"));
            Assert.Equal("參數格式錯誤", payload.Value<string>("message"));
            Assert.Equal(0, readOnlyAppService.GetAllCallCount);
        }

        private static TestReportController CreateController(FakeStatCardAppService statCardAppService, FakeReadOnlyAppService readOnlyAppService = null, HttpResponseBase response = null)
        {
            var formModel = new ReadOnlyReportModel<StatStudentViewModel>();
            var controller = new TestReportController(readOnlyAppService ?? new FakeReadOnlyAppService(), statCardAppService, formModel);
            var routeData = new RouteData();
            routeData.Values["controller"] = "ReportBaseControllerJsonValidation";
            var httpContext = Substitute.For<HttpContextBase>();
            httpContext.Response.Returns(response ?? Substitute.For<HttpResponseBase>());
            controller.ControllerContext = new ControllerContext(httpContext, routeData, controller);
            return controller;
        }
    }

    internal class TestReportController : ReportBaseController<StatStudentViewModel>
    {
        public TestReportController(
            IReadOnlyAppService<StatStudentViewModel> readOnlyAppService,
            IStatCardAppService<StatStudentViewModel> statCardAppService,
            IReadOnlyReportModel<StatStudentViewModel> formModel)
            : base(readOnlyAppService, statCardAppService, formModel)
        {
        }

        public override string CardForm => "_TestCard";

        public override IResult Initial(FormDataRequest Parameter)
        {
            return new Result(true);
        }
    }

    internal class FakeStatCardAppService : IStatCardAppService<StatStudentViewModel>
    {
        public int GetTourCardCallCount { get; private set; }

        public StatCardModel BuildSampleData(IEnumerable<StatStudentViewModel> source, string objectId)
        {
            return null;
        }

        public StatCardModel GetTourCard(string Card, string Parameter)
        {
            GetTourCardCallCount++;
            return null;
        }
    }

    internal class FakeReadOnlyAppService : IReadOnlyAppService<StatStudentViewModel>, IReportExport
    {
        private readonly IEnumerable<StatStudentViewModel> _items;

        public FakeReadOnlyAppService(IEnumerable<StatStudentViewModel> items = null)
        {
            _items = items ?? Enumerable.Empty<StatStudentViewModel>();
        }

        public int GetAllCallCount { get; private set; }

        public IEnumerable<StatStudentViewModel> GetAll(string Parameter)
        {
            GetAllCallCount++;
            return _items;
        }

        public string[] ExportStatisticalDefinition(bool IsAuthenticated)
        {
            return new string[0];
        }

        public string[] ExportSheetHeader(string FormName, bool IsAuthenticated)
        {
            return new[] { "TestForm" };
        }

        public string[] ExportSheetColumn(bool IsAuthenticated)
        {
            return new string[0];
        }

        public string ExportSheetFormName => "TestForm";

        public string MoneyUnit => string.Empty;
    }
}
