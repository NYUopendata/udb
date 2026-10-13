# 教21-1 Gate 2 Behavior RED v3（待主 agent 審查）

日期：2026-10-13。範圍為 `migration/teacher21` 的教21-1；[Gate 1 契約](contract-candidate.md)與[Expected Graph](expected-graph.md)為測試依據。此階段仍是可編譯 stub，**尚未填 CLI 或共用 Python 實作**，也沒有寫正式資料。完整命令、原始 stdout／stderr、process exit、TRX、pytest JUnit、來源檔 SHA 分別保存在 [`evidence/`](evidence/) 的 `gate2-red-v3-*`、`teacher21-gate2-red-v3.trx` 及 `teacher21-gate2-python-v3.xml`。前兩次試跑紀錄保留：v1 的正向 manifest fixture 筆數與核定來源不一致、v2 有一例因索引例外而非 assertion；v3 修正後才供審查，不將舊試跑改寫為有效 RED。更早的手動 no-build 試跑曾執行已移除的無效輸入成功案例，未納入 v1–v3 正式證據。

| 關卡 | v3 結果 |
| --- | --- |
| source snapshot | 契約、兩 mapping、Expected Graph、CLI stub／Program dispatch、C#／Python 測試、共用正規化程式共 11 檔 SHA-256；build／discovery／test 後逐檔重算全同 |
| `dotnet build` | 真實 process exit `0`，51 個既有 warning、0 compiler error；完整 log 已存 |
| `dotnet test --list-tests` | exit `0`，列出預期 19 個 `T21_RED_*` theory／fact 案 |
| `dotnet test` + TRX | exit `1`；19 執行、19 assertion failure、0 pass／skip／abort／error；TRX SHA-256 `3d629c98b5b5eaeae1cb1a14fba8c9155bd59e96d13e82f946277631eee37a8f` |
| `pytest` + JUnit | exit `1`；TVEDB 15 欄投影案為 assertion failure，MOE 7,404 列平面正規化案 pass，後者是回歸控制，不冒充 RED |

[逐案 reviewer 候選摘要](evidence/gate2-red-v3-review-candidate.json)列 19 個 C# test ID、outcome、失敗首行及 Python 兩案例。C# 所有失敗都是 xUnit `Assert.*` 未滿足，沒有編譯、相依、discovery、testhost 或環境失敗。Python TVEDB 案預期 18 欄原件依 `columnMapping` 投影成 15 欄，但共用正規化程式在套用 mapping 前以輸出欄數 15 檢查來源列寬 18，回報 `ColumnCountMismatch`；pytest 於 `assert process.returncode == 0` 產生 assertion RED。MOE mapping 已由同一共用入口成功產 7,404 列平面檔、manifest 及 report，產物在 `/tmp/udb-teacher21-gate2/moe/`；TVEDB 因上述行為 RED，尚無可驗收產物。

C# RED 覆蓋核定來源／工作表／15 欄格式、manifest 追溯、來源列展八原因、講師 `lecturer`、浮點表示殘差、真超精度／空／負／文字、查無學校拒絕、來源重鍵、現行／舊鍵同值及衝突、完整原列錯誤清單。CLI public command 目前僅 fail-closed stub；有效來源的公開 JSON 預覽需在 Gate 3 使用實際平面產物與 manifest 驗證，不以缺檔命令要求成功。

本文件是主 agent 審查候選，**不能自行視為 Gate 2 放行或進入填充實作**。
