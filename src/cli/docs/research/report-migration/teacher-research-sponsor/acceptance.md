# 研5離線驗收

2026-10-05；契約 [1.1.0](contract-1.1.0.yaml)。完成範圍是113學年度高教／技專第三次兩份原始Excel，不是18份歷史raw全部，也不涵蓋衍生公開報表每師平均分母或發布流程。

| Profile | 原始列 | 每輪目標列 | 不重設輪數 |
| --- | ---: | ---: | ---: |
| hedb_113_third | 15,637 | 140,733 | 2 |
| tvedb_113_third | 2,294 | 20,646 | 2 |

原始來源與SHA見 [source-audit.json](source-audit.json)。正規化後逐格比對原始Excel，獨立oracle逐來源列展開九種資助；JSON及SQL的20欄、筆數、年度／主持人類別／資助類別金額合計均吻合。技專四筆負額保留且輸出原始列1889、2155、2160、2163定位警告。原始檔hash前後相同。

## SQL與交易證據

專用container `udb-acceptance-research5-20261005`，`127.0.0.1,14355`，database `IPWEB_RESEARCH5_20261005`。未重設其他資源，未連正式資料庫。

- Schema gate逐20欄ordinal／型別／長度／nullable／identity／collation核對。
- 125所學校是來源衍生 `UT-` 模擬key；0007、1036加入同碼old-key，保留來源非舊key；1195模擬Reorganized狀態仍可匯入，不依SBRD CURRENT篩選。
- 實際Dapper SQL：同碼兩筆皆有效回報 `UniversityLookupAmbiguous`；0筆有效回報 `UniversityNotFound`；皆含定位、0新增且SYS_SEQ不變。不是以mock代替SQL邊界測試。
- 雙輪追加不重設，所有既有列／sentinel逐欄不變，業務key持續配號、RPT_SEQ由identity產生。
- 真CHECK限制使bulk失敗；資料列與SEQ_RPT完整rollback。移除故障後重試高教成功新增140,733筆。
- 最終463,492列（含sentinel 1）、SEQ_RPT463,491；參照資料全欄回復原狀。identity失敗可能留間隙，不以回退identity作交易成功條件。

Identity(101,3)、Chinese_Taiwan_Stroke_CI_AS及模擬學校參照是使用者明示核准的離線設定。正式identity/collation、今日學校參照、呈現端報表皆 **NOT_VERIFIED**。10/2正式快照僅支持當時125校唯一解析，不升格為今日正式驗收。

## 可重現入口與收據

`tools/acceptance/research_teacher_research_sponsor_acceptance.py` 提供render-bundle／verify-replay；`tools/excel/normalize_excel.py`負責正規化，兩者分離。Container建立使用 `core/operations/import-acceptance-db/run.py`。

本地完整證據（不含密碼、不入版控）：

- `src/cli/.local/research5-bundle-20261005/`
- `src/cli/.local/research5-normalized-20261005/`
- `src/cli/.local/research5-replay-20261005/receipt.json`（各輪20欄判定、分組合計、rollback、lookup邊界）
- 同目錄 `*.summary.json`（warnings／七stage traces）、`schema.json`、各輪快照。
- `/tmp/research5-bootstrap-result.json`、`/tmp/research5-replay.log`。

## 架構與測試

有效RED、版本化expected、fresh Roslyn observed及審查見 [skeleton-red.md](skeleton-red.md)、[amendment-1.1.0.md](amendment-1.1.0.md)、[architecture-review.md](architecture-review.md)。28 types／7 bindings／337 calls，semantic diagnostics 0、graph差異0。

.NET完整1,726通過、1正式參照跳過；本表45通過。Python最終357通過／28 subtests，其中本表oracle19項。既有nullable／xUnit警告保留。Log：`/tmp/research5-full-dotnet-green.log`、`/tmp/research5-final-python-green.log`。未commit/push；其他研2／研3／AcademicExchange dirty保留。
