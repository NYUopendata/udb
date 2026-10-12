# 教16 Gate 2 前處理與 Behavior RED

狀態：**Gate 2 執行證據完成，待主 agent 審查；禁止 fill**。依[鎖定契約](contract-candidate.md)與[Expected Graph](expected-graph.md)建立可編譯骨架和測試。骨架目前只有固定 `false`、空集合、`pending`、空 CSV 與 usage 回應，未填入匯入功能；沒有使用 `NotImplementedException` 偽造 RED。正式資料庫本關未寫入。

## 共用 Python 前處理

核定 114 平面原件由[JSON mapping](normalization-moe.json)經 `src/cli/tools/excel/normalize_excel.py` 產出新的平面 Excel、轉換報告及 manifest，實際 process exit **0**。確切命令、完整 stdout／stderr 及 exit 在[evidence](evidence/gate2-normalize.command.json)的 `gate2-normalize.*`；產物只留本機 `/tmp/udb-teacher16-gate2/moe/`，manifest 與報告另存[摘要證據](evidence/normalization-moe.manifest.json)和[轉換報告](evidence/normalization-moe.validation-report.json)。

| 項目 | SHA-256 |
| --- | --- |
| 唯讀原件 | `b7ff9ca17cad678b7268f5c42666fe54524cad7a7972960cfc9a536ae05cf8b9` |
| mapping | `70c904f7bab35d7d0993993fb8336ae6d33cd651514221734fc7ab86515e4d93` |
| 正規化平面 XLSX | `03403dc292bfd772ce79dec9f4db4f0b946f73b2b0c8705bc12ff0d32c5a539e` |
| 轉換報告 | `00bb056d7a56ad9c1b0a357bd916c346c555251d45b31e53b0623e96c0e2649a` |

manifest 記 147 列、原件第 2–148 列對應產物第 2–148 列，無隔離列或數值改動；轉換報告 `success=true`，七項檢查全過。[獨立原件 oracle](oracle/verify_gate2_original.py)直接讀原始 Excel 與新產物，不載入受驗 mapping 或正規化程式。它核對 147×24＝**3,528 個資料格**、24 個表頭格、原列對應、原件／平面／報告雜湊，均零差；原件數字格與平面十進位文字格按文字表示比較。詳[機器摘要](evidence/gate2-original-parity.json)。這僅為前處理預核，尚非 CLI JSON 或 SQL 驗收。

## 同一來源快照的 Behavior RED

依契約新增教16 boundary、來源／目標／issue DTO、CLI 命令骨架及 Program dispatch；測試涵蓋來源精確表頭與範圍、原件與產物四種雜湊、報告與原列、18 理由與零值、錯數值／總計、來源重鍵、參照缺漏、同值／異值既存、`0007` 舊鍵衝突與無衝突、錯誤 CSV，以及 CLI 只接受 normalized artifact 和 `--error-output`。`Program`、兩個骨架檔與兩個測試檔共五檔的 SHA-256 在[來源快照](evidence/gate2-red-source-snapshot.json)；build、discovery、test 後重算，**五檔均未變**。

| 證據 | 實際結果 |
| --- | --- |
| `evidence/gate2-red-build.{command.json,stdout.txt,stderr.txt,exit}` | `dotnet build` process exit **0**，**0 compiler error**，51 warning |
| `evidence/gate2-red-discovery.{command.json,stdout.txt,stderr.txt,exit}` | `dotnet test --list-tests` process exit **0**，列出教16全部 **31** 案 |
| `evidence/gate2-red-test.{command.json,stdout.txt,stderr.txt,exit}` | `dotnet test` process exit **1**；完整 stdout／stderr，無 testhost、相依套件或環境失敗 |
| 本機 `evidence/teacher16-gate2-red.trx` | **31 執行、31 assertion failure、0 pass／skip／abort／error**；SHA-256 `577ee86c9ff762a34425a0e985099f72e6e6b4216c52f71390234e770e16c9b3` |

[逐案 reviewer 候選摘要](evidence/gate2-red-review-candidate.json)有 31 個 test ID、outcome 與 assertion 類型；失敗僅為 `Assert.True`、`Assert.Equal`、`Assert.Throws`、`Assert.Contains`，均對應固定 stub 尚未實作的契約行為。TRX 依本表冊 `evidence/.gitignore` 留本機，不納入 git。主 agent 審查並明確放行之前，**不得開始 Gate 3 fill**。
