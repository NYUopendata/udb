# Review process／SOP trace

Version: 0.1.0；2026-10-01；final code／parity review PASS，P2已修正复審關閉。

Contract review：先鎖定來源113/1、mapping、signed Int32逐欄fallback、male-major、mixed-period拒絕；第二agent指出numeric failure／mixed-period／order缺少機器可讀規則，已補到YAML與tests。
QA planner review：closeout_review確認20個初次red cases足以填充；要求green前加equivalent semester、unknown empty/trim、university/query exception、單次commit／failure零commit／跨次sequence，已補26unit+3integration+4functional及full two-run DB oracle。
流程修正：首次CHANGELOG、guard逐條projection及完整green順序不符合SOP；暫存填充，补齊contract versioning／guard／review紀錄，三個核心stage回到空實作。2026-10-01第二次red：26 failed、0 passed、0 skipped，因未填充業務而失敗；再回填核准實作，重新Roslyn後才進入final full green。不是忽略第一次流程偏差。
架構review：Roslyn真實MSBuild／reference語意Compilation 0 errors；七stage泛型接線、入口delegation、Shape owns expansion、QueryService port、無cross-role business helper。boundary Pure/Effect和演化限制詳見architecture.md。存在33 definitions不代表其他32slice已做職責补審。
Acceptance review：真實原始303→normalized303→JSON606→MSSQL606，两次DB1212；sourceCTotal606checks、grouped10buckets、numeric與full16columnordered parity；JSON前後DB不變。schema DDL/DB/DataTable/model一致。
Conditional guards詳見reverse-and-gates.md；没有新的跨slice guard需求，mixed-period reject為本contract scope decision。Environment已有COE：Linux net48 hook MSB4019與repo private localsettings隔離問題，沿用原documented處置，未聲稱remoteCI或全legacy solution通過。

擴大Python基線64cases揭露一個既有test stale import：test_render_accounting_schema_from_erd.py仍從DockerCLI wrapper找SchoolRow／render_sql，但SSOT已搬到tools/acceptance_db/university_seed.py。修正test載入canonical module（全部原assert保留），沒有增加wrapper helper／fallback入口或略過測試，64cases重跑。

Final review提出P2：QueryService新加ORDER BY RPT_MST_KEY與Public.GetRptMstKey無排序不等價；SYS_RPT_MST無period/ACTIVE唯一constraint。已移除新增排序並补Roslyn slice guard，保留未排序first-row語意，不引入key選擇政策；回到architecture→green→完整data oracle重跑後再final review。

Final verdict：closeout_review PASS，無剩餘阻擋finding；修正後再做Roslyn／CLI594／two-runfulloracle均通過。Python64、build通過；本輪precommitSQL/secret PASS，legacy root MSB4019／invalidDLL限制與處置記錄COE。
