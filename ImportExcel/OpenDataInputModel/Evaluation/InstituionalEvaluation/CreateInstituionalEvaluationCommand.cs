using ImportExcel.OpenDataInputModel.Shared;
using ImportExcel.OpenDataInputModel.Shared.Command;
using ImportExcel.OpenDataInputModel.Shared.Flag;
using ImportExcel.Queries;
using IP_Web.DataAccess.IP;
using IP_Web.Service.System.Interface;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Evaluation.InstituionalEvaluation
{
    public class CreateInstituionalEvaluationCommand : IEventRequest
    {
        [Header("週期")]
        public int Seq { get; set; }
        [Header("起")]
        public int Start { get; set; }
        [Header("迄")]
        public int End { get; set; }
        [Header("學校代碼")]
        public string UniversityId { get; set; }
        [Header("學校名稱")]
        public string UniversityName { get; set; }
        [Header("項目")]
        public string Item { get; set; }
        [Header("值")]
        public string Value { get; set; }
    }

    public class CreateInstituionalEvaluationCommandHandler
        : IEventHandler<CreateInstituionalEvaluationCommand, InstituionalEvaluationRows>
    {
        private IUniversityQueryService _university;
        public CreateInstituionalEvaluationCommandHandler(IUniversityQueryService university)
        {
            _university = university;
        }
        public InstituionalEvaluationRows Handle(CreateInstituionalEvaluationCommand request)
        {
            var entity = _university.Find(request.UniversityId,false);
            var university = UniversityInfo.FromString(entity);
            var data = InstituionalEvaluation.CreateNew(university,request.UniversityName, request.Start,request.End,
                                 request.Seq, request.Item,request.Value);
            var row = new InstituionalEvaluationRows(0, data);
            return row;
        }
    }
}
