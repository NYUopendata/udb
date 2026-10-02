# Internship：獨立 staged final closeout review

日期：2026-10-02。依 migration-batch-closeout／shared SOP，審 Institution／Situation 兩 pipeline、五 tables 的最終 staged bytes。僅 review／readonly capture；未改 runtime／tests／DB，未 reset／reimport／commit。

## Findings／verdict

**PASS：無阻擋 finding，本實習 family 可 commit。** 原兩 oracle P2（optional model／DataTable probes、numeric lexical 能力過窄）已修正並獨立 regression／完整 source 重播覆核。此簽核僅本批兩 pipeline；其餘13 pipeline 與正式 reference 驗收仍未完成。

## Scope／架構與 legacy

40 staged paths 的38非刪除檔逐一核 index／worktree byte parity；兩刪除檔為已收進 Apply 的 report-only ValueParser。未含 temp source、Seed engine、會計、reader、DataTables／DDL／models 或其他報表修改。SQL golden／Regex assert 拆行只有 hook recognition 修正，原 expected SQL／runtime 語意保持。獨立 `git diff --cached --check` PASS。

沿用已獨立通過的 design／architecture gate：Rules source-grain named metrics，school／education readonly lookup，原 numeric／required-cell／lookup／Id 的錯誤順序；SHA deterministic source Id 在 Rules 合理且 input 未回灌 stored name。Shape source-major 展 flat equity8／gender stats10／hours5，ParentIndex 關聯與原 tokens／zero 保持；Prepare 只投影 technical plan／audit／本次 RptSeq，不再自行 SelectMany 展列。泛型七階段由既有 Seed 唯一編排，未新增 engine／public business helper。

Report-owned readonly Query DTO 解 Queries→Student type 反向依賴，resolver負責 trim／structured mapping。原 name-only SYSDET TOP1／ORDER／aliases／Name Trim／無ACTIVE保持，Situation 捕捉 Institution resolver issue轉自己的 structured issue。Hours只新增批准的 decimal(10,2) round後容量 guard，原 Number／round2／nonnegative policy不改。五MAX offset只checked；兩／三 DataTable全部完成後才第一個 Bulk，原 Bulk順序／joint transaction／Commit保持，無新SEQ使用。

最終staged before／after architecturefacts已限縮為本批2pipeline，scopedPipelineCount=2；獨立核兩節點與完整/tmp rolefacts片段 exact、全掃26／182、globalcounts、三compilations／0errors、sourceRevision／rawGraphSha全部exact保留，僅裁切其他24pipeline冗餘資料。Fresh semantic Roslyn三 compilations0errors、26pipeline／182bindings、wrappers6→4；Raw SHA與 canonical facts一致，Shape／Prepare沒有parse／query，兩Apply造RuledRow而不造target。會計 control及engine未變。本輪staged runtime與 architecturegate版本一致；沒有用 class名稱／接線取代reachable能力核對。

## 獨立 source／JSON／DB／schema 驗證

重新執行 staged-byte oracle `verify-acceptance.py --workdir /tmp/student-internship-role-20261002` exit0；獨立 stdout存 `/tmp/internship-independent-final-oracle.json`。四 source raw／normalized hashes與 lexical matrix exact，來源3337／3344／1512／1449；before／after完整 ordered whole-plan與metadata保持批准變更。Canonical acceptance-facts除 negative外與獨立結果逐欄相同。

兩輪 after五表：Institution13362、Equity106896、Situation5922、Stats59220、Hours29610。全部SQL欄位集合／值、RptSeq、原businessId、parent關聯、numeric buckets／decimal與source-derived expected exact；full SYS_SEQ未變。五 mandatory probes存在且model／DataTable欄與actual SQL／canonical DDL順序、type、byte length、nullability、precision／scale一致，column counts15／10／13／10／9；schema-facts與retained actual schemas／probes逐欄相同。九adversarialtests獨立重跑9／9PASS，包括每份probe缺漏、Number合法形式／Integer-0、wrongparent／bucket／columnset／sourcepins。

Before17個DepartmentName codepoint loss例外固定source／index／Id／DB值；after唯一Institution DepartmentName FormKC投影，原Rules name／SHA／Id保持，Situation／industry及其他欄不normalize。完整source→plan→DB全欄exact；沒有global容差或直接改Id掩蓋文字差異。

## Actual failure／readonly live DB

獨立讀三actual outcome：second-equity、second-stats、third-hours各1個CK_INTERNSHIP_ROLE_NEGATIVE實際Bulk issue，Prepare完成、Commit未成功。五negative scenarios逐一核11份 retained snapshots（五表full exports、五schema、完整SYS_SEQ）SHA：negative-before、after-negative、原after bytes完全相同，canonical negative facts與retainedfacts exact；證明第一／第二Bulk成功後的失敗仍jointrollback。

Missing school兩importers各35／19 structured UniversityLookupNotFound；missing system各3337／1512 EducationSystemLookupNotFound。Issue均保留source row，沒有UnexpectedImportFailure，且無Shape／Prepare／Commit，全部target／schema／SYS_SEQ hash不變。Harness在finally restore後對完整school／SYSDET reference rows exact比對，該證據保持；本review另以readonly live query核150個active school ID／key與原snapshot exact（0001存在且ACTIVE=Y）、17個SYSDET key／Id／name exact。

獨立readonly capture liveDB `IPWEB_INTERNSHIP_ROLES_20261002`，輸出 `/tmp/internship-independent-final-live/`：五表全部bytes／五schema／SYS_SEQ與原after snapshots逐一完全一致，非只rowcount；negative CHECK residual0。空CHECK JSON查詢初次無stdout，改以COUNT scalar JSON完成0核對，沒有DB或runtime變更。

## Tests／治理證據與限制

實读 full CLI log：771unit＋195functional＋46integration＋37architecture＋9analyzer＝1058PASS；Python125PASS、build0warning／error。正式compiled96cases＝25有效assertion red＋71controls，focused84unit／12functional、fresh architecture→fullgreen→actualsource順序有canonical记录。Hook初SQLgolden／Regex同一行誤判透明記錄且拆行不變expected；stagedSQL／secret subsetPASS由batch證據提供，whitespace及9oracletests／fulloracle本review獨立重跑，沒有聲稱重新執行1058suite或完整legacyWindows hook。Linuxlegacy hook COE／focusedCLI解決方案範圍保留。

正式 reference尚未提供：SYSDET fixture與source-derivedschool為使用者授權驗收能力，Formalreference NOT_RUN；未宣稱正式環境完整等價或全學生DONE。正式SQL到位需依SOP新隔離庫、same來源及actualreference snapshot重播。本批通過後仍需對其餘13pipeline依序完成SOP。
