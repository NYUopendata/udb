# WI-01 來源命中處置分類

WI-01-0011；來源版本 `951564c430e993aa25d74440b9d85a021f27a50e`。對既有 [165 檔清冊](repo-references.json)逐項分類，不增加原始掃描母體、不分析四個排除的 Qc Controller，也沒有執行來源程式。分類不需資料庫連線；收尾另以 2 次唯讀 SELECT 核對 DB_NAME 及 SQL Agent 權限，job metadata 仍回 error 229，寫入 0。

[逐檔分類](reference-dispositions.json)保存來源 SHA-256、候選識別字、530 個行錨點雜湊、判斷範圍、理由及既有證據連結。分類已覆蓋全部 165 檔，但 `all_writers_complete=false`、`independent_review=NOT_RUN`；本輪不是正式呼叫圖、執行時可達性或獨立驗收證明。

## 分類結果

| 分類 | 檔數 | 判讀方式 |
|---|---:|---|
| 核心／共用 CRUD 骨幹 CORE_CHAIN | 23 | Qa Service、Domain、Controller 及共同儲存流程，沿用 W01–W05 的走查證據。 |
| 共用主檔／檔案維護 SHARED_MAINTENANCE | 30 | SW01–SW09 與 SysFile 相依；不推導整套主檔功能移入 Verification。 |
| 契約宣告 CONTRACT_DECLARATION | 30 | 介面與泛型型別；可宣告 CRUD，但型別引用不表示執行 SQL。 |
| ViewModel 欄位 VIEW_MODEL | 5 | 屬性、驗證屬性及分頁清單，不直接構成資料寫入。 |
| Legacy UI／導航 LEGACY_UI | 4 | 子 action 與操作連結；後端授權及所有入口仍需獨立判斷。 |
| 匯出讀取引用 EXPORT_READ_REFERENCE | 22 | 所命中的學校／表冊／進度為 SELECT 或 LINQ 讀取；部分工具產生檔案，不宣稱整個程式無副作用。 |
| 其他讀取引用 READ_REFERENCE | 8 | 聯絡人、學校／期別查詢、首頁及下載／報表清單等；按命中物件界定。 |
| 外部功能共用相依 EXTERNAL_MODULE_BOUNDARY | 14 | 其他功能可寫自己的表，本次命中是共用表查詢／選項；保留邊界，不搬其功能。 |
| 舊登入／帳號寫入 AUTH_SHARED_WRITER | 3 | AccountController、IdentityConfig、IdentityModels；新增 W07 補充如下。 |
| 驗登入／DI 邊界 AUTH_OR_DI_BOUNDARY | 2 | StartupAuth、UnityConfig；與新 API 的資源授權分開。 |
| 檢核結果匯入 IMPORT_WRITER | 1 | ImportExcel.Program 的 W06 已有 Add 呼叫，但仍未證明現行使用。 |
| 測試／快照／重現工具 TEST_OR_REPRODUCTION_TOOL | 20 | 有產生 SQL、固定隔離測試及唯讀擷取等不同用途；本輪沒有執行。 |
| 未實作 stub UNIMPLEMENTED_STUB | 1 | IUniversityMaterial 路徑下實際為 class，六個方法皆拋 NotImplementedException。 |
| 排除功能相依邊界 EXCLUDED_FEATURE_BOUNDARY | 2 | Qc 相關 Service 的既有掃描命中只保留外部相依分類；未展開其功能或任何排除 Controller。 |
| **合計** | **165** | 每個原始候選恰有一項處置，沒有重複或遺漏。 |

這些分類不是單憑檔名推定讀寫；使用命中語句、所屬查詢／型別責任、已走查的共用鏈及必要呼叫對照。分析範圍是與 Verification 候選物件的關係，並非宣稱已審查每檔所有商業邏輯；外部部署完整性仍交由 READY-01／02 確認。

## W07：登入／帳號亦會寫入共用使用者

| 呼叫鏈 | 來源錨點 | 靜態結論與界線 |
|---|---|---|
| Account.Login → HeipSignInManager.FindAsync → SysUserService.IsExistUser → UpdateErrorTimes → base.Update | [Account](../../../../slnOpenInfo/Areas/Backend/Controllers/Account/AccountController.cs:74)、[IdentityConfig](../../../../slnOpenInfo/App_Start/IdentityConfig.cs:252)、[SysUserService](../../../../IP_Web.Service.System/SysUserService.cs:210)／301 | 輸入錯誤可改登入失敗計數；不能把名為 IsExistUser 的方法當成純讀。 |
| Account.Login 成功 → ClearErrorTimes → base.Update | Account 79；SysUserService 304–312 | 成功登入也可能寫共用使用者資料。 |
| Account.ChangePassWord → ChangePassword → IsResetPassWordSuccess → base.Update | Account 128；SysUserService 154、158、233 | 改密碼是另一個共用寫入入口；失敗驗證也可能走前述計數更新。 |
| HeipUserStore.UpdateAsync → SysUserService.Update | [IdentityModels](../../../../slnOpenInfo/Models/IdentityModels.cs:96)／103 | 經既有 SysUser Service 保存；不是僅有 EF 型別宣告。 |

以上鏈接入 [SW03 共用使用者維護](shared-dependencies.md)，對應 SYS_B_USER 及其 ServiceBase 的 LOG 路徑；尚未執行，不能宣稱帳號／LOG 原子性或實際部署使用情形已驗證。

另在 IdentityModels 36 行觀察到 ApplicationDbContext 建構時呼叫 `Database.Initialize(true)`；是否建立／改變 schema 取決於 initializer 與部署設定。本輪只記錄呼叫存在，沒有啟動此 context，不推定它一定修改或清空資料庫。這也說明不能用啟動舊站或登入測試來繞過使用者的現行唯讀限制。

遷移的登入仍由 IdentityServer 管理。W07 是來源相依與切換對帳的證據，不是要求新 Verification 重製舊密碼儲存、驗證或計數功能。

## 易誤判的命中與具體處置

- [IUniversityMaterial](../../../../IP_Web.Domain.UniversityMaterial/Interface/IUniversityMaterial.cs:12)是 internal class；Add／Delete／Update 及讀取方法皆直接拋 NotImplementedException。保留為未實作候選，不當成另一條已運作持久化鏈。
- [ReportDisplayFormService](../../../../IP_Web.Service.ReportBase/ReportDisplayFormService.cs:18)持久化型別是 `SBR_REPORT_DISPLAY_FORM`；本次命中的 `SBR_REPORT_DISPLAY` 在 48 行只是 join 名稱。不能因 Service 可寫入，就把 join 來源也列為寫入目標。
- AccountingWeb、SqcmUniversity、SwipEntity、SysStepUser、UserGroupFunction 的服務／Controller，對本次 User、Group、Period、學校候選是查詢或選項；其泛型持久化型別是各自功能的表。只保留必要相依，不擴張其他功能遷移。
- [FrmRptQueryImport](../../../../ImportExcel/Ulist/FrmRptQueryImport.cs:1612)對 SYS_B_PERIOD 是 SELECT 取得期別；1528–1573 行另有 Ulist DataTable 的 bulk insert。這是「該命中唯讀」，不能因此宣告整個匯入工具唯讀。
- [DapperPeriodKeyResolver](../../../../src/cli/src/IPWeb.ReportImport.Cli/School/PeriodKeyResolvers.cs:19)查詢年／學期鍵，缺值時拋例外，沒有自動新增期別；MoeLectureInfo 的相鄰服務也是學校查詢。
- [db_service.execute_query](../../../../ExportExcel/tool/export/db_service.py:79)能接受傳入 query；本次 GetReportName 使用 SELECT。沒有關鍵字寫入命中不保證所有未列動態呼叫都唯讀。
- 驗收 bootstrap／snapshot 工具中出現 `CREATE`、`INSERT SYS_B_PERIOD`、學校 seed 或 `ALTER`，必須分清楚產生 SQL 文字、對隔離目標執行、以及唯讀來源擷取。現有工具有不同目標參數與保護，不把所有工具統稱可安全重跑。本輪只讀來源，沒有執行這些工具，也沒有從外部任務匯入資料。
- [ExportExcel.Program](../../../../ExportExcel/Program.cs:161)的結果與進度查詢及輸出入口已於 [module 分析](../read-only/module-analysis.md)確認；原掃描的 188／230 行只命中進度名稱，因此本輪補上 124／161／192／205 行，避免只靠候選名稱漏掉呼叫脈絡。

## 驗證與後續

```sh
python3 external/as-is-candidates/verification/baseline/scan-references.py --check
python3 external/as-is-candidates/verification/baseline/verify-reference-dispositions.py --self-test
```

驗證器核對：165 候選集合完全相等、每檔唯一分類、14 類計數、來源與清單雜湊、530 個行錨點、原識別字引用涵蓋、既有證據連結及排除範圍。4 個故意損壞案例確認遺漏、重複、過期行錨點與無根據的全部寫入者完成聲明會被拒絕。這些檢查不替代人工語意判斷或獨立 review。

本輪完成既有清單的本地分類收尾；後續維持 [READY-01–04](review-readiness.md) 的具體外部缺口。取得 job／部署／受控輸出／審查回覆後才補相應證據，不反覆重做同一批來源分類，也不以掃描完整度跳過 WI-01 成功門檻。
