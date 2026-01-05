using ImportExcel.Kernal;
using ImportExcel.Kernal.Error;
using ImportExcel.OpenDataInputModel.Shared;
using ImportExcel.Report;
using NPOI.SS.Formula.Functions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Financial.BalanceOfPayments.Entity
{
    public sealed class AccountingBalanceOfPaymentRows : AbstractReportRow<AccountingBalanceOfPayments>
    {
        public AccountingBalanceOfPaymentRows(int index, AccountingBalanceOfPayments entity) : base(index, entity)
        {
        }

        protected override IEnumerable<IErrorResult> RowValidate()
        {
            return Enumerable.Empty<IErrorResult>();
        }
    }
    public sealed class AccountingBalanceOfPayments : ValueObject
    {
        public int Year { get; }
        public UniversityInfo University { get; }
        public Currency Income { get; }
        public Currency Expenses { get; }
        public Currency CurrentPeriodSurplus { get; }
        public Currency AccumulatedSurplus { get; }

        internal AccountingBalanceOfPayments(
            int year,
            UniversityInfo university,
            string income,
            string expenses,
            string currentPeriodSurplus,
            string accumulatedSurplus)
        {
            Year = year;
            University = university;
            Income = Currency.Parse(income);
            Expenses = Currency.Parse(expenses);
            CurrentPeriodSurplus = Currency.Parse(currentPeriodSurplus);
            AccumulatedSurplus = Currency.Parse(accumulatedSurplus);
        }

        public static AccountingBalanceOfPayments CreateNew(
                       int year,
                       UniversityInfo university,
                       string income,
                       string expenses,
                       string currentPeriodSurplus,
                       string accumulatedSurplus)
            => new AccountingBalanceOfPayments(
                year,
                university,
                income,
                expenses,
                currentPeriodSurplus,
                accumulatedSurplus);

        public override IEnumerable<object> GetAtomicValues()
        {
            yield return Year;
            yield return University.Key;
            yield return University.Id;
            yield return University.Name;
            yield return Income;
            yield return Expenses;
            yield return CurrentPeriodSurplus;
            yield return AccumulatedSurplus;
        }
    }
}