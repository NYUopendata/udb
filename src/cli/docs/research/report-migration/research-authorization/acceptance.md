# 研3離線驗收

2026-10-05，Contract1.0.1，最新Observed `observed-graph-amended2.json`。11410最新第三次兩份原Excel、資料年度113；歷史17份中的其餘15份不在本次驗收範圍。正式schema NOT_VERIFIED，正式reference NOT_RUN。

| Profile | 原Excel列 | 每輪target | 七項合計（ROC/PATENT、ROC/NEW_ITEM、US/PATENT、OTHER/PATENT、OTHER/NEW_ITEM、AUTHORISED/PATENT、AUTHORISED/NEW_ITEM） |
| --- | ---: | ---: | --- |
| tvedb_114_third | 61 | 427 | 816 / 0 / 33 / 18 / 0 / 61 / 1 |
| hedb_114_third | 62 | 434 | 947 / 3 / 234 / 245 / 0 / 413 / 5 |

每輪123來源→861列，兩輪4次不reset匯入共1722列，bulk失敗後技專重試427列，另既存sentinel1列，最終2150列、SEQ_RPT2150。每來源列獨立七筆、0與原代表單位保留，無補零、分組或去重。

## 已驗證

- 共享normalization保留原raw/座標；高教434numeric→text為准許承載，原型別仍為件數判讀權威。原Excel SHA前後不變，七合計由獨立XML oracle重算。
- 真sys.columns依ordinal核對15欄名稱/type/length/nullability/precision/scale/identity/codepage，identity(101,3)、CP950。schema name/nullability/length/codepage/identity五個真SQL負向皆TargetSchemaMismatch且零寫入；完整schema恢復一致。
- 兩JSON preview全15欄比對，report與全部reference/sequence前後快照一致；新artifact、placeholder identity/key，無序號消耗。
- 兩輪與retry全部新列15欄、筆數、七合計、key十六進位、identity連續step3、單一batch clock及CLI時間窗比對PASS。每批之前所有既存列完整不變。
- B25真SQL missing/negative/exhausted sequence三例，完整before/after相同，依序SequenceMissing/InvalidSequence/SequenceExhausted，恢復原序號記錄，不reset。
- D02五組明示synthetic negative（前後含空白的非數字字串 `  bad  `、兩種極小尾小數、Int32兩邊越界）各跑JSON及MSSQL，共10次真CLI；exit2、InvalidCount的sourceFile/row3/column11/header/raw逐字一致，artifact不存在、所有report/reference/sequence快照不變。Synthetic負向來源不冒稱真Excel或formal reference。
- CK_RESEARCH3_ROLLBACK真bulk CHECK失敗，前五stage成功、Commit失敗；identity5267→5273證明已進bulk。完整資料與sequence三份快照（before/failed/cleanup）相同；清除CHECK恢復schema後retry427列PASS。identity gap是DB失敗分配行為，不重設。
- 113所來源衍生SIM references；一所ACTIVE=N/IS_OLD=Y仍命中，符合legacy全表無filter查詢。除成功配置SEQ_RPT外七reference表保持。

## 證據

- `src/cli/.local/research3-replay-20261005/receipt.json` SHA `b5600792f9ad1ca1324bb6cb3fca7e06f08c582bccd4db1be3311bf279e9d6ef`；同目錄含每次CLI invocation/stdout/stderr/summary、schema、全欄batch、negative前後、rollback與final snapshots。
- 實際執行目錄 `/tmp/research3-replay-final`；交付local副本保留原manifest/argv絕對路徑，未改寫執行證據。前置失敗 `/tmp/research3-replay`另保留history，未寫DB。
- bootstrap `src/cli/.local/research3-bundle-20261005/`，manifest SHA `845cf976e11bba296572240a23357b1a83d2cb67d3374725900746e41e41fb05`；operation `src/cli/.local/udb-acceptance-research3-20261005/result.json`。
- normalized `src/cli/.local/research3-normalized-20261005/`；execution lock `src/cli/.local/research3-execution-lock-20261005.json`，20檔全部match。Lock捕獲於schema/sequence負向期間、首筆來源成功匯入前；從amended2到驗收後runtime與binary未變。
- container `udb-acceptance-research3-20261005`，ID `2409023445d413f1016532dfdfd639c19731f245c3ccb8f904ccfe5bbe957198`，127.0.0.1:14361／IPWEB_RESEARCH3_20261005。僅初次bootstrap00/01/02/03/90，未跑04，兩輪/rollback/retry不reset。
- 執行器 `src/cli/tools/acceptance/research_authorization_acceptance.py`，獨立原XML件數oracle；`/tmp/research3-replay-final.log` exit0。

身份欄、CP950及SIM-key/reference均為explicit offline overlay。Renderer manifest的universityKeyPrefix=UT是原renderer metadata，實際seed/root核對為SIM；原始base SHA及overlay已記manifest。正式來源到位須另於新隔離庫重播，不將本地完整GREEN升格formal。

## Tests與審查

.NET1918pass／1既有formal lookup skip，Python435pass；研3 92、研7控制79、unit/functional/integration/analyzer/architecture全綠。Contract／Expected／Observed／amendment均root審查通過；最終root獨立source XML逐15欄／5batch、live2150rows／七references／SEQ／20lock全部PASS；見root-acceptance-review.md、root-acceptance-audit.json。不自行commit／push，研2dirty保持。

最新提交：`9aa327a43061d24cab7c11318b65aeecc6517d6d`，root最終獨立審查及scoped commit完成；詳見[提交紀錄](commit-receipt.md)。未push。
