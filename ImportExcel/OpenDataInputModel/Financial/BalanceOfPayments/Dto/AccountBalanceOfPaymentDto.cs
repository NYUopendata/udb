using ImportExcel.OpenDataInputModel.Shared.Command;
using ImportExcel.OpenDataInputModel.Shared.Flag;

namespace ImportExcel.OpenDataInputModel.Financial.BalanceOfPayments.Dto
{
    public class AccountBalanceOfPaymentDto
    {
        [Header("學年度")]
        public string Year { get; set; }

        [Header("年度類別")]
        public string YearType { get; set; }

        [Header("學校代碼")]
        public string UniversityId { get; set; }

        [Header("學校名稱")]
        public string UniversityName { get; set; }

        [Header("各項收入")]
        public string Income { get; set; }

        [Header("各項支出")]
        public string Expenses { get; set; }

        [Header("本期餘絀")]
        public string CurrentPeriodSurplus { get; set; }

        [Header("累積餘絀")]
        public string AccumulatedSurplus { get; set; }
    }
}
