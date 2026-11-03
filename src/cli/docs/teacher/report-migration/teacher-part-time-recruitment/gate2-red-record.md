# 教15 Gate 2 前處理與 Behavior RED

狀態：**Gate 2 執行證據完成，待主 agent 審查；禁止 fill**。依[鎖定契約](contract-candidate.md)與[Expected Graph](expected-graph.md)建立可編譯骨架和測試。骨架回傳固定 `false`、空集合、`pending`、空 CSV 或 usage exit；未填充教15匯入行為，也未以 `NotImplementedException` 冒充 RED。正式庫本關無寫入。

## 共用 Python 前處理

核定 114 平面原件由[JSON mapping](normalization-moe.json)經 `src/cli/tools/excel/normalize_excel.py` 產出新的平面 Excel、轉換報告及 manifest；實際 process exit **0**。精確命令、完整 stdout／stderr、exit 見[evidence](evidence/gate2-normalize.command.json)的 `gate2-normalize.*`。平面產物只留本機 `/tmp/udb-teacher15-gate2/moe/`；manifest 與[轉換報告](evidence/normalization-moe.validation-report.json)存摘要證據。

| 項目 | SHA-256 |
| --- | --- |
| 唯讀原件 | `494c45288f94d18e919ddc801a873b5cb84a4be489531276b4ede23b65a5603c` |
| mapping | `4c5399118ed9fdd3bb39f754aedb71254bd97babc28b83c774a51ef91801ab4a` |
| 正規化平面 XLSX | `777a036ef71958afbada2b1bdd98f5888764760713cec35390eed6c049d22e2d` |
| 轉換報告 | `4b0dbe68d48feb159cf83c8f3b505ab67e2c3682123bae177859e36588c2cd64` |

[manifest](evidence/normalization-moe.manifest.json)記 147 列，原件第 2–148 列對應平面第 2–148 列；未作業務值轉換。報告 `success=true`，七項檢查通過。[獨立原件 oracle](oracle/verify_gate2_original.py)直接讀原始 Excel 與新產物，不載入 mapping 或正規化程式，核對 **147×11＝1,617 個資料格**、11 個表頭格、原列與雜湊，零差；原件數字格與平面文字格按文字值比對。詳[機器摘要](evidence/gate2-original-parity.json)。本關尚未驗 CLI JSON 或 SQL。

## 同一來源快照的 Behavior RED

新增教15 boundary、CLI 命令骨架與 Program dispatch；測試涵蓋來源表頭與範圍、manifest/report 與四種篡改、六筆展開及零值、空白／非整數／負數／溢位、來源重鍵／錯年度／缺參照、同值／異值既存、0007 舊鍵衝突、CSV 原值與 normalized CLI 輸入。五個程式／測試檔的 SHA-256 見[來源快照](evidence/gate2-red-source-snapshot.json)；build、discovery、test 後重算，五檔均未變。

| 證據 | 實際結果 |
| --- | --- |
| `evidence/gate2-red-build.{command.json,stdout.txt,stderr.txt,exit}` | `dotnet build` process exit **0**，0 compiler error，51 warning |
| `evidence/gate2-red-discovery.{command.json,stdout.txt,stderr.txt,exit}` | `dotnet test --list-tests` process exit **0**，列出全部 **28** 案 |
| `evidence/gate2-red-test.{command.json,stdout.txt,stderr.txt,exit}` | `dotnet test` process exit **1**，完整 stdout／stderr；無 testhost、相依或環境錯誤 |
| 本機 `evidence/teacher15-gate2-red.trx` | **28 執行、28 assertion failure、0 pass／skip／abort／error**；SHA-256 `ad63bf595b002cd17a436aa2bb27ddc7ed9bceee2888a3c8e03e5dfd19e68511` |

[逐案 reviewer 候選摘要](evidence/gate2-red-review-candidate.json)有 28 個測試 ID、outcome 與 assertion 類型；全部是 `Assert.True`、`Assert.Equal`、`Assert.Throws`、`Assert.StartsWith` 或 `Assert.Contains`，對應骨架未實作的契約行為。TRX 留本機並受本目錄 `.gitignore` 忽略。主 agent 明確審查放行前不得開始 Gate 3 fill。
