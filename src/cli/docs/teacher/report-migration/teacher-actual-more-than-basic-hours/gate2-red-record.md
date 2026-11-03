# 教20-1 Gate 2 正規化與 Behavior RED

狀態：**主 agent 已於 2026-10-13 11:54 Asia/Taipei 複核並標記有效 Behavior RED，放行 Gate 3 fill。** 複核確認來源逐格 296,395/296,395、來源快照 9 檔 SHA 與當時現況相符、build/discovery 成功、41/41 未實作行為 assertion RED，公開 import 正反入口及 test ID 對契約對照已補齊。以下 RED 證據固定保存；Gate 3 填實作後不得覆寫或將新 GREEN 混入本次來源快照。Gate 1 契約見[contract-candidate.md](contract-candidate.md)，預期路徑見[Expected Graph](expected-graph.md)。正式資料庫只做 Gate 1 SELECT，沒有寫入。

## 來源正規化與獨立核對

兩個核定原件各用自己的 [技職 JSON mapping](normalization-tvedb.json)／[教育部 JSON mapping](normalization-moe.json)，但都由同一 `src/cli/tools/excel/normalize_excel.py` 處理。技職多層表頭後第 4–7 列是模板誤置，由 mapping 明示略過；資料第 8–5463 列完整保留。教育部資料第 2–20498 列完整保留。共用 Python 兩次程序 exit 0，其實際命令、原始 stdout／stderr 與 exit 在 `evidence/normalization-{tvedb,moe}.*`。原始 Excel 只讀，平面 Excel、完整轉換報告和 manifest 位於 `/tmp/udb-teacher20-1-gate2/{tvedb,moe}/`；這些含來源列的產物沒有納入 Git。

[獨立核對程式](oracle/verify_gate2_original_flat.py)以 openpyxl 直接讀原件及平面檔，不匯入正規化器。它按 manifest 的連續原列映射逐格比對：技職 5,456×13＝70,928 格、教育部 20,497×11＝225,467 格，兩者差異皆 0，且 manifest 的來源、平面、報告雜湊和成功旗標均驗過。摘要與每次產物 SHA 在[機器證據](evidence/gate2-original-flat-parity.json)；核對命令及原始 log 見 `evidence/gate2-original-flat-parity.*`。平面 xlsx 含產生時的檔案中繼資料，重播可能改變檔案 SHA；每次均以同次 manifest 與獨立核對證據成組驗證。此核對只證明逐格轉送，業務聚合、拒絕和 SQL 行為仍待 CLI 實作及隔離驗收。

## 同一來源快照的有效 RED

[來源快照](evidence/gate2-red-source-snapshot.json)鎖定契約、決策、Expected Graph、兩份 mapping、Program dispatch、公開命令、boundary 骨架與測試檔的 SHA-256；build／discovery／test 前後逐檔相同。[重播腳本](oracle/replay_gate2_red.py)依序保存各程序的 argv、stdout、stderr、真實 exit，並解析 TRX 逐案結果。

| 證據 | 真實結果 |
| --- | --- |
| `evidence/gate2-red-build.{command.json,stdout.txt,stderr.txt,exit}` | `dotnet build` exit **0**；51 warning、0 compiler error |
| `evidence/gate2-red-discovery.{command.json,stdout.txt,stderr.txt,exit}` | `dotnet test --list-tests` exit **0**；41 案皆在 discovery 中 |
| `evidence/gate2-red-test.{command.json,stdout.txt,stderr.txt,exit}` | `dotnet test` exit **1**；完整 stdout／stderr 已保存 |
| [TRX](evidence/teacher20-1-gate2-red.trx) | **41 執行、41 assertion failure、0 pass／skip／abort／error**；SHA-256 `84fa60d7670e074478a5e1170fe5f640d2b981c0138f5b65e7f971e892c0b64b` |

[逐案摘要](evidence/gate2-red-review-candidate.json)含全部 41 案的 test ID、outcome 及原始錯誤首行，皆為 xUnit `Assert` 失敗，不是編譯、testhost 或相依環境失敗。測試以自身字面核定來源 SHA、工作表、表頭、列界，未取用待驗 boundary 常數。公開命令入口的 `T20_1_RED_15` 使用暫存約定副檔名的平面／manifest／mapping 佔位檔與可注入 importer，驗命令完整傳參及 `json` 返回；這個 unit 案只驗委派，真實核定產物內容由 Gate 3 importer 與 Gate 4 端到端案驗證。

## RED 案例與契約條款

| 測試 ID／theory case | 鎖定契約的預期行為 |
| --- | --- |
| `01` TVEDB、MOE | 核定兩來源 SHA、config、工作表、表頭與列界才接收 |
| `02` sha、sheet、header、row_count | 任一來源身分或正規化結構不符整批拒絕 |
| `03` | manifest、report 雜湊及全部原列追溯一致 |
| `04` mapping、flat、report、lineage | 任一 artifact 或原列映射竄改拒絕 |
| `05` | 技職預聚合一來源群展四整數原因；講師用 Lecturer、系名 trim、1148 保留 |
| `06` | MOE 同鍵個別列容許重複並聚合「是」與空白；1195 保留原碼 |
| `06B` | 系名只 trim 邊界，`料` 原字保留 |
| `07` | 助教排除 raw，但問題／排除記錄保留來源原列 |
| `08` -1、1.5、2147483648、空白 | 技職四原因必為 SQL int 範圍內非負整數，拒絕附原列 |
| `09` 1、否、前後帶空白的是 | MOE 原旗標僅精確「是」或空白 |
| `10` | 技職預聚合來源群不可重複 |
| `10B` 112下、113上、期間鍵缺失、校鍵缺失 | 核定年期及唯一有效期間／學校參照，拒絕附原列 |
| `11` same、absent、partial、different | 四原因整群同值保留、整群缺列補入、部分缺列／異值拒絕 |
| `12` same、partial、different、both_keys | 0007 舊鍵完整同值保留；部分、異值、雙鍵拒絕 |
| `13` | 問題 CSV 保留完整原儲存格並使公式字面惰性化 |
| `14` | 公開命令 `--help` 可達 |
| `15` | 公開 `import` 接收平面／manifest／mapping 約定路徑並調用 importer，JSON 預覽零資料庫寫入 |
| `16` raw_multilevel_excel、missing_manifest、bad_config_extension | 公開入口拒絕原始多層檔、缺 manifest、錯誤 config 副檔名；不調用 importer，寫問題清單 |

這是 Gate 2 的未實作行為 RED。隔離 SQL 交易、故障回滾、重試和原件→平面→CLI JSON→SQL 逐群驗收屬後續 Gate，不能由這份 RED 宣稱已通過。
