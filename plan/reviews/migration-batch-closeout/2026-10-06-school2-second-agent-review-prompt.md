# 校2 fixed physicalProjection 審查

唯一 writer：school_normalization；第二位 reviewer：root。範圍為校2共用 Python/JSON mapping、固定13欄CLI、schema、對应測試及原件驗收文件。

核對原件113第三次高教11,496與技專7,061列；source-facts為來源選取，business contract0.2與既有Legacy為業務authority。Expected必須獨立從原始Excel讀取，不引用normalizer/mapping轉換結果。

審查項目：完整實際RED與snapshot SHA、固定欄位presence/value/原順序、missing/empty/nullable/decimal及學制last wins、所有原始格完整disposition、排除原列仍計source count、lookup前拒絕違約、全部JSON/SQL欄位、兩輪無reset、兩次bulk失敗rollback/retry、既存資料/SEQ/identity/reference、全suite與fresh Roslyn、封存無settings。

預修正acceptance是歷史過程，最終驗收使用acceptance-final、從111,343既存列起算。已知限制：正式schema/reference未驗證；原有隔離庫為syntheticreference及identityoverlay；舊程式業務語意不改。
