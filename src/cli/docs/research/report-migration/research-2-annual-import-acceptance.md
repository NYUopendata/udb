# 研2逐年度原件匯入驗收

狀態：ANNUAL_RAW_IMPORT_OFFLINE_ACCEPTED。驗收日期2026-10-05；依使用者核准的[範圍修訂](research-2-import-scope-amendment.yaml)，只判定各年度原件經既定映射至raw table的一致性。正式schema NOT_VERIFIED、reference NOT_RUN；本次本地提交保存，未push。

## 驗收範圍

研2沿用研1 `research-industry-cooperative-research-project import` 與 `SIRD_INDUSTRY_COOPERATIVE_RESEARCH_PROJECT`，沒有新增研2 importer。先驗最新資料年度113的高教／技專第三次來源，再驗105–112跨年原件的各年度。目錄11410是交付批次，不是資料年度114。

各profile各自執行一次JSON與兩輪SQL，不reset。下表僅代表指定來源；不宣稱其他尚未選定的workbook全覆蓋。

| 年度 | Profile | 原始列 | 每輪target列 | JSON／SQL雙輪 |
| --- | --- | ---: | ---: | --- |
| 113 | hedb-113-third | 85 | 1020 | PASS |
| 113 | tvedb-113-third | 74 | 888 | PASS |
| 112 | tvedb-112-annual | 78 | 936 | PASS |
| 111 | tvedb-111-annual | 80 | 960 | PASS |
| 110 | tvedb-110-annual | 81 | 972 | PASS |
| 109 | tvedb-109-annual | 82 | 984 | PASS |
| 108 | tvedb-108-annual | 83 | 996 | PASS |
| 107 | tvedb-107-annual | 83 | 996 | PASS |
| 106 | tvedb-106-annual | 90 | 1080 | PASS |
| 105 | tvedb-105-annual | 90 | 1080 | PASS |

## 原件與目標一致性

- 最新113來源直接使用原件；來源路徑與SHA見既有研1契約的 `hedb-113-third`、`tvedb-113-third`。
- 歷史來源為研2舊契約中的667列跨年raw，SHA `9e4ac0bb82097a7976fce0dd8ff578459a2946b97d8c844993f8c052372abd0e`。逐年度複本保留原列順序、原始列號與全部16欄內容；經既有字串化／trim規則比較，不宣稱XLSX型別或bytes相同。全部原件SHA前後不變。
- 每來源列依既有規則展開12桶；JSON及SQL完整15欄核對，包含年度、來源、金額、代表單位、學校key、固定metadata、生成key、identity及稽核時間。校名不是raw持久化欄；來源文字保留，不自行統一跨年校名。
- 各輪所有既有列、其他年度資料及參照表保持不變；僅SYS_SEQ業務序號作預期增量。DB-owned identity獨立驗證，不由業務key反算。
- 最新高教 `1R10` 不在本次112年模擬名冊中，依既有缺鍵規則持久化 `UNIVERSITY_KEY=-`。歷史缺碼各profile列於receipt；這是已揭露的lookup fallback，不能稱正式校碼／key對應完整。
- 教師分母、每師平均及view校名投影屬跨表／呈現範圍，未列入本次匯入完成gate；舊四校名稱差異保留為歷史比較，不再阻擋匯入。

## 真實SQL結果

沿用固定container `udb-acceptance-research-derived-20261003`，ID `9aa82b9efd45b008ca1ac60fb76b0384d402503fa11a3421c19c0e26645a4f2a`，`127.0.0.1:14348`，DB `IPWEB_RESEARCH_DERIVED_20261003`。本輪重啟原停止容器；不重設、不清除舊資料，未連正式DB。

起點24013列／SEQ24012；十個profile各自兩輪後，施加本輪CHECK使真正bulk Commit失敗，完整資料表與序號回復before-state，移除本輪constraint後retry成功。最終 **44857列／SEQ44856**。IDENTITY(101,3)、CP950及162校reference為離線fixture，非正式metadata。

## 驗證與證據

- 目前HEAD `57c85b475`；本輪runtime無變更，未重掃Roslyn，沿用既有架構審查。
- build skill collect/execute成功：8項既有CS8602警告，沒有build error；event `6fa58ac5-d728-4d1e-bc06-e65b329caf59`。
- test skill完整Python：435 passed。先前兩次啟動分別缺pytest／openpyxl；以既有環境補足import path後通過，未安裝或修改依賴；提交前另完成完整.NET suite：1918 passed、1 formal-reference skipped、0 failed。
- 獨立複核PASS_WITH_DISCLOSED_LIMITS，10 profiles與rollback/retry全部通過，294個證據hash相符；收據 `src/cli/.local/research-2-acceptance/independent-review-all.receipt.json`。
- [獨立審查](../../../../../plan/reviews/migration-batch-closeout/2026-10-05-research2-annual-second-agent-review.md)；[legacy對照](../../../../../plan/reviews/migration-batch-closeout/2026-10-05-research2-annual-mapping-template.md)。
- 建置／測試事件與先前啟動失敗紀錄：`src/cli/.local/research-2-acceptance/annual-verification-20261005/`。
- 本地證據：`src/cli/.local/research-2-acceptance/annual-replay-20261005/`，逐profile provenance、JSON、CLI exit/stages、before/after完整snapshot、各輪rows、rollback與hash清單。
- `receipt.json` SHA-256：`7a9db669271cc9c6b79740cc85c5a6a1a0eb5fd58390a5cb73724e962479b0e8`。
- Session runner `annual-replay-20261005.py` SHA-256：`e21e02010a3a17076e31f07c70a6256efeb19e4a7b8bd2543a4b3cbc67cdf59f`；僅本次驗收使用，不是新產品入口。

原鎖定derived contract及歷史replay收據保持原樣；本次更新驗收範圍與清單，不以修改舊expected或收據消除差異。
