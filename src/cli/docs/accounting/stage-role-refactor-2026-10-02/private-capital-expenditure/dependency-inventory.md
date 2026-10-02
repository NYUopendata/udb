# 財2-8 驗收資料庫依賴

固定本機 `udb-acceptance-accounting-capital`、`127.0.0.1:14340`、`IPWEB_ACCOUNTING_SH01_PRIVATE_CAPITAL_EXPENDITURE`。初始化由 `core/operations/import-acceptance-db/run.py` 套用本張 bootstrap SQL；不連正式庫。初步 inventory 已於 contract review 列出，此文件補齊各物件來源與驗證欄位。

- SYS_B_UNIVERSITY：實際 lookup，UniversityQueryService／LegacyUniversityKeyResolver；DDL／rows 來自既有 `student-current-school-20261002/snapshot.json` formal references。保留 snapshot、不 reset；驗證來源每個 code 都存在 reference snapshot；另依實際 lookup predicate 區分有 key 與既有空字串結果，不要求被排除的歷史學校取得 current key。
- OPENDATA_B_SBRD_UNIVERSITY_MTL：lookup 的 EXISTS CURRENT 篩選依賴，同 QueryService；DDL／rows 來自相同 snapshot。保留 references、不 reset；由 lookup 與 source-to-DB 全欄 parity 驗證。
- SYS_SEQ：DapperSysSequenceService 實際配置 SEQ_RPT；DDL 來自相同 snapshot，seed 使用 bootstrap renderer 的 deterministic 起始 0。只有本張 replay 顯式 `--reset` 可設回 0，兩輪間不 reset；查 NOW_VALUE 與完整 rollback snapshot。
- ACCOUNTING_PRIVATE_CAPITAL_EXPENDITURE：本張唯一 target，SqlPrivateCapitalExpenditurePersistence 寫入；DDL 來自 `Docs/ERD/HEIP_114_PRODUCTION/tables/ACCOUNTING_PRIVATE_CAPITAL_EXPENDITURE.md`，初始空表。replay 顯式 `--reset` 只清本張固定 DB 的此表；驗證 DB_NAME、COUNT、十四欄 sys.columns、RPT_SEQ 非 identity PK、十三欄逐值、兩 sums、TRX_DATE。
- SYS_B_PERIOD、SYS_RPT_MST、SSYS_COMBOBOX_LIST、SYS_SYSTEM_DET：本張無實際 call-site，僅 shared baseline readiness。DDL／rows 來自相同 snapshot；不 reset，以 operation manifest 中列數驗證。

Reference snapshot 的 SQL hash 只證明既有產物一致性，不構成本次 live capture 或獨立 rows payload 來源證明。Target 採 documented ERD，兩者來源分列。密碼、完整 reference rows、原始 workbook、normalized artifacts、before DLL 與 SQL 均保留 `.local`，不提交。

本張102個來源code皆存在SYS_B_UNIVERSITY；1148、1195、1R04被既有current-school predicate排除，依現行resolver保留空key。驗收須明列此差異，不更改lookup、補假seed或將其當reference缺漏。
