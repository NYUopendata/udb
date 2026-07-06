# Core Specs Test Plans

`core/specs/testplans/` 保存由上游 spec 與 contract 推導出的 test plan。

規則：

- 每個 test case 應具有穩定編號
- 每個 test case 至少對應一個 `context`、`outcome`、`constraint`、`structure` 或 `contract` 引用
- test plan 應反映 red-first 的驗證策略，而不是為既有實作補理由
