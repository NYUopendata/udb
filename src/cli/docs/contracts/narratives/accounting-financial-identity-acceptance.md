# FinancialSituation identity 驗收

版本1.0.2，2026-10-06。對應 accounting-financial-identity-acceptance.contract.yaml；本版校正學校參照敘述，對齊已核准的 shared.university_lookup 3.0.0，不變更 runtime。

永久驗收器依正規化 Excel 及匯入前完整快照（main、log、sequence）獨立推導 insert／update 混合結果；不從匯入後資料回推預期。快照必須在匯入前建立並由呼叫者保留來源與hash，不可使用匯入後查詢替代。
YEAR＋UNIVERSITY_KEY 群組遇 ACTIVE=N 舊列時，保留所有舊列業務欄與主表identity，只變serial、RESULT、COMMENT、TRX_DATE；新文字來自incoming群組第一列。LOG保存每個舊列原始內容與舊TRX_DATE。沒有舊列的群組才分配SYS_SEQ與主表identity。

主表identity與SYS_SEQ互相獨立；LOG明示copy或identity模式。既有QueryService未保證組內排序，因此新LOG identity核對獨立集合，快照按業務key／serial核對，不強加identity與key的未定義配對。既有LOG則完整保留identity及每欄。
新稽核日期核對合法格式、單次匯入一致及LOG_DATE與更新主表日期一致；舊日期逐字保留。NULL與空字串不混同。主表／LOG皆比較全欄、筆數與numeric sums。

CLI v3明確要求server、database、before快照、main identity第一值／正增量及LOG模式；identity LOG另需第一值／正增量。替換舊v2的insert/update及serial推測參數，不保留第二套錯誤oracle。連線只讀；憑證由環境提供。純source展開仍放在oracles，使用者選定sheet，無task路徑或驗收DB依賴。

Sheet優先精確名稱，否則使用唯一trimmed名稱；DATA_SOURCE沿ReportDataSource檔名規則，unknown為N/A，不硬編碼ACCOUNTING。學校參照區分不存在的fixture缺口與存在但因inactive／old而無合格來源master者；後者沿既有空key預期並在輸出excludedSourceMasters列明，不修改runtime政策。

學校條件依 [shared.university_lookup 3.0.0](../shared-university-lookup.contract.yaml)，與 DapperUniversityQueryService 一致：保留既有四字元代碼匹配、ACTIVE=Y、IS_OLD 為 NULL 或非 Y；不查 MTL 或要求 CURRENT。Closed、Reorganized 或無 state 的合格來源仍回傳來源 master key，不映射至後繼學校。依學校代碼、key、名稱去除重複候選；同代碼不同 key 或同 key 不同名稱仍為歧義，比較依 SQL Server collation。Case-owned SQL 資料庫固定 Chinese_Taiwan_Stroke_CI_AS，避免繼承主機 collation 而改變 varchar 與比較語意。

SQL長期測試使用case-owned唯一資料庫，主表IDENTITY(101,3)，LOG分copy與IDENTITY(1001,7)兩組假設。晚期update failure須main／LOG／SYS_SEQ一起回滾，後續retry容許identity缺號，但不允許業務key遺失。所有offline identity是假設，不是正式metadata；本批不改CLI runtime、學校查詢或業務規則。
