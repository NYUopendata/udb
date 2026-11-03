# 教20-1 主 agent 複核（2026-11-02）

本輪由單一執行 agent 實作、主 agent 逐關審查。核准範圍為兩份11410來源的原字保存與本機 Unicode raw 驗收；正式 schema／資料寫入、完整衍生 view 與發布不在完成範圍。

## 已核對的證據

- 契約：原字只 trim 頭尾；`nvarchar(150)`、原 collation、嚴格字形群鍵。既存八筆不更正，另新增來源原字八筆；不套用教21的資料修復方案。
- 追加 RED：親讀測試及 runner，驗證 build／discovery exit 0、20個案例實際執行，15個行為斷言失敗、5個既有控制通過；核對測試與實作快照、TRX SHA。Unicode GREEN 同一測試檔20／20通過；教20測試70／70、架構37／37通過。
- 排除追溯：真公開 CLI 的兩份 JSON 缺 `excludedRows` 產生兩個有效 assertion RED；最小投影修正後，同一測試 SHA 的兩個案例通過。Python不承接業務排除，四個助教的完整原列與原因由 CLI 保存。含原列片段的原始失敗輸出保留本機，repo去識別副本明列身分與原件hash。
- 正式唯讀快照：主 agent 獨立核對完整快照文件 SHA 及10項歷史 metadata／計數／內容hash一致。完整資料只留本機忽略目錄。
- SQL：親讀獨立原件 oracle 與負例 runner，核對8次成功 CLI 的輸出／CSV SHA、兩個庫各兩輪的全資料hash一致、7項拒絕／retry的收據。既存56,792列全欄保全、另新增72列；部分原因、異值、舊鍵異值與雙鍵拒絕均保全既存。
- 真實回滾：故障CHECK觸發時identity由545868至545872，資料／參照／期間hash不變；同庫移除故障後重試成功至545892，未reset，空號保留。
- 額外唯讀SQL抽查：主 agent直接查 `SNAPSHOT` 庫，確認實際系名型別／容量為 `nvarchar`／300 bytes、collation為 `Chinese_Taiwan_Stroke_CI_AS`；總56,864列、N72／Y56,792；`CHARINDEX(NCHAR(63934), department_name)`為8列。從正式metadata另算唯一索引宣告容量234→384 bytes。
- 限制：raw ACTIVE／字形投影顯示來源原字8列N、舊字8列Y，各四原因合計3；完整兩個view未重播。Python驅動的CP950讀取差異已以資料不變的唯讀hash橋接修正，不改原件、runtime或expected。
- 最終測試：逐一驗證 `gate5-20261102-r1` 的5份TRX及SHA，2,194 passed／0 failed；2項既有SQL整合測試因專用fixture未配置而未執行。Python 3 passed，build／.NET／Python皆exit 0。首次3項失敗因教師整合測試仍用舊版manifest；只補fixture追溯metadata與實際hash/checksum，原斷言及runtime不變。

上述證據支持 **114_UNICODE_ISOLATED_RAW_PASS_FORMAL_SCHEMA_PENDING**。正式目標仍是varchar，本CLI會拒絕該schema；此結果不能作為正式DDL、匯入、ACTIVE發布或教20-2完整view通過的聲明。

證據入口：[Unicode驗收](gate4-unicode-acceptance-20261102.md)、[最終測試](evidence/gate5-20261102-r1/summary.json)、[正式schema草案](formal-unicode-schema-plan.md)。本次主 agent 未執行正式資料庫寫入。

提交檢查：暫存後 `git diff --cached --check` 僅在原始 `evidence/unicode-red-20261102/unicode.trx` 回報12行測試runner產生的行尾空白；保留原始位元組與既有SHA，不修剪或改寫RED證據。明確排除這一份原始TRX後，其餘全部程式、文件、測試及證據的whitespace檢查通過。先前未暫存時的diff檢查不涵蓋這份當時尚未追蹤的原始產物。
