using ImportExcel.OpenDataInputModel.Shared;
using NPOI.SS.Formula.Functions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Financial.BalanceOfPayments.Entity
{
    public class AccountingBalanceOfPayments : ReportRow
    {
        public int Year { get; }
        public StatId StatId { get; }
        public YearType YearType { get; }
        public Currency Income { get; }
        public Currency Expenses { get; }
        public Currency CurrentPeriodSurplus { get; }
        public Currency AccumulatedSurplus { get; }

        internal AccountingBalanceOfPayments(
            int year,
            string universityId,
            string yearType,
            string income,
            string expenses,
            string currentPeriodSurplus,
            string accumulatedSurplus)
        {
            Year = year;
            StatId = StatId.University(universityId);
            YearType = YearType.FromDisplayName<YearType>(yearType);
            Income = Currency.Parse(income);
            Expenses = Currency.Parse(expenses);
            CurrentPeriodSurplus = Currency.Parse(currentPeriodSurplus);
            AccumulatedSurplus = Currency.Parse(accumulatedSurplus);
        }

        public static AccountingBalanceOfPayments CreateNew(
                       int year,
                       string universityId,
                       string yearType,
                       string income,
                       string expenses,
                       string currentPeriodSurplus,
                       string accumulatedSurplus)
            => new AccountingBalanceOfPayments(
                year,
                universityId,
                yearType,
                income,
                expenses,
                currentPeriodSurplus,
                accumulatedSurplus);

        public override void Validate()
        {
            throw new NotImplementedException();
        }

        public override IEnumerable<object> GetAtomicValues()
        {
            throw new NotImplementedException();
        }
    }
}