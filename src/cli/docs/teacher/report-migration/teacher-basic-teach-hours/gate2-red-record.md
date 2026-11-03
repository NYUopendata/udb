# 教19 Gate 2 前處理與 Behavior RED

狀態：**Gate 2 證據已收集，待主 agent 逐案審查；禁止填充 CLI 功能**。依[鎖定契約](contract-candidate.md)、[決策](decision-record.md)與[Expected Graph](expected-graph.md)建立兩份 mapping、共用 Python 平面產物、可編譯的 C# boundary／公開命令骨架及行為測試。骨架明示 `false`、空列、`pending`、空問題清單或命令 exit 2；沒有執行教19匯入或資料庫寫入。

## 前處理與原件獨立核對

技職司原始 `教19` 用[TVEDB mapping](normalization-tvedb.json)指定第 2–3 列雙層表頭、第 4–5 列期間提示明示略過、第 6–152 列資料、尾段說明停止；教育部第二次 `工作表2` 用[MOE mapping](normalization-moe.json)指定第 1 列單列表頭與第 2–150 列資料。兩份均由同一 `src/cli/tools/excel/normalize_excel.py` 執行，未加入表冊專用 Python 分支。兩次程序 exit **0**，各自原始完整 stdout／stderr、實際 exit 和命令見 `evidence/normalization-{tvedb,moe}.{command.json,stdout.txt,stderr.txt,exit}`；產物在 `/tmp/udb-teacher19-gate2/{tvedb,moe}/`，原始 Excel 未修改。

| 來源 | 原件 SHA-256 | mapping SHA-256 | 平面 SHA-256 | 報告 SHA-256 | manifest SHA-256 | 原列→平面列 |
| --- | --- | --- | --- | --- | --- | --- |
| TVEDB | `5376ca612cad4c5a2ae0aad86fccfc9c683303c152f2dfffbd4fb90d9e23b1ec` | `cfb3443d6e6f69d16a9758ef368bbc818243916bab1d576d5341cb80336a64b7` | `ac878f4c21ee92b61ad801f8c8bd8b79c83fe72cbb15a707078d0a83584be8d8` | `50f4a15cbd800fb4febd426176c05e9b5ece0aa66cfa187ffa0b32d51f687bdc` | `1ef35a8f0af4da8dd114a618d29cd169f72e7d21e48cf794d4f0b25e31176993` | 6–152→2–148，147 列 |
| MOE | `f576f80fad35e4fad230f3ac283d4db82276486315d582807df0307b3fe80539` | `38cbc4f99dba19790bae9cb955f16d37683da2adcf0e323d4759c3f1c370389e` | `f7e0f33f931ee75bf3895ac85ec9e4754bfe9f6472c285592344f054d5127add` | `cf3f81582cf83da47c5c2679245c912bf6ded63aad3f5cb6cd398b0fd369356c` | `cf145e10b4a67439faaa5ea29e922b0f13fb7f398321fcc8d9c917f1f5fe365e` | 2–150→2–150，149 列 |

兩份[manifest／報告](evidence/)均 `success=true`，TVEDB 唯一套用的資料列轉換為 mapping 明示的 `skipLeadingSourceRows`，MOE 無資料列轉換。獨立[原件核對程式](oracle/verify_gate2_original.py)不引用 mapping 或受驗正規化程式，直接逐原列讀原件並核對平面表頭、資料格、來源追溯與三項產物雜湊；結果為技職 **147×10＝1,470 格**、教育部 **149×8＝1,192 格**，均零差。[核對摘要](evidence/gate2-original-parity.stdout.json)及命令／stderr／exit 均已保存。此關尚未核對 CLI JSON 或 SQL。

## 同一來源快照的 Behavior RED

[來源快照](evidence/gate2-red-source-snapshot.json)記兩份 mapping、CLI boundary、公開命令、Program dispatch 與測試檔 SHA-256；build、discovery、test 期間未編輯這些檔案。[逐案 reviewer 候選](evidence/gate2-red-review-candidate.json)列出 32 個 theory／Fact 實例的名稱、結果與錯誤首行，待主 agent 審核。

| 測試 ID | 契約行為 |
| --- | --- |
| `T19_RED_01`、`02` | 兩核定來源的 SHA、工作表、約定表頭與列數；錯版本及格式拒絕 |
| `T19_RED_03`、`04` | manifest、報告、mapping、平面 SHA 與原始列號追溯；篡改拒絕 |
| `T19_RED_05`、`06` | 兩來源期間、四職級展列、`Lecturer`、原精度、新列 `ACTIVE=N`；錯期間拒絕 |
| `T19_RED_07` | 真空白、非數、超兩位小數、超 `decimal(10,2)` 拒絕 |
| `T19_RED_08`、`09` | 來源重鍵及期間／學校參照缺漏拒絕 |
| `T19_RED_10`、`11` | 既存同值忽略、異值拒絕、缺列新增；`0007` 舊鍵同值保留與異常拒絕 |
| `T19_RED_12`、`13` | 問題清單原列追溯；公開 CLI 的 help 與缺少約定輸入時的 usage |

| 證據 | 實際結果 |
| --- | --- |
| `evidence/gate2-red-build.{command.json,stdout.txt,stderr.txt,exit}` | `dotnet build` 真正 process exit **0**，51 warning、0 compiler error |
| `evidence/gate2-red-discovery.{command.json,stdout.txt,stderr.txt,exit}` | `dotnet test --list-tests` exit **0**，列出預期 **32** 個案例 |
| `evidence/gate2-red-test.{command.json,stdout.txt,stderr.txt,exit}` | `dotnet test` 真正 process exit **1**；完整原始 stdout／stderr 已保存 |
| `evidence/teacher19-gate2-red.trx` | **32 執行、32 assertion failure、0 pass／skip／abort／error**；SHA-256 `1af67f0fdd1f494c9efd86f4415873216e9c80824cebf1f638448e76be50cc9c` |

逐案失敗首行皆為 xUnit `Assert.*` 行為斷言，沒有編譯、discovery、testhost、相依或環境失敗。TRX、log 與 source snapshot 供主 agent 人工審查，**不得在審查通過前進入 Gate 3 fill**。正式庫本 Gate 未查寫；先前 Gate 1 正式查詢僅 SELECT。
