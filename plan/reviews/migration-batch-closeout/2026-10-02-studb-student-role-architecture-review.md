# STUDB 在學生統計 architecture／tool gate

Verdict：**PASS；0 findings**。本次只讀實作與工具 gate，允許接續 fullgreen／after acceptance；尚未簽 final acceptance，未操作 DB。

- 實際 diff 僅兩個 CLI runtime 檔與原 contracts 的 ProgramCount 單欄。Rules 首先呼叫 private Year invariant，保原 lookup-before-TypeDescriptor、optional count header／cell／blank=0、quote→whitespace、signed／hex；每校保八個 source literal header/count，未提前編 target code。Shape 真正固定映射 D/MR/MT/4R/4T/2R/2T/5、school-major 展八列、保零與 signed count，並持有三個 target 長度 guard。Unknown typed program 的 private guard不影響 Rules 固定八種來源；無新公共 helper、DTO copy、degree lookup 或 engine。
- Prepare 保原 technical defaults／keys／單 plan；SQL adapter private wide Int64 key−1 後 checked Int32／nonnegative，原 business hex key不變。完整 DataTable.Create 枚舉成功後才呼叫 Bulk，原同 transaction allocation／commit保持。原 query SQL／DTO／CLI positive-year input grammar、Seed 編排、DDL／DataTable／accounting control未修改。
- Fresh raw SHA 與 role facts一致；三 project semantic compilation 0 errors、diagnostics空，全37 pipelines／259 bindings（學生26／182、會計11／77）。本 slice 七 roles 實際 call/construction 與程式互核：lookup僅Effect Rules，Shape／Prepare 無 query或parser、公用業務 helper空。Canonical scoped單節點與完整 role facts exact；四個既有合法 identity wrappers保持。
- 正式 TRX 獨立核25 successfully compiled cases、19 Assert.* failures／6 controls。聚焦 Unit50／Integration5／Functional4 PASS之證據；新 integration 檢查 typed Year 零lookup／persistence、晚列 Shape 容量失敗無 Prepare／Commit。必要 build 62既有 warnings／0 errors，不宣稱此階段0 warnings。
- Before oracle／四個 Python adversarial 已於 design 獨立 PASS，本 gate 不重跑完整 before。工具仍固定來源 grammar／原 lexical pins、全13欄、canonical DDL與 mandatory model／DataTable probe；TypeDescriptor 更廣 grammar 由 C# controls覆蓋。

限制：fullsuite與 after DB／實際 rollback 尚待執行；正式 school reference **NOT_RUN**，149校source-derived，固定八code不需要 HEIP／GIVE_GEGREE。不得據此升格全學生完成。

證據：`src/cli/docs/student/report-migration/stage-role-audit-2026-10-01/studb-student/`，`/tmp/student-studb-student-role-20261002/{after-execution-raw.json,after-role-facts.json,formal-red.trx}`。
