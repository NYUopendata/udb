# 研2逐年度匯入獨立審查

## Findings

全部十個指定 profile 的原件至 raw 匯入驗收，獨立複核 PASS_WITH_DISCLOSED_LIMITS，無阻擋 finding。執行前指出的初始 24,013 列、SEQ_RPT 24,012 與最新兩 profile ID assertions 已補上。113 年最新來源及 105–112 年逐年來源均已複核，並驗證 rollback/retry。

## 已獨立複核的證據

證據目錄：`src/cli/.local/research-2-acceptance/annual-replay-20261005/`。

獨立唯讀檢查腳本：`src/cli/.local/research-2-acceptance/independent-review-20261005.py`；最新年度檢查收據：`src/cli/.local/research-2-acceptance/independent-review-latest.receipt.json`。執行指令：`python3 src/cli/.local/research-2-acceptance/independent-review-20261005.py`。

全年度追加複核指令：`python3 src/cli/.local/research-2-acceptance/independent-review-20261005.py --all`，exit 0；完整收據：`src/cli/.local/research-2-acceptance/independent-review-all.receipt.json`。

以另行編寫的唯讀 Python 檢核，未呼叫 runner 的 expected-row／compare helper；由 openpyxl 重讀原件與 normalized workbook，再由 Decimal 及既定十二桶映射重算預期值，與 JSON artifact 及 SQL before/after snapshots 比較。

| 來源 | 原件列數 | 每輪目標列數 | JSON | SQL 第一輪 | SQL 第二輪 |
|---|---:|---:|---|---|---|
| hedb-113-third | 85 | 1,020 | PASS | PASS | PASS |
| tvedb-113-third | 74 | 888 | PASS | PASS | PASS |
| tvedb-112-annual | 78 | 936 | PASS | PASS | PASS |
| tvedb-111-annual | 80 | 960 | PASS | PASS | PASS |
| tvedb-110-annual | 81 | 972 | PASS | PASS | PASS |
| tvedb-109-annual | 82 | 984 | PASS | PASS | PASS |
| tvedb-108-annual | 83 | 996 | PASS | PASS | PASS |
| tvedb-107-annual | 83 | 996 | PASS | PASS | PASS |
| tvedb-106-annual | 90 | 1,080 | PASS | PASS | PASS |
| tvedb-105-annual | 90 | 1,080 | PASS | PASS | PASS |

- 原件 SHA-256 與 provenance 相符，normalized SHA-256 與 manifest 相符；兩 workbook 的十六欄正規化文字逐列一致。
- 每輪十五個 target 欄位核對通過，包含十二桶分類、金額、學年、來源、reference 對應、產生鍵值、identity 與 audit 欄位；timestamp 位於該次程序開始／結束的一秒容差內。
- JSON 執行前後全表 snapshot 完全相同；SQL 每輪所有舊列保留原值，其他資料表除 SEQ_RPT 按新增列數增加外不變。
- 兩輪沒有 reset，各 profile 的後一輪 before 等於前一輪 after。
- 高教 1R10 不存在於隔離 reference，每輪十二筆 UNIVERSITY_KEY 均依既有 fallback 寫入 `-`。
- 各歷史年度 provenance 的原列索引等於獨立重讀原件、依年度篩選的全部列索引；原件對應列、年度複本與 normalized 十六欄文字完整一致，667 列未漏取或重複分配。
- 跨 profile 的所有 before/after snapshots 連續相接；最後一輪之後的真 CHECK 失敗 exit 2，問題訊息含本次 constraint 名稱，失敗前後全資料表及 SYS_SEQ 相同。移除 constraint 後 retry 的十五欄與最新高教來源一致。
- 最終 snapshot 為 44,857 列、SEQ_RPT 44,856；其值與獨立重算各 profile 兩輪及高教 retry 增量相符。evidence-hashes.json 所列證據均重新計算 SHA-256 且相符。

## 文件一致性

已檢閱本輪逐年度驗收文件、清單 YAML／Markdown 與最新 handoff／worklog 段落。指定來源完成、未提交、正式 reference／schema 未驗證及跨表呈現排除的敘述與證據一致。JSON／SQL 次數已修正為一次 JSON、兩輪 SQL；YAML 已加入 historical_replay_fields_scope，將原先 final_raw_rows／root review 等欄位明標歷史範圍，文件精確度建議已處理。

## 限制

本審查核對離線 evidence，不聲稱正式 schema／reference 完整。校名未持久化於本 raw table；教師分母、平均值與呈現時的校名一致性不屬匯入驗收。十六欄一致係既定 trim／字串轉換後的文字一致，不是 Excel 儲存型別或二進位一致。

本審查未執行資料庫 mutation，亦未 commit／push。Build 與 435 項 Python 測試為主 agent 提供的驗證結果，非本 reviewer 重跑。
