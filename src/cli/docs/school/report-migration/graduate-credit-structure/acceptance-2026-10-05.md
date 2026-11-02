# 校3 離線驗收紀錄

範圍：`udb-school`／`refactor/school`，11410第三次目錄的114學年度高教／技專真來源，原件唯讀。契約與 Expected 在填充前由 root 依本輪自主監控授權審查；0.2.0 數值顯示修訂有獨立增量 RED 與重新鎖定證據。

| 來源 | 原始列 | 通過篩選列 | 每次目標列 | AREA 配額 |
| --- | ---: | ---: | ---: | ---: |
| 高教 | 5,713 | 5,713 | 57,130 | 5,713 |
| 技專 | 3,104 | 3,101 | 31,010 | 3,104 |

兩來源各做 JSON 預覽、SQL 連續兩輪無 reset，再各自施加 CHECK constraint 造成 bulk failure，核對全部既存資料與兩段序號回滾，解除 constraint 後各 retry 一次。兩輪共176,280筆，含 retry 共264,420筆業務資料＋1 sentinel；最終 SEQ_RPT=290,872。SEQ 包括 AREA 與 business keys，與 DB identity(101,3)分離；失敗 identity 有空號而不回填。

AREA_ID 保留原來源列 ordinal，技專3個中心篩除後仍占 AREA 配額。各來源列的10分類共用 AREA，不同列不合併。分類/科目學分合計逐組核對；每個來源、批次、20欄逐列比較，timestamp 限定 CLI process 時間窗。NoCenter 依實作條件，不依相異註解：中心排除；不分且 Total=0 排除；一般學系 Total=0 仍保留。

獨立 runner 以原件 XML 與唯讀 reference snapshot 推導 expected，不取 CLI JSON 作 expected。JSON 數字由 Decimal 解析。高教 J1356 XML `154.19999999999999` 的 NPOI 2.7.0 實際顯示與 decimal.Parse 為 `154.2`；0.1.0 首次 JSON 差異及原件、原庫保留。root 核定有限 numeric display profile，65,947個來源 numeric cells 全數與 NPOI display 相同。支援精度範圍外拒絕，文字 credits 與 Rules 不做同樣捨入。SQL numeric(10,2) 的正負 midpoint CAST 已獨立驗證。

第一次驗收只建立 sentinel、完成 guard 負例與首份 JSON，尚無業務 SQL 匯入。修訂後以 exact container ID、20欄 sentinel/SEQ1/identity101、原 schema/reference snapshots、原件與 normalized/manifest hashes、receipt SHA gate 續跑到新的 acceptance-v2 目錄，沒有重插 sentinel 或 reset；首輪失敗 evidence 保留。

環境：container `udb-acceptance-school3-20261005`，ID `4e8c181c4825b2c076b8e5e63a78db0c8a6de09d0497650d8426bde556b73ecc`，loopback `127.0.0.1:14369`，database `IPWEB_SCHOOL3_20261005`。只套用00/01/02/03/90；未執行04。其他既有 container ID 保留。

20欄型別、長度、numeric(10,2)、NULL、PK、identity seed/increment、NVARCHAR 實際 collation 首尾一致；四份 reference snapshots 前後一致。歷史 HEIP ERD 的第4欄 RPT_MST_KEY 與 legacy YEAR 相異，本次明示採 YEAR nvarchar(12) fixture overlay，沒有臆測 YEAR→RPT_MST_KEY。正式 schema/identity/reference 尚未驗證；學校與學制為 synthetic source-derived，學制 ACTIVE=N 驗證沒有額外 ACTIVE 篩選。未連正式 DB，未部署、未 push。

build 成功；完整.NET 1,761 passed／1 skipped，Python350 passed。原49個.NET與8個Python有效 RED，以及0.2.0增量8個.NET assertion RED 均先由 root review 才 fill；57個校3.NET cases green。Roslyn 28types／7bindings／301calls／0errors，Expected 只經核定更新契約版本與 hash，架構內容不變。

root 以獨立 openpyxl reader 重讀兩原件，六批業務欄、分類學分、AREA/keys/clock、兩 rollback 全 snapshot 與 final 保留前批及 sentinel 均 PASS；腳本與結果一併封存。機器收據見[acceptance-receipt.json](acceptance-receipt.json)，詳細來源與限制見[README](README.md)及[數值修訂](numeric-amendment.md)。封存保留完整 raw logs、RED snapshots/TRX/JUnit、JSON、SQL每批結果與rollback/final snapshots，不包含連線憑證。
