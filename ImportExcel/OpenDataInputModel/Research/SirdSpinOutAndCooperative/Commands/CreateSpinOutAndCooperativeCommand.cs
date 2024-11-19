using ImportExcel.OpenDataInputModel.Research.SirdSpinOutAndCooperative.Entity;
using ImportExcel.OpenDataInputModel.Shared;
using ImportExcel.OpenDataInputModel.Shared.Command;
using ImportExcel.OpenDataInputModel.Shared.Flag;
using ImportExcel.Queries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Research.SirdSpinOutAndCooperative.Commands
{
    public struct CreateSpinOutAndCooperativeCommand
    {
        [Header("年度")]
        public string Year { get; set; }
        [Header("學校代碼")]
        public string UniversityId { get; set; }
        [Header("學校名稱")]
        public string UniversityName { get; set; }
        [Header("衍生企業數")]
        [Header("合作企業新事業部門總數")]
        public string Count { get; set; }
        [Header("衍生企業資本額組成之學校資源投入總金額")]
        public string Investment { get; set; }
        [Header("衍生企業回饋學校之總金額")]
        [Header("合作企業新事業部門回饋學校之總金額")]
        public string FeedbackFund { get; set; }
        [Header("專任教師兼職")]
        public string PartTime { get; set; }
        [Header("專任教師借調")]
        public string Secondment { get; set; }
        [Header("在學學生")]
        public string Undergraduate { get; set; }
        [Header("畢業學生")]
        public string Graduate { get; set;}
    }

    public class CreateSpinOutAndCooperativeCommandHandler
        : IEventHandler<CreateSpinOutAndCooperativeCommand, SirdSpinOutAndCooperativeInfo>
    {
        private IUniversityQueryService _university;
        public CreateSpinOutAndCooperativeCommandHandler(IUniversityQueryService university)
        {
            _university = university;
        }
        public SirdSpinOutAndCooperativeInfo Handle(CreateSpinOutAndCooperativeCommand request)
        {
            var entity = SirdSpinOutAndCooperativeInfo.CreateNew(0
                , AcademicYear.FromValue(request.Year)
                , UniversityInfo.FromString(request.UniversityId, _university)
                , string.IsNullOrEmpty(request.Investment) ? 2 : 1
                , Count.FromString(request.Count)
                , Currency.Parse(string.IsNullOrEmpty(request.Investment)?"0":request.Investment)
                , Currency.Parse(request.FeedbackFund));
            entity.AddEmployee("專任教師兼職", request.PartTime);
            entity.AddEmployee("專任教師借調", request.Secondment);
            entity.AddEmployee("在學學生", request.Undergraduate);
            entity.AddEmployee("近5年畢業學生", request.Graduate);
            return entity;
           
        }
    }
}
