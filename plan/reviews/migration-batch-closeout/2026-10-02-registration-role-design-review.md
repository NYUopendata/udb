# 註冊率三 pipeline：獨立 design／QA review

日期：2026-10-02。範圍為 Department／System／University 註冊率契約修訂、現有七階段、legacy decoder／period lookup／persistence schema 與本輪 before 證據。只讀 review；未改 runtime、tests、來源或資料庫。

## 必要修訂

1. **P2 — 契約例外互相矛盾。** Department contract `architecture_conformance.value_policy`（第337行）及 University（第297行）仍宣稱不改 numeric／persistence，而本輪 `role_amendment` 明載容量、decoder 與連續 RPT_SEQ 修正。應明示原有效值、query predicate/order、transaction 保留，僅本輪列舉 amendment 為例外，避免實作落在兩個互斥權威內。
2. **P2 — 序號前置条件與合法界限尚需落 QA。** 已配 `SEQ_RPT` key 轉 checked Int32−1 可沿用原 transaction 修復重匯 PK 碰撞；但既有資料可能不是該 allocator 產生。bootstrap 必須確保序號覆蓋三張既有 target 的 MAX(RPT_SEQ)，不足先修建置／隔離驗收前置條件，不另長自動 MAX repair／新引擎。測試須區分非 local key、前序已配 key、key0、合法上界、溢位與零 Bulk。

在以上修訂落地前，不簽正式 red／填充批准；整體七階段設計方向合理。

## 已獨立核對

- 三份 `Shape` 均為 accepted source 1:1 target，既有 business Row 已是完整目標業務值。保留 identity 是合理的最小演化，不要求新增 RuledRow 或 cosmetic copy。原泛型 Seed 七角色足以承接；沒有新增 importer 編排理由。
- 報表 numeric／text parser 僅供 Rules，可收為 private。結構 HeaderMap 同時供 reader 與 Validate，保留共用有能力範圍依據。
- period resolver 原 SQL 為 `SELECT PERIOD_KEY FROM SYS_B_PERIOD WHERE YEAR = @Year AND SEMESTER = @Semester`，使用 SingleOrDefault，沒有 TOP1／ACTIVE／ORDER。QueryService 只負責 readonly DTO 與 SQL；resolver 保留 trim、NotFound、Unavailable、row／Semester field，以及 OOM 不吞的邊界。
- Dept ReadRaw required extraction 在 published filter 前；unpublished bad numeric 可跳過，missing required 仍原錯。unknown school 空 key 原 skip，不能改 fail；year 原合法負值／字串格式不改。count 仍非負 whole Int32，decimal 1.0、blank0、signed zero 政策不變，超界改 structured InvalidCount。
- percent 不做 ratio 重算、不加 100 上限；先原 Dept round2／其餘 round4 AwayFromZero，再驗 DECIMAL(10,4) 容量。建議具體 boundary controls：Dept 999999.994 合法／.995 進位超界；另兩份 999999.99994 合法／.99995 超界。
- legacy `HtmlDecoder` 僅 matching `&#\w+;` 呼叫 HttpUtility.HtmlDecode；named entity 保留。Dept/System 補此 decode，沿既有契約 quote doubling，不擴為一般 HTML parsing。FEATURES 原 raw max 與輸出 max 分別驗，System600／其餘800 UTF-16 長度；blank/null 各自原政策保留。
- System production DDL 的 FOREIGN_REGISTER_COUNT nullable、DataTable optional，但 model int，改 int?／DBNull 是 infra 對齊；上游 blank0 不變。Dept/University nullable 欄位政策保持，三完整 schema 22／20／17 必須繼續驗收。
- 目前沒有 source→VARCHAR 損失證據；五相容字形 target 已 exact，不加 NFKC。

## Before 證據與驗收守則

獨立執行 packet `verify-acceptance.py --workdir /tmp/student-registration-role-20261002 --before-only`，exit0：Dept 8023來源→8005目標，System720→720，University146→146；lexical、whole plan、DB all-fields PASS，after NOT_RUN、formalReferences NOT_RUN。before-reimport-facts 記錄三個實際 second-import PK(0) failure，三表／三 schema／完整 sequence 七份快照 hash 不变，屬失敗 baseline，不能記為已修復。

填充後須 fresh semantic graph 核實 private reachable methods、DTO port、七 bindings／stage role、SQL literal／params／SingleOrDefault、原 accounting 控制不變，之後 full green 與相同 source 完整兩輪／ordered JSON parity（唯一 declared decoder synthetic 差異）／all DB columns、DDL-model-DataTable-probe／SEQ、actual Bulk rollback／duplicate period fail-stop。formal fixture 未提供，不升格 production reference。

Oracle後續工具 gate另需注意：目前 Python count regex 容 `+ 1`，與 .NET numeric parser 不一致；Python html.unescape 對 C1／NUL 等特殊 numeric entities 不應直接假設與 HttpUtility/WebUtility 同義。需加入精準 lexical synthetic controls。當前真實來源無 entity，已核 before 數值與全欄結論不受影響；不能用此 before PASS 取代未來工具 gate。

## 補強複審

兩份 value_policy 已改為保留 valid/query/order/transaction，唯 explicit role_amendment 例外，P2(1) CLOSED。QA 已明載合法 allocator keys1..2147483648 對應 RPT_SEQ0..2147483647、key0／overflow 在首次 Bulk 前全 materialize 失敗；減1後才 checked cast 是必要順序。ROUND carry 與兩段 FEATURES 長度 controls 已補。

工具已移除 count leading-sign 後空白容忍，並改明確 decimal／hex Unicode scalar decoder；12份 .NET WebUtility／HttpUtility actual probe 同值，包含 NUL、C1、surrogate literal、out-of-range literal、supplementary、大小寫hex。source0entities 的 before PASS 維持；新 synthetic regressions／after oracle 完成仍屬後續工具 gate。

序號 readiness 必須精確為：非空 target 的 `SEQ_RPT.NOW_VALUE > MAX(RPT_SEQ)`，因 first allocated key−1 等於舊 NOW_VALUE；空 target 可 NOW_VALUE0。單純 NOW_VALUE=MAX 仍有碰撞。此公式落地後 design／QA 可正式 PASS，允許 compiled assertion red，尚不批准填充後 architecture／full acceptance。

## Final design verdict

**PASS — 允許依 SOP 進行正式可編譯 assertion red，再填充本輪批准範圍。** QA 第20行已精確落 `NOW_VALUE > 每個既有 MAX(RPT_SEQ)` 與 Int64 減1後 checked Int32 cast，P2(2) CLOSED；無剩餘阻擋 design finding。

這是 design／QA gate，不是實作架構 gate 或 final acceptance。須維持上述 legacy error order、publication/unknown-school skip、readonly SingleOrDefault 語義、數值政策、identity Shape、無 NFKC，以及已明載 schema／decoder／容量／連續序號例外；正式 references 與 legacy Linux 全方案仍 NOT_RUN。
