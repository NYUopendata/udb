# 學基庫休學角色修正：獨立 Design／QA review

日期：2026-10-02。判定：**Design PASS／QA planner PASS**。範圍僅為填充前的 contract、必要性、角色方案與測試設計；不是實作後 architecture、green 或 final acceptance 簽核。

基準 revision：`454b2495ad54d00fec99cf6ef7ec16a028b70cf8`。前一在學生實作 `022ff348197284f7e73f664530739ed2515e332e` 已提交；active board 的下一項為 STUDB 休學。已讀 AGENTS.md、CHARTER.md、PRINCIPLES.md、migration-batch-closeout skill 與其第二人 review 指引、共用 migration SOP 1.19.0、student handoff／board，以及休學 contract 0.3.0、narrative 與 CHANGELOG 1.103.0。

## Findings 與處理

初次檢查提出兩項 QA 缺口，作者在 runtime 填充前已修正，本次重新閱讀確認關閉：

1. 原 `StudbSuspensionTests.Invalid_year_is_rejected` 仍直接要求 Validate 拋 InvalidYear。現已改由原 Rules 測試入口驗證整體 year 拒絕行為；新的 role case 另驗 Validate 可過結構、Rules 擁有正值 invariant、原 message／null row／Year 與零查詢。
2. draft 僅有直接 Shape 超長案例，尚不能證明晚列失敗阻止 Prepare／Commit。現 `StudbSuspensionImporterTests` 新增四個展開案例：typed year 0／-1 在 Rules 前停止查詢與寫入；第二列 UniversityKey／EducationSystemId 超長在 Shape 失敗，保留 row 3／field，成功 trace 止於 ApplyBusinessRules，零 Commit。

複核後無未解 Design／QA 阻擋 finding。Formal red 必須記錄成功編譯後的 assertion failures 與 passing controls 實際分布；新 Unit 23 cases 與 Integration 4 cases 不代表全部應失敗。

## 核准的角色方案與必要性

| 邊界 | 判定與核准內容 |
| --- | --- |
| Validate／Rules | positive typed academic year 是業務 metadata invariant，移至 ApplyBusinessRules 的第一個 private 檢查。Validate 保持 required headers、rows、positions。保留原 InvalidYear／`Academic year must be positive.`／null row／Year；typed 混合錯誤以結構先失敗的差異已明載。CLI 原 positive `--year` 公開 grammar 與 before-read 拒絕維持。 |
| Rules 解析與查詢 | 保留原 local Count、signed Int32、NumberStyles.Integer／CurrentCulture、strict failure 與 counts-before-query 優先序。既有 readonly HEIP port 被休學與退學共用，兩個 callers 具必要性，無須另造／更名 port。QueryService 保原 parameterized exact-name、unordered TOP 1、no ACTIVE、Trim ID 與 missing empty；不宣稱重複 name 的結果穩定。 |
| Shape | 原 school-degree grain 與八具名 counts 的 1:1 flatten 是合法轉換，不為減少掃描數量製造 DTO copy。新增 DataSource／UniversityKey／EducationSystemId 各 12 UTF-16 容量，對齊 ERD／DataTable；FieldTooLong 保 row／field 並在 Prepare 前停止。合法 12 字、空 degree ID、signed Min／Max 及不一致 subtotal 保值。 |
| Prepare | 保原 source order、單 plan、audit defaults 與 batch-local zero-based placeholder RptSeq；只作技術投影。 |
| SQL adapter | 原兩 runtime 檔最小修正方案足夠。adapter 的 private wide-hex 解碼後減一，再 checked Int32／nonnegative；全 DataTable materialize 成功才 Bulk，沿原 transaction 與既有 SEQ_RPT service。allocated key 1／101／2147483648 可分別產生 0／100／Int32.MaxValue；key 0／overflow／late overflow 不得 Bulk。bootstrap readiness 應為 NOW_VALUE > MAX(RPT_SEQ)，首筆新 RptSeq 等於舊 NOW_VALUE；不在 runtime 作 MAX repair。 |

沒有核准新增 Seed 能力、編排入口、public business helper、parser／query port／DTO copy／allocator／aggregate engine。沒有新增 counts 非負限制、subtotal rewrite、NFKC、truncate、STATUS／ACADEMIC_YEAR／HAVE_DATA／RPT_MST_KEY 或業務 hex key。

Legacy 對照已核 `ImportExcel/OpenData/Student/FrmStudbFllowUpOfStudentStatus.cs`、`ImportExcel/Public.cs` 的 HEIP 查詢及 production 17 欄 ERD；原 int.Parse signed 政策、學位首列與 trim／查無 empty、八欄直接落表、audit defaults 均相符。每批 AutoIncrement0 的非 identity PK 碰撞已由先前核准的既有 SEQ_RPT 決策處理，本輪不新增 sequence 策略。

## QA 與唯讀驗證

已完整閱讀新 Unit／Query role tests、原 Unit／functional／integration tests 與追加 Integration4。單元角色觀察、adapter 邊界及 SQL technical guard 分層合理；原 parser grammar、unknown degree、reference unavailable、source-order、多學位 1:1 與 CLI before-read controls 仍需保留。Integration 案例驗 executor 實際 fail-stop，未以 trace 類別存在代替實作後架構審查。

本 reviewer 實跑下列唯讀命令，均 exit 0：

```text
python3 src/cli/docs/student/report-migration/stage-role-audit-2026-10-01/studb-suspension/verify-acceptance.py --workdir /tmp/student-studb-suspension-role-20261002 --phase before
python3 -m unittest discover -s src/cli/tests/python -p test_studb_suspension_role_oracle.py -v
```

Before oracle：source pin `6434406762e7f257e6093d3894eec4740f015616625488b7032327d4ae2bae17`、literal 休學 header／113 source year、2×13 merged header materialization 對原 source facts、631×13 raw／normalized lexical matrix、零 data transforms、whole JSON631、兩輪 DB1262 所有 17 欄、ERD／DB schema／DataTable／model probe、八 numeric buckets、1893 個 source-only subtotal checks、SEQ_RPT1262 均 PASS。149 個 source-derived school fixture 覆蓋 146 個 source schools，八個 HEIP fixture 與原授權 simulated fixture exact。

Python4 controls：固定來源 signed Int32 邊界、artifact identity／envelope、所有17 DB欄位與完整 column set／order、pinned provenance 不可 self-rehash 與 model probe 必填，均 PASS。此 Python parser 是 pinned source oracle，不取代 runtime CurrentCulture 規則。

這次重跑讀 source workbook 與既有 before snapshots，沒有重新 import、沒有修改 DB／runtime，也沒有重跑 full suite。其證據不能取代填充後 fresh Roslyn、green 或 after acceptance。舊 before-architecture-facts revision 與当前 HEAD 不同，只作歷史觀察，不用作本輪 architecture PASS。

條件 guardrails：merged materialized matrix apply；subtotal verification apply（只驗，不改）；derived companion summary skip（本 target 無 summary）；identifier parity apply（原學校碼四位與既有 lookup）；run-dir/config precedence apply。其 apply／skip 理由可追溯原 `studb-suspension-status/reverse-and-gates.md`，本輪來源及 target shape 均不變。

## 下一個 gate 與保留限制

本次 PASS 允許先完成成功編譯的 formal assertion-red，再填充核准兩 runtime 檔。之後依 SOP：必要 build／fresh Roslyn／預期與實際架構差異 review PASS，才 full green、after631／two1262／全17欄與 schema／numeric／SEQ、actual negative rollback 完整 hash 與 reference rows／DDL 還原，再 selective stage、final review、hooks 及 impl／progress commits。

正式 HEIP／school reference acceptance 維持 **NOT_RUN**；模擬 fixture 是既有明示授權的驗收資料，不能升格 production-equivalent 代碼驗收。正式 SQL 到位後必須新隔離 DB／同來源重播／actual lookup snapshot 與 coverage gate。Linux 全 legacy build／test 仍沿既有 COE 限制，本 reviewer 未宣稱通過。
