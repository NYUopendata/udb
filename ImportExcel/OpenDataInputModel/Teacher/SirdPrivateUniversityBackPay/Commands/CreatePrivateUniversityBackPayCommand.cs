using ImportExcel.OpenDataInputModel.Shared;
using ImportExcel.OpenDataInputModel.Shared.Command;
using ImportExcel.OpenDataInputModel.Shared.Flag;
using ImportExcel.OpenDataInputModel.Teacher.SirdPrivateUniversityBackPay.Entity;
using ImportExcel.Queries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Teacher.SirdPrivateUniversityBackPay.Commands
{
    public class CreatePrivateUniversityBackPayCommand
    {
        [Header("學年度")]
        public string Year { get; set; }
        [Header("學校代碼")]
        public string UniversityId { get; set; }
        [Header("是否積欠專任教師薪資情形")]
        public string BackPay { get; set; }
        [Header("開始積欠時間")]
        public string StartDate { get; set; }
        [Header("最後積欠時間")]
        public string LastDate { get; set; }
        [Header("完成改善時間")]
        public string ImprovementDate { get; set; }
        [Header("欠薪理由")]
        public string Reason { get; set; }
    }

    public class CreatePrivateUniversityBackPayCommandHandler
: IEventHandler<CreatePrivateUniversityBackPayCommand, PrivateUniversityBackPay>
    {
        private IUniversityQueryService _university;
        private IPeriodQueryService _period;
        public CreatePrivateUniversityBackPayCommandHandler(
            IUniversityQueryService university)
        {
            _university = university;
        }
        public PrivateUniversityBackPay Handle(CreatePrivateUniversityBackPayCommand request)
        {
            var entity = PrivateUniversityBackPay.CreateNew(
                  AcademicYear.FromValue(request.Year)
                , UniversityInfo.FromString(request.UniversityId, _university)
                , YesOrNo.FromString(request.BackPay)
                , request.StartDate
                , request.LastDate
                , request.ImprovementDate,
                  request.Reason);
            return entity;

        }
    }
}
