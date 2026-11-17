# 證據索引

status: candidate；captured: 2026-11-17；HEAD: `aef7322e77c6f8e12fc44b9de7fb5a73e2b5f4c5`。

以下 SHA-256 對應工作目錄原始 bytes；行號依文字換行解析。DB 文件為 2026-02-12 匯出，非本次實際 DB 查詢。未列出的共用遞移依賴不視為已查證。

重現：於 repo 根目錄執行 `git rev-parse HEAD`、`git status --short`；對下列檔案以 `sha256sum <path>` 驗證來源，以 `rg -n <方法或條件> <path>` 定位程式。View 文件含 CR 換行，可用 Python `Path(path).read_text().splitlines()` 對照下列行號。

## Docs/ERD/IP_114_PRODUCTION/views/QA_OPENDATA_STAT_AUDIT_FORM_VIEW.md

- source: [QA_OPENDATA_STAT_AUDIT_FORM_VIEW.md](/home/cys/core/projects/udb/Docs/ERD/IP_114_PRODUCTION/views/QA_OPENDATA_STAT_AUDIT_FORM_VIEW.md)
- SHA-256: `48e906893159219b8021941aa1b5f6c69bd31c5c6911a93622d68dd894044841`
- 錨點：
  - [L93](/home/cys/core/projects/udb/Docs/ERD/IP_114_PRODUCTION/views/QA_OPENDATA_STAT_AUDIT_FORM_VIEW.md:93)：`WHERE DATA.ACTIVE='Y' AND DATA.CHECK_STATUS='Processing'`
  - [L95](/home/cys/core/projects/udb/Docs/ERD/IP_114_PRODUCTION/views/QA_OPENDATA_STAT_AUDIT_FORM_VIEW.md:95)：`AND SRO.OPERATOR_STATUS='DataIdentifier'`

## Docs/ERD/IP_114_PRODUCTION/views/QA_OPENDATA_STAT_FORM_CURRENT_STATUS.md

- source: [QA_OPENDATA_STAT_FORM_CURRENT_STATUS.md](/home/cys/core/projects/udb/Docs/ERD/IP_114_PRODUCTION/views/QA_OPENDATA_STAT_FORM_CURRENT_STATUS.md)
- SHA-256: `25c7aeeb83f06457044d4ca549d298f5eaa4c56fb769e723f9708518552e0276`
- 錨點：
  - [L112](/home/cys/core/projects/udb/Docs/ERD/IP_114_PRODUCTION/views/QA_OPENDATA_STAT_FORM_CURRENT_STATUS.md:112)：`,COUNT(FINISH_COUNT) AS FINISH_COUNT`
  - [L314](/home/cys/core/projects/udb/Docs/ERD/IP_114_PRODUCTION/views/QA_OPENDATA_STAT_FORM_CURRENT_STATUS.md:314)：`)TOTAL ON TOTAL.STAT_UNIVERSITY_ID=RESULT.STAT_UNIVERSITY_ID`
  - [L344](/home/cys/core/projects/udb/Docs/ERD/IP_114_PRODUCTION/views/QA_OPENDATA_STAT_FORM_CURRENT_STATUS.md:344)：`INNER JOIN SYS_B_PERIOD P ON P.PERIOD_KEY=SAS.PERIOD_KEY) AUDIT_SIGNATURE ON AUDIT_SIGNATURE.UNIVERSITY_KEY= TOTAL.UNIVERSITY_KEY AND AUDIT_SIGNATURE.YEAR=TOTAL.YEAR`

## IP_Web.Domain/Service/Report/BaseService.cs

- source: [BaseService.cs](/home/cys/core/projects/udb/IP_Web.Domain/Service/Report/BaseService.cs)
- SHA-256: `a6032d06273e25d768f47bfa3a568c5d4779fa59bfd983f4e6b60c4474d9b09f`
- 錨點：
  - [L25](/home/cys/core/projects/udb/IP_Web.Domain/Service/Report/BaseService.cs:25)：`public BaseService(IBaseRepository<T> respository)`
  - [L30](/home/cys/core/projects/udb/IP_Web.Domain/Service/Report/BaseService.cs:30)：`public virtual T Create(T obj)`
  - [L35](/home/cys/core/projects/udb/IP_Web.Domain/Service/Report/BaseService.cs:35)：`public virtual bool Delete(T obj)`
  - [L40](/home/cys/core/projects/udb/IP_Web.Domain/Service/Report/BaseService.cs:40)：`public virtual bool Delete(string key)`
  - [L45](/home/cys/core/projects/udb/IP_Web.Domain/Service/Report/BaseService.cs:45)：`public virtual bool Delete(Expression<Func<T, bool>> predicate)`
  - [L50](/home/cys/core/projects/udb/IP_Web.Domain/Service/Report/BaseService.cs:50)：`public virtual void Dispose()`
  - [L56](/home/cys/core/projects/udb/IP_Web.Domain/Service/Report/BaseService.cs:56)：`public virtual T Find(string key)`
  - [L61](/home/cys/core/projects/udb/IP_Web.Domain/Service/Report/BaseService.cs:61)：`public virtual T Find(Expression<Func<T, bool>> predicate)`
  - [L66](/home/cys/core/projects/udb/IP_Web.Domain/Service/Report/BaseService.cs:66)：`public abstract object GenerateDataList();`
  - [L68](/home/cys/core/projects/udb/IP_Web.Domain/Service/Report/BaseService.cs:68)：`public virtual IList<T> Select(`
  - [L76](/home/cys/core/projects/udb/IP_Web.Domain/Service/Report/BaseService.cs:76)：`public virtual IList<T> SelectAsQuery(`
  - [L84](/home/cys/core/projects/udb/IP_Web.Domain/Service/Report/BaseService.cs:84)：`public virtual T Update(T obj)`
  - [L96](/home/cys/core/projects/udb/IP_Web.Domain/Service/Report/BaseService.cs:96)：`public ServiceBase(RepositoryBase<TEntity> obj)`
  - [L107](/home/cys/core/projects/udb/IP_Web.Domain/Service/Report/BaseService.cs:107)：`public ServiceBase(IRepository<TEntity> obj)`
  - [L118](/home/cys/core/projects/udb/IP_Web.Domain/Service/Report/BaseService.cs:118)：`public virtual TViewModel GetSingle(Expression<Func<TEntity, bool>> whereCondition)`
  - [L124](/home/cys/core/projects/udb/IP_Web.Domain/Service/Report/BaseService.cs:124)：`public virtual TViewModel GetSingle(string pk)`
  - [L130](/home/cys/core/projects/udb/IP_Web.Domain/Service/Report/BaseService.cs:130)：`public abstract IResult Validation(TViewModel entity);`
  - [L132](/home/cys/core/projects/udb/IP_Web.Domain/Service/Report/BaseService.cs:132)：`public IResult Add(TViewModel entity)`
  - [L157](/home/cys/core/projects/udb/IP_Web.Domain/Service/Report/BaseService.cs:157)：`public IResult Delete(TViewModel entity)`
  - [L183](/home/cys/core/projects/udb/IP_Web.Domain/Service/Report/BaseService.cs:183)：`public IResult Update(TViewModel entity)`
  - [L209](/home/cys/core/projects/udb/IP_Web.Domain/Service/Report/BaseService.cs:209)：`public virtual IEnumerable<TViewModel> GetAll(Expression<Func<TEntity, bool>> whereCondition)`
  - [L214](/home/cys/core/projects/udb/IP_Web.Domain/Service/Report/BaseService.cs:214)：`public virtual IEnumerable<TViewModel> GetAll()`
  - [L219](/home/cys/core/projects/udb/IP_Web.Domain/Service/Report/BaseService.cs:219)：`public IQueryable<TEntity> Query(Expression<Func<TEntity, bool>> whereCondition)`
  - [L224](/home/cys/core/projects/udb/IP_Web.Domain/Service/Report/BaseService.cs:224)：`public long Count(Expression<Func<TEntity, bool>> whereCondition)`
  - [L229](/home/cys/core/projects/udb/IP_Web.Domain/Service/Report/BaseService.cs:229)：`public long Count()`
  - [L234](/home/cys/core/projects/udb/IP_Web.Domain/Service/Report/BaseService.cs:234)：`public TEntity Find(Expression<Func<TEntity, bool>> whereCondition)`
  - [L239](/home/cys/core/projects/udb/IP_Web.Domain/Service/Report/BaseService.cs:239)：`public TEntity Load(object Pk)`
  - [L253](/home/cys/core/projects/udb/IP_Web.Domain/Service/Report/BaseService.cs:253)：`public ServiceBase(RepositoryBase<TEntity> obj, RepositoryBase<TLog> objlog)`
  - [L266](/home/cys/core/projects/udb/IP_Web.Domain/Service/Report/BaseService.cs:266)：`public ServiceBase(IRepository<TEntity> obj, IRepository<TLog> objlog)`
  - [L279](/home/cys/core/projects/udb/IP_Web.Domain/Service/Report/BaseService.cs:279)：`public virtual TViewModel GetSingle(System.Linq.Expressions.Expression<Func<TEntity, bool>> whereCondition)`
  - [L285](/home/cys/core/projects/udb/IP_Web.Domain/Service/Report/BaseService.cs:285)：`public virtual TViewModel GetSingle(string pk)`
  - [L291](/home/cys/core/projects/udb/IP_Web.Domain/Service/Report/BaseService.cs:291)：`public abstract IResult Validation(TViewModel entity);`
  - [L293](/home/cys/core/projects/udb/IP_Web.Domain/Service/Report/BaseService.cs:293)：`public IResult Add(TViewModel entity)`
  - [L332](/home/cys/core/projects/udb/IP_Web.Domain/Service/Report/BaseService.cs:332)：`public IResult Delete(TViewModel entity)`
  - [L368](/home/cys/core/projects/udb/IP_Web.Domain/Service/Report/BaseService.cs:368)：`public IResult Update(TViewModel entity)`
  - [L405](/home/cys/core/projects/udb/IP_Web.Domain/Service/Report/BaseService.cs:405)：`public virtual IEnumerable<TViewModel> GetAll(System.Linq.Expressions.Expression<Func<TEntity, bool>> whereCondition)`
  - [L410](/home/cys/core/projects/udb/IP_Web.Domain/Service/Report/BaseService.cs:410)：`public virtual IEnumerable<TViewModel> GetAll()`
  - [L415](/home/cys/core/projects/udb/IP_Web.Domain/Service/Report/BaseService.cs:415)：`public IQueryable<TEntity> Query(Expression<Func<TEntity, bool>> whereCondition)`
  - [L420](/home/cys/core/projects/udb/IP_Web.Domain/Service/Report/BaseService.cs:420)：`public long Count(Expression<Func<TEntity, bool>> whereCondition)`
  - [L425](/home/cys/core/projects/udb/IP_Web.Domain/Service/Report/BaseService.cs:425)：`public long Count()`
  - [L430](/home/cys/core/projects/udb/IP_Web.Domain/Service/Report/BaseService.cs:430)：`public void AddLog(TViewModel entity)`
  - [L436](/home/cys/core/projects/udb/IP_Web.Domain/Service/Report/BaseService.cs:436)：`public TEntity Find(Expression<Func<TEntity, bool>> whereCondition)`

## IP_Web.Domain.ReportVerification/QaOpenDataCurrentStatus.cs

- source: [QaOpenDataCurrentStatus.cs](/home/cys/core/projects/udb/IP_Web.Domain.ReportVerification/QaOpenDataCurrentStatus.cs)
- SHA-256: `c3ba6f85d0a44fd7e77020fc22c5e240297ef7334444813137e69bb0b2cf63af`
- 錨點：
  - [L17](/home/cys/core/projects/udb/IP_Web.Domain.ReportVerification/QaOpenDataCurrentStatus.cs:17)：`public QaOpenDataCurrentStatus()`
  - [L22](/home/cys/core/projects/udb/IP_Web.Domain.ReportVerification/QaOpenDataCurrentStatus.cs:22)：`public QaOpenDataCurrentStatus(IDbContextFactory repositoryContext)`
  - [L32](/home/cys/core/projects/udb/IP_Web.Domain.ReportVerification/QaOpenDataCurrentStatus.cs:32)：`public override Expression<Func<QA_OPENDATA_STAT_FORM_CURRENT_STATUS, bool>> GetFilters()`
  - [L37](/home/cys/core/projects/udb/IP_Web.Domain.ReportVerification/QaOpenDataCurrentStatus.cs:37)：`public int GetQaStatFormCurrentStatusYear()`
  - [L42](/home/cys/core/projects/udb/IP_Web.Domain.ReportVerification/QaOpenDataCurrentStatus.cs:42)：`public override Expression<Func<QA_OPENDATA_STAT_FORM_CURRENT_STATUS, bool>> SearchFilters(QA_OPENDATA_STAT_FORM_CURRENT_STATUS obj)`
  - [L47](/home/cys/core/projects/udb/IP_Web.Domain.ReportVerification/QaOpenDataCurrentStatus.cs:47)：`public override Expression<Func<QA_OPENDATA_STAT_FORM_CURRENT_STATUS, bool>> SearchFiltersByPk(string pk)`

## IP_Web.Domain.ReportVerification/QaOpenDataStatAuditForm.cs

- source: [QaOpenDataStatAuditForm.cs](/home/cys/core/projects/udb/IP_Web.Domain.ReportVerification/QaOpenDataStatAuditForm.cs)
- SHA-256: `66083ab93e69e84a944ead191154f454cc5b06042640e880054a446558167e7d`
- 錨點：
  - [L17](/home/cys/core/projects/udb/IP_Web.Domain.ReportVerification/QaOpenDataStatAuditForm.cs:17)：`public QaOpenDataStatAuditForm()`
  - [L22](/home/cys/core/projects/udb/IP_Web.Domain.ReportVerification/QaOpenDataStatAuditForm.cs:22)：`public QaOpenDataStatAuditForm(IDbContextFactory repositoryContext)`
  - [L32](/home/cys/core/projects/udb/IP_Web.Domain.ReportVerification/QaOpenDataStatAuditForm.cs:32)：`public override Expression<Func<QA_OPENDATA_STAT_AUDIT_FORM, bool>> GetFilters()`
  - [L37](/home/cys/core/projects/udb/IP_Web.Domain.ReportVerification/QaOpenDataStatAuditForm.cs:37)：`public override Expression<Func<QA_OPENDATA_STAT_AUDIT_FORM, bool>> SearchFilters(QA_OPENDATA_STAT_AUDIT_FORM obj)`
  - [L42](/home/cys/core/projects/udb/IP_Web.Domain.ReportVerification/QaOpenDataStatAuditForm.cs:42)：`public override Expression<Func<QA_OPENDATA_STAT_AUDIT_FORM, bool>> SearchFiltersByPk(string pk)`
  - [L50](/home/cys/core/projects/udb/IP_Web.Domain.ReportVerification/QaOpenDataStatAuditForm.cs:50)：`public QaOpenDataStatFormLog()`
  - [L55](/home/cys/core/projects/udb/IP_Web.Domain.ReportVerification/QaOpenDataStatAuditForm.cs:55)：`public QaOpenDataStatFormLog(IDbContextFactory repositoryContext)`
  - [L65](/home/cys/core/projects/udb/IP_Web.Domain.ReportVerification/QaOpenDataStatAuditForm.cs:65)：`public override Expression<Func<QA_OPENDATA_STAT_AUDIT_FORM_LOG, bool>> GetFilters()`
  - [L70](/home/cys/core/projects/udb/IP_Web.Domain.ReportVerification/QaOpenDataStatAuditForm.cs:70)：`public override Expression<Func<QA_OPENDATA_STAT_AUDIT_FORM_LOG, bool>> SearchFilters(QA_OPENDATA_STAT_AUDIT_FORM_LOG obj)`
  - [L75](/home/cys/core/projects/udb/IP_Web.Domain.ReportVerification/QaOpenDataStatAuditForm.cs:75)：`public override Expression<Func<QA_OPENDATA_STAT_AUDIT_FORM_LOG, bool>> SearchFiltersByPk(string pk)`

## IP_Web.Domain.ReportVerification/QaOpenDataStatAuditNotify.cs

- source: [QaOpenDataStatAuditNotify.cs](/home/cys/core/projects/udb/IP_Web.Domain.ReportVerification/QaOpenDataStatAuditNotify.cs)
- SHA-256: `c73d0229d2a593b2a0af829bb2f724f17b97507ab4bd7d71ecc0416875b5fce5`
- 錨點：
  - [L17](/home/cys/core/projects/udb/IP_Web.Domain.ReportVerification/QaOpenDataStatAuditNotify.cs:17)：`public QaOpenDataStatAuditNotify()`
  - [L22](/home/cys/core/projects/udb/IP_Web.Domain.ReportVerification/QaOpenDataStatAuditNotify.cs:22)：`public QaOpenDataStatAuditNotify(IDbContextFactory repositoryContext)`
  - [L29](/home/cys/core/projects/udb/IP_Web.Domain.ReportVerification/QaOpenDataStatAuditNotify.cs:29)：`public override Expression<Func<QA_OPENDATA_STAT_AUDIT_NOTIFY, bool>> GetFilters() => x => x.ACTIVE == "Y";`
  - [L31](/home/cys/core/projects/udb/IP_Web.Domain.ReportVerification/QaOpenDataStatAuditNotify.cs:31)：`public override Expression<Func<QA_OPENDATA_STAT_AUDIT_NOTIFY, bool>> SearchFilters(QA_OPENDATA_STAT_AUDIT_NOTIFY obj) => x => x.AUDIT_NOTIFY_KEY.Equals(obj.AUDIT_NOTIFY_KEY);`
  - [L33](/home/cys/core/projects/udb/IP_Web.Domain.ReportVerification/QaOpenDataStatAuditNotify.cs:33)：`public override Expression<Func<QA_OPENDATA_STAT_AUDIT_NOTIFY, bool>> SearchFiltersByPk(string pk) => x => x.AUDIT_NOTIFY_KEY.Equals(pk);`
  - [L38](/home/cys/core/projects/udb/IP_Web.Domain.ReportVerification/QaOpenDataStatAuditNotify.cs:38)：`public QaOpenDataStatAuditNotifyLog()`
  - [L43](/home/cys/core/projects/udb/IP_Web.Domain.ReportVerification/QaOpenDataStatAuditNotify.cs:43)：`public QaOpenDataStatAuditNotifyLog(IDbContextFactory repositoryContext)`
  - [L50](/home/cys/core/projects/udb/IP_Web.Domain.ReportVerification/QaOpenDataStatAuditNotify.cs:50)：`public override Expression<Func<QA_OPENDATA_STAT_AUDIT_NOTIFY_LOG, bool>> GetFilters() => x => x.ACTIVE == "Y";`
  - [L52](/home/cys/core/projects/udb/IP_Web.Domain.ReportVerification/QaOpenDataStatAuditNotify.cs:52)：`public override Expression<Func<QA_OPENDATA_STAT_AUDIT_NOTIFY_LOG, bool>> SearchFilters(QA_OPENDATA_STAT_AUDIT_NOTIFY_LOG obj) => x => x.AUDIT_NOTIFY_KEY.Equals(obj.AUDIT_NOTIFY_KEY);`
  - [L54](/home/cys/core/projects/udb/IP_Web.Domain.ReportVerification/QaOpenDataStatAuditNotify.cs:54)：`public override Expression<Func<QA_OPENDATA_STAT_AUDIT_NOTIFY_LOG, bool>> SearchFiltersByPk(string pk) => x => x.AUDIT_NOTIFY_KEY.Equals(pk);`

## IP_Web.Domain.ReportVerification/QaOpenDataStatAuditResult.cs

- source: [QaOpenDataStatAuditResult.cs](/home/cys/core/projects/udb/IP_Web.Domain.ReportVerification/QaOpenDataStatAuditResult.cs)
- SHA-256: `1581c2720ffdd72ed65f1ff333bf3c1950a6449da80ae8f1fa8d85f85a68350b`
- 錨點：
  - [L17](/home/cys/core/projects/udb/IP_Web.Domain.ReportVerification/QaOpenDataStatAuditResult.cs:17)：`public QaOpenDataStatAuditResult()`
  - [L22](/home/cys/core/projects/udb/IP_Web.Domain.ReportVerification/QaOpenDataStatAuditResult.cs:22)：`public QaOpenDataStatAuditResult(IDbContextFactory repositoryContext)`
  - [L32](/home/cys/core/projects/udb/IP_Web.Domain.ReportVerification/QaOpenDataStatAuditResult.cs:32)：`public override Expression<Func<QA_OPENDATA_STAT_AUDIT_RESULT, bool>> GetFilters()`
  - [L37](/home/cys/core/projects/udb/IP_Web.Domain.ReportVerification/QaOpenDataStatAuditResult.cs:37)：`public override Expression<Func<QA_OPENDATA_STAT_AUDIT_RESULT, bool>> SearchFilters(QA_OPENDATA_STAT_AUDIT_RESULT obj)`
  - [L42](/home/cys/core/projects/udb/IP_Web.Domain.ReportVerification/QaOpenDataStatAuditResult.cs:42)：`public override Expression<Func<QA_OPENDATA_STAT_AUDIT_RESULT, bool>> SearchFiltersByPk(string pk)`
  - [L50](/home/cys/core/projects/udb/IP_Web.Domain.ReportVerification/QaOpenDataStatAuditResult.cs:50)：`public QaOpenDataStatAuditResultLog()`
  - [L55](/home/cys/core/projects/udb/IP_Web.Domain.ReportVerification/QaOpenDataStatAuditResult.cs:55)：`public QaOpenDataStatAuditResultLog(IDbContextFactory repositoryContext)`
  - [L65](/home/cys/core/projects/udb/IP_Web.Domain.ReportVerification/QaOpenDataStatAuditResult.cs:65)：`public override Expression<Func<QA_OPENDATA_STAT_AUDIT_RESULT_LOG, bool>> GetFilters()`
  - [L70](/home/cys/core/projects/udb/IP_Web.Domain.ReportVerification/QaOpenDataStatAuditResult.cs:70)：`public override Expression<Func<QA_OPENDATA_STAT_AUDIT_RESULT_LOG, bool>> SearchFilters(QA_OPENDATA_STAT_AUDIT_RESULT_LOG obj)`
  - [L75](/home/cys/core/projects/udb/IP_Web.Domain.ReportVerification/QaOpenDataStatAuditResult.cs:75)：`public override Expression<Func<QA_OPENDATA_STAT_AUDIT_RESULT_LOG, bool>> SearchFiltersByPk(string pk)`

## IP_Web.Domain.ReportVerification/QaOpendataStatAuditSignature.cs

- source: [QaOpendataStatAuditSignature.cs](/home/cys/core/projects/udb/IP_Web.Domain.ReportVerification/QaOpendataStatAuditSignature.cs)
- SHA-256: `49940de91550496807ef3ad17ee547e967e96bba66feccc31d5eb71c04cb2ede`
- 錨點：
  - [L18](/home/cys/core/projects/udb/IP_Web.Domain.ReportVerification/QaOpendataStatAuditSignature.cs:18)：`public QaOpendataStatAuditSignature()`
  - [L23](/home/cys/core/projects/udb/IP_Web.Domain.ReportVerification/QaOpendataStatAuditSignature.cs:23)：`public QaOpendataStatAuditSignature(IDbContextFactory repositoryContext)`
  - [L33](/home/cys/core/projects/udb/IP_Web.Domain.ReportVerification/QaOpendataStatAuditSignature.cs:33)：`public override Expression<Func<QA_OPENDATA_STAT_AUDIT_SIGNATURE, bool>> GetFilters()`
  - [L38](/home/cys/core/projects/udb/IP_Web.Domain.ReportVerification/QaOpendataStatAuditSignature.cs:38)：`public bool HasSignatureFile(string universityKey)`
  - [L44](/home/cys/core/projects/udb/IP_Web.Domain.ReportVerification/QaOpendataStatAuditSignature.cs:44)：`return file.HasSignatureFile(x => x.DATA_KEY.Equals(key));`
  - [L47](/home/cys/core/projects/udb/IP_Web.Domain.ReportVerification/QaOpendataStatAuditSignature.cs:47)：`public override Expression<Func<QA_OPENDATA_STAT_AUDIT_SIGNATURE, bool>> SearchFilters(QA_OPENDATA_STAT_AUDIT_SIGNATURE obj)`
  - [L52](/home/cys/core/projects/udb/IP_Web.Domain.ReportVerification/QaOpendataStatAuditSignature.cs:52)：`public override Expression<Func<QA_OPENDATA_STAT_AUDIT_SIGNATURE, bool>> SearchFiltersByPk(string pk)`
  - [L60](/home/cys/core/projects/udb/IP_Web.Domain.ReportVerification/QaOpendataStatAuditSignature.cs:60)：`public QaOpendataStatAuditSignatureLog()`
  - [L65](/home/cys/core/projects/udb/IP_Web.Domain.ReportVerification/QaOpendataStatAuditSignature.cs:65)：`public QaOpendataStatAuditSignatureLog(IDbContextFactory repositoryContext)`
  - [L75](/home/cys/core/projects/udb/IP_Web.Domain.ReportVerification/QaOpendataStatAuditSignature.cs:75)：`public override Expression<Func<QA_OPENDATA_STAT_AUDIT_SIGNATURE_LOG, bool>> GetFilters()`
  - [L80](/home/cys/core/projects/udb/IP_Web.Domain.ReportVerification/QaOpendataStatAuditSignature.cs:80)：`public override Expression<Func<QA_OPENDATA_STAT_AUDIT_SIGNATURE_LOG, bool>> SearchFilters(QA_OPENDATA_STAT_AUDIT_SIGNATURE_LOG obj)`
  - [L85](/home/cys/core/projects/udb/IP_Web.Domain.ReportVerification/QaOpendataStatAuditSignature.cs:85)：`public override Expression<Func<QA_OPENDATA_STAT_AUDIT_SIGNATURE_LOG, bool>> SearchFiltersByPk(string pk)`

## IP_Web.Service.ReportVerification/QaOpenDataCurrentStatusService.cs

- source: [QaOpenDataCurrentStatusService.cs](/home/cys/core/projects/udb/IP_Web.Service.ReportVerification/QaOpenDataCurrentStatusService.cs)
- SHA-256: `54ff8049e84aff766d75db0b4885542d48f18100b65f616a4cfc5f97b21199c8`
- 錨點：
  - [L30](/home/cys/core/projects/udb/IP_Web.Service.ReportVerification/QaOpenDataCurrentStatusService.cs:30)：`public QaOpenDataCurrentStatusService(IQaOpenDataCurrentStatus obj, IQaOpenDataStatFormAuditService qaOpenDataStatFormAuditService)`
  - [L37](/home/cys/core/projects/udb/IP_Web.Service.ReportVerification/QaOpenDataCurrentStatusService.cs:37)：`public override IResult Validation(QaOpenDataCurrentStatusViewModel entity)`
  - [L44](/home/cys/core/projects/udb/IP_Web.Service.ReportVerification/QaOpenDataCurrentStatusService.cs:44)：`public override IEnumerable<QaOpenDataCurrentStatusViewModel> GetAll()`
  - [L49](/home/cys/core/projects/udb/IP_Web.Service.ReportVerification/QaOpenDataCurrentStatusService.cs:49)：`public Result SendUndoReportNotify(string UniversityId)`
  - [L70](/home/cys/core/projects/udb/IP_Web.Service.ReportVerification/QaOpenDataCurrentStatusService.cs:70)：`private OpenDataVerifyUndoNotify CreateEmailContactInfo(string UniversityId, string UndoReportList, int UndoReportCount, bool IsUndoUploadSignatureFile)`
  - [L99](/home/cys/core/projects/udb/IP_Web.Service.ReportVerification/QaOpenDataCurrentStatusService.cs:99)：`public override QaOpenDataCurrentStatusViewModel GetSingle(string pk)`
  - [L105](/home/cys/core/projects/udb/IP_Web.Service.ReportVerification/QaOpenDataCurrentStatusService.cs:105)：`public Result GetUniversityAuditCurrentStatus(string UniversityKey)`

## IP_Web.Service.ReportVerification/QaOpenDataStatAuditNotifyService.cs

- source: [QaOpenDataStatAuditNotifyService.cs](/home/cys/core/projects/udb/IP_Web.Service.ReportVerification/QaOpenDataStatAuditNotifyService.cs)
- SHA-256: `9599e2abc8628c0dddc7e373f2dbb89af40500d5e556a835952236e77d05ada5`
- 錨點：
  - [L22](/home/cys/core/projects/udb/IP_Web.Service.ReportVerification/QaOpenDataStatAuditNotifyService.cs:22)：`public QaOpenDataStatAuditNotifyService()`
  - [L28](/home/cys/core/projects/udb/IP_Web.Service.ReportVerification/QaOpenDataStatAuditNotifyService.cs:28)：`public QaOpenDataStatAuditNotifyService(QaOpenDataStatAuditNotify obj, QaOpenDataStatAuditNotifyLog log)`
  - [L32](/home/cys/core/projects/udb/IP_Web.Service.ReportVerification/QaOpenDataStatAuditNotifyService.cs:32)：`public override IResult Validation(QaOpenDataStatAuditNotifyViewModel entity)`
  - [L39](/home/cys/core/projects/udb/IP_Web.Service.ReportVerification/QaOpenDataStatAuditNotifyService.cs:39)：`public override IEnumerable<QaOpenDataStatAuditNotifyViewModel> GetAll(Expression<Func<QA_OPENDATA_STAT_AUDIT_NOTIFY, bool>> whereCondition)`

## IP_Web.Service.ReportVerification/QaOpenDataStatAuditResultService.cs

- source: [QaOpenDataStatAuditResultService.cs](/home/cys/core/projects/udb/IP_Web.Service.ReportVerification/QaOpenDataStatAuditResultService.cs)
- SHA-256: `04b02151a693c4f6e5e13202a2d420eef664c5f9c129ec413152c4da2ced32a5`
- 錨點：
  - [L23](/home/cys/core/projects/udb/IP_Web.Service.ReportVerification/QaOpenDataStatAuditResultService.cs:23)：`public QaOpenDataStatAuditResultService(IQaOpenDataStatAuditResult obj, IQaOpenDataStatAuditResultLog log)`
  - [L27](/home/cys/core/projects/udb/IP_Web.Service.ReportVerification/QaOpenDataStatAuditResultService.cs:27)：`public override IResult Validation(QaOpenDataStatAuditResultViewModel entity)`
  - [L34](/home/cys/core/projects/udb/IP_Web.Service.ReportVerification/QaOpenDataStatAuditResultService.cs:34)：`private List<QaOpenDataStatAuditResultViewModel> ReadData(Expression<Func<QA_OPENDATA_STAT_AUDIT_RESULT, bool>> whereCondition)`
  - [L75](/home/cys/core/projects/udb/IP_Web.Service.ReportVerification/QaOpenDataStatAuditResultService.cs:75)：`public override IEnumerable<QaOpenDataStatAuditResultViewModel> GetAll()`
  - [L80](/home/cys/core/projects/udb/IP_Web.Service.ReportVerification/QaOpenDataStatAuditResultService.cs:80)：`public override IEnumerable<QaOpenDataStatAuditResultViewModel> GetAll(Expression<Func<QA_OPENDATA_STAT_AUDIT_RESULT, bool>> whereCondition)`
  - [L85](/home/cys/core/projects/udb/IP_Web.Service.ReportVerification/QaOpenDataStatAuditResultService.cs:85)：`public override QaOpenDataStatAuditResultViewModel GetSingle(string pk)`
  - [L91](/home/cys/core/projects/udb/IP_Web.Service.ReportVerification/QaOpenDataStatAuditResultService.cs:91)：`public bool HasSameData(QaOpenDataStatAuditResultViewModel entity)`

## IP_Web.Service.ReportVerification/QaOpenDataStatFormAuditService.cs

- source: [QaOpenDataStatFormAuditService.cs](/home/cys/core/projects/udb/IP_Web.Service.ReportVerification/QaOpenDataStatFormAuditService.cs)
- SHA-256: `5bb2156481139f50f989e948758486590a4ec983608685d4b2b7a06aca25d084`
- 錨點：
  - [L26](/home/cys/core/projects/udb/IP_Web.Service.ReportVerification/QaOpenDataStatFormAuditService.cs:26)：`public QaOpenDataStatFormAuditService(IQaOpenDataStatAuditForm obj, IQaOpenDataStatFormLog log, IQaOpenDataStatAuditResult auditResult)`
  - [L32](/home/cys/core/projects/udb/IP_Web.Service.ReportVerification/QaOpenDataStatFormAuditService.cs:32)：`public override IResult Validation(QaOpenDataStatFormAuditViewModel entity)`
  - [L39](/home/cys/core/projects/udb/IP_Web.Service.ReportVerification/QaOpenDataStatFormAuditService.cs:39)：`private List<QaOpenDataStatFormAuditViewModel> ReadData(Expression<Func<QA_OPENDATA_STAT_AUDIT_FORM, bool>> whereCondition = null)`
  - [L70](/home/cys/core/projects/udb/IP_Web.Service.ReportVerification/QaOpenDataStatFormAuditService.cs:70)：`public override IEnumerable<QaOpenDataStatFormAuditViewModel> GetAll()`
  - [L75](/home/cys/core/projects/udb/IP_Web.Service.ReportVerification/QaOpenDataStatFormAuditService.cs:75)：`public override IEnumerable<QaOpenDataStatFormAuditViewModel> GetAll(Expression<Func<QA_OPENDATA_STAT_AUDIT_FORM, bool>> whereCondition)`
  - [L80](/home/cys/core/projects/udb/IP_Web.Service.ReportVerification/QaOpenDataStatFormAuditService.cs:80)：`public override QaOpenDataStatFormAuditViewModel GetSingle(string pk)`
  - [L92](/home/cys/core/projects/udb/IP_Web.Service.ReportVerification/QaOpenDataStatFormAuditService.cs:92)：`public string CreateUndoReportContent(string UnitId)`
  - [L108](/home/cys/core/projects/udb/IP_Web.Service.ReportVerification/QaOpenDataStatFormAuditService.cs:108)：`public List<QaOpenDataStatFormAuditViewModel> GetProcessingAuditForm(string UserKey)`

## IP_Web.Service.ReportVerification/QaOpendataStatAuditSignatureService.cs

- source: [QaOpendataStatAuditSignatureService.cs](/home/cys/core/projects/udb/IP_Web.Service.ReportVerification/QaOpendataStatAuditSignatureService.cs)
- SHA-256: `cb147dee3c364842483292decf157f9a711f636a7fa5b665e4d8f84ae05eb910`
- 錨點：
  - [L21](/home/cys/core/projects/udb/IP_Web.Service.ReportVerification/QaOpendataStatAuditSignatureService.cs:21)：`public QaOpendataStatAuditSignatureService()`
  - [L26](/home/cys/core/projects/udb/IP_Web.Service.ReportVerification/QaOpendataStatAuditSignatureService.cs:26)：`public QaOpendataStatAuditSignatureService(QaOpendataStatAuditSignature obj, QaOpendataStatAuditSignatureLog log)`
  - [L30](/home/cys/core/projects/udb/IP_Web.Service.ReportVerification/QaOpendataStatAuditSignatureService.cs:30)：`public override IResult Validation(QaOpendataStatAuditSignatureViewModel entity)`
  - [L37](/home/cys/core/projects/udb/IP_Web.Service.ReportVerification/QaOpendataStatAuditSignatureService.cs:37)：`private List<QaOpendataStatAuditSignatureViewModel> ReadData(Expression<Func<QA_OPENDATA_STAT_AUDIT_SIGNATURE, bool>> whereCondition)`
  - [L76](/home/cys/core/projects/udb/IP_Web.Service.ReportVerification/QaOpendataStatAuditSignatureService.cs:76)：`public override IEnumerable<QaOpendataStatAuditSignatureViewModel> GetAll()`
  - [L81](/home/cys/core/projects/udb/IP_Web.Service.ReportVerification/QaOpendataStatAuditSignatureService.cs:81)：`public override IEnumerable<QaOpendataStatAuditSignatureViewModel> GetAll(Expression<Func<QA_OPENDATA_STAT_AUDIT_SIGNATURE, bool>> whereCondition)`
  - [L86](/home/cys/core/projects/udb/IP_Web.Service.ReportVerification/QaOpendataStatAuditSignatureService.cs:86)：`public override QaOpendataStatAuditSignatureViewModel GetSingle(string pk)`

## IP_Web.Service.ReportVerification/ViewModel/QaOpenDataStatAuditResultlViewModel.cs

- source: [QaOpenDataStatAuditResultlViewModel.cs](/home/cys/core/projects/udb/IP_Web.Service.ReportVerification/ViewModel/QaOpenDataStatAuditResultlViewModel.cs)
- SHA-256: `f45a500b45d68b23098d1c81f4b6639eebd8e87446354ad36e547b61a03cd989`
- 錨點：
  - [L1](/home/cys/core/projects/udb/IP_Web.Service.ReportVerification/ViewModel/QaOpenDataStatAuditResultlViewModel.cs:1)：`檔案入口；畫面作為流程與顯示規則依據`

## slnOpenInfo/ActionFilter/ActionTimeAttribute.cs

- source: [ActionTimeAttribute.cs](/home/cys/core/projects/udb/slnOpenInfo/ActionFilter/ActionTimeAttribute.cs)
- SHA-256: `bba9dea3dad159eed35e5dcbbd863e5b2c3d02b7e2d98074da0dad504151e5d6`
- 錨點：
  - [L19](/home/cys/core/projects/udb/slnOpenInfo/ActionFilter/ActionTimeAttribute.cs:19)：`public ActionTimeAttribute()`
  - [L26](/home/cys/core/projects/udb/slnOpenInfo/ActionFilter/ActionTimeAttribute.cs:26)：`public override void OnActionExecuting(ActionExecutingContext filterContext)`
  - [L33](/home/cys/core/projects/udb/slnOpenInfo/ActionFilter/ActionTimeAttribute.cs:33)：`public override void OnActionExecuted(ActionExecutedContext filterContext)`
  - [L59](/home/cys/core/projects/udb/slnOpenInfo/ActionFilter/ActionTimeAttribute.cs:59)：`public override void OnResultExecuting(ResultExecutingContext filterContext)`
  - [L65](/home/cys/core/projects/udb/slnOpenInfo/ActionFilter/ActionTimeAttribute.cs:65)：`public override void OnResultExecuted(ResultExecutedContext filterContext)`

## slnOpenInfo/ActionFilter/CreateMenuAttribute.cs

- source: [CreateMenuAttribute.cs](/home/cys/core/projects/udb/slnOpenInfo/ActionFilter/CreateMenuAttribute.cs)
- SHA-256: `e1d05b8df110b744f9ec1b6ee8edfefdc1896c4de684b38fa7cc610b9acc9140`
- 錨點：
  - [L13](/home/cys/core/projects/udb/slnOpenInfo/ActionFilter/CreateMenuAttribute.cs:13)：`public CreateMenuAttribute()`
  - [L17](/home/cys/core/projects/udb/slnOpenInfo/ActionFilter/CreateMenuAttribute.cs:17)：`public override void OnActionExecuting(ActionExecutingContext filterContext)`

## slnOpenInfo/App_Start/FilterConfig.cs

- source: [FilterConfig.cs](/home/cys/core/projects/udb/slnOpenInfo/App_Start/FilterConfig.cs)
- SHA-256: `a624b2ed074763119dd5a9498b88ae454855d4f72970fcb518d2304ef3a5e70c`
- 錨點：
  - [L8](/home/cys/core/projects/udb/slnOpenInfo/App_Start/FilterConfig.cs:8)：`public static void RegisterGlobalFilters(GlobalFilterCollection filters)`

## slnOpenInfo/Areas/Backend/Controllers/System/SysFileController.cs

- source: [SysFileController.cs](/home/cys/core/projects/udb/slnOpenInfo/Areas/Backend/Controllers/System/SysFileController.cs)
- SHA-256: `7c8ef44c161cb607c21384e827956e5034d7de559f7a65e798fcbc81513a85aa`
- 錨點：
  - [L23](/home/cys/core/projects/udb/slnOpenInfo/Areas/Backend/Controllers/System/SysFileController.cs:23)：`public SysFileController(ISysFileService sysFileService) : base(sysFileService)`
  - [L38](/home/cys/core/projects/udb/slnOpenInfo/Areas/Backend/Controllers/System/SysFileController.cs:38)：`public override string ReturnUrl => throw new NotImplementedException();`
  - [L40](/home/cys/core/projects/udb/slnOpenInfo/Areas/Backend/Controllers/System/SysFileController.cs:40)：`protected override IResult ServiceDeleteCommit(SysFileViewModel obj)`
  - [L65](/home/cys/core/projects/udb/slnOpenInfo/Areas/Backend/Controllers/System/SysFileController.cs:65)：`public override Result AfterConfirm(SysFileViewModel obj, FormMode mode)`
  - [L74](/home/cys/core/projects/udb/slnOpenInfo/Areas/Backend/Controllers/System/SysFileController.cs:74)：`public override Result BeforeAddorUpdate(FormDataRequest Parameter)`
  - [L85](/home/cys/core/projects/udb/slnOpenInfo/Areas/Backend/Controllers/System/SysFileController.cs:85)：`public override Result Initial(FormDataRequest Parameter)`
  - [L100](/home/cys/core/projects/udb/slnOpenInfo/Areas/Backend/Controllers/System/SysFileController.cs:100)：`public override string GetMasterKey(SysFileViewModel obj)`
  - [L105](/home/cys/core/projects/udb/slnOpenInfo/Areas/Backend/Controllers/System/SysFileController.cs:105)：`public override Expression<Func<SYS_B_FILE, bool>> MasterFieldExpression(string value)`

## slnOpenInfo/Areas/Backend/Controllers/Verification/QaOpenDataCurrentStatusController.cs

- source: [QaOpenDataCurrentStatusController.cs](/home/cys/core/projects/udb/slnOpenInfo/Areas/Backend/Controllers/Verification/QaOpenDataCurrentStatusController.cs)
- SHA-256: `7aa1fe5698d8dd9eb1609fc5999375b2aff52dca38af0003d551a7642902698a`
- 錨點：
  - [L23](/home/cys/core/projects/udb/slnOpenInfo/Areas/Backend/Controllers/Verification/QaOpenDataCurrentStatusController.cs:23)：`public QaOpenDataCurrentStatusController(IQaOpenDataCurrentStatusService qaOpenDataCurrentStatusService) : base(qaOpenDataCurrentStatusService)`
  - [L41](/home/cys/core/projects/udb/slnOpenInfo/Areas/Backend/Controllers/Verification/QaOpenDataCurrentStatusController.cs:41)：`public override Result AfterConfirm(QaOpenDataCurrentStatusViewModel obj, FormMode mode)`
  - [L46](/home/cys/core/projects/udb/slnOpenInfo/Areas/Backend/Controllers/Verification/QaOpenDataCurrentStatusController.cs:46)：`public override Result BeforeAddorUpdate(FormDataRequest Parameter)`
  - [L51](/home/cys/core/projects/udb/slnOpenInfo/Areas/Backend/Controllers/Verification/QaOpenDataCurrentStatusController.cs:51)：`public override Result Initial(FormDataRequest Parameter)`
  - [L58](/home/cys/core/projects/udb/slnOpenInfo/Areas/Backend/Controllers/Verification/QaOpenDataCurrentStatusController.cs:58)：`public ActionResult SendUndoNotify(string UniversityId)`
  - [L75](/home/cys/core/projects/udb/slnOpenInfo/Areas/Backend/Controllers/Verification/QaOpenDataCurrentStatusController.cs:75)：`private IResult AddAuditNotifyTimes(string UniversityId)`

## slnOpenInfo/Areas/Backend/Controllers/Verification/QaOpenDataStatAuditResultController.cs

- source: [QaOpenDataStatAuditResultController.cs](/home/cys/core/projects/udb/slnOpenInfo/Areas/Backend/Controllers/Verification/QaOpenDataStatAuditResultController.cs)
- SHA-256: `c7ead4a8c24de540f75ee7e0a3b7f1d67af346d06082e4069f2c1c4b050e8761`
- 錨點：
  - [L23](/home/cys/core/projects/udb/slnOpenInfo/Areas/Backend/Controllers/Verification/QaOpenDataStatAuditResultController.cs:23)：`public QaOpenDataStatAuditResultController(IQaOpenDataStatAuditResultService qaOpenDataStatAuditResultService, IQaOpenDataCurrentStatusService qaOpenDataCurrentStatusService) : base(qaOpenDataStatAuditResultService)`
  - [L48](/home/cys/core/projects/udb/slnOpenInfo/Areas/Backend/Controllers/Verification/QaOpenDataStatAuditResultController.cs:48)：`protected override IResult ServiceAddNewCommit(QaOpenDataStatAuditResultViewModel obj)`
  - [L62](/home/cys/core/projects/udb/slnOpenInfo/Areas/Backend/Controllers/Verification/QaOpenDataStatAuditResultController.cs:62)：`public override Result AfterConfirm(QaOpenDataStatAuditResultViewModel obj, FormMode mode)`
  - [L91](/home/cys/core/projects/udb/slnOpenInfo/Areas/Backend/Controllers/Verification/QaOpenDataStatAuditResultController.cs:91)：`public override Result BeforeAddorUpdate(FormDataRequest Parameter)`
  - [L102](/home/cys/core/projects/udb/slnOpenInfo/Areas/Backend/Controllers/Verification/QaOpenDataStatAuditResultController.cs:102)：`public override Result Initial(FormDataRequest Parameter)`
  - [L123](/home/cys/core/projects/udb/slnOpenInfo/Areas/Backend/Controllers/Verification/QaOpenDataStatAuditResultController.cs:123)：`public override string GetMasterKey(QaOpenDataStatAuditResultViewModel obj)`
  - [L128](/home/cys/core/projects/udb/slnOpenInfo/Areas/Backend/Controllers/Verification/QaOpenDataStatAuditResultController.cs:128)：`public override Expression<Func<QA_OPENDATA_STAT_AUDIT_RESULT, bool>> MasterFieldExpression(string value)`

## slnOpenInfo/Areas/Backend/Controllers/Verification/QaOpenDataStatFormController.cs

- source: [QaOpenDataStatFormController.cs](/home/cys/core/projects/udb/slnOpenInfo/Areas/Backend/Controllers/Verification/QaOpenDataStatFormController.cs)
- SHA-256: `12ac5866897b51bdc593645778c3954f56fcbcbd92db30ea03f9391387ac9eb1`
- 錨點：
  - [L32](/home/cys/core/projects/udb/slnOpenInfo/Areas/Backend/Controllers/Verification/QaOpenDataStatFormController.cs:32)：`private readonly int _validationYear = 114;`
  - [L33](/home/cys/core/projects/udb/slnOpenInfo/Areas/Backend/Controllers/Verification/QaOpenDataStatFormController.cs:33)：`private readonly string _validationDeadline = "114年12月22日(一)下午17時";`
  - [L35](/home/cys/core/projects/udb/slnOpenInfo/Areas/Backend/Controllers/Verification/QaOpenDataStatFormController.cs:35)：`public QaOpenDataStatFormController(`
  - [L66](/home/cys/core/projects/udb/slnOpenInfo/Areas/Backend/Controllers/Verification/QaOpenDataStatFormController.cs:66)：`private List<SYS_B_USER> UserList = ContextManager.GetObjectSet(new SYS_B_USER(), ContextManager.DataAccessIP).AsNoTracking().ToList();`
  - [L67](/home/cys/core/projects/udb/slnOpenInfo/Areas/Backend/Controllers/Verification/QaOpenDataStatFormController.cs:67)：`private List<SBRD_UNIVERSITY_MTL> UniversityList = ContextManager.GetObjectSet(new SBRD_UNIVERSITY_MTL(), ContextManager.DataAccessIP).AsNoTracking().ToList();`
  - [L69](/home/cys/core/projects/udb/slnOpenInfo/Areas/Backend/Controllers/Verification/QaOpenDataStatFormController.cs:69)：`public override Result Initial(FormDataRequest Parameter)`
  - [L102](/home/cys/core/projects/udb/slnOpenInfo/Areas/Backend/Controllers/Verification/QaOpenDataStatFormController.cs:102)：`public override Result AfterConfirm(QaOpenDataStatFormAuditViewModel obj, FormMode mode)`
  - [L121](/home/cys/core/projects/udb/slnOpenInfo/Areas/Backend/Controllers/Verification/QaOpenDataStatFormController.cs:121)：`public override Result BeforeAddorUpdate(FormDataRequest Parameter)`
  - [L178](/home/cys/core/projects/udb/slnOpenInfo/Areas/Backend/Controllers/Verification/QaOpenDataStatFormController.cs:178)：`public ActionResult Preview(FormDataRequest Parameter)`
  - [L194](/home/cys/core/projects/udb/slnOpenInfo/Areas/Backend/Controllers/Verification/QaOpenDataStatFormController.cs:194)：`public ActionResult Close(FormDataRequest Parameter)`
  - [L211](/home/cys/core/projects/udb/slnOpenInfo/Areas/Backend/Controllers/Verification/QaOpenDataStatFormController.cs:211)：`public ActionResult Commit(FormDataRequest Parameter)`
  - [L259](/home/cys/core/projects/udb/slnOpenInfo/Areas/Backend/Controllers/Verification/QaOpenDataStatFormController.cs:259)：`public void DefinitionFindAssembly(string definitionID, string reportGroupID)`
  - [L273](/home/cys/core/projects/udb/slnOpenInfo/Areas/Backend/Controllers/Verification/QaOpenDataStatFormController.cs:273)：`public ActionResult Download(string user, string fileType)`
  - [L354](/home/cys/core/projects/udb/slnOpenInfo/Areas/Backend/Controllers/Verification/QaOpenDataStatFormController.cs:354)：`public ActionResult ProxyReportRead(string reportId, string filterParameters)`

## slnOpenInfo/Areas/Backend/Controllers/Verification/QaOpendataStatAuditSignatureController.cs

- source: [QaOpendataStatAuditSignatureController.cs](/home/cys/core/projects/udb/slnOpenInfo/Areas/Backend/Controllers/Verification/QaOpendataStatAuditSignatureController.cs)
- SHA-256: `027f4cce7e04db688cc08d7535fc50b0bf0d992b8fc8374a1dacd3df3f008a0b`
- 錨點：
  - [L32](/home/cys/core/projects/udb/slnOpenInfo/Areas/Backend/Controllers/Verification/QaOpendataStatAuditSignatureController.cs:32)：`private readonly int FILE_MAX_LENGTH = 4194394;`
  - [L34](/home/cys/core/projects/udb/slnOpenInfo/Areas/Backend/Controllers/Verification/QaOpendataStatAuditSignatureController.cs:34)：`public QaOpendataStatAuditSignatureController(`
  - [L63](/home/cys/core/projects/udb/slnOpenInfo/Areas/Backend/Controllers/Verification/QaOpendataStatAuditSignatureController.cs:63)：`public ActionResult FileUpload()`
  - [L126](/home/cys/core/projects/udb/slnOpenInfo/Areas/Backend/Controllers/Verification/QaOpendataStatAuditSignatureController.cs:126)：`public void AddNewFile(ISysFileService SysFile`
  - [L158](/home/cys/core/projects/udb/slnOpenInfo/Areas/Backend/Controllers/Verification/QaOpendataStatAuditSignatureController.cs:158)：`public override Result AfterConfirm(QaOpendataStatAuditSignatureViewModel obj, FormMode mode)`
  - [L178](/home/cys/core/projects/udb/slnOpenInfo/Areas/Backend/Controllers/Verification/QaOpendataStatAuditSignatureController.cs:178)：`public override Result BeforeAddorUpdate(FormDataRequest Parameter)`
  - [L204](/home/cys/core/projects/udb/slnOpenInfo/Areas/Backend/Controllers/Verification/QaOpendataStatAuditSignatureController.cs:204)：`public override Result Initial(FormDataRequest Parameter)`
  - [L223](/home/cys/core/projects/udb/slnOpenInfo/Areas/Backend/Controllers/Verification/QaOpendataStatAuditSignatureController.cs:223)：`public Result CheckFinishStatus()`

## slnOpenInfo/Areas/Backend/Views/Verification/QaOpenDataCurrentStatus/_QaOpenDataCurrentStatusDetial.cshtml

- source: [_QaOpenDataCurrentStatusDetial.cshtml](/home/cys/core/projects/udb/slnOpenInfo/Areas/Backend/Views/Verification/QaOpenDataCurrentStatus/_QaOpenDataCurrentStatusDetial.cshtml)
- SHA-256: `b42f2099187886def637d6aa840022266e05cb6c987a9394e708e23cd505eb46`
- 錨點：
  - [L1](/home/cys/core/projects/udb/slnOpenInfo/Areas/Backend/Views/Verification/QaOpenDataCurrentStatus/_QaOpenDataCurrentStatusDetial.cshtml:1)：`檔案入口；畫面作為流程與顯示規則依據`

## slnOpenInfo/Areas/Backend/Views/Verification/QaOpenDataCurrentStatus/_QaOpenDataCurrentStatusList.cshtml

- source: [_QaOpenDataCurrentStatusList.cshtml](/home/cys/core/projects/udb/slnOpenInfo/Areas/Backend/Views/Verification/QaOpenDataCurrentStatus/_QaOpenDataCurrentStatusList.cshtml)
- SHA-256: `f0418a2c41bb3522706d0a58e90359373d23d9e4d0bf879e404a3c32faf2d0f8`
- 錨點：
  - [L1](/home/cys/core/projects/udb/slnOpenInfo/Areas/Backend/Views/Verification/QaOpenDataCurrentStatus/_QaOpenDataCurrentStatusList.cshtml:1)：`檔案入口；畫面作為流程與顯示規則依據`

## slnOpenInfo/Areas/Backend/Views/Verification/QaOpenDataStatAuditResult/_QaOpenDataStatAuditResultAddNew.cshtml

- source: [_QaOpenDataStatAuditResultAddNew.cshtml](/home/cys/core/projects/udb/slnOpenInfo/Areas/Backend/Views/Verification/QaOpenDataStatAuditResult/_QaOpenDataStatAuditResultAddNew.cshtml)
- SHA-256: `9e6b99b0deb0c79613a63103d8d451a4ca4a848dad050bfae2b2f6e635d5354e`
- 錨點：
  - [L22](/home/cys/core/projects/udb/slnOpenInfo/Areas/Backend/Views/Verification/QaOpenDataStatAuditResult/_QaOpenDataStatAuditResultAddNew.cshtml:22)：`data-val-length-max="12" data-val-required="錯誤識別碼為必填欄位" id="ERROR_ID" name="ERROR_ID" readonly="readonly" type="text" value="已檢核">`

## slnOpenInfo/Areas/Backend/Views/Verification/QaOpenDataStatAuditResult/_QaOpenDataStatAuditResultDelete.cshtml

- source: [_QaOpenDataStatAuditResultDelete.cshtml](/home/cys/core/projects/udb/slnOpenInfo/Areas/Backend/Views/Verification/QaOpenDataStatAuditResult/_QaOpenDataStatAuditResultDelete.cshtml)
- SHA-256: `fd627eddd914663a4a1c2dfbc5ba324749602773c6eb5e0b250464e8c1614085`
- 錨點：
  - [L1](/home/cys/core/projects/udb/slnOpenInfo/Areas/Backend/Views/Verification/QaOpenDataStatAuditResult/_QaOpenDataStatAuditResultDelete.cshtml:1)：`檔案入口；畫面作為流程與顯示規則依據`

## slnOpenInfo/Areas/Backend/Views/Verification/QaOpenDataStatAuditResult/_QaOpenDataStatAuditResultEdit.cshtml

- source: [_QaOpenDataStatAuditResultEdit.cshtml](/home/cys/core/projects/udb/slnOpenInfo/Areas/Backend/Views/Verification/QaOpenDataStatAuditResult/_QaOpenDataStatAuditResultEdit.cshtml)
- SHA-256: `661e989dbb5c5f1af618cec8d915f3245515578990b24c7e36916cfdb0fa60c9`
- 錨點：
  - [L1](/home/cys/core/projects/udb/slnOpenInfo/Areas/Backend/Views/Verification/QaOpenDataStatAuditResult/_QaOpenDataStatAuditResultEdit.cshtml:1)：`檔案入口；畫面作為流程與顯示規則依據`

## slnOpenInfo/Areas/Backend/Views/Verification/QaOpenDataStatAuditResult/_QaOpenDataStatAuditResultList.cshtml

- source: [_QaOpenDataStatAuditResultList.cshtml](/home/cys/core/projects/udb/slnOpenInfo/Areas/Backend/Views/Verification/QaOpenDataStatAuditResult/_QaOpenDataStatAuditResultList.cshtml)
- SHA-256: `7c1b5974a803513d7828a805738487c63bd9a52e0fb5d774abe3ba5257b7d50b`
- 錨點：
  - [L68](/home/cys/core/projects/udb/slnOpenInfo/Areas/Backend/Views/Verification/QaOpenDataStatAuditResult/_QaOpenDataStatAuditResultList.cshtml:68)：`hasFile = file.HasSignatureFile(universityKey);`

## slnOpenInfo/Areas/Backend/Views/Verification/QaOpenDataStatForm/QaOpenDataStatFormAddNew.cshtml

- source: [QaOpenDataStatFormAddNew.cshtml](/home/cys/core/projects/udb/slnOpenInfo/Areas/Backend/Views/Verification/QaOpenDataStatForm/QaOpenDataStatFormAddNew.cshtml)
- SHA-256: `e006ae7348131d3238caddd074c0517c3c5c5c0d6cafdb66dcc977324c4cc9e2`
- 錨點：
  - [L1](/home/cys/core/projects/udb/slnOpenInfo/Areas/Backend/Views/Verification/QaOpenDataStatForm/QaOpenDataStatFormAddNew.cshtml:1)：`檔案入口；畫面作為流程與顯示規則依據`

## slnOpenInfo/Areas/Backend/Views/Verification/QaOpenDataStatForm/QaOpenDataStatFormDelete.cshtml

- source: [QaOpenDataStatFormDelete.cshtml](/home/cys/core/projects/udb/slnOpenInfo/Areas/Backend/Views/Verification/QaOpenDataStatForm/QaOpenDataStatFormDelete.cshtml)
- SHA-256: `6e8d6046ae79940d395407679283d08163a8a79d790ebd5adf61c8aaa38e1ef3`
- 錨點：
  - [L1](/home/cys/core/projects/udb/slnOpenInfo/Areas/Backend/Views/Verification/QaOpenDataStatForm/QaOpenDataStatFormDelete.cshtml:1)：`檔案入口；畫面作為流程與顯示規則依據`

## slnOpenInfo/Areas/Backend/Views/Verification/QaOpenDataStatForm/QaOpenDataStatFormEdit.cshtml

- source: [QaOpenDataStatFormEdit.cshtml](/home/cys/core/projects/udb/slnOpenInfo/Areas/Backend/Views/Verification/QaOpenDataStatForm/QaOpenDataStatFormEdit.cshtml)
- SHA-256: `14a8d8be36602b089c1b6ac13ff5173fa956094db5db33eed7881355e787a9b1`
- 錨點：
  - [L57](/home/cys/core/projects/udb/slnOpenInfo/Areas/Backend/Views/Verification/QaOpenDataStatForm/QaOpenDataStatFormEdit.cshtml:57)：`@*@{Html.RenderAction("TourCard", Model.Entity.REPORT_ID, new { Area = "", Parameter = jsonParameter });}*@`
  - [L75](/home/cys/core/projects/udb/slnOpenInfo/Areas/Backend/Views/Verification/QaOpenDataStatForm/QaOpenDataStatFormEdit.cshtml:75)：`@{Html.RenderAction("Read", Model.Entity.REPORT_ID, new { Area = "", FilterParameters = jsonParameter });}`

## slnOpenInfo/Areas/Backend/Views/Verification/QaOpenDataStatForm/_QaOpenDataStatFormFilter.cshtml

- source: [_QaOpenDataStatFormFilter.cshtml](/home/cys/core/projects/udb/slnOpenInfo/Areas/Backend/Views/Verification/QaOpenDataStatForm/_QaOpenDataStatFormFilter.cshtml)
- SHA-256: `b787bc6a44a6b3ecd8b17c2bed4c45800220f171d1b8479ceaf80c61d5fb918b`
- 錨點：
  - [L1](/home/cys/core/projects/udb/slnOpenInfo/Areas/Backend/Views/Verification/QaOpenDataStatForm/_QaOpenDataStatFormFilter.cshtml:1)：`檔案入口；畫面作為流程與顯示規則依據`

## slnOpenInfo/Areas/Backend/Views/Verification/QaOpenDataStatForm/_QaOpenDataStatFormList.cshtml

- source: [_QaOpenDataStatFormList.cshtml](/home/cys/core/projects/udb/slnOpenInfo/Areas/Backend/Views/Verification/QaOpenDataStatForm/_QaOpenDataStatFormList.cshtml)
- SHA-256: `a66cdd7248e52852c7d11e0f31eed558c8ede3e91b022572401eee7bf9616d8e`
- 錨點：
  - [L1](/home/cys/core/projects/udb/slnOpenInfo/Areas/Backend/Views/Verification/QaOpenDataStatForm/_QaOpenDataStatFormList.cshtml:1)：`檔案入口；畫面作為流程與顯示規則依據`

## slnOpenInfo/Areas/Backend/Views/Verification/QaOpenDataStatForm/_QaOpenDataStatFormPreview.cshtml

- source: [_QaOpenDataStatFormPreview.cshtml](/home/cys/core/projects/udb/slnOpenInfo/Areas/Backend/Views/Verification/QaOpenDataStatForm/_QaOpenDataStatFormPreview.cshtml)
- SHA-256: `6799c5b1740b7a38e7fd79673f600b441122f662ef830e3741f219f356b0ef99`
- 錨點：
  - [L1](/home/cys/core/projects/udb/slnOpenInfo/Areas/Backend/Views/Verification/QaOpenDataStatForm/_QaOpenDataStatFormPreview.cshtml:1)：`檔案入口；畫面作為流程與顯示規則依據`

## slnOpenInfo/Areas/Backend/Views/Verification/QaOpendataStatAuditSignature/QaOpenDataStatAuditSignatureEdit.cshtml

- source: [QaOpenDataStatAuditSignatureEdit.cshtml](/home/cys/core/projects/udb/slnOpenInfo/Areas/Backend/Views/Verification/QaOpendataStatAuditSignature/QaOpenDataStatAuditSignatureEdit.cshtml)
- SHA-256: `19d9c38158f68bdea215c6b4ec78f3a802c3ef341eefdc80791476fc97e9b3e3`
- 錨點：
  - [L98](/home/cys/core/projects/udb/slnOpenInfo/Areas/Backend/Views/Verification/QaOpendataStatAuditSignature/QaOpenDataStatAuditSignatureEdit.cshtml:98)：`@{ Html.RenderAction("Index", "SysFile", new { PrimaryKey = Model.Entity.AUDIT_SIGNATURE_KEY }); }`

## slnOpenInfo/Areas/Backend/Views/Verification/QaOpendataStatAuditSignature/QaOpendataStatAuditSignatureAddNew.cshtml

- source: [QaOpendataStatAuditSignatureAddNew.cshtml](/home/cys/core/projects/udb/slnOpenInfo/Areas/Backend/Views/Verification/QaOpendataStatAuditSignature/QaOpendataStatAuditSignatureAddNew.cshtml)
- SHA-256: `d214918e306b38c7998d0d6e6c0204fe2b8907f39384c69c8dd52cdea11016c8`
- 錨點：
  - [L1](/home/cys/core/projects/udb/slnOpenInfo/Areas/Backend/Views/Verification/QaOpendataStatAuditSignature/QaOpendataStatAuditSignatureAddNew.cshtml:1)：`檔案入口；畫面作為流程與顯示規則依據`

## slnOpenInfo/Areas/Backend/Views/Verification/QaOpendataStatAuditSignature/QaOpendataStatAuditSignatureDelete.cshtml

- source: [QaOpendataStatAuditSignatureDelete.cshtml](/home/cys/core/projects/udb/slnOpenInfo/Areas/Backend/Views/Verification/QaOpendataStatAuditSignature/QaOpendataStatAuditSignatureDelete.cshtml)
- SHA-256: `53c2246de89ca9f52eafe15a12341b24b1015c9d1bb8c56fa3e34aad26a141ad`
- 錨點：
  - [L1](/home/cys/core/projects/udb/slnOpenInfo/Areas/Backend/Views/Verification/QaOpendataStatAuditSignature/QaOpendataStatAuditSignatureDelete.cshtml:1)：`檔案入口；畫面作為流程與顯示規則依據`

## slnOpenInfo/Areas/Backend/Views/Verification/QaOpendataStatAuditSignature/_QaOpendataStatAuditSignatureList.cshtml

- source: [_QaOpendataStatAuditSignatureList.cshtml](/home/cys/core/projects/udb/slnOpenInfo/Areas/Backend/Views/Verification/QaOpendataStatAuditSignature/_QaOpendataStatAuditSignatureList.cshtml)
- SHA-256: `bc326917a9138444f7bab861b0d55cbdfc01caa7b423008e4bd2c96e6f54be3f`
- 錨點：
  - [L1](/home/cys/core/projects/udb/slnOpenInfo/Areas/Backend/Views/Verification/QaOpendataStatAuditSignature/_QaOpendataStatAuditSignatureList.cshtml:1)：`檔案入口；畫面作為流程與顯示規則依據`

## slnOpenInfo/Controllers/ReportBase/DetailBaseController.cs

- source: [DetailBaseController.cs](/home/cys/core/projects/udb/slnOpenInfo/Controllers/ReportBase/DetailBaseController.cs)
- SHA-256: `6af0e4a6e3c463f9042ab16978acd10bbd1962639834449b9db2f779fea65ed1`
- 錨點：
  - [L55](/home/cys/core/projects/udb/slnOpenInfo/Controllers/ReportBase/DetailBaseController.cs:55)：`public abstract Expression<Func<TEntity, bool>> MasterFieldExpression(string value);`
  - [L65](/home/cys/core/projects/udb/slnOpenInfo/Controllers/ReportBase/DetailBaseController.cs:65)：`public DetailBaseController(IService<TViewModel, TEntity, TRepository> service)`
  - [L83](/home/cys/core/projects/udb/slnOpenInfo/Controllers/ReportBase/DetailBaseController.cs:83)：`public virtual ActionResult AddNew(FormDataRequest Parameter)`
  - [L89](/home/cys/core/projects/udb/slnOpenInfo/Controllers/ReportBase/DetailBaseController.cs:89)：`protected virtual IResult ServiceAddNewCommit(TViewModel obj)`
  - [L96](/home/cys/core/projects/udb/slnOpenInfo/Controllers/ReportBase/DetailBaseController.cs:96)：`protected virtual IResult ServiceDeleteCommit(TViewModel obj)`
  - [L105](/home/cys/core/projects/udb/slnOpenInfo/Controllers/ReportBase/DetailBaseController.cs:105)：`public virtual ActionResult AddNew(TViewModel obj)`
  - [L136](/home/cys/core/projects/udb/slnOpenInfo/Controllers/ReportBase/DetailBaseController.cs:136)：`public virtual PartialViewResult _MessageBox(IResult Result)`
  - [L143](/home/cys/core/projects/udb/slnOpenInfo/Controllers/ReportBase/DetailBaseController.cs:143)：`public virtual ActionResult Delete(FormDataRequest Parameter)`
  - [L160](/home/cys/core/projects/udb/slnOpenInfo/Controllers/ReportBase/DetailBaseController.cs:160)：`public virtual ActionResult DeleteConfirmed(FormModel<TViewModel> obj)`
  - [L185](/home/cys/core/projects/udb/slnOpenInfo/Controllers/ReportBase/DetailBaseController.cs:185)：`public virtual ActionResult Edit(FormModel<TViewModel> obj)`
  - [L219](/home/cys/core/projects/udb/slnOpenInfo/Controllers/ReportBase/DetailBaseController.cs:219)：`public virtual ActionResult Edit(FormDataRequest Parameter)`
  - [L236](/home/cys/core/projects/udb/slnOpenInfo/Controllers/ReportBase/DetailBaseController.cs:236)：`public virtual ActionResult Index(int? PageIndex)`
  - [L257](/home/cys/core/projects/udb/slnOpenInfo/Controllers/ReportBase/DetailBaseController.cs:257)：`public virtual ActionResult Read(FormDataRequest Parameter)`
  - [L274](/home/cys/core/projects/udb/slnOpenInfo/Controllers/ReportBase/DetailBaseController.cs:274)：`public virtual string GetMasterKey(TViewModel obj)`
  - [L287](/home/cys/core/projects/udb/slnOpenInfo/Controllers/ReportBase/DetailBaseController.cs:287)：`public abstract Result Initial(FormDataRequest Parameter);`
  - [L289](/home/cys/core/projects/udb/slnOpenInfo/Controllers/ReportBase/DetailBaseController.cs:289)：`public abstract Result AfterConfirm(TViewModel obj, FormMode mode);`
  - [L291](/home/cys/core/projects/udb/slnOpenInfo/Controllers/ReportBase/DetailBaseController.cs:291)：`public abstract Result BeforeAddorUpdate(FormDataRequest Parameter);`
  - [L293](/home/cys/core/projects/udb/slnOpenInfo/Controllers/ReportBase/DetailBaseController.cs:293)：`public virtual TViewModel SetSystemValue(TViewModel obj, FormMode mode)`
  - [L403](/home/cys/core/projects/udb/slnOpenInfo/Controllers/ReportBase/DetailBaseController.cs:403)：`public virtual ActionResult List(string PrimaryKey)`
  - [L409](/home/cys/core/projects/udb/slnOpenInfo/Controllers/ReportBase/DetailBaseController.cs:409)：`public virtual ActionResult Index(string PrimaryKey, int? PageIndex)`
  - [L438](/home/cys/core/projects/udb/slnOpenInfo/Controllers/ReportBase/DetailBaseController.cs:438)：`public ActionResult DetailRead(string PrimaryKey, int PageIndex)`

## slnOpenInfo/Controllers/ReportBase/MasterBaseController.cs

- source: [MasterBaseController.cs](/home/cys/core/projects/udb/slnOpenInfo/Controllers/ReportBase/MasterBaseController.cs)
- SHA-256: `d5c63f808f303220ce1a6f6f8d393ae2ec612837d2fc993855ed6e73a89d1377`
- 錨點：
  - [L50](/home/cys/core/projects/udb/slnOpenInfo/Controllers/ReportBase/MasterBaseController.cs:50)：`public MasterBaseController(IService<TViewModel, TEntity, TRepository> service)`
  - [L68](/home/cys/core/projects/udb/slnOpenInfo/Controllers/ReportBase/MasterBaseController.cs:68)：`public ActionResult AddNew(FormDataRequest Parameter)`
  - [L78](/home/cys/core/projects/udb/slnOpenInfo/Controllers/ReportBase/MasterBaseController.cs:78)：`public ActionResult AddNew(TViewModel obj)`
  - [L106](/home/cys/core/projects/udb/slnOpenInfo/Controllers/ReportBase/MasterBaseController.cs:106)：`public ActionResult Delete(FormDataRequest Parameter)`
  - [L125](/home/cys/core/projects/udb/slnOpenInfo/Controllers/ReportBase/MasterBaseController.cs:125)：`public ActionResult DeleteConfirmed(FormModel<TViewModel> obj)`
  - [L143](/home/cys/core/projects/udb/slnOpenInfo/Controllers/ReportBase/MasterBaseController.cs:143)：`public ActionResult Edit(FormModel<TViewModel> obj)`
  - [L168](/home/cys/core/projects/udb/slnOpenInfo/Controllers/ReportBase/MasterBaseController.cs:168)：`public ActionResult Edit(FormDataRequest Parameter)`
  - [L190](/home/cys/core/projects/udb/slnOpenInfo/Controllers/ReportBase/MasterBaseController.cs:190)：`public virtual PartialViewResult _MessageBox(IResult Result)`
  - [L197](/home/cys/core/projects/udb/slnOpenInfo/Controllers/ReportBase/MasterBaseController.cs:197)：`public ActionResult Index(int? PageNumber)`
  - [L225](/home/cys/core/projects/udb/slnOpenInfo/Controllers/ReportBase/MasterBaseController.cs:225)：`public ActionResult Read(FormDataRequest Parameter)`
  - [L247](/home/cys/core/projects/udb/slnOpenInfo/Controllers/ReportBase/MasterBaseController.cs:247)：`public TViewModel SetSystemValue(TViewModel obj, FormMode mode)`
  - [L357](/home/cys/core/projects/udb/slnOpenInfo/Controllers/ReportBase/MasterBaseController.cs:357)：`public abstract Result Initial(FormDataRequest Parameter);`
  - [L359](/home/cys/core/projects/udb/slnOpenInfo/Controllers/ReportBase/MasterBaseController.cs:359)：`public abstract Result BeforeAddorUpdate(FormDataRequest Parameter);`
  - [L361](/home/cys/core/projects/udb/slnOpenInfo/Controllers/ReportBase/MasterBaseController.cs:361)：`public abstract Result AfterConfirm(TViewModel obj, FormMode mode);`

## slnOpenInfo/Models/UserExtended.cs

- source: [UserExtended.cs](/home/cys/core/projects/udb/slnOpenInfo/Models/UserExtended.cs)
- SHA-256: `1fe6cc70bd3aa468ee40589c0ff2448eb2102174d2514bb424058458f28d5ead`
- 錨點：
  - [L17](/home/cys/core/projects/udb/slnOpenInfo/Models/UserExtended.cs:17)：`public static string GetGroupID(this IPrincipal user)`
  - [L23](/home/cys/core/projects/udb/slnOpenInfo/Models/UserExtended.cs:23)：`public static string GetUserKey(this IPrincipal user)`
  - [L29](/home/cys/core/projects/udb/slnOpenInfo/Models/UserExtended.cs:29)：`public static string GetUserGroupUniversity(this IPrincipal user)`
  - [L37](/home/cys/core/projects/udb/slnOpenInfo/Models/UserExtended.cs:37)：`public static bool IsUniversity(this IPrincipal user)`
