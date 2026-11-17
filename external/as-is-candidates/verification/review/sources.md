# 本輪來源錨點

status: observed-static；原始bytes與行數見 [sources.json](sources.json)。方法宣告掃描不代表路由可達性已實測。

四個排除的Qc Controller未納入。既有更完整View來源另見 [前輪證據](../evidence.md)。

## Docs/ERD/IP_114_PRODUCTION/views/QA_OPENDATA_STAT_AUDIT_FORM_VIEW.md

[來源](/home/cys/core/projects/udb/Docs/ERD/IP_114_PRODUCTION/views/QA_OPENDATA_STAT_AUDIT_FORM_VIEW.md)；SHA-256 `48e906893159219b8021941aa1b5f6c69bd31c5c6911a93622d68dd894044841`。


## Docs/ERD/IP_114_PRODUCTION/views/QA_OPENDATA_STAT_FORM_CURRENT_STATUS.md

[來源](/home/cys/core/projects/udb/Docs/ERD/IP_114_PRODUCTION/views/QA_OPENDATA_STAT_FORM_CURRENT_STATUS.md)；SHA-256 `25c7aeeb83f06457044d4ca549d298f5eaa4c56fb769e723f9708518552e0276`。


## IP_Web.DataAccess.IP/IP.edmx

[來源](/home/cys/core/projects/udb/IP_Web.DataAccess.IP/IP.edmx)；SHA-256 `36a579a8e2a6cd3e873f461d50f3d6564635e05b5347e4c8e4a7b372f071783f`。


## IP_Web.DataAccess.Repository/DbContextFactory/ContextManager.cs

[來源](/home/cys/core/projects/udb/IP_Web.DataAccess.Repository/DbContextFactory/ContextManager.cs)；SHA-256 `a619761f5c61d66ca4893ce1fb3913f9d6761906e968dc853452fc941e1f6902`。

- [L26](/home/cys/core/projects/udb/IP_Web.DataAccess.Repository/DbContextFactory/ContextManager.cs:26)：`public static IDbSet<T> GetObjectSet<T>(T entity, string contextKey)`
- [L35](/home/cys/core/projects/udb/IP_Web.DataAccess.Repository/DbContextFactory/ContextManager.cs:35)：`public static DbContext GetObjectContext(string contextKey)`
- [L65](/home/cys/core/projects/udb/IP_Web.DataAccess.Repository/DbContextFactory/ContextManager.cs:65)：`public static object GetRepositoryContext(string contextKey)`
- [L74](/home/cys/core/projects/udb/IP_Web.DataAccess.Repository/DbContextFactory/ContextManager.cs:74)：`public static void SetRepositoryContext(object repositoryContext, string contextKey)`
- [L91](/home/cys/core/projects/udb/IP_Web.DataAccess.Repository/DbContextFactory/ContextManager.cs:91)：`private static DbContext GetCurrentObjectContext(string contextKey)`
- [L104](/home/cys/core/projects/udb/IP_Web.DataAccess.Repository/DbContextFactory/ContextManager.cs:104)：`private static void StoreCurrentObjectContext(DbContext objectContext, string contextKey)`
- [L115](/home/cys/core/projects/udb/IP_Web.DataAccess.Repository/DbContextFactory/ContextManager.cs:115)：`private static void RemoveCurrentObjectContext(string contextKey)`
- [L128](/home/cys/core/projects/udb/IP_Web.DataAccess.Repository/DbContextFactory/ContextManager.cs:128)：`private static DbContext GetCurrentHttpContextObjectContext(string contextKey)`
- [L136](/home/cys/core/projects/udb/IP_Web.DataAccess.Repository/DbContextFactory/ContextManager.cs:136)：`private static void StoreCurrentHttpContextObjectContext(DbContext objectContext, string contextKey)`
- [L147](/home/cys/core/projects/udb/IP_Web.DataAccess.Repository/DbContextFactory/ContextManager.cs:147)：`private static void RemoveCurrentHttpContextObjectContext(string contextKey)`
- [L164](/home/cys/core/projects/udb/IP_Web.DataAccess.Repository/DbContextFactory/ContextManager.cs:164)：`private static DbContext GetCurrentThreadObjectContext(string contextKey)`
- [L183](/home/cys/core/projects/udb/IP_Web.DataAccess.Repository/DbContextFactory/ContextManager.cs:183)：`private static void StoreCurrentThreadObjectContext(DbContext objectContext, string contextKey)`
- [L194](/home/cys/core/projects/udb/IP_Web.DataAccess.Repository/DbContextFactory/ContextManager.cs:194)：`private static void RemoveCurrentThreadObjectContext(string contextKey)`
- [L211](/home/cys/core/projects/udb/IP_Web.DataAccess.Repository/DbContextFactory/ContextManager.cs:211)：`private static string BuildContextThreadName()`
- [L216](/home/cys/core/projects/udb/IP_Web.DataAccess.Repository/DbContextFactory/ContextManager.cs:216)：`private static string BuildHttpContextName()`

## IP_Web.DataAccess.Repository/DbContextFactory/DbContextFactory.cs

[來源](/home/cys/core/projects/udb/IP_Web.DataAccess.Repository/DbContextFactory/DbContextFactory.cs)；SHA-256 `5a7438864260bb56aaf4664f14877f4e5371225594bf2c43ad5476e6e6519815`。

- [L13](/home/cys/core/projects/udb/IP_Web.DataAccess.Repository/DbContextFactory/DbContextFactory.cs:13)：`public DbContextFactory(string connectionString)`
- [L34](/home/cys/core/projects/udb/IP_Web.DataAccess.Repository/DbContextFactory/DbContextFactory.cs:34)：`public DbContext GetDbContext()`
- [L47](/home/cys/core/projects/udb/IP_Web.DataAccess.Repository/DbContextFactory/DbContextFactory.cs:47)：`public IDbSet<T> GetObjectSet<T>() where T : class`
- [L52](/home/cys/core/projects/udb/IP_Web.DataAccess.Repository/DbContextFactory/DbContextFactory.cs:52)：`public int SaveChanges()`
- [L57](/home/cys/core/projects/udb/IP_Web.DataAccess.Repository/DbContextFactory/DbContextFactory.cs:57)：`public void Terminate()`
- [L62](/home/cys/core/projects/udb/IP_Web.DataAccess.Repository/DbContextFactory/DbContextFactory.cs:62)：`public TDbContext CreateDbContext<TDbContext>() where TDbContext : DbContext`
- [L67](/home/cys/core/projects/udb/IP_Web.DataAccess.Repository/DbContextFactory/DbContextFactory.cs:67)：`public int TransactionSaveChanges()`
- [L132](/home/cys/core/projects/udb/IP_Web.DataAccess.Repository/DbContextFactory/DbContextFactory.cs:132)：`public DbContext GetDbContext()`
- [L137](/home/cys/core/projects/udb/IP_Web.DataAccess.Repository/DbContextFactory/DbContextFactory.cs:137)：`public IDbSet<T> GetObjectSet<T>() where T : class`
- [L142](/home/cys/core/projects/udb/IP_Web.DataAccess.Repository/DbContextFactory/DbContextFactory.cs:142)：`public int SaveChanges()`
- [L147](/home/cys/core/projects/udb/IP_Web.DataAccess.Repository/DbContextFactory/DbContextFactory.cs:147)：`public int TransactionSaveChanges()`
- [L168](/home/cys/core/projects/udb/IP_Web.DataAccess.Repository/DbContextFactory/DbContextFactory.cs:168)：`public void Terminate()`
- [L173](/home/cys/core/projects/udb/IP_Web.DataAccess.Repository/DbContextFactory/DbContextFactory.cs:173)：`public TDbContext CreateDbContext<TDbContext>() where TDbContext : DbContext`
- [L208](/home/cys/core/projects/udb/IP_Web.DataAccess.Repository/DbContextFactory/DbContextFactory.cs:208)：`public DbContext GetDbContext()`
- [L213](/home/cys/core/projects/udb/IP_Web.DataAccess.Repository/DbContextFactory/DbContextFactory.cs:213)：`public IDbSet<T> GetObjectSet<T>() where T : class`
- [L218](/home/cys/core/projects/udb/IP_Web.DataAccess.Repository/DbContextFactory/DbContextFactory.cs:218)：`public int SaveChanges()`
- [L223](/home/cys/core/projects/udb/IP_Web.DataAccess.Repository/DbContextFactory/DbContextFactory.cs:223)：`public int TransactionSaveChanges()`
- [L244](/home/cys/core/projects/udb/IP_Web.DataAccess.Repository/DbContextFactory/DbContextFactory.cs:244)：`public void Terminate()`
- [L249](/home/cys/core/projects/udb/IP_Web.DataAccess.Repository/DbContextFactory/DbContextFactory.cs:249)：`public void Dispose()`
- [L254](/home/cys/core/projects/udb/IP_Web.DataAccess.Repository/DbContextFactory/DbContextFactory.cs:254)：`public TDbContext CreateDbContext<TDbContext>() where TDbContext : DbContext`
- [L289](/home/cys/core/projects/udb/IP_Web.DataAccess.Repository/DbContextFactory/DbContextFactory.cs:289)：`public DbContext GetDbContext()`
- [L294](/home/cys/core/projects/udb/IP_Web.DataAccess.Repository/DbContextFactory/DbContextFactory.cs:294)：`public IDbSet<T> GetObjectSet<T>() where T : class`
- [L299](/home/cys/core/projects/udb/IP_Web.DataAccess.Repository/DbContextFactory/DbContextFactory.cs:299)：`public int SaveChanges()`
- [L304](/home/cys/core/projects/udb/IP_Web.DataAccess.Repository/DbContextFactory/DbContextFactory.cs:304)：`public int TransactionSaveChanges()`
- [L325](/home/cys/core/projects/udb/IP_Web.DataAccess.Repository/DbContextFactory/DbContextFactory.cs:325)：`public void Terminate()`
- [L330](/home/cys/core/projects/udb/IP_Web.DataAccess.Repository/DbContextFactory/DbContextFactory.cs:330)：`public void Dispose()`
- [L335](/home/cys/core/projects/udb/IP_Web.DataAccess.Repository/DbContextFactory/DbContextFactory.cs:335)：`public TDbContext CreateDbContext<TDbContext>() where TDbContext : DbContext`
- [L370](/home/cys/core/projects/udb/IP_Web.DataAccess.Repository/DbContextFactory/DbContextFactory.cs:370)：`public DbContext GetDbContext()`
- [L375](/home/cys/core/projects/udb/IP_Web.DataAccess.Repository/DbContextFactory/DbContextFactory.cs:375)：`public IDbSet<T> GetObjectSet<T>() where T : class`
- [L380](/home/cys/core/projects/udb/IP_Web.DataAccess.Repository/DbContextFactory/DbContextFactory.cs:380)：`public int SaveChanges()`
- [L385](/home/cys/core/projects/udb/IP_Web.DataAccess.Repository/DbContextFactory/DbContextFactory.cs:385)：`public int TransactionSaveChanges()`
- [L406](/home/cys/core/projects/udb/IP_Web.DataAccess.Repository/DbContextFactory/DbContextFactory.cs:406)：`public void Terminate()`
- [L411](/home/cys/core/projects/udb/IP_Web.DataAccess.Repository/DbContextFactory/DbContextFactory.cs:411)：`public void Dispose()`
- [L416](/home/cys/core/projects/udb/IP_Web.DataAccess.Repository/DbContextFactory/DbContextFactory.cs:416)：`public TDbContext CreateDbContext<TDbContext>() where TDbContext : DbContext`

## IP_Web.DataAccess.Repository/DbContextFactory/IPContextManager.cs

[來源](/home/cys/core/projects/udb/IP_Web.DataAccess.Repository/DbContextFactory/IPContextManager.cs)；SHA-256 `0bac96c11370cb19a48af4f840db8a4e7d5dbcceef031c4a4f1a20c969c8b54f`。

- [L18](/home/cys/core/projects/udb/IP_Web.DataAccess.Repository/DbContextFactory/IPContextManager.cs:18)：`public static IDbSet<T> GetObjectSet<T>(T entity, string contextKey)`
- [L27](/home/cys/core/projects/udb/IP_Web.DataAccess.Repository/DbContextFactory/IPContextManager.cs:27)：`public static DbContext GetObjectContext(string contextKey)`
- [L42](/home/cys/core/projects/udb/IP_Web.DataAccess.Repository/DbContextFactory/IPContextManager.cs:42)：`public static object GetRepositoryContext(string contextKey)`
- [L51](/home/cys/core/projects/udb/IP_Web.DataAccess.Repository/DbContextFactory/IPContextManager.cs:51)：`public static void SetRepositoryContext(object repositoryContext, string contextKey)`
- [L68](/home/cys/core/projects/udb/IP_Web.DataAccess.Repository/DbContextFactory/IPContextManager.cs:68)：`private static DbContext GetCurrentObjectContext(string contextKey)`
- [L81](/home/cys/core/projects/udb/IP_Web.DataAccess.Repository/DbContextFactory/IPContextManager.cs:81)：`private static void StoreCurrentObjectContext(DbContext objectContext, string contextKey)`
- [L92](/home/cys/core/projects/udb/IP_Web.DataAccess.Repository/DbContextFactory/IPContextManager.cs:92)：`private static void RemoveCurrentObjectContext(string contextKey)`
- [L105](/home/cys/core/projects/udb/IP_Web.DataAccess.Repository/DbContextFactory/IPContextManager.cs:105)：`private static DbContext GetCurrentHttpContextObjectContext(string contextKey)`
- [L113](/home/cys/core/projects/udb/IP_Web.DataAccess.Repository/DbContextFactory/IPContextManager.cs:113)：`private static void StoreCurrentHttpContextObjectContext(DbContext objectContext, string contextKey)`
- [L124](/home/cys/core/projects/udb/IP_Web.DataAccess.Repository/DbContextFactory/IPContextManager.cs:124)：`private static void RemoveCurrentHttpContextObjectContext(string contextKey)`
- [L141](/home/cys/core/projects/udb/IP_Web.DataAccess.Repository/DbContextFactory/IPContextManager.cs:141)：`private static DbContext GetCurrentThreadObjectContext(string contextKey)`
- [L160](/home/cys/core/projects/udb/IP_Web.DataAccess.Repository/DbContextFactory/IPContextManager.cs:160)：`private static void StoreCurrentThreadObjectContext(DbContext objectContext, string contextKey)`
- [L171](/home/cys/core/projects/udb/IP_Web.DataAccess.Repository/DbContextFactory/IPContextManager.cs:171)：`private static void RemoveCurrentThreadObjectContext(string contextKey)`
- [L188](/home/cys/core/projects/udb/IP_Web.DataAccess.Repository/DbContextFactory/IPContextManager.cs:188)：`private static string BuildContextThreadName()`
- [L193](/home/cys/core/projects/udb/IP_Web.DataAccess.Repository/DbContextFactory/IPContextManager.cs:193)：`private static string BuildHttpContextName()`

## IP_Web.DataAccess.Repository/Repository/RepositoryBase.cs

[來源](/home/cys/core/projects/udb/IP_Web.DataAccess.Repository/Repository/RepositoryBase.cs)；SHA-256 `1d776894d98da0a8976688a9c622a2d33d39ad10bd0af53c95521425fbdaeb6f`。

- [L17](/home/cys/core/projects/udb/IP_Web.DataAccess.Repository/Repository/RepositoryBase.cs:17)：`public RepositoryBase()`
- [L22](/home/cys/core/projects/udb/IP_Web.DataAccess.Repository/Repository/RepositoryBase.cs:22)：`public RepositoryBase(IDbContextFactory repositoryContext)`
- [L29](/home/cys/core/projects/udb/IP_Web.DataAccess.Repository/Repository/RepositoryBase.cs:29)：`public abstract Expression<Func<TEntity, bool>> SearchFilters(TEntity obj);`
- [L31](/home/cys/core/projects/udb/IP_Web.DataAccess.Repository/Repository/RepositoryBase.cs:31)：`public abstract Expression<Func<TEntity, bool>> SearchFiltersByPk(string pk);`
- [L33](/home/cys/core/projects/udb/IP_Web.DataAccess.Repository/Repository/RepositoryBase.cs:33)：`public abstract Expression<Func<TEntity, bool>> GetFilters();`
- [L48](/home/cys/core/projects/udb/IP_Web.DataAccess.Repository/Repository/RepositoryBase.cs:48)：`public void Add(TEntity entity)`
- [L64](/home/cys/core/projects/udb/IP_Web.DataAccess.Repository/Repository/RepositoryBase.cs:64)：`public void AddRange(ICollection<TEntity> entityList)`
- [L69](/home/cys/core/projects/udb/IP_Web.DataAccess.Repository/Repository/RepositoryBase.cs:69)：`public void Insert(TEntity entity)`
- [L78](/home/cys/core/projects/udb/IP_Web.DataAccess.Repository/Repository/RepositoryBase.cs:78)：`public void Update(TEntity entity, TEntity NewEntity)`
- [L86](/home/cys/core/projects/udb/IP_Web.DataAccess.Repository/Repository/RepositoryBase.cs:86)：`public void Delete(TEntity entity)`
- [L92](/home/cys/core/projects/udb/IP_Web.DataAccess.Repository/Repository/RepositoryBase.cs:92)：`public virtual IEnumerable<TEntity> GetAll()`
- [L97](/home/cys/core/projects/udb/IP_Web.DataAccess.Repository/Repository/RepositoryBase.cs:97)：`public virtual IEnumerable<TEntity> GetAll(Expression<Func<TEntity, bool>> whereCondition)`
- [L102](/home/cys/core/projects/udb/IP_Web.DataAccess.Repository/Repository/RepositoryBase.cs:102)：`public TEntity GetSingle(Expression<Func<TEntity, bool>> whereCondition)`
- [L107](/home/cys/core/projects/udb/IP_Web.DataAccess.Repository/Repository/RepositoryBase.cs:107)：`public void Attach(TEntity entity)`
- [L112](/home/cys/core/projects/udb/IP_Web.DataAccess.Repository/Repository/RepositoryBase.cs:112)：`public virtual IQueryable<TEntity> GetQueryable()`
- [L117](/home/cys/core/projects/udb/IP_Web.DataAccess.Repository/Repository/RepositoryBase.cs:117)：`public long Count()`
- [L122](/home/cys/core/projects/udb/IP_Web.DataAccess.Repository/Repository/RepositoryBase.cs:122)：`public long Count(Expression<Func<TEntity, bool>> whereCondition)`
- [L134](/home/cys/core/projects/udb/IP_Web.DataAccess.Repository/Repository/RepositoryBase.cs:134)：`protected Expression<Func<TEntity, bool>> FilterByPk(object Pk)`
- [L145](/home/cys/core/projects/udb/IP_Web.DataAccess.Repository/Repository/RepositoryBase.cs:145)：`public virtual TEntity Load(object Pk)`
- [L153](/home/cys/core/projects/udb/IP_Web.DataAccess.Repository/Repository/RepositoryBase.cs:153)：`public TEntity Insert(TEntity entity, bool status)`
- [L162](/home/cys/core/projects/udb/IP_Web.DataAccess.Repository/Repository/RepositoryBase.cs:162)：`public async Task<IList<TEntity>> GetAllAsync(Expression<Func<TEntity, bool>> whereCondition)`
- [L167](/home/cys/core/projects/udb/IP_Web.DataAccess.Repository/Repository/RepositoryBase.cs:167)：`public async Task<IList<TEntity>> GetAllAsync()`
- [L172](/home/cys/core/projects/udb/IP_Web.DataAccess.Repository/Repository/RepositoryBase.cs:172)：`public async Task<TEntity> GetSingleAsync(Expression<Func<TEntity, bool>> whereCondition)`

## IP_Web.Domain/Service/Report/BaseService.cs

[來源](/home/cys/core/projects/udb/IP_Web.Domain/Service/Report/BaseService.cs)；SHA-256 `a6032d06273e25d768f47bfa3a568c5d4779fa59bfd983f4e6b60c4474d9b09f`。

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

[來源](/home/cys/core/projects/udb/IP_Web.Domain.ReportVerification/QaOpenDataCurrentStatus.cs)；SHA-256 `c3ba6f85d0a44fd7e77020fc22c5e240297ef7334444813137e69bb0b2cf63af`。

- [L17](/home/cys/core/projects/udb/IP_Web.Domain.ReportVerification/QaOpenDataCurrentStatus.cs:17)：`public QaOpenDataCurrentStatus()`
- [L22](/home/cys/core/projects/udb/IP_Web.Domain.ReportVerification/QaOpenDataCurrentStatus.cs:22)：`public QaOpenDataCurrentStatus(IDbContextFactory repositoryContext)`
- [L32](/home/cys/core/projects/udb/IP_Web.Domain.ReportVerification/QaOpenDataCurrentStatus.cs:32)：`public override Expression<Func<QA_OPENDATA_STAT_FORM_CURRENT_STATUS, bool>> GetFilters()`
- [L37](/home/cys/core/projects/udb/IP_Web.Domain.ReportVerification/QaOpenDataCurrentStatus.cs:37)：`public int GetQaStatFormCurrentStatusYear()`
- [L42](/home/cys/core/projects/udb/IP_Web.Domain.ReportVerification/QaOpenDataCurrentStatus.cs:42)：`public override Expression<Func<QA_OPENDATA_STAT_FORM_CURRENT_STATUS, bool>> SearchFilters(QA_OPENDATA_STAT_FORM_CURRENT_STATUS obj)`
- [L47](/home/cys/core/projects/udb/IP_Web.Domain.ReportVerification/QaOpenDataCurrentStatus.cs:47)：`public override Expression<Func<QA_OPENDATA_STAT_FORM_CURRENT_STATUS, bool>> SearchFiltersByPk(string pk)`

## IP_Web.Domain.ReportVerification/QaOpenDataStatAuditForm.cs

[來源](/home/cys/core/projects/udb/IP_Web.Domain.ReportVerification/QaOpenDataStatAuditForm.cs)；SHA-256 `66083ab93e69e84a944ead191154f454cc5b06042640e880054a446558167e7d`。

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

[來源](/home/cys/core/projects/udb/IP_Web.Domain.ReportVerification/QaOpenDataStatAuditNotify.cs)；SHA-256 `c73d0229d2a593b2a0af829bb2f724f17b97507ab4bd7d71ecc0416875b5fce5`。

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

[來源](/home/cys/core/projects/udb/IP_Web.Domain.ReportVerification/QaOpenDataStatAuditResult.cs)；SHA-256 `1581c2720ffdd72ed65f1ff333bf3c1950a6449da80ae8f1fa8d85f85a68350b`。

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

[來源](/home/cys/core/projects/udb/IP_Web.Domain.ReportVerification/QaOpendataStatAuditSignature.cs)；SHA-256 `49940de91550496807ef3ad17ee547e967e96bba66feccc31d5eb71c04cb2ede`。

- [L18](/home/cys/core/projects/udb/IP_Web.Domain.ReportVerification/QaOpendataStatAuditSignature.cs:18)：`public QaOpendataStatAuditSignature()`
- [L23](/home/cys/core/projects/udb/IP_Web.Domain.ReportVerification/QaOpendataStatAuditSignature.cs:23)：`public QaOpendataStatAuditSignature(IDbContextFactory repositoryContext)`
- [L33](/home/cys/core/projects/udb/IP_Web.Domain.ReportVerification/QaOpendataStatAuditSignature.cs:33)：`public override Expression<Func<QA_OPENDATA_STAT_AUDIT_SIGNATURE, bool>> GetFilters()`
- [L38](/home/cys/core/projects/udb/IP_Web.Domain.ReportVerification/QaOpendataStatAuditSignature.cs:38)：`public bool HasSignatureFile(string universityKey)`
- [L47](/home/cys/core/projects/udb/IP_Web.Domain.ReportVerification/QaOpendataStatAuditSignature.cs:47)：`public override Expression<Func<QA_OPENDATA_STAT_AUDIT_SIGNATURE, bool>> SearchFilters(QA_OPENDATA_STAT_AUDIT_SIGNATURE obj)`
- [L52](/home/cys/core/projects/udb/IP_Web.Domain.ReportVerification/QaOpendataStatAuditSignature.cs:52)：`public override Expression<Func<QA_OPENDATA_STAT_AUDIT_SIGNATURE, bool>> SearchFiltersByPk(string pk)`
- [L60](/home/cys/core/projects/udb/IP_Web.Domain.ReportVerification/QaOpendataStatAuditSignature.cs:60)：`public QaOpendataStatAuditSignatureLog()`
- [L65](/home/cys/core/projects/udb/IP_Web.Domain.ReportVerification/QaOpendataStatAuditSignature.cs:65)：`public QaOpendataStatAuditSignatureLog(IDbContextFactory repositoryContext)`
- [L75](/home/cys/core/projects/udb/IP_Web.Domain.ReportVerification/QaOpendataStatAuditSignature.cs:75)：`public override Expression<Func<QA_OPENDATA_STAT_AUDIT_SIGNATURE_LOG, bool>> GetFilters()`
- [L80](/home/cys/core/projects/udb/IP_Web.Domain.ReportVerification/QaOpendataStatAuditSignature.cs:80)：`public override Expression<Func<QA_OPENDATA_STAT_AUDIT_SIGNATURE_LOG, bool>> SearchFilters(QA_OPENDATA_STAT_AUDIT_SIGNATURE_LOG obj)`
- [L85](/home/cys/core/projects/udb/IP_Web.Domain.ReportVerification/QaOpendataStatAuditSignature.cs:85)：`public override Expression<Func<QA_OPENDATA_STAT_AUDIT_SIGNATURE_LOG, bool>> SearchFiltersByPk(string pk)`

## IP_Web.Domain.System/SysFile.cs

[來源](/home/cys/core/projects/udb/IP_Web.Domain.System/SysFile.cs)；SHA-256 `b6f0ee82f0d85b038328ac9e56bf6665609d372e37ea779f0200d10d26099383`。

- [L17](/home/cys/core/projects/udb/IP_Web.Domain.System/SysFile.cs:17)：`public SysFile()`
- [L22](/home/cys/core/projects/udb/IP_Web.Domain.System/SysFile.cs:22)：`public SysFile(IDbContextFactory repositoryContext)`
- [L32](/home/cys/core/projects/udb/IP_Web.Domain.System/SysFile.cs:32)：`public override Expression<Func<SYS_B_FILE, bool>> GetFilters()`
- [L37](/home/cys/core/projects/udb/IP_Web.Domain.System/SysFile.cs:37)：`public bool HasSignatureFile(Expression<Func<SYS_B_FILE, bool>> whereCondition)`
- [L42](/home/cys/core/projects/udb/IP_Web.Domain.System/SysFile.cs:42)：`public override Expression<Func<SYS_B_FILE, bool>> SearchFilters(SYS_B_FILE obj)`
- [L47](/home/cys/core/projects/udb/IP_Web.Domain.System/SysFile.cs:47)：`public override Expression<Func<SYS_B_FILE, bool>> SearchFiltersByPk(string pk)`
- [L55](/home/cys/core/projects/udb/IP_Web.Domain.System/SysFile.cs:55)：`public SysFileLog()`
- [L60](/home/cys/core/projects/udb/IP_Web.Domain.System/SysFile.cs:60)：`public SysFileLog(IDbContextFactory repositoryContext)`
- [L70](/home/cys/core/projects/udb/IP_Web.Domain.System/SysFile.cs:70)：`public override Expression<Func<SYS_B_FILE_LOG, bool>> GetFilters()`
- [L75](/home/cys/core/projects/udb/IP_Web.Domain.System/SysFile.cs:75)：`public override Expression<Func<SYS_B_FILE_LOG, bool>> SearchFilters(SYS_B_FILE_LOG obj)`
- [L80](/home/cys/core/projects/udb/IP_Web.Domain.System/SysFile.cs:80)：`public override Expression<Func<SYS_B_FILE_LOG, bool>> SearchFiltersByPk(string pk)`

## IP_Web.Service.ReportVerification/QaOpenDataCurrentStatusService.cs

[來源](/home/cys/core/projects/udb/IP_Web.Service.ReportVerification/QaOpenDataCurrentStatusService.cs)；SHA-256 `54ff8049e84aff766d75db0b4885542d48f18100b65f616a4cfc5f97b21199c8`。

- [L30](/home/cys/core/projects/udb/IP_Web.Service.ReportVerification/QaOpenDataCurrentStatusService.cs:30)：`public QaOpenDataCurrentStatusService(IQaOpenDataCurrentStatus obj, IQaOpenDataStatFormAuditService qaOpenDataStatFormAuditService)`
- [L37](/home/cys/core/projects/udb/IP_Web.Service.ReportVerification/QaOpenDataCurrentStatusService.cs:37)：`public override IResult Validation(QaOpenDataCurrentStatusViewModel entity)`
- [L44](/home/cys/core/projects/udb/IP_Web.Service.ReportVerification/QaOpenDataCurrentStatusService.cs:44)：`public override IEnumerable<QaOpenDataCurrentStatusViewModel> GetAll()`
- [L49](/home/cys/core/projects/udb/IP_Web.Service.ReportVerification/QaOpenDataCurrentStatusService.cs:49)：`public Result SendUndoReportNotify(string UniversityId)`
- [L70](/home/cys/core/projects/udb/IP_Web.Service.ReportVerification/QaOpenDataCurrentStatusService.cs:70)：`private OpenDataVerifyUndoNotify CreateEmailContactInfo(string UniversityId, string UndoReportList, int UndoReportCount, bool IsUndoUploadSignatureFile)`
- [L99](/home/cys/core/projects/udb/IP_Web.Service.ReportVerification/QaOpenDataCurrentStatusService.cs:99)：`public override QaOpenDataCurrentStatusViewModel GetSingle(string pk)`
- [L105](/home/cys/core/projects/udb/IP_Web.Service.ReportVerification/QaOpenDataCurrentStatusService.cs:105)：`public Result GetUniversityAuditCurrentStatus(string UniversityKey)`

## IP_Web.Service.ReportVerification/QaOpenDataStatAuditNotifyService.cs

[來源](/home/cys/core/projects/udb/IP_Web.Service.ReportVerification/QaOpenDataStatAuditNotifyService.cs)；SHA-256 `9599e2abc8628c0dddc7e373f2dbb89af40500d5e556a835952236e77d05ada5`。

- [L22](/home/cys/core/projects/udb/IP_Web.Service.ReportVerification/QaOpenDataStatAuditNotifyService.cs:22)：`public QaOpenDataStatAuditNotifyService()`
- [L28](/home/cys/core/projects/udb/IP_Web.Service.ReportVerification/QaOpenDataStatAuditNotifyService.cs:28)：`public QaOpenDataStatAuditNotifyService(QaOpenDataStatAuditNotify obj, QaOpenDataStatAuditNotifyLog log)`
- [L32](/home/cys/core/projects/udb/IP_Web.Service.ReportVerification/QaOpenDataStatAuditNotifyService.cs:32)：`public override IResult Validation(QaOpenDataStatAuditNotifyViewModel entity)`
- [L39](/home/cys/core/projects/udb/IP_Web.Service.ReportVerification/QaOpenDataStatAuditNotifyService.cs:39)：`public override IEnumerable<QaOpenDataStatAuditNotifyViewModel> GetAll(Expression<Func<QA_OPENDATA_STAT_AUDIT_NOTIFY, bool>> whereCondition)`

## IP_Web.Service.ReportVerification/QaOpenDataStatAuditResultService.cs

[來源](/home/cys/core/projects/udb/IP_Web.Service.ReportVerification/QaOpenDataStatAuditResultService.cs)；SHA-256 `04b02151a693c4f6e5e13202a2d420eef664c5f9c129ec413152c4da2ced32a5`。

- [L23](/home/cys/core/projects/udb/IP_Web.Service.ReportVerification/QaOpenDataStatAuditResultService.cs:23)：`public QaOpenDataStatAuditResultService(IQaOpenDataStatAuditResult obj, IQaOpenDataStatAuditResultLog log)`
- [L27](/home/cys/core/projects/udb/IP_Web.Service.ReportVerification/QaOpenDataStatAuditResultService.cs:27)：`public override IResult Validation(QaOpenDataStatAuditResultViewModel entity)`
- [L34](/home/cys/core/projects/udb/IP_Web.Service.ReportVerification/QaOpenDataStatAuditResultService.cs:34)：`private List<QaOpenDataStatAuditResultViewModel> ReadData(Expression<Func<QA_OPENDATA_STAT_AUDIT_RESULT, bool>> whereCondition)`
- [L75](/home/cys/core/projects/udb/IP_Web.Service.ReportVerification/QaOpenDataStatAuditResultService.cs:75)：`public override IEnumerable<QaOpenDataStatAuditResultViewModel> GetAll()`
- [L80](/home/cys/core/projects/udb/IP_Web.Service.ReportVerification/QaOpenDataStatAuditResultService.cs:80)：`public override IEnumerable<QaOpenDataStatAuditResultViewModel> GetAll(Expression<Func<QA_OPENDATA_STAT_AUDIT_RESULT, bool>> whereCondition)`
- [L85](/home/cys/core/projects/udb/IP_Web.Service.ReportVerification/QaOpenDataStatAuditResultService.cs:85)：`public override QaOpenDataStatAuditResultViewModel GetSingle(string pk)`
- [L91](/home/cys/core/projects/udb/IP_Web.Service.ReportVerification/QaOpenDataStatAuditResultService.cs:91)：`public bool HasSameData(QaOpenDataStatAuditResultViewModel entity)`

## IP_Web.Service.ReportVerification/QaOpenDataStatFormAuditService.cs

[來源](/home/cys/core/projects/udb/IP_Web.Service.ReportVerification/QaOpenDataStatFormAuditService.cs)；SHA-256 `5bb2156481139f50f989e948758486590a4ec983608685d4b2b7a06aca25d084`。

- [L26](/home/cys/core/projects/udb/IP_Web.Service.ReportVerification/QaOpenDataStatFormAuditService.cs:26)：`public QaOpenDataStatFormAuditService(IQaOpenDataStatAuditForm obj, IQaOpenDataStatFormLog log, IQaOpenDataStatAuditResult auditResult)`
- [L32](/home/cys/core/projects/udb/IP_Web.Service.ReportVerification/QaOpenDataStatFormAuditService.cs:32)：`public override IResult Validation(QaOpenDataStatFormAuditViewModel entity)`
- [L39](/home/cys/core/projects/udb/IP_Web.Service.ReportVerification/QaOpenDataStatFormAuditService.cs:39)：`private List<QaOpenDataStatFormAuditViewModel> ReadData(Expression<Func<QA_OPENDATA_STAT_AUDIT_FORM, bool>> whereCondition = null)`
- [L70](/home/cys/core/projects/udb/IP_Web.Service.ReportVerification/QaOpenDataStatFormAuditService.cs:70)：`public override IEnumerable<QaOpenDataStatFormAuditViewModel> GetAll()`
- [L75](/home/cys/core/projects/udb/IP_Web.Service.ReportVerification/QaOpenDataStatFormAuditService.cs:75)：`public override IEnumerable<QaOpenDataStatFormAuditViewModel> GetAll(Expression<Func<QA_OPENDATA_STAT_AUDIT_FORM, bool>> whereCondition)`
- [L80](/home/cys/core/projects/udb/IP_Web.Service.ReportVerification/QaOpenDataStatFormAuditService.cs:80)：`public override QaOpenDataStatFormAuditViewModel GetSingle(string pk)`
- [L92](/home/cys/core/projects/udb/IP_Web.Service.ReportVerification/QaOpenDataStatFormAuditService.cs:92)：`public string CreateUndoReportContent(string UnitId)`
- [L108](/home/cys/core/projects/udb/IP_Web.Service.ReportVerification/QaOpenDataStatFormAuditService.cs:108)：`public List<QaOpenDataStatFormAuditViewModel> GetProcessingAuditForm(string UserKey)`

## IP_Web.Service.ReportVerification/QaOpendataStatAuditSignatureService.cs

[來源](/home/cys/core/projects/udb/IP_Web.Service.ReportVerification/QaOpendataStatAuditSignatureService.cs)；SHA-256 `cb147dee3c364842483292decf157f9a711f636a7fa5b665e4d8f84ae05eb910`。

- [L21](/home/cys/core/projects/udb/IP_Web.Service.ReportVerification/QaOpendataStatAuditSignatureService.cs:21)：`public QaOpendataStatAuditSignatureService()`
- [L26](/home/cys/core/projects/udb/IP_Web.Service.ReportVerification/QaOpendataStatAuditSignatureService.cs:26)：`public QaOpendataStatAuditSignatureService(QaOpendataStatAuditSignature obj, QaOpendataStatAuditSignatureLog log)`
- [L30](/home/cys/core/projects/udb/IP_Web.Service.ReportVerification/QaOpendataStatAuditSignatureService.cs:30)：`public override IResult Validation(QaOpendataStatAuditSignatureViewModel entity)`
- [L37](/home/cys/core/projects/udb/IP_Web.Service.ReportVerification/QaOpendataStatAuditSignatureService.cs:37)：`private List<QaOpendataStatAuditSignatureViewModel> ReadData(Expression<Func<QA_OPENDATA_STAT_AUDIT_SIGNATURE, bool>> whereCondition)`
- [L76](/home/cys/core/projects/udb/IP_Web.Service.ReportVerification/QaOpendataStatAuditSignatureService.cs:76)：`public override IEnumerable<QaOpendataStatAuditSignatureViewModel> GetAll()`
- [L81](/home/cys/core/projects/udb/IP_Web.Service.ReportVerification/QaOpendataStatAuditSignatureService.cs:81)：`public override IEnumerable<QaOpendataStatAuditSignatureViewModel> GetAll(Expression<Func<QA_OPENDATA_STAT_AUDIT_SIGNATURE, bool>> whereCondition)`
- [L86](/home/cys/core/projects/udb/IP_Web.Service.ReportVerification/QaOpendataStatAuditSignatureService.cs:86)：`public override QaOpendataStatAuditSignatureViewModel GetSingle(string pk)`

## IP_Web.Service.ReportVerification/ViewModel/QaOpenDataCurrentStatusViewModel.cs

[來源](/home/cys/core/projects/udb/IP_Web.Service.ReportVerification/ViewModel/QaOpenDataCurrentStatusViewModel.cs)；SHA-256 `ce7040d1b06d2c07ffd53c3a64bf25954f2823ab597253120db2633d605c770d`。


## IP_Web.Service.ReportVerification/ViewModel/QaOpenDataStatAuditNotifyViewModel.cs

[來源](/home/cys/core/projects/udb/IP_Web.Service.ReportVerification/ViewModel/QaOpenDataStatAuditNotifyViewModel.cs)；SHA-256 `f4fdb0ddcae7fcdf6813d629192c3e142f126bf03205e7468b5ea1c2d18d894d`。


## IP_Web.Service.ReportVerification/ViewModel/QaOpenDataStatAuditResultlViewModel.cs

[來源](/home/cys/core/projects/udb/IP_Web.Service.ReportVerification/ViewModel/QaOpenDataStatAuditResultlViewModel.cs)；SHA-256 `f45a500b45d68b23098d1c81f4b6639eebd8e87446354ad36e547b61a03cd989`。


## IP_Web.Service.ReportVerification/ViewModel/QaOpenDataStatFormAuditViewModel.cs

[來源](/home/cys/core/projects/udb/IP_Web.Service.ReportVerification/ViewModel/QaOpenDataStatFormAuditViewModel.cs)；SHA-256 `8437f317166100c8afc836c5e5d4b47aed0edb1dda5c0a10724ab7f7d65453bd`。


## IP_Web.Service.ReportVerification/ViewModel/QaOpenDataStatFormCurrentStatusViewModel.cs

[來源](/home/cys/core/projects/udb/IP_Web.Service.ReportVerification/ViewModel/QaOpenDataStatFormCurrentStatusViewModel.cs)；SHA-256 `7fcdc92c0efd561ab61c29387aaf9efdd990a98290d568d2657ab91d7bcb1214`。


## IP_Web.Service.ReportVerification/ViewModel/QaOpendataStatAuditSignatureViewModel.cs

[來源](/home/cys/core/projects/udb/IP_Web.Service.ReportVerification/ViewModel/QaOpendataStatAuditSignatureViewModel.cs)；SHA-256 `f2484a2924d144cd4a7268ca1f0d19d24e73860b79f997bb51eb8f9855cb66dc`。

- [L15](/home/cys/core/projects/udb/IP_Web.Service.ReportVerification/ViewModel/QaOpendataStatAuditSignatureViewModel.cs:15)：`public QaOpendataStatAuditSignatureViewModel()`

## IP_Web.Service.System/SysFileService.cs

[來源](/home/cys/core/projects/udb/IP_Web.Service.System/SysFileService.cs)；SHA-256 `07232e1758592304656f5785c744cd7d890a5f37ccd92a00cdf6e29adc34b790`。

- [L18](/home/cys/core/projects/udb/IP_Web.Service.System/SysFileService.cs:18)：`public SysFileService()`
- [L23](/home/cys/core/projects/udb/IP_Web.Service.System/SysFileService.cs:23)：`public SysFileService(SysFile obj, SysFileLog log)`
- [L27](/home/cys/core/projects/udb/IP_Web.Service.System/SysFileService.cs:27)：`public override IResult Validation(SysFileViewModel entity)`

## IP_Web.Service.System/SysUserService.cs

[來源](/home/cys/core/projects/udb/IP_Web.Service.System/SysUserService.cs)；SHA-256 `ba113c498dc2bae2e359d5b8541ab315c399f39107a1b7623b18f4066df4ee81`。

- [L30](/home/cys/core/projects/udb/IP_Web.Service.System/SysUserService.cs:30)：`public SysUserService()`
- [L36](/home/cys/core/projects/udb/IP_Web.Service.System/SysUserService.cs:36)：`public SysUserService(SysUser user, SysUserLog userlog)`
- [L48](/home/cys/core/projects/udb/IP_Web.Service.System/SysUserService.cs:48)：`public override IResult Validation(SysUserViewModel entity)`
- [L57](/home/cys/core/projects/udb/IP_Web.Service.System/SysUserService.cs:57)：`public async Task<List<SysUserAuthorizedFunctionViewModel>> GetAuthorizedUserFunctionList(Expression<Func<SYS_B_USER, bool>> whereCondition)`
- [L98](/home/cys/core/projects/udb/IP_Web.Service.System/SysUserService.cs:98)：`public string GetUserGroupUniversity(string userKey)`
- [L113](/home/cys/core/projects/udb/IP_Web.Service.System/SysUserService.cs:113)：`public bool IsUniversity(string userKey)`
- [L121](/home/cys/core/projects/udb/IP_Web.Service.System/SysUserService.cs:121)：`public Result SendPasswordMail(string UserId)`
- [L135](/home/cys/core/projects/udb/IP_Web.Service.System/SysUserService.cs:135)：`private AccountNotify CreateEmailContactInfo(string UserId, string NewPassWord)`
- [L154](/home/cys/core/projects/udb/IP_Web.Service.System/SysUserService.cs:154)：`public Result ChangePassword(string UserId, string OldPassword, string NewPassword, string ConfirmPassword)`
- [L171](/home/cys/core/projects/udb/IP_Web.Service.System/SysUserService.cs:171)：`private bool IsPassWordFormatCrroect(string OldPassword, string NewPassword, string ConfirmPassword)`
- [L201](/home/cys/core/projects/udb/IP_Web.Service.System/SysUserService.cs:201)：`public bool IsExistUser(string UserId, string password)`
- [L221](/home/cys/core/projects/udb/IP_Web.Service.System/SysUserService.cs:221)：`private bool IsResetPassWordSuccess(string UserId, string PassWord)`
- [L236](/home/cys/core/projects/udb/IP_Web.Service.System/SysUserService.cs:236)：`public Result SendAlarmNotify(string UserId)`
- [L256](/home/cys/core/projects/udb/IP_Web.Service.System/SysUserService.cs:256)：`public IResult PermissionReset(string UserId)`
- [L271](/home/cys/core/projects/udb/IP_Web.Service.System/SysUserService.cs:271)：`public IResult PermissionReset(string UserId, string ip, string hostName)`
- [L286](/home/cys/core/projects/udb/IP_Web.Service.System/SysUserService.cs:286)：`public bool UpdateErrorTimes(string userId)`
- [L304](/home/cys/core/projects/udb/IP_Web.Service.System/SysUserService.cs:304)：`public bool ClearErrorTimes(ClearLoginLockCommand command)`

## slnOpenInfo/ActionFilter/ActionTimeAttribute.cs

[來源](/home/cys/core/projects/udb/slnOpenInfo/ActionFilter/ActionTimeAttribute.cs)；SHA-256 `bba9dea3dad159eed35e5dcbbd863e5b2c3d02b7e2d98074da0dad504151e5d6`。

- [L19](/home/cys/core/projects/udb/slnOpenInfo/ActionFilter/ActionTimeAttribute.cs:19)：`public ActionTimeAttribute()`
- [L26](/home/cys/core/projects/udb/slnOpenInfo/ActionFilter/ActionTimeAttribute.cs:26)：`public override void OnActionExecuting(ActionExecutingContext filterContext)`
- [L33](/home/cys/core/projects/udb/slnOpenInfo/ActionFilter/ActionTimeAttribute.cs:33)：`public override void OnActionExecuted(ActionExecutedContext filterContext)`
- [L59](/home/cys/core/projects/udb/slnOpenInfo/ActionFilter/ActionTimeAttribute.cs:59)：`public override void OnResultExecuting(ResultExecutingContext filterContext)`
- [L65](/home/cys/core/projects/udb/slnOpenInfo/ActionFilter/ActionTimeAttribute.cs:65)：`public override void OnResultExecuted(ResultExecutedContext filterContext)`

## slnOpenInfo/ActionFilter/CreateMenuAttribute.cs

[來源](/home/cys/core/projects/udb/slnOpenInfo/ActionFilter/CreateMenuAttribute.cs)；SHA-256 `e1d05b8df110b744f9ec1b6ee8edfefdc1896c4de684b38fa7cc610b9acc9140`。

- [L13](/home/cys/core/projects/udb/slnOpenInfo/ActionFilter/CreateMenuAttribute.cs:13)：`public CreateMenuAttribute()`
- [L17](/home/cys/core/projects/udb/slnOpenInfo/ActionFilter/CreateMenuAttribute.cs:17)：`public override void OnActionExecuting(ActionExecutingContext filterContext)`

## slnOpenInfo/Areas/Backend/Controllers/System/SysFileController.cs

[來源](/home/cys/core/projects/udb/slnOpenInfo/Areas/Backend/Controllers/System/SysFileController.cs)；SHA-256 `7c8ef44c161cb607c21384e827956e5034d7de559f7a65e798fcbc81513a85aa`。

- [L23](/home/cys/core/projects/udb/slnOpenInfo/Areas/Backend/Controllers/System/SysFileController.cs:23)：`public SysFileController(ISysFileService sysFileService) : base(sysFileService)`
- [L40](/home/cys/core/projects/udb/slnOpenInfo/Areas/Backend/Controllers/System/SysFileController.cs:40)：`protected override IResult ServiceDeleteCommit(SysFileViewModel obj)`
- [L65](/home/cys/core/projects/udb/slnOpenInfo/Areas/Backend/Controllers/System/SysFileController.cs:65)：`public override Result AfterConfirm(SysFileViewModel obj, FormMode mode)`
- [L74](/home/cys/core/projects/udb/slnOpenInfo/Areas/Backend/Controllers/System/SysFileController.cs:74)：`public override Result BeforeAddorUpdate(FormDataRequest Parameter)`
- [L85](/home/cys/core/projects/udb/slnOpenInfo/Areas/Backend/Controllers/System/SysFileController.cs:85)：`public override Result Initial(FormDataRequest Parameter)`
- [L100](/home/cys/core/projects/udb/slnOpenInfo/Areas/Backend/Controllers/System/SysFileController.cs:100)：`public override string GetMasterKey(SysFileViewModel obj)`
- [L105](/home/cys/core/projects/udb/slnOpenInfo/Areas/Backend/Controllers/System/SysFileController.cs:105)：`public override Expression<Func<SYS_B_FILE, bool>> MasterFieldExpression(string value)`

## slnOpenInfo/Areas/Backend/Controllers/Verification/QaOpenDataCurrentStatusController.cs

[來源](/home/cys/core/projects/udb/slnOpenInfo/Areas/Backend/Controllers/Verification/QaOpenDataCurrentStatusController.cs)；SHA-256 `7aa1fe5698d8dd9eb1609fc5999375b2aff52dca38af0003d551a7642902698a`。

- [L23](/home/cys/core/projects/udb/slnOpenInfo/Areas/Backend/Controllers/Verification/QaOpenDataCurrentStatusController.cs:23)：`public QaOpenDataCurrentStatusController(IQaOpenDataCurrentStatusService qaOpenDataCurrentStatusService) : base(qaOpenDataCurrentStatusService)`
- [L41](/home/cys/core/projects/udb/slnOpenInfo/Areas/Backend/Controllers/Verification/QaOpenDataCurrentStatusController.cs:41)：`public override Result AfterConfirm(QaOpenDataCurrentStatusViewModel obj, FormMode mode)`
- [L46](/home/cys/core/projects/udb/slnOpenInfo/Areas/Backend/Controllers/Verification/QaOpenDataCurrentStatusController.cs:46)：`public override Result BeforeAddorUpdate(FormDataRequest Parameter)`
- [L51](/home/cys/core/projects/udb/slnOpenInfo/Areas/Backend/Controllers/Verification/QaOpenDataCurrentStatusController.cs:51)：`public override Result Initial(FormDataRequest Parameter)`
- [L58](/home/cys/core/projects/udb/slnOpenInfo/Areas/Backend/Controllers/Verification/QaOpenDataCurrentStatusController.cs:58)：`public ActionResult SendUndoNotify(string UniversityId)`
- [L75](/home/cys/core/projects/udb/slnOpenInfo/Areas/Backend/Controllers/Verification/QaOpenDataCurrentStatusController.cs:75)：`private IResult AddAuditNotifyTimes(string UniversityId)`

## slnOpenInfo/Areas/Backend/Controllers/Verification/QaOpenDataStatAuditResultController.cs

[來源](/home/cys/core/projects/udb/slnOpenInfo/Areas/Backend/Controllers/Verification/QaOpenDataStatAuditResultController.cs)；SHA-256 `c7ead4a8c24de540f75ee7e0a3b7f1d67af346d06082e4069f2c1c4b050e8761`。

- [L23](/home/cys/core/projects/udb/slnOpenInfo/Areas/Backend/Controllers/Verification/QaOpenDataStatAuditResultController.cs:23)：`public QaOpenDataStatAuditResultController(IQaOpenDataStatAuditResultService qaOpenDataStatAuditResultService, IQaOpenDataCurrentStatusService qaOpenDataCurrentStatusService) : base(qaOpenDataStatAuditResultService)`
- [L48](/home/cys/core/projects/udb/slnOpenInfo/Areas/Backend/Controllers/Verification/QaOpenDataStatAuditResultController.cs:48)：`protected override IResult ServiceAddNewCommit(QaOpenDataStatAuditResultViewModel obj)`
- [L62](/home/cys/core/projects/udb/slnOpenInfo/Areas/Backend/Controllers/Verification/QaOpenDataStatAuditResultController.cs:62)：`public override Result AfterConfirm(QaOpenDataStatAuditResultViewModel obj, FormMode mode)`
- [L91](/home/cys/core/projects/udb/slnOpenInfo/Areas/Backend/Controllers/Verification/QaOpenDataStatAuditResultController.cs:91)：`public override Result BeforeAddorUpdate(FormDataRequest Parameter)`
- [L102](/home/cys/core/projects/udb/slnOpenInfo/Areas/Backend/Controllers/Verification/QaOpenDataStatAuditResultController.cs:102)：`public override Result Initial(FormDataRequest Parameter)`
- [L123](/home/cys/core/projects/udb/slnOpenInfo/Areas/Backend/Controllers/Verification/QaOpenDataStatAuditResultController.cs:123)：`public override string GetMasterKey(QaOpenDataStatAuditResultViewModel obj)`
- [L128](/home/cys/core/projects/udb/slnOpenInfo/Areas/Backend/Controllers/Verification/QaOpenDataStatAuditResultController.cs:128)：`public override Expression<Func<QA_OPENDATA_STAT_AUDIT_RESULT, bool>> MasterFieldExpression(string value)`

## slnOpenInfo/Areas/Backend/Controllers/Verification/QaOpenDataStatFormController.cs

[來源](/home/cys/core/projects/udb/slnOpenInfo/Areas/Backend/Controllers/Verification/QaOpenDataStatFormController.cs)；SHA-256 `12ac5866897b51bdc593645778c3954f56fcbcbd92db30ea03f9391387ac9eb1`。

- [L35](/home/cys/core/projects/udb/slnOpenInfo/Areas/Backend/Controllers/Verification/QaOpenDataStatFormController.cs:35)：`public QaOpenDataStatFormController(`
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

[來源](/home/cys/core/projects/udb/slnOpenInfo/Areas/Backend/Controllers/Verification/QaOpendataStatAuditSignatureController.cs)；SHA-256 `027f4cce7e04db688cc08d7535fc50b0bf0d992b8fc8374a1dacd3df3f008a0b`。

- [L34](/home/cys/core/projects/udb/slnOpenInfo/Areas/Backend/Controllers/Verification/QaOpendataStatAuditSignatureController.cs:34)：`public QaOpendataStatAuditSignatureController(`
- [L63](/home/cys/core/projects/udb/slnOpenInfo/Areas/Backend/Controllers/Verification/QaOpendataStatAuditSignatureController.cs:63)：`public ActionResult FileUpload()`
- [L126](/home/cys/core/projects/udb/slnOpenInfo/Areas/Backend/Controllers/Verification/QaOpendataStatAuditSignatureController.cs:126)：`public void AddNewFile(ISysFileService SysFile`
- [L158](/home/cys/core/projects/udb/slnOpenInfo/Areas/Backend/Controllers/Verification/QaOpendataStatAuditSignatureController.cs:158)：`public override Result AfterConfirm(QaOpendataStatAuditSignatureViewModel obj, FormMode mode)`
- [L178](/home/cys/core/projects/udb/slnOpenInfo/Areas/Backend/Controllers/Verification/QaOpendataStatAuditSignatureController.cs:178)：`public override Result BeforeAddorUpdate(FormDataRequest Parameter)`
- [L204](/home/cys/core/projects/udb/slnOpenInfo/Areas/Backend/Controllers/Verification/QaOpendataStatAuditSignatureController.cs:204)：`public override Result Initial(FormDataRequest Parameter)`
- [L223](/home/cys/core/projects/udb/slnOpenInfo/Areas/Backend/Controllers/Verification/QaOpendataStatAuditSignatureController.cs:223)：`public Result CheckFinishStatus()`

## slnOpenInfo/Areas/Backend/Models/FileOperation.cs

[來源](/home/cys/core/projects/udb/slnOpenInfo/Areas/Backend/Models/FileOperation.cs)；SHA-256 `428dd279fb8a0c51f9f3f9e8057e5f4029a9661881684163df0d98aef46a501b`。

- [L11](/home/cys/core/projects/udb/slnOpenInfo/Areas/Backend/Models/FileOperation.cs:11)：`public static bool FileDelete(string FilePath)`

## slnOpenInfo/Areas/Backend/Views/System/SysFile/_SysFileList.cshtml

[來源](/home/cys/core/projects/udb/slnOpenInfo/Areas/Backend/Views/System/SysFile/_SysFileList.cshtml)；SHA-256 `30c19284766f806bf989ed2364a47033f8dc0620c46b203a22a480a0cf022759`。


## slnOpenInfo/Areas/Backend/Views/Verification/QaOpenDataStatAuditResult/_QaOpenDataStatAuditResultList.cshtml

[來源](/home/cys/core/projects/udb/slnOpenInfo/Areas/Backend/Views/Verification/QaOpenDataStatAuditResult/_QaOpenDataStatAuditResultList.cshtml)；SHA-256 `7c1b5974a803513d7828a805738487c63bd9a52e0fb5d774abe3ba5257b7d50b`。


## slnOpenInfo/Areas/Backend/Views/Verification/QaOpenDataStatForm/_QaOpenDataStatFormPreview.cshtml

[來源](/home/cys/core/projects/udb/slnOpenInfo/Areas/Backend/Views/Verification/QaOpenDataStatForm/_QaOpenDataStatFormPreview.cshtml)；SHA-256 `6799c5b1740b7a38e7fd79673f600b441122f662ef830e3741f219f356b0ef99`。


## slnOpenInfo/Controllers/ReportBase/DetailBaseController.cs

[來源](/home/cys/core/projects/udb/slnOpenInfo/Controllers/ReportBase/DetailBaseController.cs)；SHA-256 `6af0e4a6e3c463f9042ab16978acd10bbd1962639834449b9db2f779fea65ed1`。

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

[來源](/home/cys/core/projects/udb/slnOpenInfo/Controllers/ReportBase/MasterBaseController.cs)；SHA-256 `d5c63f808f303220ce1a6f6f8d393ae2ec612837d2fc993855ed6e73a89d1377`。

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

[來源](/home/cys/core/projects/udb/slnOpenInfo/Models/UserExtended.cs)；SHA-256 `1fe6cc70bd3aa468ee40589c0ff2448eb2102174d2514bb424058458f28d5ead`。

- [L17](/home/cys/core/projects/udb/slnOpenInfo/Models/UserExtended.cs:17)：`public static string GetGroupID(this IPrincipal user)`
- [L23](/home/cys/core/projects/udb/slnOpenInfo/Models/UserExtended.cs:23)：`public static string GetUserKey(this IPrincipal user)`
- [L29](/home/cys/core/projects/udb/slnOpenInfo/Models/UserExtended.cs:29)：`public static string GetUserGroupUniversity(this IPrincipal user)`
- [L37](/home/cys/core/projects/udb/slnOpenInfo/Models/UserExtended.cs:37)：`public static bool IsUniversity(this IPrincipal user)`
