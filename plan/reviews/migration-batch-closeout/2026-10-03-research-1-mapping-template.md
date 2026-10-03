# 研1 各類計畫經費 — Legacy / Migration Mapping

## 批次邊界

本批只交付研1 importer、JSON/MSSQL adapters、三個16欄來源 profile、獨立離線驗收工具；研究類7身分／17關係僅完成盤點。研2為 derived 候選，不建第二 importer；研3至研7未實作。

## Legacy System Function

- WinForms入口：`ImportExcel/OpenData/Research/FrmSirdIndustryCooperativeResearchProject.cs`。
- Mapping：`Service/Research/IP_Web.Domain.Research/FileOperation/SirdIndustryCooperativeResearchProject/IndustryCooperativeResearchProjectFileMapping.cs`。
- Business：`Service/Research/IP_Web.Domain.Research/Entities/SirdIndustryCooperativeResearchProject/Domain/ResearchProject.cs`；負數驗證僅log不擋。
- DB：`Docs/ERD/HEIP_114_PRODUCTION/tables/SIRD_INDUSTRY_COOPERATIVE_RESEARCH_PROJECT.md`。
- 學校：legacy `ImportExcel/Public.cs` GetUniversity；已核准統一 shared QueryService current/non-old 與 missing '-'。

## Migration System Function

- Command：`research-industry-cooperative-research-project import`。
- Runtime：`src/cli/src/IPWeb.AccountingImport.Cli/Research/`；contracts `IndustryResearchContracts.cs`。
- Persistence：`SqlIndustryResearchPersistence.cs`、`JsonIndustryResearchPersistence.cs`，共用15欄plan。
- 規格：`src/cli/docs/contracts/research-industry-cooperative-research-project.contract.yaml` v1.2。
- 工具：單一 normalize_excel 入口加research profile；acceptance/research_industry_acceptance.py 獨立原檔oracle。

## 功能對照

| Legacy | Migration | 證據／差異 |
| --- | --- | --- |
| full FileName 三 if last-wins | manifest sourcePath＋三if | 父目錄token／未知空字串tests；source/output SHA before query |
| 4 identifiers＋12metrics | ReadSource／Rules | 16欄exact；15欄舊檔unsupported |
| decimal signed parentheses/thousands/roundAwayFromZero | 純Rules | signed與culture／capacity tests；三原檔ordered exact |
| 12桶含T/N | 純Shape | 1020／1020／888 rows，各bucket sums |
| 未過濾學校query | shared current lookup snapshot ReadSource | 使用者已核准差異；missing '-'；歧義fail；錯誤優先序明列 |
| SEQ_RPT business key | SQL adapter原shared sequence | 同transaction bulk＋sequence rollback；12hex大寫 |
| RPT_SEQ INSERT省略 | DB identity | ERD缺metadata；offline identity(101,3)實查，formal NOT_VERIFIED |
| 固定audit／serial等 | provider-independent Prepare15欄plan | JSON/SQL逐欄比對，只有技術keys由provider處理 |
| WinForms直接匯入 | 新CLI＋manifest／新JSON路徑限定 | 已核准操作介面／輸出安全差異，未保留GUI路由 |
| physical blank終止 | runtime physical blank；oracle ambiguous textblank fail | inlineStr None regression red→green；三原檔 datatype核查無歧義 |

## 已完成／未完成

- 已完成：contract/QA、Red、實作、fresh Roslyn、root架構附條件review、.NET1597 pass/1formal skip、Python245 pass、isolated3profile雙輪／rollback／retry。
- 未完成：root最終review、commit、worklog/handoff；本包不宣稱整研究類完成。
- 正式 reference NOT_RUN；正式身份metadata NOT_VERIFIED；simulated UT- keys僅離線。
- Legacy .NET Framework 4.8未build／執行；formal DB零連線，plan-work SQL只讀不执行。
- 源SHA、bootstrap、schema、replay、datatype receipts見 `src/cli/docs/research/report-migration/research-1-acceptance.md`。原檔與衍生資料不stage。
