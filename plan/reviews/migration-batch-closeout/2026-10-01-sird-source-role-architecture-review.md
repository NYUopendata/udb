# SIRD source family：獨立實作後架構 gate

日期：2026-10-02。範圍：Participation、InternationalUniversityCooperation、CollegeGrandPeopleStatisticsAndDegreeInfo。本次依 shared SOP／migration-batch-closeout 比對實際 runtime diff、before／after Roslyn execution graph、role facts 與已核准 design amendments。只 review，不改 production、不修改 DB、不 commit。

## Findings／verdict

**無阻擋 finding；architecture gate PASS。** 既有泛型七階段 Seed 足以承接本批實作，未發現新的自行編排或未授權 helper 能力。本結果允許進行完整 green／build／真實 source 與 DB acceptance，**不代表本批 final acceptance 已完成**。

## 實際架構與能力核對

Fresh after-execution.json 的 SHA256 `42029c8875d7fd0af66b0cf0d9d145f0244c4f6353f4c43ee73c4217aec167c0` 與 canonical after-architecture-facts.json 一致；三 project compilation errors=0、diagnostics=[]，student 26 pipelines／182 bindings，queryInPureRules=0、shapeCallsValueParser=0，wrapper 指標 9→7。

- Participation Apply 只構成 RuledRow：來源／year／master／school／department／system／in-school context，加四個 typed counts，沒有 Item／Area／Articles target discriminator。Shape 無 parser／query，source-major 展 Competition、Thesis ARTICLES、Thesis PUBLISHING、InternationalConference 四列，原 default tokens 與零值保留。
- Cooperation Apply 只構成 source-grain RuledRow 與四 counts；Shape 按 Partner、DualDegree、ExchangeProgrammeCount、ExchangeProgrammeAmount 建立 target，不偷換 count／amount 次序。Ruled records 是不可變 positional typed contracts，沒有 target discriminator。
- College 保留一 source 一 Row、同列男女 counts；Shape 為 identity，符合已核准 genuine 1:1 邊界。Roslyn 的 wrapper 指標仍包含它，不能據此判成漂移。未新增 cosmetic copy、pseudo gender expansion 或不必要 public DTO 層。
- 三 Prepare 只構成 WritePlan／WritePlanRow，audit/default technical 欄、local temp keys 與索引沒有新增 business parse、query 或 grain expansion；Commit 沿既有 persistence port。SeedPipeline、Reader、HeaderMap 與 Accounting production 沒有本批 diff，共用 Seed executor 沒有修改。已抽取的 accounting control stage/type/method/call 集合 before／after 相同。

## Query 邊界與 helper 必要性

兩份新 ReferenceQueryService 回各報表 owned readonly EducationSystemDto，不引用 Student。既有 ResolvedEduSystem 位於 Student resolver 檔，因此 resolver 的逐欄 trim／轉換有必要性；不搬共用型別、不加 session／engine。Participation master 回 readonly KeyDto。

獨立從 HEAD 原 resolver 擷取 SQL，對照新 QueryService：Participation 三段、College 兩段，逐行忽略 indentation 後全部相同。Aliases、TOP 1、LTRIM/RTRIM、predicate、ORDER 與原參數 Trim 保留。GetEducationSystem 在同一 connection 內 code-first，blank code 跳過、missing／blank key 才 name fallback；有效 code 不查 name。原成功 DTO trim、NotFound／Unavailable row／field、OOM 不吞，仍由 resolver 承接。Master 保留原 ACTIVE='Y'、TOP 1 ORDER；未引進不同報表的 duplicate-period 拒絕政策。

三 public report-only ValueParser 檔已移除，數值／文字／provenance methods 收到 Apply-private。已獨立對比原 private 搬移 method bodies：Participation 八個、College 七個保持原 body；Cooperation 五個僅 ParseCount 的 approved upper bound 改動。College GeneratedRegex 仍原 `\s+`／CultureInvariant，由 sealed partial Apply 擁有。HeaderMapBuilder 留在 Reader／Validate 的共享 structural recognition／aliases，未承接數值、lookup 或 target 能力，保留原因已明示；不存在 blanket static/public 禁令。

## 明示 behavior／infra amendments

Cooperation 原非負 decimal 先 truncate，再檢查 truncated value≤Int32Max；2147483647.999 可轉 Max，超界回原來源 row／field InvalidCount，負值／格式／error order 保留。沒有在 Shape 或 Prepare 補 numeric guards。

College 只有 DepartmentName、DegreeChineseName、DegreeEnglishName 三個明示 `.Normalize(FormKC)` 呼叫，位於原 required trim 或 dash 後的 Apply construction；CollegeName、DepartmentId、DepartmentGroup、shortname 沿原方法，沒有修改共同 helper 擴大正規化。原 required cells／school／system lookup／male-female parse 次序不變。這是 baseline 已證明 codepage loss 的 accepted change，後续 oracle 只能逐欄允許三項 NFKC，不能整個 plan 正規化掩蓋差異。

三 SQL persistence diff 僅 `checked(row.RptSeq + rptSeqOffset)`；獨立還原此字串後，各 adapter 與 HEAD 完全相同。原 MAX SQL、SEQ_RPT allocation（僅原兩報表）、transaction、DataTable materialization-before-Bulk、單次 Commit 不變。College 原無 sequence allocation，必須在後续 acceptance 保持 SEQ=0。Late overflow 在完整 DataTable 建立前停止，不能有任何 Bulk／Commit。

Infra model 僅 Participation ISCED_ID 改 string?、College DEGREE_CHINESE_NAME／DEGREE_ENGLISH_NAME 改 string?，符合原 nullable DDL／DataTable；business Row 的 required／dash／counts 不變。DataTable／DDL 無本批 runtime 修改。

## 驗證狀態與限制

Canonical compiled-red.json 明載成功編譯 48 件：25 assertion failures／23 controls。首輪 fixture 缺欄、CS0131、提前 fill 後還原 13 owned paths、TRX 被 rsync 清除等 incidents 已透明記錄；原 HEAD source 在隔離 mirror 重跑，保留 unit46 與 functional2 的有效 red，沒有把編譯失敗充當 red。主 agent 報告 filled focused unit91 PASS，functional 首輪唯一 trace assertion 將一個既有雙 school fixture 誤設單 school，修正預期為 2／2→2／8，不需改 runtime；完整 suite 尚未完成。

本 review 未重跑 source／DB acceptance；必須另行完成六來源 raw／normalized lexical matrix、ordered wholeplan（College 僅三 name NFKC 差異）、19／14／19 欄 canonical DDL／DataTable／model／DB exact parity、兩輪 keys／MAX／SEQ、actual Bulk failure joint rollback、reference miss fail-stop與 schema/null controls。正式 reference acceptance 維持 NOT_RUN，使用者授權 source-derived fixture 不能升格正式 reference PASS。其餘 19 pipelines 仍 open；只有本批三條全部 final closeout 後才為 16。
