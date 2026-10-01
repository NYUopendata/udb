# STUDB 在學生統計 role design／QA review

Verdict：**Design／QA PASS；0 unresolved findings**。方案可由既有七階段承接，允許接續正式 compiled assertion red；尚未批准填充後架構或 final acceptance。

1. Bootstrap readiness 明載 `NOW_VALUE > MAX(RPT_SEQ)`（至少 MAX+1）；第一個新 RPT_SEQ 等於匯入前 NOW_VALUE。不在 runtime 做 MAX repair。
2. 加入目前已接受流程的錯誤優先序 control：missing university 與 bad count 同時出現，仍回 UniversityKeyNotFound；lookup 保持先於 TypeDescriptor conversion。

兩項已獨立 focused 複核關閉：contract `role_amendment.bootstrap_readiness` 與 QA 精確明載前置條件；新增 `Missing_university_precedes_bad_count_as_original_lookup_first_policy` 同時放入 bad count／空 university，驗證 UniversityKeyNotFound、UniversityId、row7 與 lookup 一次。Runtime 尚未填充，未把 control 當作新增業務政策。

已核對 contract 0.2／narrative／QA、草稿 role assertions、原 stages／SQL adapter／唯讀 university query、legacy Create／Batch／domain 與既有 converter／two-school tests。原 ProgramCount 單欄改 SourceHeader，Rules 保來源八種 literal count，Shape 才映射固定八 code／school-major 展列與目標容量，沒有假 DTO copy、額外 degree lookup 或 helper engine。Positive typed Year 歸 Rules 首 private；CLI 已批准 positive input 文法維持。原 quotes→whitespace、signed／hex、optional missing／blank=0、零列不過濾、HaveData=Y、原 transaction 保留；原 key 減一需先寬型別再 checked/nonnegative，全 DataTable 在 Bulk 前完成。

獨立重跑 before oracle 與四個 Python adversarial cases：PASS。來源 147×12 lexical／唯一校碼 header rename／Year114／固定八 code、全 JSON1176、兩輪 DB2352 全13欄、canonical DDL／model／DataTable／probe、八 buckets、1062 zero rows、SEQ2352 通過。Oracle 明示只處理 pinned source token grammar；quote／hex 相容性由 C# stage tests 驗證，未宣稱 Python oracle 取代 TypeDescriptor。

限制：正式 school reference NOT_RUN；149 校為 source-derived。固定學制不需要 HEIP／GIVE_GEGREE 或模擬學位。尚未簽填充後架構或 final acceptance，正式 red 須成功編譯並以 assertion failure 證明。

證據：`src/cli/docs/student/report-migration/stage-role-audit-2026-10-01/studb-student/` 與 `/tmp/student-studb-student-role-20261002`。
