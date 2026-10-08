# 教6 Gate 2 前處理證據

狀態：**原件前處理與唯讀對帳已經主 agent Gate 2 審查通過**。本證據只涵蓋已核定 114 單表與共用 Python；CLI 與 SQL 結果另見[驗收紀錄](acceptance-record.json)。

- 原件：`local-imports/11410/資訊公開/教育部/統計處/教職類/教6.近3學年度專任教師數增減比率-以「校」統計.xlsx`／`工作表2`，SHA-256 `35f8b69c6637a3ee81a9bf113d7db1109e740777bcf92ee0d731085e4049c6fa`。
- mapping：[normalization.json](normalization.json)，SHA-256 `66c66a6feb2f65cf7470c26a46a676b53e3d2b1c1e8416c975bc3bb71993b3ea`。精確工作表、單列表頭、12 欄一對一映射、首個實體空白列前停止，未授權資料值轉換。
- 執行：`python3 src/cli/tools/excel/normalize_excel.py --source <上述原件絕對路徑> --config src/cli/docs/teacher/report-migration/teacher-growth-rate/normalization.json --out src/cli/.local/teacher-growth-rate-preprocessing-20261008`；process exit 0，batch `success=true`，成功 1／失敗 0，資料列 147。
- 產物：`src/cli/.local/teacher-growth-rate-preprocessing-20261008/` 下 `*.normalized.xlsx`、`*.manifest.json`、`*.validation-report.json`；manifest 記來源第 2–148 列連續對應輸出第 2–148 列，12 欄映射 `[1..12]`，產物 SHA-256 `eb46f20643d0369c57333ba75d449e57ea2888ce44280f81c46bdd87761c73d1`，manifest SHA-256 `33979dfb2cd2e76f67e3c3183a44557e2fcaa969ab790a83149764c869fd9e3b`，轉換報告 SHA-256 `2f6fabc4190e0c42859e6eefae91b7fb1bde5aea3ff0b6d1b6fb6afbf15de314`。
- 獨立於 mapping 的原件 OOXML 文字核對：以核定原件 `工作表2` 與平面產物相同工作表逐格讀取底層 XML，表頭加資料共 148×12 格，**原值文字差異 0**。三個比率欄合計 441 格，底層十進位數量化至小數四位後，與 openpyxl 顯示的單表數值量化至小數四位相比，差異 0。

原件 OOXML `J2` 存 `-0.28000000000000003`，`J4` 存 `0.14000000000000001`，`J148` 存 `133.33000000000001`；平面產物忠實保留這些底層文字。試算表的兩位顯示分別為 `-0.28`、`0.14`、`133.33`；目標 `decimal(10,4)` 值相同。這是原件底層表示與顯示值的差別，共用 Python 未新增偏移，也未改寫百分比。
