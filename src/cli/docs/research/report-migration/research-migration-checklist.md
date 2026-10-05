# 研究類表冊遷移盤點

進度權威為 [research-migration-checklist.yaml](research-migration-checklist.yaml)。來源索引為 [source-inventory.json](source-inventory.json)，逐檔保留相對路徑、SHA-256、工作表尺寸及首列，原檔未修改。基底為 `00bbda94f3c83bd6f77f4770cbfe08fec296f20f`，分支 `refactor/research`。

## 盤點結果

統一 registry 有 **7 個暫定表冊身分、17 個提供單位／表冊關係**；不是 17 張獨立表冊。檔案盤點有 134 份可讀 XLSX、131 個不同 SHA-256，其中 108 份具研1至研7檔名、26 份彙總 workbook。尺寸是 worksheet metadata，不等於核實的有效資料列數；首列也不一定是完整 header block。

| 順序 | 表冊 | 個別檔案數 | Legacy / target | 現況 |
| --- | --- | ---: | --- | --- |
| 1 | 研1 各類計畫經費 | 20 | FrmSirdIndustryCooperativeResearchProject / SIRD_INDUSTRY_COOPERATIVE_RESEARCH_PROJECT | v1.2 實作／green／三来源離線SQL驗收通過；最終review通過，本地已commit |
| 2 | 研2 產學合作計畫經費 | 1 | 同表 derived view 候選 | 唯一具名檔標示已刪除；不可直接獨立建 importer |
| 3 | 研3 專利、新品種、授權 | 17（選定2） | FrmSirdResearchAuthorization / SIRD_RESEARCH_AUTHORIZATION_STATISTICS | OFFLINE_ACCEPTED_FORMAL_NOT_VERIFIED |
| 4 | 研4 智慧財產權運用金額 | 18 | FrmSirdIntellectualProperty / SIRD_INTELLECTUAL_PROPERTY_STATISTICS | v1.1兩份契約來源離線驗收通過；七階段／警告／雙輪／rollback完成，本批提交，正式參照未驗證，非18份全覆蓋 |
| 5 | 研5 教師學術研究資助 | 21（18 raw＋3輔助） | FrmSirdTeacherResearchSponsor / SIRD_TEACHER_RESEARCH_SPONSOR | v1.1兩份113第三次來源離線驗收完成；七階段、20欄雙輪、rollback/retry通過，未commit；正式schema/reference未驗證 |
| 6 | 研6 衍生企業 | 17 | FrmSirdSpinOutAndCooperativeInfo / info + employees，category 1 | CLI_PENDING |
| 7 | 研7 合作企業新事業部門 | 14 | 同主明細表，category 2 | CLI_PENDING |

研1／研2有高教、技專、技職司及教育部已刪除標記等不同 profile；其餘保持高教／技專來源分立，不能因 table 相同便混作同一次匯入。其他 legacy Research 目錄中的教師活動、交流、研討會等入口尚未綁定這七個 registry identity；不因這次清單未列就宣稱已排除或完成。

## 第一張：研1

Legacy form、file mapping、domain `ResearchProject` 與 plan-work 高教／技專 SQL 均指向同一 raw table。四個識別欄為年度、學校代碼、學校名稱、代表單位，另有十二個金額欄；一來源列固定展開十二列，包括實際持久化的全校總經費 T/N。

11410 高教第一次為 15 欄、缺代表單位；第二次與第三次為 16 欄，各 85 資料列，內容不相同。技專第三次為 16 欄、74 資料列。可先使用符合既有 mapping 的三份獨立 profile 驗收；這是測試語料選擇，不是認定某次為正式最終版本。不得補造舊版缺失代表單位。

| 候選 profile | SHA-256 |
| --- | --- |
| HEDB 113／11410 第二次 | c8c59088c52a42e74c0e35b4c97e0f64e43f72817b9581e8ebdf335f47dc1641 |
| HEDB 113／11410 第三次 | 1d18d13b1c4db67a38e49d983b0a6c04a5720247e60293e5a55734f0fc352347 |
| TVEDB 113／11410 第三次 | d02aa7833bf46d9cfd8e7d3a085c149be360b4bc63ed84af5501dc8239cedf31 |

詳細規則、guardrail、root-cause matrix 與 QA 見 [research-1-design-review.md](research-1-design-review.md)。已完成 contract／QA、Red、runtime、fresh Roslyn 與 root 附條件架構審查；完整 green 為 .NET 1,597 passed／1 formal-reference skipped、Python 245 passed、CLI build 0 diagnostics。三來源逐格／JSON15欄／隔離SQL雙輪／rollback＋retry通過，見 [research-1-acceptance.md](research-1-acceptance.md)。正式參照 NOT_RUN；最終review通過、實作commit e8ceb3f7453be605b832f9e363533f671a05bc6b、worklog/handoff已更新；僅研1完成，不宣告整類migration完成。

## SOP 與環境界線

本 worktree 為 SOP 1.19.0；另已讀會計分支 1.20.0，採其 identity 修正守則：RPT_SEQ 若為 DB identity，應由 DB 產生，不得從 SYS_SEQ 業務 key 反算。現有 ERD DDL 未列 IDENTITY，須在 schema gate 列出離線 overlay 假設，不冒稱正式 metadata。沒有把會計分支 merge 或 cherry-pick 進來。

三類工作共用主機，研究驗收必須使用專屬 DB／輸出，建立前先協調。歷史 SQL 含 DELETE／UPDATE，仅作唯讀證據，未執行。來源 `/home/cys/external/plan-work` 唯讀；`.venv` 與 `~$` 鎖檔排除。

## 最新研6進度（2026-10-05）

上表研6的先前CLI_PENDING由本節及YAML研6entry更新：Contract1.0.0完整鎖版、骨架有效RED、Expected/Observed與root架構審查、全17來源596列／輪離線驗收皆完成。模擬完整cohort每輪另補371列，主967／從3868；兩輪不重設、從表真CHECK失敗使兩表rollback、retry通過，最終主2011／從8041。正式schema/reference未驗證；本輪尚待root scoped commit，未push。詳見[研6驗收](spin-out/acceptance.md)、[root獨立複核](spin-out/root-acceptance-review.md)、[交接](spin-out/handoff.md)。其餘表冊原狀態／未決項保留。

## 最新研7進度（2026-10-05）

研7全部14來源離線migration完成，root四gate獨立PASS；新cooperative command、共用同表persistence、category2/investment0，.NET1826PASS/1formalSKIP、Python406PASS。每輪320来源+261模擬補零＝581主/2324從，兩輪不reset及child真rollback/retry通過，最終1239/4953。正式schema/reference未驗；待root scoped commit，禁止push。

[研7驗收](cooperative/acceptance.md)、[root獨立複核](cooperative/root-acceptance-review.md)、[交接](cooperative/handoff.md)。先前其他表冊狀態與未決項保持。

## 最新研3進度（2026-10-05）

研3選定11410最新第三次兩來源，資料年度113，離線migration完成。Contract1.0.1／七階段／新research-authorization CLI；InvalidCount整批拒絕且公開原file/row/column/raw，原numeric精度不round。最新Observed為research-authorization/observed-graph-amended2.json，原numeric→normalizedtext僅同raw承載，其他歷史/failed圖保留。

.NET1918PASS／1既有formal SKIP、Python435PASS；每輪123來源→861列，兩輪不reset、五schema／三sequence／十InvalidCount真CLI負向與bulk rollback/retry通過，最終2150列/SEQ2150。正式schema NOT_VERIFIED、reference NOT_RUN，113 SIM校與identity(101,3)/CP950僅offline。root獨立原XML／live SQL／negative／rollback／20lock審查PASS，待scoped commit，不push。

[研3驗收](research-authorization/acceptance.md)、[交接](research-authorization/handoff.md)、[修訂](research-authorization/amendment.md)。研2及其他既有dirty保持；研7已提交不改。
