# 校10／11行為測試證據

歷史RED欠完整stub、build/discovery與原始log，維持historical_sequence_gap。本轮不回填歷史test-first；在隔離copy使用原四個tests與可編譯boundary stub重建，最終52/52 assertion RED、無skip、build/discovery exit0、test exit1。首輪50RED/2Equivalent_semesters控制pass已保存在remediation-initial-controls；改Rules空collection stub後52/52有效RED，沒有改原assertions。最終證據僅remediation-valid-red及其review，exploratory remediation-red不作最終。

新增行為.NET22/22 assertion RED（SQLguard20、MOE pipeline/CLI2）與normalizer Python12/12 assertion RED（3profile、5shape拒絕、4path保護），均build/discovery成功，保精確command、exit、完整raw logs、source snapshot/SHA及逐case TRX/JUnit。Root B核可後fill。

現行實作原52與新22均GREEN，記remediation_red_green而非原test-first。RoleTests只接schema/readiness mock及排版，原assertions保留。新normalizer12GREEN；tool-layout列舉缺新檔首次fullsuite425pass/1fail，更新inventory後426pass。此failure不是runtime行為RED。

C完整.NET2195pass/1既有skip、5個unique TRX；Python426主tests+28subtests（JUnit454case、0failure/skip）；新增runner後layout4pass。真Roslyn33types/7bindings/304calls/0errors；鎖定Expected未因Observed更改。完整證據於本group evidence封存，原暫存/tmp/udb-school1011-evidence。
