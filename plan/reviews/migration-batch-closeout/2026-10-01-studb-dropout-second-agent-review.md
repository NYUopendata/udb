# STUDB dropout independent final review

2026-10-01；對照 canonical legacy `FrmStudbFllowUpOfDropOutStudent`、model、Public HEIP lookup、production DDL，以及本批 contract／runtime／tests／normalizer／oracle。Reviewer 不修改 implementation。

## Findings 與目前判定

**Final review PASS；沒有剩餘阻擋 findings。** 範圍包含 runtime、architecture 及使用者授權的 simulated-reference 完整來源驗收；正式 reference 仍為 NOT_RUN。

**P2／RESOLVED：舊 school seed coverage 表述不符本次來源。** 原 `reverse-and-gates.md` 宣稱147校 seed 已覆蓋146來源校，但本輪首次 JSON 因1148 lookup 缺項 fail-stop；Reviewer 獨立核實1148為大漢技術學院、原始退學資料有4列。最新 reverse／evidence 已記錄首次零寫入失敗，從本批 raw 衍生146校 school-list，隔離 bootstrap union149校後完整覆蓋146來源校。未改 runtime 或偽造學校資料，P2已關閉。

## 程式、契約與來源核對

- 使用者裁定已鎖定：退學 sheet 的 total「休學」為誤植；完整八項 canonical 承接並取代 broken alternate，沒有宣稱 duplicate 等價。來源 literal header 與 user decisions 保留在 source-facts；original/source hash 已獨立核對。
- Normalizer 精確匹配原兩層13欄 literal headers，只投影 canonical flat headers；資料列不插 synthetic YEAR／不改值。YEAR113為明示 request metadata，114只代表次年度追蹤。
- 八個 strict有號 Int32，invalid／blank／fractional／comma／exponent／overflow fail-stop並保留 row／field。八欄依 legacy 對到 `TOTAL_DROP_UP_BY_YEAR` 與原校／他校／未在學、同／不同學位的17欄 target，沒有住宿式0 fallback，也沒有新增STATUS／HAVE_DATA／master／business key欄。
- Source grain 為 school-degree；同校不同學位保持一對一。Apply只建 ruled counts，Shape構造 flat target，Prepare一plan、Commit既有 sequence+bulk同 transaction。Importer 委派既有七角色 Seed，沒有跨角色公開helper或新 allocator。
- 直接重用既有 `IStudbSuspensionReferenceQueryService` 的 name-only HEIP readonly DTO lookup；沒有休學業務分支。SQL exactname、無ACTIVE／排序、trim ID、unknown empty／unavailable零Commit與原 Public行為及契約相符。
- Production nonidentity RPT_SEQ PK的跨批連續性，沿已 review 的 existing SEQ_RPT port模式，不重現 local AutoIncrement每批0的衝突。

## 獨立驗證與待補事實

Reviewer 自原 workbook 驗證633資料列／146學校、原source SHA、八項 numeric totals與source-facts一致；獨立執行 oracle五個 tests通過。Oracle要求 user source-decision的SHA／sheet／literal header／APPROVED state與alternate SUPERSEDED state，再檢查原633×13 cells及完整 normalized headers。Missing approval／SHA或literal header不符均有負向測試，沒有只憑sheet名採認誤植。

本批九項 Roslyn checks PASS，source SHA與現行runtime一致；全CLI666核心＋analyzer9、Python78、build0error為主 agent完整驗證紀錄。最新 canonical DB facts 已落位並完成複審：633每輪／兩輪1266、17欄、8bucket、1899subtotal、JSON無DB，以及 failedBulk 時 target1266／SEQ1266／MaxRptSeq1265共同保持原值。

Reviewer 獨立加總八桶筆數為1266；八 numeric sums 各等於 source-facts 原始加總的兩倍。17 schema欄順序、DATA_SOURCE NVARCHAR(12)的SQL24bytes、正式reference NOT_RUN／completecoverage、sourceHeaderTypoDecisionParity與失敗ledger一致。驗收文件suite分母誤植已同步為666/666及78/78，與test-facts吻合；oracle共五個red案例（包含兩個source-decision guards），文件中的舊3案例數已通知主 agent同步。

Actual reference snapshots提供 expected university／HEIP keys；simulated mode fixtureexact、real reference NOT_RUN。正式degree缺項INCOMPLETE／successfalse／exit2，runtimeunknownempty維持。後續正式SQL另建庫重播原資料、actualkeys與coverage／schema／numeric／sequence／rollback全重驗；不就地改SIM資料。

Linuxlegacyhook範圍依COE，不宣稱legacyfullsolution／remoteCI。其他報表的Seed接線數量不是其他slice完整role驗收。主 agent可同步finalreview／board／worklog／handoff及commit；正式SQL重播待辦須保留。
