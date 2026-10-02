# FinancialSituation schema／MT01

基線5a6a1592b。使用者要求修正schema與MT01並追查migration差異。舊FrmAccountingFinancialSituation.Execute先完整建立單一insertDataTable才bulk（約209–240行），沒有新CLI的update/LOG混合路徑；其Data()也沒有length/nullability設定。故MT01為新混合路徑缺口，schema是migration未完成的DB對齊要求，不宣稱舊程式已有全部防護。保留已核准ACTIVE=N／school-group upsert，不退回舊ACTIVE=T insert-only。

根因→契約→測試：DataTable未約束／AUDIT_RANGE可空→persistence2.1完整17/18欄metadata及model→M01 schema與超長/null邊界；先insert再建log→全部insert/log/update materialize後才第一個bulk→M02晚列log失敗零bulk；update文字未先檢查→結果update model先驗證→M03更新超長零bulk；缺混合交易實證→M04真SQL混合成功及M05在第一次update完成後故障，完整main/log/SEQ回滾。

設計：既有Commit adapter內建立三份DataTable（insert、old log、new update），update使用main model且完整檢查。完成後依原insert→log→update順序寫入；全部在既有transaction，SEQ也在同transaction。私有ToUpdateDataModel純映射；ExecuteUpdate消費已驗證model，既有serial+1與original serial match不變。不新增public入口／shared helper。字串長度宣告對齊documented ERD，SQL varchar實際byte容量仍由SQL最終強制，不宣稱DataColumn字元計數等於所有encoding bytes。

QA packet：M01主/LOG全部欄序型別length/nullable與model annotation，比對允許null僅FACTOR/RESULT/COMMENT；邊界長度exact通過、+1失敗、AUDIT_RANGE null失敗。M02混合new與old，第二個old日期超長，零bulk/commit；M03incoming update RESULT超長，零bulk/commit。M04真SQL新school與兩個既有列混合成功，完整main/log/SEQ與serial核。M05同fixture在第一個update成功後第二個update失敗，要求全部三種寫入及配號rollback，故障只在test context注入，runtime不新增fault seam。

Guardrails：header/totals/companion skip（不改來源與Shape）；identifier/text apply（精確文字保留、不截斷）；run-dir apply（14341固定DB/明示override）。來源三profile沿normalized XLSX，另新materialization phase留證，兩輪間不reset。schema/refs沿既有documented ERD和snapshot，不改正式庫、不push。freshRoslyn與獨立架構gate先於fullgreen/來源重播。

獨立contract/QA條件已採納：update模型另攜原Serial供WHERE，不由newSerial-1反推；update-only不配key與未變欄值完整保持。M04為1new+2old、incoming第一列文字更新，LOG完整舊值。M05在真SQL已完成insert/log及一次UPDATE後故障並核全state。三個nullable欄需null正例，AUDIT_RANGE null真拒絕而非僅annotation。既有serial Int32 overflow不在本次範圍，另列風險不宣稱所有容量已防護。

## 驗證與效益

6項新增unit compiled red全部預期失敗後實作。獨立postfill架構PASS後才fullgreen／replay；fresh Roslyn前後0診斷、266 bindings不变，方法4652→4653（私有純映射），calls16598→16605。CLI build零diagnostics；.NET1722通過0失敗9略過，Python245通過；其他四張8SQL rollback與formal lookup未提供連線而略過，本張D01／M04／M05實跑通過。

M04於Commit邊界檢查完整真SQL交易，最後回滾fixture，不作durable mixed-commit主張。M05兩bulk與第一次update完成後第二次失敗，原main／LOG／SEQ全快照復原且交易內trigger消失。三來源materialization phase各兩輪durable提交成功：22／21／100；LOG全欄舊值、serial、key、SEQ、numeric sums、JSON及target ERD檢查通過，既有before/after/date-fix artifact保留。

七維效益審查：正確性（schema與all-materialize-first）；可靠性（真SQL joint rollback）；可維護性（兩table builder明確約束，不新增shared abstraction）；可測試性（compiled red、真SQL故障在test context）；相容性（ACTIVE=N、school-group、原serial WHERE、文字不截斷及JSON保持）；安全性（僅固定localhost14341，正式庫零存取、不推送）；效能（多一份update DataTable／O(n)記憶體，未作吞吐提升宣稱）。字元／SQLbyte限制與unchecked serial上限保留風險，非本批擴修。

獨立最終review：`related_ratio_sop_review` 技術QA／code／七維效益 PASS，直接核TRX共1722 passed，D01／M04／M05均Passed、9skip未冒認；無阻擋runtime提交finding。治理收尾仍須實際commit及同lineage worklog／handoff，不以本review代替。既有dirty均排除。repository未設定core.hooksPath且預設pre-commit不存在；staged diff whitespace檢查通過，建置與測試另已執行。
