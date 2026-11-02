# 研3驗證證據

## Contract／架構

- 初始Candidate1.0.0→root-contract-review.md鎖定；skeleton build成功，有效RED 87 fail / 2控制pass（89 total），Expected於root-expected-review.md核准後才填充。
- 初始fresh Observed：31 types、7 bindings、324 calls、0semantic/0drift，root-implementation-review.md通過。
- 真來源normalization相容性修訂1.0.1：保留舊Contract/Expected/Observed，新增3例先RED再92GREEN；Expected只更動version/hash，types/bindings/edges不變。最新Observed為observed-graph-amended2.json：31 types、7 bindings、326calls、0semantic/0drift。amended.json是中途編譯失敗觀察，不能作完成證據。

## Tests

初始完整.NET solution：1915 pass、1既有formal lookup skip，包含研3 89、研7控制79、unit1269、functional221、integration61、analyzer9、architecture37；Python434pass。amendment後研3定向92pass、Python oracle29pass，完整重跑結果由收尾補記。原始log均由test skill產生，wrapper成功與runner成功分開核對。

## 精度與位置

原XML numeric lexeme直接digit/exponent整數判定；不用G15、double或decimal round-trip。合法signed Int32/0保留，原text1.0與1e2不合法；原numeric1.0與1e2可精確整數。兩種极小尾小數、Int32上下越界、空白与非數字皆拒絕，公共outcome含file/row/one-basedcolumn/field/raw。原numeric→normalized inlineString同raw可承載，反向與數值字串改動不允許。

## 正式與模擬界線

正式schema NOT_VERIFIED，正式reference NOT_RUN；本地14361僅user核准identity(101,3)/CP950/SIM overlay，不能由offline GREEN推定formal。共享renderer manifest的universityKeyPrefix仍記原UT命名規則；實際SQL與source-oracle依明示offlineOverlay改為SIM，root-bootstrap-review.md已逐項核對。歷史17source audit與本輪兩檔123列scope分開。

修訂後完整重跑：.NET1918 pass／1既有formal lookup skip，Python435 pass；`/tmp/research3-final-green.log`、`/tmp/research3-final-python.log`。研3新增92全過，研7控制79全過，其他unit/functional/integration/analyzer/architecture全綠。仍有既有nullable/xUnit warnings，不宣稱零warning。
