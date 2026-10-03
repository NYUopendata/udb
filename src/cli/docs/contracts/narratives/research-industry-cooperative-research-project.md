# 研1 各類計畫經費匯入

版本1.2.0；設計核准、實作未完成。完整設計與QA：[review packet](../../research/report-migration/research-1-design-review.md)。機器定義：[contract](../research-industry-cooperative-research-project.contract.yaml)。

1.2修訂：root核准既有--manifest為必要來源binding；ReadSource先驗manifest、原始sourcePath/sourceSha256及目前outputSha256，再lookup。來源分類僅用manifest原始完整path，因此父目錄來源token亦保留；不從normalizedprefix捏造分類。原檔不可讀必須fail，目前未授權portable artifact fallback。

1.1修訂：ReadSource在讀取與必要header防護後，經shared QueryService materialize readonly lookup snapshot；Rules純粹消費snapshot。Root在填充前核准query提早與lookup錯誤可能先於numeric錯誤的架構差異，不宣稱legacy異常順序等價；下方v1.0的Rules lookup敘述由本條取代。

一來源列十二具名metrics，在Rules完成解析與school lookup，由Shape展開十二桶；總經費T/N也實際寫入。負數保留，decimal依CurrentCulture解析千分位、括號、leading sign，AwayFromZero至整數，不接受空numeric或exponent。Legacy DataFormatter僅宣告未使用，實際cell.ToString後Trim；年度字串送SQL int，空字串為0，其餘需signed Int32。第一個實體all-blank row終止，文字空白不等於CellType.Blank，不靜默跳过含文字的壞資料。

來源分類為三個獨立if：高教HEDB、技專TVEDB、統計處STAT，後匹配覆蓋前者，皆未匹配為空字串。Normalization固定前綴由各source profile鎖定，須保留原來源的分類，不把未知檔名加上高教前綴冒充來源。

學校使用既有current／active／non-old shared QueryService；這是既有使用者授權相對legacy unfiltered GetUniversity的刻意差異。missing仍寫'-'，歧義不first-wins。正式reference未核實，驗收使用明示simulated keys，不能升格formal。

DB identity與SEQ_RPT業務key分離。ERD未記identity，legacy INSERT省略RPT_SEQ，只能明示離線overlay；正式metadata仍待核實。JSON與MSSQL是同一report port的兩個provider；SQL所有配號與bulk同交易。假設不等於正式環境驗收。
