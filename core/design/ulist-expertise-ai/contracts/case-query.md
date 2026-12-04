# 案件查詢契約 v1（W06b2）

依 D01、D02、D06、D11 與 AC02／AC05。僅 SELECT，單一 Serializable 讀取交易；不新增 ledger、不讀人工答案、不回填 QC。傳入部署設定及規則，回傳可交給 RUN store 的完整 PreparedReview。

- 年度、section、來源、批次及 expected-count 先驗格式；批次以 ordinal 去重。每個批次須存在且年度／section 完全符合；批次內部 SEMESTER 不作篩選或相等條件，不新增學期要求。依年度解析 SYS_B_PERIOD，必須恰一筆；同年度不同學期或跨年度重複同鍵也拒絕。
- 以既有 ULIST_IMPORT_ROW_MAP 證實批次的 provider；只接受 HEDB／TVEDB，指定來源須在每個批次有映射證據。可含雙來源的批次依明示來源選案件；缺少來源證據拒絕，不從學校類型或目前 selection 猜批次。零案件仍須通過批次、來源及期間驗證。
- 候選為 ACTIVE=Y、CHECK_STATUS=N，且 QC.IMPORT_BATCH_ID 為指定批次，或其批次為 NULL 且來源表／教師鍵有指定批次映射。已知批次優先；其他已知批次的 QC 不混入。
- 每案必須唯一對應其來源表／教師鍵的 ROW_MAP。已知批次只使用該批次映射；歷史來源表未知但教師鍵碰到指定批次時，明確拒絕，不因無法關聯而消失。歷史 NULL 必須在全部批次中唯一，不能只在 requested 子集合中假裝唯一。SOURCE_ROW_ID 已知時須與映射相同，未知不回填。來源列 ID 保存到快照。
- 僅接受 SYS_B_TEACHER／SYS_B_TEACHER_WRONG 及各自正確 KEY_COLUMN；缺失、錯誤來源、重複關聯、QC／教師／學校期間不符皆拒絕。教師與學校主鍵不是邏輯鍵單欄唯一，不能用 TOP、DISTINCT 或 COALESCE 蓋過歧義。
- 正常教師 IMPORT_TYPE 必須符合 section；WRONG 無該欄，以已核對的 batch section 證明。provider 與學校類型須相符（HEDB: Reg/Rel/Air；TVEDB: Tech）。不以教師／學校 ACTIVE 過濾掉 QC 已指向的資料。
- 保留去年／今年完整原文與空白、姓名與來源識別供本地遮蔽；缺失原文拒絕，不補空字串。同教師多個 QC 保留為不同案件，expected-count 以 QC 案件數核對。選定 provider 以外的合法案件可排除，不可排除來源尚未確定的案件。
- 快照 scope 增加內部 resolvedPeriodKey／resolvedSemester，零案件也凍結解析結果；不是新增 CLI 參數。ReviewCase 的 sourceRowId 為可空相容欄，舊快照省略時維持舊 hash；SQL 新查詢必須保存已證實值。

本查詢API只產快照；產品 prepare 須使用 [W06b3原子整合](atomic-prepare.md)，不可先結束查詢交易再另開保存交易。CLI接線與網站相容驗收另驗。
