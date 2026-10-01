# STAT 休／退學：驗收 oracle 設計審查

日期：2026-10-01。僅審 stat-status/verify-acceptance.py、capture-db.py 與本地負向 runner；actual after DB／negative acceptance 尚在執行，不簽 final。

## Finding

**P2：DB 欄位驗證允許漏欄。** `verify-acceptance.py` 的 DB loop 目前用 `len(row)==colcount`，再 `all(... for k,v in mapping.items() if k in row)`。若必要欄位被換成未知欄位，總欄數不變，該必要欄位會被 if clause 跳過。因此現邏輯不足以證明「全22／21與19／18欄」驗收。須 assert exact expected SQL column-name set，再比較每個指定欄位；補「missing expected＋unexpected replacement且欄數相同」的負向 regression。Nullable欄必須包含在exactset中，以INCLUDE_NULL_VALUES維持完整欄位證據。

另需精確聲稱：目前 before／after比較涵蓋兩個ordered row arrays，沒有完整writePlan metadata。若宣稱whole-plan exact，須追加table names／dryRun／university-resolution-mode等metadata exact；否則維持facts目前的ordered-all-write-rows措辭。Schema capture 本身只輸出證據，仍須實際執行DDL／DataTable／model／DB的name／type／length／nullability／order比對才可schema PASS。

## 已確認的可信度

- Independent stdlib OpenXML讀取保留原 lexical tokens，逐raw／normalized全28欄matrix exact，pin raw／normalizedhash；不以openpyxlfloat字串或同runtimeparser作source oracle。
- Expected details由固定來源欄與獨立factor／status／gender／NFKC rules生成；verification totals／subtotals獨立驗，Pythonint避免原Int32算術問題。Summary由expected detail group及ordinalkeys生成，驗target完整signedInt32bounds；不是拿runtimesummary倒推預期。
- Source148schoolIDs必須全部被actualreference snapshot150涵蓋；unmatchedassertfail而非skip。兩個source年度／semester政策依currentsource明載，不從file名字推。
- Ordered before／after／expected zip_longest能偵測漏列、加列與重排。Two-run DB逐table按allocatedkeyoffset驗RPT_SEQ、hexbusinesskey及每列business／auditfields；TRX_DATE依動態clock只驗格式，應保留此驗收限制。兩次SEQ_RPT配置形成跨兩表globaloffset，不要求每table獨立0起。
- capture-db使用固定allowlist table、validated DB名稱、sqlcmd -b／-d、DB_NAME核對及環境憑證，唯讀SELECT；INCLUDE_NULL_VALUES保留nullable欄，ORDER BY RPT_SEQ確保可重現hash。Schemaexport按column_id排序，可供完整alignment。
- Negative runner在two-runs完成後才依序執行同庫mutation，finally移除summaryCHECK及duplicateperiod；summaryCHECK真正失敗與adapter先detail後summary執行順序共同驗第二Bulkfailure。Before／post-negative全detail／summaryJSON及SEQmetadatahash相等，證明兩表資料與SEQ無變更，比rowcount alone更強。Duplicateperiod須無Prepare／Commit且issues一致；實際結果仍待跑。

## 結論

Oracle方向合理；上述P2欄位完整性修正／regression及完整schemaalignment證據完成前，不簽「all columns」或finalacceptance。此審查不要求runtime變更。

## P2 修正複審

欄位完整性 P2 **resolved**：新版 `_validate_db_row` 先驗 exact column-name set，再遍歷所有 expected columns，不再以存在條件跳過。Reviewer 獨立執行新增四個 regressions 全 PASS，包含欄數相同但 necessary column 被 unexpected column 替換、null column 缺漏、present wrong value 與 complete nullable control。

Whole-plan metadata 已追加 table names／dryRun／mode 的 before／after／expected exact；對應聲稱可成立。Mandatory schema-probe 比對已加入 names／order／CLR／nullability／length／integer precision／scale。

仍有 **P2 SQL type 完整性補點**：schema loop 把 varchar、nvarchar 都映射為 String，按實際 SQL type 決定字節倍率；若把 canonical DDL 的 varchar 改成 nvarchar 並匹配雙倍 bytes，現檢查仍會通過。因此須另外對四表 canonical DDL 的逐欄 **exact SQL type** 作 assert，不可只比 CLR String。補 varchar→nvarchar（同 logical length／雙倍 bytes）負向 regression後，方可宣稱 actual DDL type alignment。此補點亦僅驗收工具，不改 runtime。

Actual full-source second-Bulk／duplicate-period negative runs 尚待完成，不先簽 final。

## Canonical SQL type 修正複審

第二 schema P2 **resolved**。Reviewer 已核新版 `_canonical_columns` 從四份 repository production DDL 提取欄名、SQL type、nullable 與 byte length，獨立執行分別得到22／19／21／18欄，包含最後 status 欄。`_validate_schema_column` 在 CLR 比較前先 assert actual SQL type exact canonical type，並比 names／nullable／byte length／String character capacity／int precision與scale；varchar／nvarchar 不再互相通過。

Reviewer 獨立重跑全部六個 oracle regressions PASS，包含新增 Unicode type swap 保持 logical capacity／matching bytes 的反例及 canonical control。Exact column sets、metadata、source／ordered arrays與mandatory四方schemaalignment現已足以承接本批完整實際資料驗證。

**Oracle設計／修正審查 PASS。** Actual 最終兩profile oracle 重跑與dropout negative fullhash尚需取得結果，故此 verdict仍非final acceptance。
