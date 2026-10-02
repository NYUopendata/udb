using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Contracts.Student;
namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;
public sealed class SqlStatAccommodationStatusPersistence(IAccountingDbContextFactory contextFactory,
    ISysSequenceService sysSequenceService, Func<DateTime>? clock = null) : IStatAccommodationStatusPersistence
{
    private readonly Func<DateTime> _clock = clock ?? (() => DateTime.Now);
    public StatAccommodationStatusPersistenceResult Commit(StatAccommodationStatusWritePlan plan, StatAccommodationStatusImportRequest request)
    {
        using var context = contextFactory.Create();
        var keys = sysSequenceService.GetsysKey(context, "SEQ_RPT", plan.Rows.Count);
        var trxDate = _clock().ToString("yyyy/MM/dd HH:mm:ss");
        var rows = plan.Rows.Select((row, index) => new StatAccommodationStatusDataModel(
            RPT_SEQ: ReportSequence(keys[index]),
            ACCOMMODATION_KEY: keys[index],
            ACCOMMODATION_SERIAL_KEY: row.SerialKey,
            DATA_SOURCE: row.DataSource,
            RPT_MST_KEY: row.ReportMasterKey,
            UNIVERSITY_KEY: row.UniversityKey,
            COUNTY_ID: row.CountyId,
            NUMBER_OF_APPLICANTS: row.NumberOfApplicants,
            OWNERS_RESIDENCE_MALE: row.OwnersResidenceMale,
            OWNERS_RESIDENCE_FEMALE: row.OwnersResidenceFemale,
            RENT_RESIDENCE_MALE: row.RentResidenceMale,
            RENT_RESIDENCE_FEMALE: row.RentResidenceFemale,
            RESIDENCE_PERCENT: row.ResidencePercent,
            HAVE_DATA: row.HaveData,
            ACTIVE: row.Active,
            TRX_DATE: trxDate,
            TRX_USER_KEY: row.TransactionUserKey,
            TRX_USER_SERIAL_KEY: row.TransactionUserSerialKey,
            GRADE: row.Grade,
            OUTSIDE_RESIDENCE_MALE: row.OutsideResidenceMale,
            OUTSIDE_RESIDENCE_FEMALE: row.OutsideResidenceFemale));
        context.BulkInsert(StatAccommodationStatusDataTable.Create(rows));
        context.Commit();
        return new("mssql", plan.Rows.Count, plan.Rows.Count, true);
    }
    private static int ReportSequence(string key)
    {
        var sequence = checked((int)(Convert.ToInt64(key, 16) - 1));
        if (sequence < 0) throw new InvalidOperationException("Allocated key must produce a nonnegative report sequence.");
        return sequence;
    }

}
