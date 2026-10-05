# 研3 Contract 候選審查

日期：2026-10-04。工作目錄 `/home/cys/core/projects/udb-research`；開始時 HEAD `13776dfb4`。本次使用者明示開始研3，取代研2歷史 handoff 的「不開始研3」限制；研2未決事項不因本次工作而消失。

## 已核對證據

- Legacy Form、mapping、AuthorizationItem、ResearchAuthorization、ResearchAuthorizationReport 及 `Public.GetUniversity`。
- 17份獨立來源唯讀查驗，982筆；來源 hash、標題、件數合計、numeric XML token、列數與型別記錄於 [source-audit.json](source-audit.json)。共3份完整11欄、14份10欄；全17份七件數皆為合法 Int32，無 numeric 小數 token。
- 三份完整來源：技專113第三次61列→427列；高教113第二／第三次各62列→各434列。這是展開預期，尚未完成 CLI 或資料庫驗證。
- 目標 DDL 15欄，COUNT 為 int，代表單位 nullable；未提供 identity／collation metadata。未連正式資料庫。
- 目前共用學校 QueryService 有額外 ACTIVE／IS_OLD／CURRENT predicate，不適合直接用於研3。
- worktree SOP 1.19.0 的 RPT_SEQ 說明落後；已讀主 worktree 修正：DB identity 與業務 sequence 分離，離線 overlay 不代表正式 metadata。本次只在研3文件引用該規則，不覆寫共用 SOP 或其他 dirty 產物。

## 待決事項

| 決策 | 建議 | 替代與影響 |
| --- | --- | --- |
| D01 來源範圍 | 使用者於2026-10-05指定以115年新版為主；待取得確切來源路徑與年度定義 | 既有17份歷史來源僅保留盤點證據，不視為本輪驗收範圍；不自行補NULL |
| D02 無效件數 | 使用者已核准無效件數整批拒絕，回報檔案／列／欄／原值；合法0保留 | 明示改變Legacy解析失敗轉0；B09–B11改驗拒絕、無部分寫入及診斷隔離 |
| D03 隔離 schema／參照 | 新庫 IDENTITY(101,3)、Chinese_Taiwan_Stroke_CI_AS、來源衍生模擬學校 fixture | 等待正式 schema／reference；無法完成 DB acceptance 前不得宣稱四階段完成 |

D01已收到115年新版優先的決策，但來源檔案尚未定位；D02已核准整批拒絕；D03仍待決。2026-10-05查找既有plan-work、external與Downloads檔案路徑，未找到可識別的115年研3來源。現有最新研3獨立檔位於11410交付目錄，檔名資料年度為113，不能代替115年新版。候選 YAML 的 implementation_authorized=false、lock_status=not_locked；不得將交付年度當成資料年度。

## 缺口、契約與測試

| 靜態缺口／風險 | 契約處置 | 測試 |
| --- | --- | --- |
| 10欄來源缺 legacy 要求的代表單位 | D01來源分流 | B17 |
| mapping以固定offset取件數，欄序变化可能錯讀 | exact unique header mapping | B16、B18 |
| int.TryParse失敗無警告地取0 | D02核准整批拒絕政策 | B09–B11 |
| 共用查詢含legacy沒有的條件 | 專屬全表readonly snapshot query | B12–B15 |
| 同校不同單位／年度或重複列被誤合併 | 保留source row grain | B03–B05 |
| DDL缺identity／collation | D03離線假設與正式證據分離，schema guard | B21、B22及schema tests |
| 無效件數可能出現在批次後段 | 在持久化前拒絕整批，保留來源定位且診斷不跨次殘留 | B10、B11 |

此為靜態 failure baseline，未執行 net4.8 legacy，也不是可執行 RED。CLI 尚無研3實作；需要在 Contract 鎖版後建立可編譯骨架與行為測試，取得有效 RED，再鎖 Expected Graph。

## 條件式守則

| 守則 | 判定 | 理由 |
| --- | --- | --- |
| materialized header parity | apply | 每份normalized需對照已核對的10或11欄profile，依D01鎖定 |
| verification-only totals | skip | 目前七欄皆為實際持久化件數，無額外subtotal |
| same-pipeline companion summary | skip | Form只寫單一raw table，本輪不遷移每師比率view或教師分母 |
| identifier／text parity | apply | 保留前導零、英數ID及無篩選查詢；Big5容量依D03 |
| bootstrap config precedence | apply | 專屬隔離設定，禁止從repo預設連線進行驗收寫入 |

## Gate 狀態

來源／legacy盤點完成；Contract候選與BDD已具體化，待115年來源定位、D03決策及鎖版審查。骨架、可執行RED、Expected Graph、實作、Observed、GREEN、DB bootstrap與驗收均未執行。沒有新增runtime、沒有修改既有dirty檔、沒有commit／push。
