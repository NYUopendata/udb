# 財2-7 驗收資料庫依賴

固定本機 `udb-acceptance-accounting-current`、`127.0.0.1:14339`、`IPWEB_ACCOUNTING_SH01_PRIVATE_CURRENT_EXPENDITURE`。初始化由 `core/operations/import-acceptance-db/run.py` 套用本張 bootstrap SQL；不連正式庫。初步 inventory 已於 contract review 列出，此文件補齊各物件來源與驗證欄位。

- SYS_B_UNIVERSITY：實際 lookup，UniversityQueryService／LegacyUniversityKeyResolver；DDL／rows 來自既有 `student-current-school-20261002/snapshot.json` formal references。保留 snapshot、不 reset；驗證來源每個 code 都有非空 key 且同實際 lookup 結果。
- OPENDATA_B_SBRD_UNIVERSITY_MTL：lookup fallback projection，同 QueryService；DDL／rows 來自相同 snapshot。保留 references、不 reset；由 lookup 與 source-to-DB 全欄 parity 驗證。
- SYS_SEQ：DapperSysSequenceService 實際配置 SEQ_RPT；DDL 來自相同 snapshot，seed 使用 bootstrap renderer 的 deterministic 起始 0。只有本張 replay 顯式 `--reset` 可設回 0，兩輪間不 reset；查 NOW_VALUE 與完整 rollback snapshot。
- ACCOUNTING_PRIVATE_CURRENT_EXPENDITURE：本張唯一 target，SqlPrivateCurrentExpenditurePersistence 寫入；DDL 來自 `Docs/ERD/HEIP_114_PRODUCTION/tables/ACCOUNTING_PRIVATE_CURRENT_EXPENDITURE.md`，初始空表。replay 顯式 `--reset` 只清本張固定 DB 的此表；驗證 DB_NAME、COUNT、十五欄 sys.columns、RPT_SEQ 非 identity PK、十四欄逐值、三 sums、TRX_DATE。
- SYS_B_PERIOD、SYS_RPT_MST、SSYS_COMBOBOX_LIST、SYS_SYSTEM_DET：本張無實際 call-site，僅 shared baseline readiness。DDL／rows 來自相同 snapshot；不 reset，以 operation manifest 中列數驗證。

Reference snapshot 的 SQL hash 只證明既有產物一致性，不構成本次 live capture 或獨立 rows payload 來源證明。Target 採 documented ERD，兩者來源分列。密碼、完整 reference rows、原始 workbook、normalized artifacts、before DLL 與 SQL 均保留 `.local`，不提交。
