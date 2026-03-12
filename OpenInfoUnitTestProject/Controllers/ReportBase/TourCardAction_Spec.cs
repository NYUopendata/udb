using Infrastructure.Helper.PageParameter;
using Infrastructure.Helper.Result;
using Infrastructure.Helper.Result.Interface;
using IP_Web.Domain.Entities.StatCard;
using IP_Web.Domain.Report.WebExtension;
using IP_Web.Domain.Report.WebExtension.Interface;
using IP_Web.Domain.Service.Interface;
using IP_Web.Domain.Student.ServiceLayer.ViewModel;
using IP_Web.Service.Report.Interface;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using NSubstitute;
using OpenData.Controllers.ReportBase;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;
using Xunit;

namespace OpenInfoUnitTestProject.Controllers.ReportBase
{
    public class TourCardAction_Spec
    {
        /// <summary>
        /// 測試目標：確認當 TourCard 收到非 JSON 參數時，會回傳 BadRequest，且不呼叫統計卡服務。
        /// </summary>
        [Fact]
        public void TourCard_should_return_bad_request_when_parameter_is_not_json()
        {
            var statCardAppService = new FakeStatCardAppService();
            var controller = CreateController(statCardAppService);

            var result = controller.TourCard("ignored", "not-json");

            var statusCodeResult = Assert.IsType<HttpStatusCodeResult>(result);
            Assert.Equal((int)HttpStatusCode.BadRequest, statusCodeResult.StatusCode);
            Assert.Equal(0, statCardAppService.GetTourCardCallCount);
        }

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
        /// 測試目標：確認當 TourCard 收到不符合驗證規則的參數時，會回傳 BadRequest，且不呼叫統計卡服務。
        /// </summary>
        [Fact]
        public void TourCard_should_return_bad_request_when_validator_rejects_parameter()
        {
            var statCardAppService = new FakeStatCardAppService();
            var controller = CreateController(statCardAppService);
            var parameter = JsonConvert.SerializeObject(new TourParameterRequest
            {
                PageNumber = 0,
                PageSize = 0,
                AuditStatus = "INVALID"
            });

            var result = controller.TourCard("ignored", parameter);

            var statusCodeResult = Assert.IsType<HttpStatusCodeResult>(result);
            Assert.Equal((int)HttpStatusCode.BadRequest, statusCodeResult.StatusCode);
            Assert.Equal(0, statCardAppService.GetTourCardCallCount);
        }

        /// <summary>
        /// 測試目標：確認當唯讀報表收到非 JSON 參數時，會回傳既有的參數格式錯誤，且不觸發底層查詢。
        /// </summary>
        [Fact]
        public void FilterExecuted_should_throw_parameter_format_error_when_parameter_is_not_json()
        {
            var readOnlyAppService = new FakeReadOnlyAppService();
            var controller = CreateController(new FakeStatCardAppService(), readOnlyAppService: readOnlyAppService);

            var exception = Assert.Throws<InvalidOperationException>(() => controller.FilterExecuted("not-json"));

            Assert.Equal("參數格式錯誤", exception.Message);
            Assert.Equal(0, readOnlyAppService.GetAllCallCount);
        }

        /// <summary>
        /// 測試目標：確認當唯讀報表收到 JSON 物件但分頁欄位型別不符時，會回傳既有的參數格式錯誤，且不觸發底層查詢。
        /// </summary>
        [Fact]
        public void FilterExecuted_should_throw_parameter_format_error_when_parameter_has_invalid_json_types()
        {
            var readOnlyAppService = new FakeReadOnlyAppService();
            var controller = CreateController(new FakeStatCardAppService(), readOnlyAppService: readOnlyAppService);
            const string parameter = "{\"PageNumber\":\"A\",\"PageSize\":10}";

            var exception = Assert.Throws<InvalidOperationException>(() => controller.FilterExecuted(parameter));

            Assert.Equal("參數格式錯誤", exception.Message);
            Assert.Equal(0, readOnlyAppService.GetAllCallCount);
        }

        /// <summary>
        /// 測試目標：確認當唯讀報表收到無效分頁參數時，會先失敗且不觸發底層查詢。
        /// </summary>
        [Fact]
        public void FilterExecuted_should_fail_fast_when_paging_parameter_is_invalid()
        {
            var readOnlyAppService = new FakeReadOnlyAppService();
            var controller = CreateController(new FakeStatCardAppService(), readOnlyAppService: readOnlyAppService);
            var parameter = JsonConvert.SerializeObject(new ParameterRequest
            {
                PageNumber = 0,
                PageSize = 10
            });

            var exception = Assert.Throws<InvalidOperationException>(() => controller.FilterExecuted(parameter));

            Assert.Equal("分頁參數無效", exception.Message);
            Assert.Equal(0, readOnlyAppService.GetAllCallCount);
        }

        /// <summary>
        /// 測試目標：確認當唯讀報表收到有效分頁參數時，才會執行查詢並套用分頁。
        /// </summary>
        [Fact]
        public void FilterExecuted_should_execute_query_when_paging_parameter_is_valid()
        {
            var readOnlyAppService = new FakeReadOnlyAppService(Enumerable.Range(1, 15).Select(_ => new StatStudentViewModel()).ToList());
            var controller = CreateController(new FakeStatCardAppService(), readOnlyAppService: readOnlyAppService);
            var parameter = JsonConvert.SerializeObject(new ParameterRequest
            {
                PageNumber = 2,
                PageSize = 10
            });

            var result = controller.FilterExecuted(parameter);

            Assert.Equal(1, readOnlyAppService.GetAllCallCount);
            Assert.Equal(2, result.PageNumber);
            Assert.Equal(10, result.PageSize);
            Assert.Equal(15, result.TotalItems);
            Assert.Equal(5, result.Count());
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

        /// <summary>
        /// 測試目標：確認當 TourCard 收到有效的一般查詢參數時，會回傳預設統計卡 PartialView，並補上控制器與動作資訊。
        /// </summary>
        [Fact]
        public void TourCard_should_return_default_partial_view_for_valid_parameter()
        {
            var card = new TestStatCardModel();
            var statCardAppService = new FakeStatCardAppService(card);
            var controller = CreateController(statCardAppService, "StatStudent");
            var parameter = JsonConvert.SerializeObject(new TourParameterRequest
            {
                PageNumber = 0,
                PageSize = 0,
                AuditStatus = null
            });

            var result = controller.TourCard("ignored", parameter);

            var partialViewResult = Assert.IsType<PartialViewResult>(result);
            Assert.Equal("_PartialStatCard", partialViewResult.ViewName);
            Assert.Same(card, partialViewResult.Model);
            Assert.Equal("StatStudent", card.ControllerName);
            Assert.Equal("TourFilter", card.ActionName);
            Assert.Equal(1, statCardAppService.GetTourCardCallCount);
            Assert.Equal("Parameter", statCardAppService.LastCard);
            Assert.Equal(parameter, statCardAppService.LastParameter);
        }

        /// <summary>
        /// 測試目標：確認當 TourCard 收到 AuditStatus 為 Y 的參數時，仍會回傳統計卡 PartialView，並將參數交給統計卡服務決定檢核資料來源。
        /// </summary>
        [Fact]
        public void TourCard_should_return_partial_view_when_audit_status_is_y()
        {
            var card = new TestStatCardModel();
            var statCardAppService = new FakeStatCardAppService(card);
            var controller = CreateController(statCardAppService, "StatStudent");
            var parameter = JsonConvert.SerializeObject(new TourParameterRequest
            {
                PageNumber = 0,
                PageSize = 0,
                AuditStatus = "Y"
            });

            var result = controller.TourCard("ignored", parameter);

            var partialViewResult = Assert.IsType<PartialViewResult>(result);
            Assert.Equal("_PartialStatCard", partialViewResult.ViewName);
            Assert.Same(card, partialViewResult.Model);
            Assert.Equal("StatStudent", card.ControllerName);
            Assert.Equal("TourFilter", card.ActionName);
            Assert.Equal(1, statCardAppService.GetTourCardCallCount);
            Assert.Equal("Parameter", statCardAppService.LastCard);
            Assert.Equal(parameter, statCardAppService.LastParameter);
        }

        private static TestReportController CreateController(FakeStatCardAppService statCardAppService, string controllerName = "TourCardTest", FakeReadOnlyAppService readOnlyAppService = null, HttpResponseBase response = null)
        {
            var formModel = new ReadOnlyReportModel<StatStudentViewModel>();
            var controller = new TestReportController(readOnlyAppService ?? new FakeReadOnlyAppService(), statCardAppService, formModel);
            var routeData = new RouteData();
            routeData.Values["controller"] = controllerName;
            var httpContext = Substitute.For<HttpContextBase>();
            httpContext.Response.Returns(response ?? Substitute.For<HttpResponseBase>());
            controller.ControllerContext = new ControllerContext(httpContext, routeData, controller);
            return controller;
        }

    }

    public class TestReportController : ReportBaseController<StatStudentViewModel>
    {
        public TestReportController(
            IReadOnlyAppService<StatStudentViewModel> readOnlyAppService,
            IStatCardAppService<StatStudentViewModel> statCardAppService,
            IReadOnlyReportModel<StatStudentViewModel> formModel)
            : base(readOnlyAppService, statCardAppService, formModel)
        {
        }

        public override string CardForm => "_TestCard";

        public override IResult Initial(global::Infrastructure.WebExtension.Form.FormDataRequest Parameter)
        {
            return new Result(true);
        }
    }

    public class TestStatCardModel : StatCardModel
    {
    }

    public class FakeStatCardAppService : IStatCardAppService<StatStudentViewModel>
    {
        private readonly StatCardModel _card;

        public FakeStatCardAppService(StatCardModel card = null)
        {
            _card = card;
        }

        public int GetTourCardCallCount { get; private set; }

        public string LastCard { get; private set; }

        public string LastParameter { get; private set; }

        public StatCardModel BuildSampleData(IEnumerable<StatStudentViewModel> source, string objectId)
        {
            return _card;
        }

        public StatCardModel GetTourCard(string Card, string Parameter)
        {
            GetTourCardCallCount++;
            LastCard = Card;
            LastParameter = Parameter;
            return _card;
        }
    }

    public class FakeReadOnlyAppService : IReadOnlyAppService<StatStudentViewModel>, IReportExport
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
