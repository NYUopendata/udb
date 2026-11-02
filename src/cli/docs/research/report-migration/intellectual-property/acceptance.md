# 研4離線驗收結果

目前契約為 **1.1.0**。已完成本契約兩份真實 Excel 的離線验收；不代表18份歷史來源全部遷移，也不代表正式學校參照／identity／collation 已驗證。未 commit／push。

## 證據與範圍

- 原始高教315列／63組，技專185列／37組；原檔 SHA 與契約一致，正規化 raw cells 全格相同。
- 只有高教工作表2 F14、F284 為 numeric 的 XML 尾差 `1.0900000000000001` → legacy `1.09`。保留原檔與 manifest，不修改 normalizer；business/persistence 使用 decimal。
- 容器 `udb-acceptance-research4-20261004`，endpoint `127.0.0.1:14349`，DB `IPWEB_RESEARCH4_20261004`；90所模擬學校、IDENTITY(101,3)、Chinese_Taiwan_Stroke_CI_AS。16欄型別／順序／長度／nullability及numeric(20,2)已查實際metadata。
- `src/cli/.local/research4-replay-20261004/receipt.json`、`schema.json`、`numeric-source-evidence.json`、各輪 `*.rows.json`／`*.summary.json` 為完整本機證據；`evidence-index.json` 保存SHA摘要。

## 不重設重播

| Profile／輪次 | 新增筆數 | 累計報表筆數（含1筆既存sentinel） | SEQ_RPT |
| --- | ---: | ---: | ---: |
| 高教第一輪 | 2772 | 2773 | 2772 |
| 高教第二輪 | 2772 | 5545 | 5544 |
| 技專第一輪 | 1628 | 7173 | 7172 |
| 技專第二輪 | 1628 | 8801 | 8800 |
| CHECK失敗 | 0 | 8801 | 8800 |
| 解除CHECK後重試高教 | 2772 | 11573 | 11572 |

每輪全部16欄按來源展開順序比對，包含金額、中文、說明、年度、學校key、業務key、批次時間及identity；44種kind／organization金額合計亦保存。所有既存列逐欄不變。兩份JSON預覽逐欄相符，DB與sequence完全不變。

真實 `CK_RESEARCH4_ACCEPTANCE_ROLLBACK` 令 bulk 在 Commit 失敗；失敗前後全表與SEQ_RPT相同，retry從8800接續配業務key。DB identity因失敗可能留gap，這不當成SEQ_RPT消耗。沒有重設、刪除既有資料或連線正式DB。

## RED、架構及GREEN

- 第一輪29測試：28有效RED、1控制組PASS；Expected在填充前鎖定。
- numeric修訂新增5案例：先38項中2 failed／36 passed，再38 passed；原始文字及真實三位小數仍拒絕，raw provenance mismatch在查詢前拒絕。
- 驗收器先16 failed再16 passed；numeric raw補證再2 failed／16 passed，最後18 passed。
- 1.1.0 Expected另存新版，1.0.0 hash不變。Observed complete為28型別、7bindings、334 scoped calls、semantic errors0、drift errors0。新增原始檔讀取限ReadSource；其餘純stage、port及單一Executor不變。
- 首次1.1掃描在collector尚未完成時漏Contracts，為無效完整掃描。失敗圖保留 `observed-graph-1.1.0.json`；collector完成後重掃結果為 `observed-graph-1.1.0-complete.json`，不得用前者宣称完整PASS。
- 完整.NET：1681 passed、0 failed、1正式參照 skipped；含unit1269、functional221、integration61、analyzer9、architecture37、academic46、研4 38。`/tmp/research4-numeric-full-suite.log`。
- 完整Python：338 passed；`/tmp/research4-python-full.log`。最終唯讀複核live11573列／SEQ11572、來源SHA與所有receipt hashes一致；各輪16欄再次由原檔重算比對通過。
- 完整Roslyn gate確認後再次執行.NET，`/tmp/research4-post-gate-final.log`：1681 passed、1正式參照 skipped、0 failed。contract 1.1.0與Expected hash綁定正確，1.0.0兩份基準hash保持原值。

## 四步完成核對

1. Contract：1.1.0鎖版，已核准numeric-only相容語意；七stage／warning／schema／BDD B01–B20有明文邊界。
2. 第一輪：`skeleton-red.md`、初版Expected與skeleton graph保存可建置及有效RED證據；numeric修訂也有先失敗測試與填充前新版Expected。
3. 第二輪：`observed-graph-1.1.0-complete.json`及上述完整回歸通過；責任修訂只在ReadSource，kernal與唯一入口不變。
4. 真實來源：兩profile的schema、JSON、雙輪、16欄、合計、既有資料保留及rollback/retry皆通過；migration清單、worklog、handoff已更新。coding兩投影共享lineage `1cb838e7322f3e7b699ff365641a7155a3533a2fdec1b17e1fe7d4c521a49a28`。

## 重現方式

原始資料與normalization入口分開，驗收工具為 `src/cli/tools/acceptance/research_intellectual_property_acceptance.py`，提供 `render-bundle` 與 `verify-replay`。SQL bundle必須先審核，建庫沿用 `core/operations/import-acceptance-db/run.py`。新的完整重播需另取新DB／容器／port／輸出目錄，不得對已驗收庫reset。

```sh
python3 src/cli/tools/acceptance/research_intellectual_property_acceptance.py verify-replay \
  --bundle src/cli/.local/research4-bundle-20261004 \
  --normalized src/cli/.local/research4-normalized-20261004 \
  --container udb-acceptance-research4-20261004 \
  --settings src/cli/.local/udb-acceptance-research4-20261004/appsettings.local.json \
  --cli src/cli/src/IPWeb.AccountingImport.Cli/bin/Debug/net10.0/IPWeb.AccountingImport.Cli.dll \
  --output src/cli/.local/research4-replay-20261004 \
  --endpoint 127.0.0.1,14349 --database IPWEB_RESEARCH4_20261004
```

上列為本輪已執行命令，不可原樣覆跑；工具拒絕既有output與非空初始target。connection secret不收進版本控制。
