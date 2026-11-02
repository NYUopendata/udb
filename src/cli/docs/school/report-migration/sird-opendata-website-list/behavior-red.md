# 校14 behavior RED

本張為新 slice，無 historical remediation。核准 Gate A 與 contract/Expected 先鎖定，再建立可編譯 stub 與獨立業務 assertions。

- Contract SHA256：`25f7339003b0450d360c8098055553d61f300da977f53bb3c256980852b11421`。
- Expected SHA256：`bda8cf360ec5325c696209c43517214dc21491dbb094f6a34808e747f66fa157`，30 types / 7 bindings。
- 17 個原 stub/test snapshot 均保存，snapshot/worktree SHA 在 fill 前一致。
- .NET build 0、discovery 0、test 1；106 cases 全 assertion failure（98 xUnit / 8 NSubstitute received-call），非編譯或探索錯誤。
- Python collect 0、test 1；9 cases failure、0 error/skip。
- 最終逐 case test/execution IDs、failure message、TRX/JUnit SHA、commands/stdout/exits 與 snapshots 位於 evidence archive 中的 `gate-b-report.json`、`red-*`、`python-*`；原暫存根為 `/tmp/udb-school14-evidence`。
- Gate B report SHA256：`89174992c42942fa82987d35a54ccc365f79488b77232fa25e83fa7dc096a631`。

覆蓋 basename 分類、物理 URL 順序與 optional PURCHASE2、三類空URL補值、原文字、整本 lookup-before-year、signed Int32、Public unfiltered/first/trim/empty、deferred 網路診斷、JSON12/SQL13、每輸出列 clock，以及 exact schema/PK/nonidentity/UTF16 bytes/global allocator/key readiness/terminal guards。
