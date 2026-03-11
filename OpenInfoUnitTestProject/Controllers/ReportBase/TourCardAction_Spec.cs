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
using NSubstitute;
using OpenData.Controllers.ReportBase;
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
        /// 測試目標：確認當唯讀網站的 TourCard 收到 AuditStatus 為 Y 的參數時，會拒絕請求，且不回傳檢核版統計卡資訊。
        /// </summary>
        [Fact]
        public void TourCard_should_return_bad_request_when_audit_status_is_y()
        {
            var statCardAppService = new FakeStatCardAppService();
            var controller = CreateController(statCardAppService, "StatStudent");
            var parameter = JsonConvert.SerializeObject(new TourParameterRequest
            {
                PageNumber = 0,
                PageSize = 0,
                AuditStatus = "Y"
            });

            var result = controller.TourCard("ignored", parameter);

            var statusCodeResult = Assert.IsType<HttpStatusCodeResult>(result);
            Assert.Equal((int)HttpStatusCode.BadRequest, statusCodeResult.StatusCode);
            Assert.Equal(0, statCardAppService.GetTourCardCallCount);
        }

        private static TestReportController CreateController(FakeStatCardAppService statCardAppService, string controllerName = "TourCardTest")
        {
            var readOnlyAppService = new FakeReadOnlyAppService();
            var formModel = new ReadOnlyReportModel<StatStudentViewModel>();
            var controller = new TestReportController(readOnlyAppService, statCardAppService, formModel);
            var routeData = new RouteData();
            routeData.Values["controller"] = controllerName;
            controller.ControllerContext = new ControllerContext(Substitute.For<HttpContextBase>(), routeData, controller);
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

        public override IResult Initial(Infrastructure.WebExtension.Form.FormDataRequest Parameter)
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
        public IEnumerable<StatStudentViewModel> GetAll(string Parameter)
        {
            return Enumerable.Empty<StatStudentViewModel>();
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
