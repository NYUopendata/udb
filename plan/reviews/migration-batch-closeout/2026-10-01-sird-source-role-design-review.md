# SIRD source family：獨立 contract／QA design gate

日期：2026-10-01。範圍：Participation 1.1.0、InternationalUniversityCooperation 0.2.0、CollegeGrandPeopleStatisticsAndDegreeInfo 1.1.0 role amendment、narratives、sird-source/contract-qa.md 與 source-manifests.json。依 migration-batch-closeout 與 shared migration SOP 執行，只讀現有 production；本 review 不改 runtime、不重建 DB、不 commit。

## Verdict

**PASS — contract／QA design gate。** 可執行正式可編譯 red，再依契約填充。這不是實作後 Roslyn gate 或 final acceptance；兩者須另行取得。

無未解決的設計 blocker。原 query 分工、契約 value_policy 與 College text parity 的歧義已透過明示 amendment／QA controls 收斂。

## 設計裁決

- Participation／Cooperation 原 Apply 直接產生四種 target，確實應改成一筆 accepted source 的 typed business counts／context；Shape 按來源順序展四筆，保留零及原 discriminator tuples。Cooperation 原順序是 Partner、DualDegree、ExchangeProgrammeCount、ExchangeProgrammeAmount，不能按 constants 宣告順序重排。
- College 原每來源一列、同列保留男女 counts，沒有 target discriminator 或 grain expansion；identity Shape 合理。不能為消除 wrapper 指標新增無語意 DTO copy、男女 pseudo rows 或額外 engine。七階段仍由既有 generic Seed 唯一編排，Prepare 只形成 technical write plan。
- 報表專屬 readonly QueryService 可持有 `GetEducationSystem(code,name)` 的原 lookup 策略：同一 connection 先 code，未取得有效 key 才 name fallback；保留 TOP 1、LTRIM/RTRIM、ORDER 與原 predicates。QueryService 回報表 owned readonly EducationSystemDto；Resolver 僅逐欄 trim 後形成既有 `ResolvedEduSystem` 與來源 row／field issue mapping。Participation master port 回 readonly KeyDto，保留原 ACTIVE='Y'、TOP 1 ORDER 語意，不能偷渡 STAT duplicate-period 拒絕政策。不得拆成兩 connection 或新增 session／共享 orchestration engine。
- Report-only numeric parser 收進唯一 Apply owner；HeaderMapBuilder 在 Reader 與 Validate 共享 presentation recognition／aliases，沒有 numeric、lookup、target 能力，保留有必要性。static/public 本身不是錯誤判準。
- Cooperation 保留非負 decimal **先 truncate** 再 Int32 判斷；2147483647.999 合法為 Max，2147483648／.1 回原 row／field InvalidCount，負值及原格式政策不變。這是已宣告的錯誤分類修正。
- 三 SQL adapter 沿用原 MAX offset、transaction／Bulk 行為，只對 offset 加法使用 checked，完整 DataTable materialization 成功前不得 Bulk。College 原無 SEQ_RPT allocator，兩輪與失敗驗證仍應 SEQ=0；不能移植其他報表 allocated-key policy。合法 Int32Max 必須成功，晚列加法 overflow 必須零 Bulk／Commit。
- Nullable 修正限定 infra model：Participation ISCED_ID、College DEGREE_CHINESE_NAME／DEGREE_ENGLISH_NAME。DDL、DataTable 與 business required／dash 政策不變，需 reflection red、DBNull control 與 19／14／19 欄 schema 對照。

## College text amendment

實際 baseline 已暴露 VARCHAR 對 compatibility ideographs best-fit 與 NBSP replacement 的資料差異，不能宣稱原 JSON／DB 全欄相等。已讀取 before-text-loss-facts.json，保存 DepartmentName 2、DegreeChineseName 33、DegreeEnglishName 7，共 42 cell mismatch；主 agent 的 actual SQL probe 指向 Chinese_Taiwan_Stroke_CI_AS／codepage 950，原 before 資料保留。既有 SOP identifier/text parity guard 支持在必要名稱欄明示 Unicode NFKC；此次限定 DepartmentName、DegreeChineseName、DegreeEnglishName，沿原 trim／dash **之後** FormKC，不能改動共同 text helper 使 DepartmentGroup、識別碼、shortname 或其他欄連帶正規化。

QA 須先取得三欄 數／理／NBSP 正例的有效 red，另保留 unrelated text、identifier／shortname literal、原 blank／dash、lookup／numeric error order controls。Oracle 的 raw／normalized lexical matrix 仍 exact；before plan 依原規則 exact，after 只允三欄來源衍生 NFKC，其他欄／metadata／順序 exact。DB 須等於逐欄 expected，不得以整個 plan 正規化或全域禁用合法 `?` 掩蓋差異；只判定非來源期望的 replacement。此次不改 VARCHAR DDL，不宣稱所有 Unicode 都可由目前 codepage 無損保存。

## 證據與後續 gates

獨立讀取 manifest 並重新計算兩份 raw、六份 normalized workbook SHA256，八個檔案全部符合 pinned hashes。Current raw 與 historical contract hashes 分級保存合理，不能把 historical evidence 改寫為本次驗收。当前 worktree production／tests 未改，符合先 design gate 再正式 red 的順序。

主 agent 保存的完整 before replay 基準為 Participation 451+408→3436、Cooperation 1858+348→8824、College 5720+3381→9101；SEQ 分別 3436／8824／0。College text mismatch 必須保存為 baseline finding，而非把 before DB parity 升格 PASS。

填充後需 fresh semantic Roslyn 檢查 source-grain、Shape projections、parser/query capability 與既有 accounting control 未變，獨立 architecture gate 通過後才 full suite／build。Final acceptance 另須六來源 lexical matrix、whole plan 精確比較與限定 text amendment、canonical SQL DDL／model／DataTable／actual DB 全欄、兩輪 original keys／SEQ、actual Bulk failure target+sequence rollback、school missing fail-stop。正式 reference acceptance 維持 NOT_RUN；授權 source-derived fixture 不等於正式資料庫驗收。現其餘 19 pipeline 仍 open，本批三條全部收尾後才為 16。

## 2026-10-02：typed lookup DTO necessity 補審

**PASS — 最小邊界調整。** 原設計建議直接使用 `ResolvedEduSystem`，但已獨立確認此型別實際宣告在 Student/StudentInternshipInstitutionEduSystemResolver.cs:7，namespace 為 Student，並非 Contracts。Queries 直接回它會新增 Queries→Student 反向依賴，因此修正為兩個報表 owned readonly positional EducationSystemDto（Key／Id／Name），不搬動共用既有型別。

已讀實際兩份 ReferenceQueryService 與 resolvers：Queries 不引用 Student；同一 connection 內 code-first／blank-key fallback、SQL aliases／欄位／predicates／ORDER 完整保留；resolver 逐欄 Trim 後建立既有 ResolvedEduSystem，原 NotFound／Unavailable source row／field 與 OOM exception filter 保留。此 mapping 是必要的查詢與應用邊界 adapter，不是新 business helper、session 或 orchestration engine。QA 的 typed DTO 補充已同步。

formal compiled red 48 件（25 assertion failures／23 controls）由主 agent 保存於 packet。此補審僅維持 design gate 核准，未簽實作後 fresh Roslyn architecture gate、full green 或 final source／DB acceptance。
