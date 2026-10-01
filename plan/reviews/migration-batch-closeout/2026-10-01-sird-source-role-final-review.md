# SIRD source family：獨立 final closeout review

日期：2026-10-02。範圍：2026-10-01-sird-source-role-second-agent-review-prompt.md 列出的 Participation／Cooperation／College 本批 staged runtime、contracts、tests、oracle 與 evidence。依 migration-batch-closeout 與 shared SOP 執行；只 review，不修改 runtime、不執行 importer／DB mutation／reset、不 commit。

## Findings／verdict

**PASS — 無未解決的阻擋 finding。** 本批可完成選擇性 commit；progress／board 仍由主 agent 另批同步，不將其餘 16 pipelines 標成完成。

初次 oracle 三項 P2 已在獨立 focused review 關閉；本次 final staged 版本再次驗證，未新增 runtime 漂移或 acceptance 漏欄。

## Code／architecture／legacy

既有 generic Seed 仍唯一編排七階段。Participation／Cooperation Apply 產生 source-grain typed RuledRow＋四 counts，Shape source-major 展四列、原 tokens／zero rows／count-before-amount 次序保留；College 合法 1:1 identity Shape、男女同列，不為掃描指標造 cosmetic copy。Prepare 僅 technical write plan，無新 business parse／query／target expansion。三 parser 收到 Apply-private；HeaderMapBuilder 仍僅 Reader／Validate 共用 structural aliases，必要性已有契約記錄。

報表 owned readonly QueryDTO 防止 Queries→Student 反向依賴，resolver trim 轉既有 ResolvedEduSystem；同 connection code-first／blank-key fallback、原五段 SQL literal／parameters／TOP 1 ORDER／predicates、issue row／field 與 OOM filter 保留。無新 engine／session／public business helper；Reader、Seed／shared executor、accounting control 未修改。Fresh Roslyn 26 pipelines／182 bindings、三 project 0 compilation errors、wrapper 9→7，與先前 architecture PASS 對應。

刻意差異均已明示：Cooperation truncate 後 Int32 上界回 InvalidCount；三 SQL offset 加法 checked 且完整 DataTable 建立前不得 Bulk；infra nullable 僅 Participation ISCED_ID、College 兩個 degree names。原 MAX／allocation／transaction 不改，College 無 SEQ_RPT allocator。College NFKC 限 DepartmentName／DegreeChineseName／DegreeEnglishName，位於原 trim／dash 後，其他識別碼／name／shortname 不變。Before DB 的 2／33／7=42 cell codepage loss 不作正確答案；after source-derived NFKC 變化為 4／33／7，不混為同一組數字。

## 獨立 final 驗證

`git diff --cached --check` 通過。Staged 共 51 paths（含 prompt）；全部現存 staged 檔與 worktree bytes 完全一致，三 public parser 刪除符合本批收斂。沒有 temp／Excel／local config／credentials 混入。SQL／secret subset hook 通過由主 agent handoff 保存；legacy root .NET48/Linux 限制與 hook 範圍已明示，不宣稱 legacy repo-wide build 通過。

獨立重跑 13 oracle adversarial tests：13／13 PASS。用最終 staged bytes 對保留 `/tmp/student-sird-source-role-20261001` 各 profile 重跑三份唯讀完整 oracle，全部 exit 0，stdout facts 與 canonical acceptance-facts（排除另外聚合的 negative block）逐項完全相同：

| Profile | HEDB／TVEDB source | 一輪 target | DB 兩輪 | schema 欄 | SEQ |
| --- | ---: | ---: | ---: | ---: | ---: |
| Participation | 451／408 | 3436 | 6872 | 19 | 6872 |
| Cooperation | 1858／348 | 8824 | 17648 | 14 | 17648 |
| College | 5720／3381 | 9101 | 18202 | 19 | 0 |

涵蓋 canonical source pins、OpenXML raw／normalized lexical matrix、before 原 whole plan／after 限定三 name NFKC、全 metadata／ordered targets、actual DB exact column sets／all values／keys、canonical DDL type／nullable／byte length／order 及 DataTable／model。College before conversion 依 exact CP950 snapshot＋canonical 欄位／原文／encoded／occurrence counts，不能扩張例外；after 完全不使用歷史例外。

獨立重算三庫 `negative-before`、`negative-after-bulk`、`negative-after-school` 的完整 DB／metadata／schema 檔 SHA256：各三組完全相同且符合 canonical negative snapshot hashes。Bulk outcomes 均 success=false，issue 指向實際 `CK_SIRD_ROLE_BULK_FAIL`；缺校 outcomes 只有 UniversityLookupNotFound，issues 5／65／160 與 facts 一致、preparedRowCount=0、沒有 Shape／Prepare／Commit trace。目標資料與 sequence 共同 rollback 證據完整，不只 COUNT 驗證。

另直接 sqlcmd 唯讀核三 actual isolated DB：筆數／SEQ 與上表一致；每庫 residual CHECK=0，0001 school ACTIVE='Y' 已恢復。Credentials 僅注入 SQLCMDPASSWORD environment，未輸出或放入 argv。

已讀最終 `/tmp/sird-final-cli.log`：963=677 unit＋46 integration＋194 functional＋37 architecture＋9 analyzer 全 PASS；`sird-final-python.log` 109 PASS；`sird-final-build.log` 0 warnings／0 errors。Build 是 full tests 後 incremental no-restore，clean test 既有 nullable／analyzer warnings 已在 validation-facts 記錄，不誤稱 clean repo-wide warning-free。48 valid compiled red、fixture／restore／mirror stale-bin incidents與有效重跑均透明保存，沒有 compile error 計為 red。

## 剩餘限制

正式 reference acceptance **NOT_RUN**；本批為使用者授權的 source-derived／contract fixtures，不能升格正式 fixture／production DB PASS。正式建置 SQL 到位後須新 isolated DB、同一批 canonical sources、actual reference snapshot 重播。NFKC 只解已觀察三欄 codepoints，不宣稱 VARCHAR 可保存任意 Unicode。其餘 16 pipelines 的 role audit 仍需逐批 SOP，不因本批 PASS 自動閉合。
