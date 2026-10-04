# 研4 contract／BDD 審查狀態

本頁保留0.1–0.2設計審查；後續1.0.0鎖版與來源／離線設定的收斂，以 [lock-review.md](lock-review.md) 為準。

2026-10-04；工作目錄 `/home/cys/core/projects/udb-research`，`refactor/research`。本輪只有設計文件；未建立執行骨架、未跑 RED／GREEN、未產生架構圖、未連正式資料庫、未 commit／push。清單維持 CLI_PENDING。

## 來源查驗

contract 記載兩份原檔的完整路徑及本輪重算 SHA-256。高教工作表2為315列／63組，技專工作表1為185列／37組；均為113年度，每組有完整五種方式、十一機關。兩份工作表公式數均為0。先前按舊有三項警告条件核對這兩份來源，未觸發警告；因此正向真實來源不能替代警告觸發的獨立案例。

原始檔名不能作年度權威。早期來源有15欄、缺代表單位、無名欄及首頁為目錄等差異，尚未納入本次初始 profile；不能宣稱18份歷史來源已驗收。

## 根因與測試對照

| 缺口／風險 | contract action | test action |
| --- | --- | --- |
| 舊 handler 對任意方式先查已有 Other，未含年度 | D01：完整 group key、依方式配對 | B02–B04 |
| 股數／股價 Join 只按學校，可能跨年度／單位 | D01：同組同機關核對 | B02、B03、B06、B07 |
| 舊檢查只是 Console 警告 | 獨立 warnings 結果，保留非阻斷性 | B05–B11 |
| Seed 失敗不進 ProjectResult | D04：每次匯入 snapshot＋既有失敗投影 | B10、B11及技術guard |
| 重複／缺列無明確政策 | D02：拒絕歧義，不默默補值 | B12、B16 |
| DDL 未記載 identity／collation | D03：先確認，不自配RPT_SEQ | schema guard、B18 |

目前 failure baseline 為靜態來源定位；尚未以 legacy 執行程式重現，也未建立可執行 RED。不得把原碼風險當作已證明真實來源資料損壞。

## Conditional guardrails

| 守則 | 判定 | 理由 |
| --- | --- | --- |
| Materialized header matrix parity | apply | 正規化後16欄需逐欄核對；尚待鎖定 mapping／blank policy |
| Verification-only totals/subtotals | skip | 其他合計金額本來持久化；不另外產生機關或學校合計 |
| Same-pipeline derived companion | skip | 此 Form 的寫入範圍僅單一 raw table，無本輪 companion 目標 |
| Identifier/text parity | apply | 學校代碼前導零、共享lookup與varchar編碼容量 |
| Bootstrap/config precedence | apply | 未來驗收需專屬明示連線，不可讀repo預設連線就寫入 |

## QA 自查與尚未鎖定事項

BDD 與架構guard分開；B12需拆成三個可執行案例，不以檔案存在或字串包含作業務測試。B18後續拆成兩輪重播與失敗rollback測試。這是自查，不冒稱獨立QA核准。

使用者已確認三項提案，0.2.0 鎖定 D01完整配對修正、D02缺列／重複／未知方式拒絕政策、D04 report-local警告快照。初始兩份來源仍是候選 profile，不把行為核准擴大為歷史來源全覆蓋。D03需schema證據或明確隔離fixture決策。來源blank／公式／文字讀取政策及超過兩位小數的儲存政策須補證後完整鎖版。

下一步：收斂以上項目，建立核准版本及shared contract changelog entry，才進骨架、真實RED與expected graph。暫不更新共用handoff/worklog以覆蓋既有研2dirty記錄；本頁為研4範圍的接續入口。
