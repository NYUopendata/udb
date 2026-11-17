# WI-01 第三輪：序號與動態表冊依賴

status: candidate / PARTIAL；round: `WI-01-0003`；source revision: `c67a368b2514fba09aff4f1c966fc01903220345`。

[機讀證據](dynamic-dependencies.json) 保存 11 個來源檔、59 個行號錨點，以及 140 個名稱以 DefinitionCollection.cs 結尾的受版控檔案雜湊。這些檔名只是候選母體，不代表 140 個現行表冊，也不表示執行環境全部載入它們。

## 序號也是寫入依賴

Qa Form 透過注入的 ISysSequenceService 取得結果鍵；Master／Detail 基底與 CurrentStatus 也直接建立 SysSequenceService；Signature 新增檔案時使用同一服務取得 FILE_KEY。UnityConfig 的介面註冊指向 SysSequenceService。

SysSequenceService.GetSysKey 先按 ID 讀 SYS_SEQ，再將 NOW_VALUE 轉為 Int32、加一並 Update；GetsysKey 將數字轉成十六進位並補至至少 12 字元。批量版本先產生多個值，再更新最後值。Service.Validation 直接成功，GetSysDateTime 使用本機 DateTime.Now，輸出 `yyyy/MM/dd HH:mm:ss`。

因此 SYS_SEQ 是新追到的第 31 個已知物件，SSDL 欄位與模型 key 隨本輪保存。它不是 SQL Server SEQUENCE 的實證，也不能因方法叫 GetsysKey 就推定有並行保護或與後續主資料／LOG 同一交易。

該 Service 使用無 LOG 型別的 ServiceBase，其 Update 呼叫 Entity.Update；RepositoryBase 另行 SaveChanges。SysSequence.pkFieldExpression getter 拋 NotImplementedException，但目前已讀路徑按 ID 的 SearchFilters 查找，不能只因 getter 存在就判定 GetsysKey 必然失敗。並行重複鍵、Int32 上限、空結果、更新失敗後回傳鍵及消耗序號後主資料失敗，均須另外驗證。

新服務的識別、冪等及交易應按核定契約實作，不能照搬這個讀取後加一的設計。也不以修改 SYS_SEQ 的方式測試；本輪沒有 DB 寫入。

## 定義載入有版本與部署依賴

Qa Form 的 DefinitionFindAssembly 由 REPORT_ID 與 GROUP_ID 組出：

```text
assembly: IP_Web.Domain.{GROUP_ID}
type: IP_Web.Domain.{GROUP_ID}.ServiceLayer.StatDefinition.{REPORT_ID}DefinitionCollection
method: GetVersion(bool)，參數固定 true
```

它從目前 AppDomain 已載入的 assemblies 找型別，反射建立實例並呼叫方法。此段沒有對 assembly／type／method 為 null 的分支處理；是否會發生仍取決於現行資料及部署內容，不能以候選檔案存在當作可執行證明。

DefinitionCollection.GetVersion(bool) 預設取 Current；參數為 true 且存在 Test 時改取 Test。因此核章／檢核畫面所見定義，不能直接假定與公開 Current 版本相同。LoadFromJson 的版本還讀取 CurrentAcademicYear／TestAcademicYear 設定，未設定時預設字串 113；現行部署設定與實際 JSON 檔案未取得，不使用這個程式預設值推定目前學年度。

後續須以當期 FORM／DISPLAY／GROUP 的實際清冊，對照載入的 assembly 版本、具體型別、Current／Test 定義與 JSON 內容雜湊；再確認新 API 與摘要輸出應採哪個核定版本。這是技術證據缺口，不新增業務規則。

## 預覽與下載並非同一條路徑

- ProxyReportRead 組出 `/Backend/{reportId}/Read?FilterParameters=...` 並回傳 `_ProxyReportRead` PartialView。repository 目前受版控路徑中未找到同名 View；也未以此證明部署目錄沒有該 View。原四個 Qc Controller 保持排除，不追入這些動態目標。
- Download(user, fileType) 檢查使用者名稱及學校對應後，讀取 `~/Download/University/{學校名稱}.{xlsx|zip}`。這是既有匯出檔案，不是該 action 即時計算表冊內容；匯出產製時點、檔案版本、同步與公開時點須連同外部匯出流程核對。
- 檢核核章用的 Preview 與上述 Download、動態 Read 不可合併成同一種檔案能力。新 API 的下載、摘要與有效核章關聯仍依 M01–M20 及對應 AC 驗收。

## 驗證與剩餘缺口

```sh
python3 external/as-is-candidates/verification/baseline/verify-dynamic-evidence.py
```

此命令核對來源 bytes／Git 版本／錨點、候選檔案母體、未找到代理 View 的受版控範圍及 SYS_SEQ 模型。不連 DB，不執行反射或舊網站，不產生或消耗序號。Legacy 建置依使用者指示不要求；正式入口、現行資料與獨立複核仍 NOT_RUN。

接續 [共用資料分析](shared-dependencies.md)，已知物件聯集為 31，仍不宣稱所有遞移依賴完整。需要現行表冊清冊與部署 manifest 才能決定應追查的動態表冊集合；需要已授權 DB／去識別化快照與維護者提供的 job／工具清冊，才能補齊資料剖析及全部寫入者。先前已提出的來源與窗口問題尚待回答，不把容器模擬改標成正式基線。
