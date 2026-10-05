# 研6離線驗收

2026-10-05；Contract 1.0.0，研6category 1。全部17份inventory來源（111／112／113年）均以原Excel正規化後驗收；這是匯入與模擬校群證據，不是正式資料發布或正式完整校群認定。

| Profile | 來源路徑版本 | DATA_SOURCE | 來源列 | 補零列 | 每輪主／從列 |
| --- | --- | --- | ---: | ---: | ---: |
| p00 | 11210/資訊公開/技專/第一次/研究類/研6.教育部學校衍生企業-以「校」統計.xlsx | TVEDB | 9 | 67 | 76／304 |
| p01 | 11210/資訊公開/技專/第三次/研究類/技專-研6.學校衍生企業-以「校」統計.xlsx | TVEDB | 9 | 67 | 76／304 |
| p02 | 11210/資訊公開/技專/第二次/研究類/研6.教育部學校衍生企業-以「校」統計.xlsx | TVEDB | 9 | 67 | 76／304 |
| p03 | 11210/資訊公開/校庫/第一次/研究類/研6.教育部學校衍生企業-以「校」統計.xlsx | MOE | 18 | 76 | 94／376 |
| p04 | 11210/資訊公開/校庫/第三次/研究類/高教-研6.學校衍生企業-以「校」統計.xlsx | HEDB | 18 | 9 | 27／108 |
| p05 | 11210/資訊公開/校庫/第二次/研究類/研6.高教學校衍生企業-以「校」統計.xlsx | HEDB | 18 | 9 | 27／108 |
| p06 | 11310/資訊公開/技專/第一次/研究類/研6.教育部學校衍生企業-以「校」統計.xlsx | TVEDB | 75 | 1 | 76／304 |
| p07 | 11310/資訊公開/技專/第三次/研究類/研6.教育部學校衍生企業-以「校」統計.xlsx | TVEDB | 75 | 1 | 76／304 |
| p08 | 11310/資訊公開/技專/第二次/研究類/研6.教育部學校衍生企業-以「校」統計.xlsx | TVEDB | 75 | 1 | 76／304 |
| p09 | 11310/資訊公開/高教/第一次/研究類/研6.教育部學校衍生企業-以「校」統計.xlsx | HEDB | 15 | 12 | 27／108 |
| p10 | 11310/資訊公開/高教/第三次/研究類/研6.教育部學校衍生企業-以「校」統計.xlsx | HEDB | 15 | 12 | 27／108 |
| p11 | 11410/資訊公開/技專/第一次/研究類/研6.教育部學校衍生企業-以「校」統計.xlsx | TVEDB | 74 | 2 | 76／304 |
| p12 | 11410/資訊公開/技專/第三次/研究類/研6.教育部學校衍生企業-以「校」統計.xlsx | TVEDB | 73 | 3 | 76／304 |
| p13 | 11410/資訊公開/技專/第二次/研究類/研6.教育部學校衍生企業-以「校」統計.xlsx | TVEDB | 74 | 2 | 76／304 |
| p14 | 11410/資訊公開/高教/第一次/研究類/研6.教育部學校衍生企業-以「校」統計.xlsx | HEDB | 13 | 14 | 27／108 |
| p15 | 11410/資訊公開/高教/第三次/研究類/研6.教育部學校衍生企業-以「校」統計.xlsx | HEDB | 13 | 14 | 27／108 |
| p16 | 11410/資訊公開/高教/第二次/研究類/研6.教育部學校衍生企業-以「校」統計.xlsx | HEDB | 13 | 14 | 27／108 |

每輪原始596列加模擬校群補零371列，主967列／從3868列；兩輪34次不重設匯入，加一次p00故障後成功retry（76／304列）、原有sentinel各1，最終主2011／從8041。校庫第一次p03原路徑無高教token，DATA_SOURCE=MOE且補技專校群；依legacy保留，不以目录分類覆蓋。

## 驗收結果

- 原Excel→normalized逐格、JSON主14／從9欄、SQL ordered全欄、筆數及numeric exact Decimal合計全部通過。四員工固定順序；未省略0、不去重原來源或business id。
- schema gate逐欄ordinal/name/type/length/nullability/precision/scale、兩表identity、CP950通過；五種錯誤schema皆CLI exit2/TargetSchemaMismatch/零新增且恢復後sys.columns完全同最初。
- 17 JSON前後均保存兩表全列＋7reference快照並exact比較不變，沒有把意外DB寫入當下一輪既有資料。每次CLI保存argv、stdout/stderr（敏感值redact）、exit、時間窗口與七stage traces；audit timestamp落在各次執行窗口，主從同批時間相同。
- 從表CK_RESEARCH6_ROLLBACK真547錯誤，CLI exit2、前五stage成功、Commit失敗；主identity由5903前進6131证明主bulk已執行，兩表原有全列及reference均回滾保持。刪除故障CHECK後重試成功；identity gap不誤認交易失敗。
- Reference共有104 master（100來源ID＋4sentinel）、105 SBRD projection、5 combo；含old／Closed、inactive、missing combo、重複join。七reference表含SYS_SEQ完整行全程不變，SEQ_RPT=0；runtime沒有配號。
- 原17檔SHA前後一致。source/key/cohort、column/id/date/value/sum證據分開保存。

## 目標、收據與限制

專用container `udb-acceptance-research6-20261005`，ID `ed698a7626327afa1128d7c600cb277e84e3d3a54fadea54ac655c63a6c29935`；`127.0.0.1:14357`，`IPWEB_RESEARCH6_20261005`。未動其他container、未連正式DB。

- 最終receipt：`src/cli/.local/research6-replay-20261005/receipt.json`，SHA `582ff3ec0fb80d9c942b5ca14c77c3e4c5135dc09c5c62612a793abc61cd67c3`。
- Bootstrap最終bundle：`src/cli/.local/research6-bundle-20261005-attempt3/`，manifest SHA `f68f9249902a4d9bccbab2db47bf1fc1f5f150bb2b705ddcb3a250f47790c43f`。失敗operation與空庫recovery見`src/cli/.local/research6-bootstrap-recovery-receipt.json`，不覆寫失敗receipt。
- 全17normalized與manifest：`src/cli/.local/research6-normalized-20261005-attempt2/`。
- Fresh執行lock：`src/cli/.local/research6-execution-lock-20261005.json`，SHA `820c17b75d77e84892068cbf98a29a394b4431c5ffd5d6cc6f32d7bd406ad005`；runtime/source/34binary/69normalized artifacts在replay前核定。
- runner：`src/cli/tools/acceptance/research_spin_out_acceptance.py`，執行SHA `de28c0f210c67669d472f9838daef031cc872137847e803568e1db6636021f10`；全流程exit0，log `/tmp/research6-replay.log`。

Identity主(101,3)／從(1001,7)、CP950、SIM-key及source union cohort均為明示離線fixture。兩ERD的trx_user取代legacy TRX_USER_KEY是root已審的欄位修正；正式schema／identity／collation仍NOT_VERIFIED，正式reference replay NOT_RUN。正式資源到位需新隔離庫重建同來源重播，不可就地更換key冒稱升格。

## 測試與架構

Contract及Expected先鎖；骨架有效RED61FAIL／1控制組PASS；root修正另5FAIL／62PASS後填充GREEN。最終專屬67PASS，全.NET1747PASS／1既有正式參照SKIP；Python383PASS／28subtests。Observed32types／7bindings／360calls，semantic0／差異0；root Gate1/2/3 receipts另列。實資料最終root獨立驗收已PASS，見[root獨立驗收紀錄](root-acceptance-review.md)；獨立oracle重讀原Excel與reference，另直接讀固定容器核對完整資料，不以runner自報取代。
