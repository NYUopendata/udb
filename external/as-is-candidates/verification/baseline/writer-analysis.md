# WI-01 第一輪：來源母體與寫入路徑證據

status: candidate / PARTIAL；round: `WI-01-0001`；來源基線：`4536f65b94e2e83d87ff5c28be9d1a92dc76b985`。

本輪交付可重跑的 repository 引用清冊與人工走查結果。尚未取得現行 DB 快照、部署環境執行紀錄或獨立複核，因此 **WI-01 尚未驗收**，不可進入 WI-02 或實作工作。工作定義與進度分別以 [items.json](../work-items/items.json) 及 [state.json](../state.json) 為準。

## 重現與證據邊界

在 repository 根目錄執行：

```sh
python3 external/as-is-candidates/verification/baseline/scan-references.py --check
```

[掃描器](scan-references.py) 使用 `erd-maintain` 的 `scan_file` 加上指定識別字補查。既有 [schema 清冊](../schema/static-evidence.json) 的 20 個物件，加上 review/04 已發現的 `SYS_B_FILE_LOG`，合計 21 個；沒有改寫舊 schema 證據。

[來源快照](repo-references.json) 記錄 5,215 個受版控來源檔的母體雜湊；其中 165 個檔案有指定識別字或屬人工追查的共用依賴，逐檔保存 SHA-256、候選識別字行號及技能掃描結果。母體包括 4,127 個 C#、475 個 Razor、575 個 Python、16 個 SQL、15 個 PowerShell、7 個 shell 檔案。新增、刪除或修改母體來源會使 `--check` 失敗，須審查後明確重擷取。

排除產物、文件、EF 生成模型及四個指定 Qc Controller；未讀取這四個 Controller 內容。只掃描受版控檔案，不以工作目錄其他任務的未追蹤資料作證據。識別字可能出現在註解或未使用方法，不能由命中數推定可達性、寫入性或全庫 UNUSED。動態 SQL、別名、外部 SQL Agent job、trigger、SP 及部署專用工具仍須另外證明。

## 已走查的寫入鏈

下圖表示靜態呼叫／繼承關係，未證明執行時路由、交易原子性或正式資料結果。

```mermaid
flowchart TD
    F[Qa Form: Close / Commit / inherited CRUD] --> FS[Form / Result Service]
    R[Qa Result: inherited CRUD] --> RS[Result Service]
    S[Qa Signature: FileUpload / inherited CRUD] --> SS[Signature / SysFile Service]
    C[Qa CurrentStatus: SendUndoNotify] --> NS[Notify Service]
    D[SysFile: ServiceDeleteCommit] --> SS
    I[ImportExcel: CreateAuditResult, caller unknown] --> RS
    FS --> B[ServiceBase: Validation / entity / LOG]
    RS --> B
    SS --> B
    NS --> B
    B --> P[RepositoryBase / IPContextFactory / SaveChanges]
    S --> FILE[Filesystem SaveAs]
    D --> FILE
    C --> MAIL[SendUndoReportNotify]
```

| ID | 靜態證據與作用 | 可達性及待補證據 |
|---|---|---|
| W01 | [Form Controller](../../../../slnOpenInfo/Areas/Backend/Controllers/Verification/QaOpenDataStatFormController.cs) L194 `Close` 逐筆呼叫 Form Service.Update；L211 `Commit` 建立 Result 後逐筆 Add。分別影響 FORM／FORM_LOG、RESULT／RESULT_LOG。 | HTTP action 宣告存在；路由、授權及錯誤回傳須用舊站驗證。Close 是表冊設定結束，不能映射學校上傳完成。 |
| W02 | [Result Controller](../../../../slnOpenInfo/Areas/Backend/Controllers/Verification/QaOpenDataStatAuditResultController.cs) 繼承 MasterBaseController；[共用 Controller](../../../../slnOpenInfo/Controllers/ReportBase/MasterBaseController.cs) L78、125、143 提供新增、刪除確認、編輯入口。 | 隱藏 UI 按鈕不代表入口不存在；仍須負向測試完成後、跨校及跨期寫入。 |
| W03 | [Signature Controller](../../../../slnOpenInfo/Areas/Backend/Controllers/Verification/QaOpendataStatAuditSignatureController.cs) L63 `FileUpload`，先 SaveAs，再由 L126 `AddNewFile` 更新核章、新增 SYS_B_FILE；各 Service 另寫 LOG。 | 檔案與多筆 DB 寫入不是同一個呼叫；原子性、失敗補償、重試結果尚未實測。 |
| W04 | [SysFile Controller](../../../../slnOpenInfo/Areas/Backend/Controllers/System/SysFileController.cs) L40 `ServiceDeleteCommit` 先刪實體檔，再 Service.Delete，附件數為零時更新核章 HAVE_FILE／ENTITY_STATUS。 | 屬必要共用依賴；須納入上傳後鎖定／管理者解鎖的所有入口，不得讓附件刪除繞過規則。 |
| W05 | [CurrentStatus Controller](../../../../slnOpenInfo/Areas/Backend/Controllers/Verification/QaOpenDataCurrentStatusController.cs) L58 `SendUndoNotify` 先執行 L75 `AddAuditNotifyTimes`，再呼叫寄信服務；Notify Service 使用共用 Add／Update 與 LOG。 | NOTIFY_COUNT 表示先寫入的催辦次數，不能當成功寄送次數；寄信與 DB 失敗證據待補。 |
| W06 | [ImportExcel Program](../../../../ImportExcel/Program.cs) L72 `CreateAuditResult`，L77 建立 Result Service，L106 呼叫 Add。依使用者學校建立結果，使用硬編碼表冊鍵與「已檢核」狀態。 | **方法內有真實寫入呼叫，但未找到呼叫端。** `CreateAuditResult` 在本輪母體只命中其宣告；已讀 Main 未呼叫它。需維護者核對歷史工具／實際部署及執行紀錄，不能直接認定現行排程，也不能當成已排除的寫入者。 |

W01–W05 的詳細舊輸入、驗證與回傳語意沿用 [01 現況契約](../review/01-legacy-contracts.md)。本輪補足 W06 及共用授權來源，不宣稱已查證全部 165 個檔案的語意。

## 共用依賴與新發現

1. **身分檢查不是資源授權。** [StartupAuth.cs](../../../../slnOpenInfo/App_Start/StartupAuth.cs) L100–130 的 `SessionExpireFilterAttribute` 只判斷 `Request.IsAuthenticated`。未登入時 AJAX 回 `_Logon_` JSON，其他請求轉導 Home/Index。此方法未判斷學校、期別、表冊或核章鎖定；不能據此斷言其他層也沒有授權。新 API 沿用 IdentityServer，資源授權須在 WI-05 查證與實作。
2. **DI 與直接 new 兩種來源都存在。** [UnityConfig.cs](../../../../slnOpenInfo/App_Start/UnityConfig.cs) L97–107 註冊 Qa 與 SysFile 介面對應；W04/W05/W06 也直接建構服務。只追 DI 註冊會漏路徑。掃描器另納入具體型別與 `I` 介面名稱；實際容器解析及所有繼承路由仍未執行。
3. **主資料與 LOG 是分開保存。** [ServiceBase](../../../../IP_Web.Domain/Service/Report/BaseService.cs) L293 Add 先 Entity.Add 再 AddLog；L368 Update 先 Entity.Update 再 AddLog；L332 Delete 先 AddLog 再 Entity.Delete；L430 AddLog 呼叫 ILog.Add。[RepositoryBase](../../../../IP_Web.DataAccess.Repository/Repository/RepositoryBase.cs) L48 Add 取得 context 並 SaveChanges；L78 Update 及 L86 Delete 另行保存。這是靜態順序證據，不是已完成的交易故障測試。
4. **不要把其他 Factory 的交易方法套到本鏈。** [IPContextFactory](../../../../IP_Web.DataAccess.Repository/DbContextFactory/DbContextFactory.cs) L89 起，GetDbContext 走建立 DbContext 的 getter，GetObjectSet 走 IPContextManager；即使存在 TransactionSaveChanges，也不能推定前述 Service 多步操作有呼叫它或同一交易。本輪未觀察到該 ServiceBase 的 Add／Update／Delete 呼叫 TransactionSaveChanges；跨 context、dispose、外部交易仍待執行證明。
5. **讀取者也影響遷移邊界。** [StageList.cs](../../../../ExportExcel/Stage/StageList.cs) L99 `FirstStageList` 以 FORM JOIN DISPLAY，篩選 First、Processing；[第一階段清單工具](../../../../ExportExcel/tool/export/第一階段/get_first_stage_list.py) L41–46 為 SELECT。[其他匯出工具](../../../../ExportExcel/tool/export/全部匯出/export_all_reports.py) 也讀 FORM。這些特定查詢是唯讀，不以整個工具名稱推定全程無副作用；實際匯出／公開排程與選冊政策仍待維護者確認。

上述程式的既有缺陷不提升為需求：新系統仍遵守 M01–M20，管理者只能解鎖，不能由 W06 的歷史程式推導代學校完成的權限。

## 尚缺的交付與解除方式

| 缺口 | 可獨立完成的部分／需要的外部輸入 | 負責角色 |
|---|---|---|
| X01 現行 DB schema 與資料剖析 | 已有 21 物件靜態清冊；尚需指定資料庫／環境識別、讀取授權及去識別化樣本範圍。取得現行 PK、unique/filter、FK、default/check、identity/computed/collation、trigger、View、SP/function、job 快照；核對重複、孤兒、期別、狀態、附件。不能用舊 ERD 或 SQL 模擬補齊。 | DBA／資料提供者，姓名與回覆期限待指派 |
| X06 全部寫入者與遞移圖 | 已交付 repository 母體與 W01–W06。尚需逐項分類共用表的其餘引用、追查動態報表／外部副作用；維護方確認部署工具、DB job、直接 SQL／人工修補帳號與 W06 歷史執行方式。排除的 Qc Controller 保持界線，只列外部介面依賴，不能自行擴張分析。 | 舊站維護者／DBA |
| 舊站正式入口基線 | 尚無可用的 Windows/.NET Framework 建置及受控網站、測試身分與可重現資料。此輪 build/test 環境失敗，不是產品斷言失敗或等價驗收。 | 維運／QA |
| 獨立複核 | 提供本文件、來源快照、既有 O/D/BR/AC、現行 DB 差異與逐入口執行證據給未參與產出的審查者。未取得具名審查結論。 | 維護方／獨立審查者 |

本輪允許的結論只有「靜態證據部分補齊」。全部寫入者完整性仍為 false；正式 DB、舊站入口、API、UI 與實際驗收均 NOT_RUN。下一輪仍是 WI-01，不能因本輪有提交就前進 WI-02。
