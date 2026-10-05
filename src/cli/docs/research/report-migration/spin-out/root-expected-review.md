# 研6骨架與 Expected Graph 獨立審查

日期：2026-10-05。root 審查結論：PASS，可以依鎖定 Contract 填充第二輪實作。

- Contract 1.0.0 SHA-256：`a78c031817c6cee89d8a7abcbd7eb8cfbf6f6513979addbc290268451d546736`。
- 核准並鎖定 Expected SHA-256：`70ce52770d0db1cdcef6f10907a85af827c6c0837e71acb3fbc4df46c21185e7`。
- 骨架 Graph SHA-256：`9e0dd482f85a90c9cb39d51075bbd37807ac6588d84140092e585b62ca278a63`。

root 直接檢視 immutable source/business/persistence models、七個 stage 的 NotImplemented 骨架、Seed Definition／Executor、query/persistence seam、Expected 的32型別／七個binding及 architecture.py 差異檢查。Expected 來自事前 Contract 宣告；後續不得依 Observed 反填。

root 獨立執行 `dotnet test src/cli/tests/IPWeb.ResearchImport.SpinOut.Tests/IPWeb.ResearchImport.SpinOut.Tests.csproj --no-build --no-restore --logger trx --results-directory /tmp/research6-root-red-trx`：runner exit1，62項中61FAIL／1接口控制PASS／0skip。失敗原因為尚未填充的 NotImplemented；不把 wrapper exit0 當GREEN。完整紀錄 `/tmp/research6-root-red.log`。

測試包涵蓋補零／固定年度、原路徑 DataSource last-match、old／非 CURRENT、來源重複、數值精度、警告存續、provenance、格式拒絕、輸出碰撞、dry-run及主從schema。root要求的date／merged／width與查無學校公開issue定位已補入有效RED。

SQL真實schema drift（欄名／nullable／decimal／identity）與第二表失敗回滾保留於 `sql-test-packet.md` 的 Gate4，不以此階段代替實資料驗收。語意掃描0 errors、七binding無偏移只證明骨架；實作後仍須 fresh Observed及手動審查間接效果、DI與provider接線。
