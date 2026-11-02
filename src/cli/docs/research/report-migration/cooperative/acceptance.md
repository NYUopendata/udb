# 研7離線驗收

2026-10-05；Contract1.0.0。14份原Excel共320列、111–113年均經shared normalization；原Excel至SQL為Tier A。正式schema NOT_VERIFIED、正式reference NOT_RUN，模擬校群不代表正式完整校群或資料發布版本。

| Profile | 來源相對路徑 | DATA_SOURCE | 來源列 | 補零列 | 每輪主／從 |
| --- | --- | --- | ---: | ---: | ---: |
| p00 | 11210/資訊公開/技專/第一次/研究類/研7.高教學校合作企業新事業部門-以「校」統計 - Copy.xlsx | TVEDB | 3 | 73 | 76／304 |
| p01 | 11210/資訊公開/技專/第三次/研究類/技專-研7.學校合作企業新事業部門-以「校」統計 - Copy.xlsx | TVEDB | 3 | 73 | 76／304 |
| p02 | 11210/資訊公開/技專/第二次/研究類/研7.高教學校合作企業新事業部門-以「校」統計 - Copy.xlsx | TVEDB | 3 | 73 | 76／304 |
| p03 | 11210/資訊公開/校庫/第一次/研究類/研7.高教學校合作企業新事業部門-以「校」統計.xlsx | HEDB | 1 | 6 | 7／28 |
| p04 | 11210/資訊公開/校庫/第三次/研究類/高教-研7.學校合作企業新事業部門-以「校」統計.xlsx | HEDB | 1 | 6 | 7／28 |
| p05 | 11210/資訊公開/校庫/第二次/研究類/研7.高教學校合作企業新事業部門-以「校」統計.xlsx | HEDB | 1 | 6 | 7／28 |
| p06 | 11310/資訊公開/技專/第一次/研究類/研7.技專學校合作企業新事業部門-以「校」統計.xlsx | TVEDB | 75 | 1 | 76／304 |
| p07 | 11310/資訊公開/技專/第三次/研究類/研7.技專學校合作企業新事業部門-以「校」統計.xlsx | TVEDB | 75 | 1 | 76／304 |
| p08 | 11310/資訊公開/技專/第二次/研究類/研7.技專學校合作企業新事業部門-以「校」統計.xlsx | TVEDB | 75 | 1 | 76／304 |
| p09 | 11310/資訊公開/高教/第一次/研究類/研7.高教學校合作企業新事業部門-以「校」統計.xlsx | HEDB | 4 | 3 | 7／28 |
| p10 | 11310/資訊公開/高教/第三次/研究類/研7.高教學校合作企業新事業部門-以「校」統計.xlsx | HEDB | 4 | 3 | 7／28 |
| p11 | 11410/資訊公開/技專/第一次/研究類/研7.技專學校合作企業新事業部門-以「校」統計.xlsx | TVEDB | 73 | 3 | 76／304 |
| p12 | 11410/資訊公開/高教/第一次/研究類/研7.高教學校合作企業新事業部門-以「校」統計.xlsx | HEDB | 1 | 6 | 7／28 |
| p13 | 11410/資訊公開/高教/第二次/研究類/研7.高教學校合作企業新事業部門-以「校」統計.xlsx | HEDB | 1 | 6 | 7／28 |

每輪320來源＋261模擬校群補零＝581主／2324從；兩輪28次不reset匯入，再p00真失敗後成功retry（76／304），既有category1主／從各1，最終主1239／從4953。全部新主category2/investment0，ID保持MOE-r6尾2；p05同值第二sheet不重複匯入。

## 驗收事實

- 原Excel與normalized逐格相等；JSON主14／從9欄、SQL ordered全欄、筆數、主count/investment/feedback exact Decimal sums、四類employee sums皆PASS。每profile來源／補零分開計數。
- 兩表sys.columns逐ordinal名稱/type/length/nullability/precision/scale/identity/codepage與contract一致；audit_name、nullable、precision、scale、identity五負向皆TargetSchemaMismatch/零新增，恢復後schema及reference完全等於初始。
- 14 JSON前後全target/reference快照一致，無DB寫入；每次輸出全新artifact。主從批次時間同一值且落在CLI呼叫時窗。
- 28 SQL成功批次不reset或reseed；每次所有既有列（含category1 sentinel及前批category2）全欄不變，7reference與SYS_SEQ完全不變。
- child CK_RESEARCH7_ROLLBACK真547失敗，主identity由3587前進3815證明主bulk先執行；target兩表及reference完整快照回滾保持，移除CHECK復原schema後retry成功。identity gap不計為資料缺損。
- 84 master=80來源校碼聯集＋4sentinel；含old/Closed、inactive、missing combo、重複join。來源學校名只供原始provenance，reference names/keys皆明示SIM fixture。
- 原14檔SHA前後相同；107個runtime/normalized/tool/contract/binary lock驗收前固定，未使用正式DB設定。

## 證據與限制

- receipt：`src/cli/.local/research7-replay-20261005/receipt.json`，SHA `2181d9f713f920a356a636339dc7cdb9679f71ba0326945a65bf3bf144a682b1`。
- bootstrap：`src/cli/.local/research7-bundle-20261005/`，manifest SHA `05f964b3da9bbd74ce1ed0cb684c2f8319507b6a9996b6d0a18d6bf0b1b3ef90`；operation result `src/cli/.local/udb-acceptance-research7-20261005/result.json`。
- 新container `udb-acceptance-research7-20261005`，ID `8c85e2bb20acaf2fb99fe90b800ae91d05608eff81bb0fe077224615f2da3298`；127.0.0.1:14359，IPWEB_RESEARCH7_20261005。保留供複核，不reset。
- normalized：`src/cli/.local/research7-normalized-20261005/`；execution lock `src/cli/.local/research7-execution-lock-20261005.json` SHA `2a27ad681fef633d1b7af5b1fe187612b8e23b46fb9c756f4ce30d5e83dee36a`。
- full replay `/tmp/research7-replay.log` exit0；runner `src/cli/tools/acceptance/research_cooperative_acceptance.py`，獨立原Excel/snapshot oracle，不以JSON當SQL expected。

Identity(101,3)/(1001,7)、CP950、SIM-key及模擬校群是explicit offline overlay。ERD trx_user取代legacy TRX_USER_KEY已root審；正式schema/identity/collation未核、正式reference replay未執行。正式資源到位須新隔離庫重建/同來源重播再升格；共用SQL schema error既有文案仍稱研6，但code與14/9共表檢查一致，保留為診斷文案限制。

## 測試與審查

Skeleton可建置，63有效FAIL／16共享控制PASS；Expected先鎖才填充。Observed32types/7bindings/359calls/semantic0/drift0，root前三gate PASS_WITH_DISCLOSED_LIMITS；新79測試全PASS，完整.NET1826PASS／1既有formal SKIP／0FAIL，Python406PASS。既有nullable/xUnit warnings不冒稱零warning。最終root獨立驗收OFFLINE_ACCEPTED，另見root-acceptance-review.md；正式限制保持。
