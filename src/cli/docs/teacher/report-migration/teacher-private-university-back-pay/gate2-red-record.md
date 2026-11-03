# 教18 Gate 2 前處理與 Behavior RED

狀態：**執行證據已收集，待主 agent 審查；不得填充實作**。依[鎖定契約](contract-candidate.md)及[Expected Graph](expected-graph.md)建立可編譯骨架、來源正規化與逐案預期行為測試。骨架明確回傳 `false`、空集合、`pending` 或 usage exit 64；未以 `NotImplementedException` 或測試環境錯誤冒充 RED。正式資料庫零寫入。

## 來源正規化

[JSON mapping](normalization-moe.json) 指定核定 `工作表1` 第 1 列十欄表頭、資料列 2–101 與十欄直接映射。共用 `src/cli/tools/excel/normalize_excel.py` 的[精確命令](evidence/gate2-normalize.command.json)及[原始輸出](evidence/gate2-normalize.stdout.txt)顯示 process exit **0**；平面 XLSX、manifest、轉換報告留在 `/tmp/udb-teacher18-gate2/moe`。[manifest](evidence/normalization-moe.manifest.json)和[轉換報告](evidence/normalization-moe.validation-report.json)記錄來源原列 2–101 對應平面 2–101、100 列、`allowedDataRowTransforms=[]`、`appliedDataRowTransforms=[]`、七項檢查全過、隔離列零。

| 產物 | SHA-256 |
| --- | --- |
| 唯讀原件 | `0a38f364ac6e83b8f8113654a192d4a4c5786fa7ddb073c12670db21349a4203` |
| JSON mapping | `f54b7e441f625c0c57a4eeb37c509aae8374c49d35cdf60567cea058d67c1ed0` |
| 平面 XLSX | `cdc78f5f0d5656f55e4825969d30ccb1926858129c457877c134d7de969f00ea` |
| manifest | `e4dcc2ed0a167160c7d402e029db3e3832453765860df6b82515cba9f6579055` |
| 轉換報告 | `e17e6b1ef7d289b4cd8efb837dbd8c87ace0812a6f7245139dfe0664af4aa8bc` |

[獨立原件核對程式](oracle/verify_gate2_original.py)不讀 JSON mapping 或正規化程式，從原始 Excel 直接核對平面。命令與[機器摘要](evidence/gate2-original-parity.stdout.json)顯示 **100×10＝1,000 個資料格**及十個表頭格零差，來源列、原件／平面／報告雜湊相符。尚未驗 CLI JSON 或 SQL。

## 同一來源快照的有效 RED

新增 `TeacherPrivateUniversityBackPayContractBoundary` 與命令骨架，`Program` 只加入教18 dispatch。[四檔 SHA 快照](evidence/gate2-red-source-snapshot.json)在 build、discovery、test 後重算相同。[逐案摘要](evidence/gate2-red-review-candidate.json)列出 32 案、結果和 assertion 首行。對照契約的測試如下：

| ID | 契約行為 |
| --- | --- |
| `T18_RED_01`、`02`（5 案） | 核定原件、工作表、十欄表頭與 100 列契約；不符拒絕 |
| `T18_RED_03`、`04`（5 案） | manifest／報告／mapping／產物 SHA 與原列追溯 |
| `T18_RED_05`（2 案） | 是／否旗標映射、四個字面 `-`、新列 `ACTIVE=N` |
| `T18_RED_06`（7 案） | 錯年度、缺校碼、空白／公告字面旗標、空白／過長值，指出原列與欄 |
| `T18_RED_07`、`08` | 來源重鍵及現行校參照缺漏 |
| `T18_RED_09`、`10`（6 案）、`11`、`12` | 同值忽略保留既存 Y、五欄任一異值拒絕、缺列新增、舊鍵衝突 |
| `T18_RED_13`、`14`、`15` | 問題 XLSX 完整原列與診斷、無原列問題留空、CLI 只收正規化來源與 XLSX 問題輸出 |

| Gate 證據 | 實際結果 |
| --- | --- |
| `evidence/gate2-red-build.{command.json,stdout.txt,stderr.txt,exit}` | `dotnet build` process exit **0**，**0 compiler error、51 warning**；均非教18新增測試警告 |
| `evidence/gate2-red-discovery.{command.json,stdout.txt,stderr.txt,exit}` | `dotnet test --list-tests` process exit **0**，列出全部 **32** 個理論／Fact 案 |
| `evidence/gate2-red-test.{command.json,stdout.txt,stderr.txt,exit}` | `dotnet test` process exit **1**；32 執行、32 assertion failure、0 pass／skip／abort／testhost error |
| 本機 `evidence/teacher18-gate2-red.trx` | SHA-256 `1ed73f53c06ea10a54b41b421a7e98441a7285ad31a2aa20261fdf63ed00a531`；由本目錄 `.gitignore` 排除版控 |

32 個失敗首行均為 `Assert.Throws`、`Assert.Equal`、`Assert.True` 或 `Assert.Single`，與未填充骨架直接對應。主 agent 必須審查原始 log、TRX、來源快照及逐案失敗後，才可放行 Gate 2 並進入實作。
