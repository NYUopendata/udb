# Verification 遷移用本地 SQL Server

用途：後續 API 開發、遷移對照及可寫入的隔離驗證環境。依使用者授權建立，與現行資料庫分離；現行資料庫仍遵守[唯讀邊界](../baseline/database-access-boundary.md)。

## 連線與資料保存

| 項目 | 設定 |
|---|---|
| Container | `udb-verification-migration-sql` |
| 主機連線 | `127.0.0.1,14339`；只綁 loopback |
| Docker network | `udb-verification-migration-net`；後續 API container 可加入此網路 |
| 同網路連線 | `udb-verification-migration-sql,1433` |
| 持久化 volume | `udb-verification-migration-data`，掛載 `/var/opt/mssql` |
| SQL Server | 2022 Developer，映像以 digest 固定於 manage.py |
| 開發帳號 | `verification_migration` |
| 憑證 | `~/.local/state/udb/verification-migration/credentials.json`，權限 0600，不入版控 |
| 自動啟動 | `unless-stopped`；手動 stop 後需執行 up |

憑證檔 `username`／`password` 供本地開發連線；`sa_password` 僅供管理工具初始化環境。不得將檔案或其內容放入提交、驗證證據或對話。後續應用程式以自己的本地 secret 設定讀入開發帳號，勿改用目前資料庫的連線。

| Database | 用途與權限 |
|---|---|
| `VerificationLegacyReference` | 依已分析模型建立 29 張表及 2 個 View；開發帳號為 db_datareader 並有 VIEW DEFINITION，沒有寫入權限。 |
| `VerificationLegacyCatalog` | 另建的舊結構對照庫：相同 29 表／2 View，加上現行唯讀擷取的 28 個 unique constraint；開發帳號唯讀。只供重現舊限制與差異，不是新 API 設計。 |
| `VerificationMigration` | 後續新 API／遷移可寫入目標；開發帳號為此庫的 db_owner。尚未建立產品領域 schema，待相應契約與 WI 門檻通過後實作。 |
| `VerificationLegacyEnhanced` | 獨立可寫的舊表結構測試庫；已依序增設期別、表冊、學校、RESULT、期程與交易帳本側表。 |

本輪未從現行資料庫匯入資料。參考庫是空的模型快照；必要的合成 fixture 或經核准的去識別化資料應另以可追溯輪次載入。開發帳號在本地參考庫的唯讀限制與現行 DB 的唯讀裁定是兩件事；不要調高現行 DB 權限來完成測試。

## 舊表優先的獨立可寫測試庫（WI-06-0004）

使用者指定舊表作主資料、以新增表補強後，`legacy-enhanced.py` 在**同一受保護容器內**建立固定名稱 `VerificationLegacyEnhanced`。它從已審查的 SSDL／View 模型與 2026-11-17 唯讀 snapshot 重建 29 張空表、2 個 View、28 個實際擷取的 unique constraint；此庫的開發帳號可寫。腳本先核對 snapshot 與模型雜湊，拒絕接管有任何使用者物件而沒有本工具標記的同名庫；重跑只核對結構，不刪表、不重置資料。這是 WI-06-0004 的基底；後續增強見下節，不能當成最終 schema。

```sh
python3 external/as-is-candidates/verification/local-db/legacy-enhanced.py apply
python3 external/as-is-candidates/verification/local-db/legacy-enhanced.py verify
```

`verify` 逐表核對欄位／collation／PK／UK，確認表皆空且開發帳號有本庫寫入角色；`VerificationLegacyReference`、`VerificationLegacyCatalog` 的唯讀權限及 `VerificationMigration` 原型庫不更動。不得把此庫當作現行資料庫還原：沒有現行資料、檔案、job、額外 module，也未驗證新 API 或同交易寫入。後續在這個庫建立最小增強表與合成交易情境；正式資料庫仍只讀。

### 期別與表冊映射升版（WI-06-0005）

第一份增強腳本 [`legacy-enhanced-001.sql`](legacy-enhanced-001.sql) 只用於此可寫測試庫：保留 `dbo.SYS_B_PERIOD` 與 `dbo.QA_OPENDATA_STAT_AUDIT_FORM` 為原資料列，在 `verification_ext` 新增 `PeriodBinding`、`ReportBinding` 及版本帳本。舊表只新增支援複合 FK 的唯一索引；新表以確切舊 `RPT_SEQ` 連結，限定同一期別／階段與新的邏輯表冊唯一性。[第二版](legacy-enhanced-002.sql) 禁止更新已建立的映射列，避免改指其他舊列。舊表的 `CHECK_STATUS` 仍是原欄位；此升版不把它重新定義為全部新狀態權威。

```sh
python3 external/as-is-candidates/verification/local-db/legacy-enhanced.py extend
python3 external/as-is-candidates/verification/local-db/legacy-enhanced.py verify-extension
python3 external/as-is-candidates/verification/local-db/legacy-enhanced.py verify-bindings
```

WI-06-0005 當時的 `extend` 在單一交易與資料庫鎖下按順序套用前兩版腳本，保存各版腳本及 schema 雜湊；重複執行會核對而不改寫。`verify-bindings` 使用合成列驗證舊列可查、跨期／跨階段及重複邏輯表冊拒絕、映射不可改指，最後回滾合成列。這**不是**正式部署 DDL；新 API 尚未改用此庫，舊站並行寫入、來源資料映射、期程與稽核、實際回退仍待驗證及複核。

### RESULT 歸屬與有效歷史（WI-06-0006）

[第三版](legacy-enhanced-003.sql)新增校期學校映射、表冊目前有效指標及不可變回報歷史；舊 `QA_OPENDATA_STAT_AUDIT_RESULT` 繼續保存每次回報列，新增支援精確 school／form／ACTIVE 指標的索引。[第四版](legacy-enhanced-004.sql)在新增歷史時檢查舊 RESULT 必須屬於已綁定的學校與 FORM，且為 `已檢核`、有效列；缺學校鍵或跨校列不得映射成新完成事實。歷史可保存超過舊 `COMMENT` 200 字元的完整備註，合成情境沒有截短；舊欄位容不下時留 NULL，現行舊站的相容顯示須在切換前另行評估。

```sh
python3 external/as-is-candidates/verification/local-db/legacy-enhanced.py extend
python3 external/as-is-candidates/verification/local-db/legacy-enhanced.py verify-extension
python3 external/as-is-candidates/verification/local-db/legacy-result-scenarios.py
```

RESULT 情境以合成列驗證完成、撤回後舊 RESULT 失效但歷史保留，以及缺學校／跨校拒絕，全部在交易結束回滾。這不代表已實作新 API Repository、完成正式歷史資料歸屬、核章失效或跨系統原子操作。

### API 寫入的期程與交易帳本（WI-06-0007）

[第五版](legacy-enhanced-005.sql)在同一隔離庫增設 `StageWindow`、`SchoolState`、`AuditEvent`、`IdempotencyRecord`。期程窗口與提前關閉時間供寫入政策讀取；`SchoolState.RequirementRevision` 供第一階段學校核章版本檢查，第二階段修改不得使第一階段核章失效；稽核與冪等帳本須由後續 Repository 與舊 RESULT、有效指標及歷史列在**同一交易**寫入。此版沒有更動舊表欄位、PK 或來源 UK，也未接通 API。當前 `extend` 按序套用 v1～v5 並核對腳本及完整 schema 指紋；現行資料庫仍唯讀。

WI-06-0008 新增 `LegacyEnhancedSqlDatabase` 與 `LegacySqlReportRepository`，僅連固定 loopback 的 `VerificationLegacyEnhanced`，開庫後再次檢查 SQL Server machine、資料庫可寫狀態及本庫 purpose marker。Repository 目前實作第一階段 `IReportRepository` 回報讀寫；舊 RESULT、有效指標、完整歷史、要求版本、稽核及冪等回執在單一 SQL 交易內處理，舊 `SEQ_RPT` 以原子更新配置。WI-06-0009 核對現行 HTTP 命令實際使用 `IPreUploadCheckRepository`，所以這個 `IReportRepository` 是尚未接線的底層候選；[接線差距](../implementation-evidence/WI-06-0009/api-entry-gap.md)列出撤回、適用集合、核章歷史及一致讀取前置。不能把隔離回滾測試當作正式入口驗收。

## 啟停與初始化

前置：Docker、Python 3 及 [requirements.txt](requirements.txt)。從 repository 根目錄執行：

```sh
python3 external/as-is-candidates/verification/local-db/manage.py up
python3 external/as-is-candidates/verification/local-db/manage.py init
python3 external/as-is-candidates/verification/local-db/manage.py status
```

`up` 會使用固定名稱、label、映像、volume 與網路；名稱碰撞或身分不符時拒絕操作。`init` 只建立缺少的資料庫、模型物件與開發權限，不刪除既有資料或重置密碼。反覆執行會保留資料；模型變更必須另外核對差異，工具不會 ALTER 已存在的表。

```sh
python3 external/as-is-candidates/verification/local-db/manage.py stop
python3 external/as-is-candidates/verification/local-db/manage.py up
```

stop 保留 container 與 volume；up 恢復原環境。若 container 已被移除，保留原 volume 與憑證後再執行 up，可建立連接原 volume 的 container。固定 port 被其他程式占用時會失敗，不自動更換端點或操作占用者。

工具沒有 reset、刪庫或刪 volume 指令。降級例外還有 `legacy-form-catalog-revision-downgrade.py`（裁定 D4；FORM_LOG.CATALOG_REVISION 逐列封存核對後移除；需先有 form-create-audit）、`legacy-signature-deletion-downgrade.py`（同一裁定；四個 SYS_B_FILE_LOG 增強欄逐列封存核對後移除）、`legacy-signature-submission-downgrade.py`（同一裁定；兩個 SIGNATURE_LOG 增強欄逐列封存核對後移除，升版時還原）與 `legacy-signature-upload-downgrade.py`（同一裁定；把功能專屬的兩張表改名封存，資料不動，升版時改回並核對）。降級另一個例外是 `legacy-result-response-downgrade.py`：依使用者 2026-11-24 裁定「先封存再降級」，只移除 result-response 增強結構；移除前先封存並逐列核對，重新升版時完整還原。唯一例外是使用者在 2026-11-24 授權的拋棄式空庫 `VerificationMigrationEmpty`：`empty-create` 只在同名庫不存在時建立，並加上 `udb.purpose=verification-migration-empty` 標記；`empty-drop` 只刪除帶此標記的這個固定庫名。它只供 migration 升降版測試使用，測試通過後即刪除（見 implementation-evidence/WI-06-0066）。若需清空測試資料，先界定該輪 fixture 範圍；若需全新環境或升級映像，應另外準備備份與重建步驟，不能把 init 當成破壞式重建。

## 環境驗證

```sh
python3 external/as-is-candidates/verification/local-db/manage.py verify
# 專用容器會短暫停止／啟動；執行前結束正在使用它的其他開發作業。
python3 external/as-is-candidates/verification/local-db/manage.py verify --restart
```

驗證涵蓋：31 物件名稱、29 張表逐欄型別／長度／NULL／IDENTITY／PK、View 可查詢、參考庫拒絕開發帳號寫入、遷移庫可建立／新增測試資料、重複 up／init 保留原 container 與資料、UPDATE rollback、重啟後資料保留及固定 port。測試建立唯一命名的 probe 表，完成後只清除此輪 probe，不清除其他資料。

[checks.json](checks.json) 記錄最近一次實測；verify 失敗會寫入 FAIL，避免沿用舊 PASS。一般 verify 的 restart_test 是 NOT_RUN，只有 --restart 成功才能記為 PASS。該紀錄證明本地環境能力，不是舊站、新 API、正式資料或 WI-01 完整驗收。

## Schema 來源與限制

[schema-manifest.json](schema-manifest.json) 列出全部 31 個模型物件與來源 SHA-256；[reference-schema.sql](reference-schema.sql) 為本地參考庫的重現產物，含 29 張表及 2 個 View。請透過 manage.py init 使用，不要套用至現行資料庫。

欄位／PK／IDENTITY 取自既有 EF SSDL，View 取自歷史 ERD 文件；未虛構 FK、unique、check、trigger、job 或實際資料。它們仍須與現行唯讀 metadata 比對。原本 [simulation](../simulation/README.md) 的全合成行為測試及容器保留原樣，未混入本環境或重新標成驗收成果。

## 現行鍵限制的獨立對照

WI-01-0007 已取得 [31 物件唯讀基線](../read-only/snapshot.json)，其中模型欄位與 PK 比對一致，另有 28 個 unique constraint。WI-01-0009 使用 [catalog.py](catalog.py) 在同一專用容器建立 `VerificationLegacyCatalog`；原模型庫與 `VerificationMigration` 不套用這些舊限制。

```sh
python3 external/as-is-candidates/verification/local-db/catalog.py apply
python3 external/as-is-candidates/verification/local-db/catalog.py verify
```

前置為 `manage.py up` 與 `manage.py init`。工具只連固定 loopback 容器、核對 container 身分及目標庫，沒有現行 DB 連線或任意目標參數。它綁定已審閱的來源 snapshot 與模型雜湊；若來源變動、既有欄位／constraint 不符，或待加鍵的表已含資料，即拒絕，不自動修資料。建庫後，表／View／UK 及本地帳號權限在同一交易初始化；失敗可保留空庫供恢復。重複 apply 不重建、不刪資料。

[catalog-manifest.json](catalog-manifest.json) 記錄來源與 28 個鍵；[catalog-constraints.sql](catalog-constraints.sql) 是供審查的 DDL，應透過具目標檢查的工具套用。這是「模型欄位／PK＋現行 UK」的對照庫，不是完整現行資料庫還原。額外 8 個 module、job、實體檔案與現行資料未匯入。

[catalog-checks.json](catalog-checks.json) 記錄 156 項檢查，包括 29 表欄位／collation／PK／UK、權限、重複套用及合成資料案例：同一期階段表冊但不同狀態可共存、相同學校表冊可有不同結果鍵，以及核章 NULL 階段的唯一限制。測試只寫本地 catalog 庫，fixture 交易結束 rollback，全部表維持無資料；SQL Server identity 計數器可能前進，不宣稱回到未執行前的計數值。

使用者再次明確指定「舊的是目前的處理方式，不代表是對的，依照合理設計的方式遷移」。因此上述通過只證明能重現舊限制，不能作為新 API 正確性判準。新資料設計依[能力與持久化責任](../review/04-data-and-acceptance.md)，以穩定任務身分、有效回報與歷史、核章版本、授權及原子交易承接已確認需求；不把舊 UK、帳號歸屬公式或重複列數移植成業務規則。
