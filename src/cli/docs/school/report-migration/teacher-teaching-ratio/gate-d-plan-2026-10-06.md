# 校17 Gate D：四 flat profile、雙表 identity 隔離驗收

本計畫待 root 核可；目前只 render，尚未建立驗收庫或連線。全套 .NET 2864 passed／1 existing skip；真 Roslyn 46 types／7 bindings／559 calls／0 errors，Expected 未改。Python 首輪僅 tool layout 缺新 normalizer allowlist，已補精確入口並另存 final 結果；舊 log 保留。

- 唯一 endpoint `127.0.0.1,14381`，新容器 `udb-acceptance-school17-20261006`，新 DB `IPWEB_SCHOOL17_20261006`。使用 `core/operations/import-acceptance-db/run.py`，00／01／02／03／90 各一次，不執行 04，不 reset。02 DROP 限全新空庫首次。
- Bootstrap manifest `/tmp/udb-school17-evidence/bootstrap-reviewed/bootstrap-summary.json`，SHA `5a90dd7066828652c7860a96a484a6680e70875a977c2ed57d736befeffa9317`。每個 SQL 的 SHA 已入 manifest。
- 主表12欄（3int、7CP950 varchar、2decimal(10,2)）與明細10欄（4int、6CP950 varchar），全 NOT NULL／各單 rpt_seq PK。兩表 **synthetic IDENTITY(1,1)** 為離線 overlay，正式 identity metadata 未驗，nonidentity target 不支援。保 ERD 原檔不變。
- 四原件分別 bytecopy：technical_base147、technical_correction8、higher_113_2 74、higher_114_1 73；共302主列／1208明細每輪。修正8與base重疊，但各自獨立 append，**不稱合併最新修正 dataset**。raw XML→NPOI→最終2dp precision gate 已鎖；runner ratio oracle 直接讀原件 XML decimal，非 binary float。
- source union **148 synthetic schools**，ACTIVE Y／IsOld N，維持既有 v3 resolver 無 CURRENT filter 語意。SYS_B_PERIOD 113/2=PERIOD-113-2、114/1=PERIOD-114-1；SYS_RPT_MST 是 shared bootstrap 的 unused seed，runtime 不查 master。reference env OPENDATA／ULIST 均 pin 此庫；不記 credentials。
- **NO SEQ**：runtime 不配置或更新 SYS_SEQ。runner 只讀確認 seed0 全程不變；schema readiness 與 capacity 使用各表 sys.identity_columns.last_value，不用 MAX(rpt_seq) 推配置。

## 執行及核對

[runner](../../../../tools/acceptance/school_teacher_teaching_ratio_acceptance.py) 的 replay 先檢查真 DLL 路徑、endpoint/database/container binding、manifest SHA、兩表空列／last=null／SEQ0，並保存兩表 schema／PK、全部 source-derived refs。只各插一列 synthetic sentinel，SQL 自動 identity1，不寫 SEQ。

各 profile 先 JSON，核11主表 plan欄／9明細 plan欄、原件 raw numeric precision、四明細順序與source classification；JSON前後 DB 完全不變。接著四profile兩輪 noreset append，SQL主12／明細10欄全部核對、兩ratio及allocation sums、雙表各自generated identity、兩表共用單批slashclock、existing rows/sentinels不变。

各 profile 再對**第二張明細表預期最後一列 identity**加真 CHECK。讓第一表 Bulk 已執行才第二表失敗：整筆 transaction 兩表 rows／SEQ 回滾，兩個 identity last_value 的消耗 gap 完整保存；不 reseed、不reset。保存before／failure／drop／retry，移除constraint後同庫重試。四profile共4次rollback與12次成功batch；預期最後907主列／3625明細（各含1 sentinel），identity final值以實測為準，不能假設等列數。

最後核 schema／PK／refs／source SHA／sentinels 不變，交 root 獨立原件oracle。正式schema/reference未驗及原始course-network row81／formula-cache acceptance deferred保持可見；不宣稱 legacy 全等價。root E PASS後才 closeout／scopedcommit；回報hash/clean後停 exact container 保留資料，不push。
