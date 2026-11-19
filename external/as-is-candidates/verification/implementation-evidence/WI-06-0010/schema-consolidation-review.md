# 新增側表必要性盤點（WI-06，候選設計）

## 判斷基礎

- 目前隔離庫回到已提交 v5：29 張舊表與 10 張 `verification_ext` 表。盤點範圍另含尚未提交、已回復的 v6／v7 兩張適用集合表，合計檢視 12 張。`SchemaMigration` 是升版帳本，不是業務表。側表尚未接現行 HTTP `IPreUploadCheckRepository`，不能以「已建表」當作業務必要性的證據。
- 以已確認的第一階段學校檢核、局部重驗、可撤回與重傳核章、期程、稽核／冪等為判準；舊表資料仍為主資料。`QA_OPENDATA_STAT_AUDIT_FORM` 的現行唯讀快照記錄 2 組有效鍵重複（`read-only/snapshot.json`，`active_key_duplicates`），因此不能直接以 `(PERIOD_KEY, SECTION, FORM_KEY)` 當作唯一作業識別。
- 使用者指定新增表／欄位採 UDB 大寫底線命名，跨表以 UK 與同交易應用驗證關聯，不使用實體 FK。v7 試作有 21 條側表 FK；回復到 v5 後仍有 15 條，皆與裁定不符。v6／v7 只是已回復的隔離候選，不能升格成正式設計。
- 2026-11-19 對現行庫只做聚合 SELECT：`SBRD_UNIVERSITY_MTL` 196 校、`UNIVERSITY_KEY` 196 個不同值，轉小寫後仍 196 個；不合法 API 字元、前後連字號均 0，長度皆 12。`SYS_B_PERIOD` 35 列、35 個不同 `PERIOD_KEY`，但單欄未受 UK 保證；FORM 886 列，`RPT_SEQ` 均不同。此查證沒有輸出任何學校代碼或個資，沒有寫入資料庫。

## 逐表審查

| 盤點側表（含已回復試作） | 是否缺它就無法達成功能 | 收斂建議 | 具體依據／刪除風險 |
| --- | --- | --- | --- |
| `SchemaMigration`（4 欄） | 業務功能否；可回復升版需要 | 保留為基礎設施帳本，不列業務表數 | 記腳本與 schema 雜湊，防止重複或錯序套用。 |
| `PeriodBinding`（5 欄） | 否 | **移除候選**；API `periodId` 採既有 `SYS_B_PERIOD.RPT_SEQ` 的穩定表示 | `PERIOD_KEY` 單欄不是 UK，不能只用它替代；需核對既有對外名稱及歷史匯入是否允許沿用 `RPT_SEQ`。 |
| `SchoolBinding`（6 欄） | 否 | **移除候選，可進入實作**；API `schoolId` 取 `UNIVERSITY_KEY` 的小寫規範表示，還原時依舊表 UK 查找 | 現行 196 個學校鍵在小寫轉換後無碰撞、字元與長度符合 API ID；未來新鍵須用相同入口驗證。IdentityServer 歸屬仍需可信映射，不能由請求自填。 |
| `ReportBinding`（10 欄） | 目前不能證明可移除 | 暫保留一張表冊識別／例外對照表，縮掉只為複合 FK 重複的欄位；待來源重複資料與 API 命名確認後再判是否移除 | 舊 FORM 的 `(PERIOD_KEY,SECTION,FORM_KEY)` 有 2 組有效重複；直接用此組合會歧義。單用 `RPT_SEQ` 可定位物理列，仍需判定哪筆是有效的邏輯表冊。資料修正由資料單位另行處理。 |
| `CheckCurrent`（13 欄） | 需要「每校每表」目前狀態，舊 FORM／RESULT 均不能直接提供唯一完整指標 | 保留此粒度的一張狀態表；去除純為 FK 重複的 `LegacyResultFormKey`、`LegacyResultSchoolKey`、`LegacyResultActive` 候選欄位 | 舊 RESULT 沒有期別、資料版本、回報修訂與目前歷史指標；直接以結果列數計完成會錯。 |
| `ResponseHistory`（12 欄） | 需要不可變回報／撤回歷史 | 保留；不與目前狀態或一般稽核混用 | 舊 RESULT_LOG 是舊列快照，不保證每次操作、撤回及實際 IdentityServer actor 都可重建。 |
| `StageWindow`（6 欄） | 需要 First／Second 各自期程及提前 Close | 保留一張期程政策表 | `SYS_B_PERIOD` 沒有各階段開關窗與提前 Close；把檢核專屬政策塞進共用期別主檔會擴大影響。 |
| `SchoolState`（5 欄） | 需要校期要求版本與目前適用集合指標 | 保留一張校期根狀態表 | 未完成或零適用學校仍需狀態；不能依有無 SIGNATURE 列反推。 |
| `QA_OPENDATA_STAT_AUDIT_APPLICABILITY_REVISION`（11 欄） | 需要表示「零適用」與每次完整集合的版本、來源 | 保留 header；可再檢討冗餘的 `PRIOR_REVISION`，但須保留版本鏈驗證 | 只有成員列不能表示合法空集合，也不能證明來源與快照封存。 |
| `QA_OPENDATA_STAT_AUDIT_APPLICABILITY_MEMBER`（4 欄） | 需要關聯某版集合內所有表冊 | 保留明細；不為減一張表改用 JSON 或 NULL 哨兵 | 150 校進度與只重驗資料異動校需要可查詢、可唯一約束的集合成員；JSON／NULL 哨兵會增加一致性負擔。 |
| `AuditEvent`（10 欄） | 需要跨回報、期程、核章、解鎖的實際 actor 與操作稽核 | 保留一張共用操作稽核表；未來若已有等價共用基礎設施，才考慮移出本模組 | 舊 *_LOG 缺 issuer／subject／requestId 及跨操作同交易關聯。 |
| `IdempotencyRecord`（10 欄） | 需要 API 重送時回原成功結果及拒絕同 requestId 不同內容 | 保留一張共用回執表；可與其他 API 共用基礎設施，但不可與永久稽核列混成同一生命週期 | 回執可能到期，稽核須長期保留；兩者合表會導致刪除或永存策略衝突。 |

## 收斂結論與未決證據

前一版試作 12 張中，`SchoolBinding` 可從目標設計收斂，前提是 API 改用上述已驗證的學校 ID 編碼；`PeriodBinding` 仍待 API 期別名稱與 `RPT_SEQ` 穩定性確認。`ReportBinding` 因來源重複資料暫保留，不能把「欄位少」等同「可以刪表」。**已可提出 11 張候選（10 張業務＋1 張升版帳本）**；若期別映射前置再證實，可減至 10 張。這不是最終張數，核章歷史、批次結果與通知等尚未完整映射。

下一步先將每個 API 資源名稱與舊 PK／UK 的穩定性、重複資料處理和新增欄位逐一對帳，再改 DDL。新寫入路徑須在同交易驗證來源鍵、同校同期範圍、版本與並行；只有移除現存 15 條 FK，不能證明 UK 關聯可用。正式資料庫只讀，沒有執行結構變更。
