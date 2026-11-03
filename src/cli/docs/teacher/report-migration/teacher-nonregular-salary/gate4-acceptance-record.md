# 教10 Gate 4 隔離驗收紀錄

狀態：**隔離驗收與 Gate 4 主審通過；實作與證據 scoped commit `00ac443ff` 已建立（未推送）**。核定來源與決策見 [Gate 1 契約](contract-candidate.md)；預期與已觀測路徑見 [Expected Graph](expected-graph.md)、[Gate 3 Observed Graph](observed-graph.md)、[Gate 4 Observed Graph](gate4-observed-graph.md)。完整檔案 SHA、原始 log／exit／TRX 與隔離庫狀態索引見 [Gate 4 證據](gate4-evidence.json)。所有 SQL 寫入限本機 allowlist `IPWEB_TEACHER10_*_20261008`；正式庫零寫入。

## 原件、逐欄與首匯

TVEDB 114 年 12/09 整包 SHA `e192ae61b5e8145ddca0e83ab98a057459367664fc13ea39012ac715835138e8`，HEDB 114 年 12/22 修訂整包 SHA `bee5a1268928039652434e4afb0fdb307e834497d95cb9fda9c76b3498dc43bf` 均於驗收後再核對不變。兩份原件以核定三層表頭、各自 mapping 產生平面與 manifest；技職第 5／6 列說明有來源列號和原值追溯，高教不略過。來源校參照是先前已核對正式 206 校 digest `03c1ac848eecb7955318eb34682c8ae3d8df5e35275d56d9b80ecc928f841385` 的本機複本。隔離表由正式唯讀 schema 快照 SHA `3468f69eb18bc41960663494392df636a25d7d99597714d317caeb501a096cbb` 重播，16 欄及六欄唯一鍵與快照相同。

獨立 oracle 使用原件 `openpyxl`、十進位 AwayFromZero 規則及本機 206 校複本建立預期；它不讀受驗 Python 的轉換函式、CLI shaping 函式或正式 raw 值。TVEDB 119 原列／476 職級，HEDB 148 原列／592 職級；共比對 3,738 個原件至平面格、14,952 個 `--preview-rows` 候選欄位及隔離 SQL 的全部 1,068 筆 13 個固定／業務欄。金額與比率 `無` 在 SQL 以 CP950 位元組解碼後比對；另外驗證唯一 `RPT_SEQ`、12 字元業務鍵與交易時間格式。兩來源公開 CLI 各自首匯 exit 0，寫入 476＋592 筆；預設 process result 的正常列仍只計摘要，候選詳細 JSON 只留 `.local`。

## 重匯與異常案例

| 案例與隔離庫 | 實際結果 | 保護證據 |
| --- | --- | --- |
| MAIN 全重匯兩來源 | TVEDB 476、HEDB 592 職級全忽略；新增 0，問題列按 119／148 原件列分組 | 1,068 筆 raw、206 校參照及 `SYS_SEQ` 的整表 digest 前後完全相同 |
| PARTIAL 部分既存且值不同 | 每來源先 seed 1 職級 `ACTIVE=Y` 及不同金額／比率；TVEDB 新增 475／忽略 1，HEDB 新增 591／忽略 1，各原列其餘三職級補入 | seed 兩筆 digest 前後不變；差異列 `issues` 按原件列分組，四職級各列實際狀態；oracle 對其餘 1,066 筆核對 |
| HIST `0007` 歷史 key | 先 seed HEDB 舊 key `0000000A4983` 八筆，後匯 HEDB 592 筆；現行 key `00001820B2E6` 另新增八筆，HEDB 共 600 筆 | 舊八筆 digest 不變；兩組 key 各有八個不同自然鍵 |
| INVALID 合成數值 | 金額與比率各測空白、負值、非數字六案；高教數字金額／`無` 比率另測一案，均整來源批拒絕 | numeric-only 前後 raw／`SYS_SEQ` digest 同值；原列問題及四職級結果可辨認 |
| INVALID 合成分類與參照 | 未知類別、找不到學校各跳一原列；其餘有效列寫入四職級。另將校碼 `0003` 複製成兩個 ACTIVE 非舊 key，歧義原列跳過，有效列再寫四職級 | `issues` 分別保留被跳原列及四職級；歧義案例前後 raw +4 筆，無歧義 key 寫入 |
| ROLLBACK 真 SQL 故障 | 本機加 CHECK 約束使 `AP` bulk insert 失敗；公開 CLI exit 2，476 個待寫職級標回滾，119 原件列入 issues；移除約束後同來源重試 exit 0，新增 476 | 故障前後 raw 與 `SYS_SEQ` digest 完全相同；重試後獨立 oracle 逐欄 PASS |
| INDEPENDENT 來源交易獨立 | HEDB 先提交 592 筆，再以 TVEDB 專用 CHECK 約束故障；TVEDB exit 2、476 職級回滾 | HEDB 提交後與 TVEDB 失敗後的 raw／`SYS_SEQ` digest 完全相同，仍有 592 HEDB 筆 |
| MAIN 公開 CLI 結構拒絕 | 來源 SHA、來源 sheet、平面表頭各篡改一案，均 exit 2 且 `success=false` | 三案前後 raw、206 校與 `SYS_SEQ` digest 相同；篡改副本只留 `.local` |

## 最終檢查與界線

教10、教9與共用 class-hour C# 單元合計 85/85；architecture 37/37；CLI build 0 warning／0 error；教10 Python 3/3 與教9未宣告 skip 6/6。額外擴大 Python `test_teacher_*normalization.py` 一次因執行環境缺 `pytest` 而載入教 class-hour 測試模組失敗，非教10斷言失敗；該嘗試 log／exit 保留在證據索引，未宣稱廣域 Python suite GREEN。隔離驗收不代表正式庫匯入、報表 view 或發布已完成；這些均不在本次核定 raw 範圍。
