# 校10／11 修訂 C 覆核

## 核准實作

四 profiles manifest 驗原件／正規化路徑及 SHA，period 明示並逐列比對；正規化只欄名與缺欄預設，保留系所／學制及原列。Apply 排除 database A，official profile 遇非 A 拒絕，canonical D alias 後依 sector／period／resolved school／kind 穩定聚合，Shape male-major。COUNT checked Int32、money decimal，單格仍沿用 Int32 fallback 0。SQL 維持共享 allocator；identity 與業務 key readiness 分開，精確唯一約束、CP950 byte／roundtrip、decimal precision guard，單交易拒絕重複。JSON 新建輸出不覆蓋。

## 舊測試調整

| 檔案 | 調整 | 原因與保留 |
| --- | --- | --- |
| SirdAssistancesForStudentSchemaGuardTests.cs | MOE fixture 改 HEDB；metadata 改 identity＋CodePage＋唯一約束；MAX(RPT_SEQ) 換 ASSISTANCES_KEY，now=10/max=10 不再拒絕案例改 max=11 | 正式 identity 與 SEQ 無關；保留八項 schema mismatch、SEQ 缺值／終端／容量、配置個數、preview guards 全部 assertions |
| SirdAssistancesForStudentRoleTests.cs | 校內住宿優惠期望 D；超 byte 長度改明確 AccountingImportException | 已核 kind alias 與 persistence fail-fast；原序號溢位、單格預設、male-major、期別案例全部保留 |
| SirdAssistancesForStudentTests.cs | 校內住宿優惠單一 theory 預期改 D | 其他 legacy kind、raw unknown、numeric 與錯誤優先序 assertions 保留 |
| SirdAssistancesForStudentMoeCommandTests.cs | MOE 從允許改為先拒絕 InvalidDataSource | 防止錯 sector 進入參照／寫入 |
| SirdAssistancesForStudentMoeTests.cs | MOE 全流程成功改為失敗且 persistence 未呼叫 | 新 HEDB／TVEDB＋profiles 才是目前契約；原金額預設由新 normalizer 及四 profile 驗收覆蓋 |
| test_normalize_sird_assistances_for_student.py | 舊三 profile 成功 case 移除退休 MOE；保留兩個歷史 profile 的 byte preservation | 新 test_assistances_correction.py 有 MOE actionable rejection 與四 current profiles 及安全檢查；舊 v1 manifest 標 historicalOnly，無法作 SQL current profile provenance |

原測試與 fixture 皆在 baseline-snapshot／locked-red snapshot 保留；新 B assertions 未弱化。首次組建無 NPOI 的 fixture 問題已明列 Behavior RED 文件。
