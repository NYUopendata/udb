# 校1-2 離線驗收紀錄

狀態：`CLI_DONE`，限 114 學年度兩份已列明平面來源的離線 migration 驗收。工作樹 `/home/cys/core/projects/udb-research`，分支 `refactor/research`。

| 來源 | 原始資料列 | 每次展開筆數 | 資料來源碼 |
| --- | ---: | ---: | --- |
| 高教 | 74 | 1184 | HEDB |
| 技專 | 73 | 285 | MOE（完整路徑的教育部最後覆蓋） |

技專共有14分類表頭，但缺席儲存格不產生費用列；不是73×14。高教有16分類，19種既有分類映射全部有單元案例。原件及 byte-copy 的 SHA 均保持不變，完整路徑與 SHA 見 `source-facts.json`。

## 資料庫驗收

專屬容器 `udb-acceptance-school12-20261005`，端點 `127.0.0.1:14365`，資料庫 `IPWEB_SCHOOL12_20261005`。新容器 ID、loopback binding 在任何 SQL 前確認；既有其他容器未變更。SQL 及 CLI 連線均限定本機，未連線正式資料庫。

- 13欄順序、型別、長度、nullable FEE、CP950及fixture identity(101,3) 已確認。
- 參照為來源推導的模擬主檔；另含 reorganized、缺 state、missing master。使用核准 shared lookup v3，不映射後繼校 key。
- JSON兩來源逐欄對照原始 ZIP/XML oracle；資料庫 rows／SEQ 不變。
- 先置入1筆既存 sentinel，再連續兩輪各匯入兩來源，期間不清空、不 reset。
- 各來源另執行真 bulk CHECK constraint 失敗：全部既存 rows 及 SEQ_RPT 完全不變，移除測試 constraint 後各自 retry 成功。identity 可留下空號。
- 每批依來源順序比對全部13欄、fee文字及可解析數值分組合計；業務key逐筆依SEQ核對，identity另按101/3及已觀測失敗空號精確核對。
- Runtime schema 負例 FEE長度49，以及SEQ負值／溢位，均在寫入前拒絕；各負例後恢復fixture並驗狀態不變。

| 批次 | 筆數 | SEQ前 | SEQ後 |
| --- | ---: | ---: | ---: |
| round1-profile0 | 285 | 1 | 286 |
| round1-profile1 | 1184 | 286 | 1470 |
| round2-profile0 | 285 | 1470 | 1755 |
| round2-profile1 | 1184 | 1755 | 2939 |
| retry-profile0 | 285 | 2939 | 3224 |
| retry-profile1 | 1184 | 3224 | 4408 |

最終4408筆、SEQ4408＝sentinel1＋3×(285＋1184)。兩次失敗的identity分別8915→8918、9773→9776，rows與SEQ均完整回滾。

## 測試與證據

原始有效RED：53項.NET＋5項Python，全為 assertion failure；編譯與discovery成功，root審核後才fill。後續新增parent symlink／styled blank及format3反例先失敗後修正，原RED快照未回填。

- .NET solution：1989通過、1略過。略過項為綁定其他專屬端點的既有optional university SQL integration test，未為本次改動其端點限制。
- 校1-2：71項通過，含7種schema drift、manifest各欄hash/path、symlink及數值format負例。
- Python suite：447通過、28 subtests通過。
- Fresh semantic Roslyn：27 types、7 bindings、270 calls、0 semantic error、0 contract drift；Expected與契約SHA未變。排版後另保存token序列完全相同及fresh scan證據。

`evidence/manifest.json` 索引封存的原始log、exit、TRX/XML、stub/test SHA、SQL原始逐欄結果及rollback快照；`evidence/school12-evidence.tar.gz` 不含credentials或Excel複本。完整本地工作證據保留於 `src/cli/.local/school12/`。

## 範圍限制

正式schema／reference未驗證；正式RPT_SEQ identity未知，本次fixture設定不代表正式事實。未驗多列表頭原件或其他年度，不代表正式發布／匯入完成。沒有修改legacy、原件、正式資料庫，未合併到school工作樹或推送。
