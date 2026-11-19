# Verification analyzer 原始基線

本輪依使用者要求，在不更動原程式與測試的情況下，暫時載入 research 的 CSharpRule 4.0.2 和 CSharpTestRule，對 Verification 做真實建置掃描。掃描後已移除暫時的 `Directory.Build.targets`；目前正式建置尚未接入 analyzer。這些數字是**診斷數**，不是已確認缺陷數，也不表示 WI-18 驗收通過。

| 掃描入口 | 唯一診斷 | 說明 |
| --- | ---: | --- |
| API 測試 | 88 | CTR001 1、CTR002 76、CTR005 11；36 個檔案。 |
| SQL 測試 | 472 | CTR002 392、CTR005 80；79 個檔案。 |
| API 專案 | 15 | CSR001 11、CSR003 4；未完成逐案正誤分類。 |
| Application 專案 | 11 | CSR003 11；未完成逐案正誤分類。 |
| Contracts 專案 | 0 | 單獨建置完成。 |
| Infrastructure 專案 | 未得結果 | 單獨掃描超過兩分鐘無輸出而中止，不能視為零診斷。 |

每筆原始診斷的檔名、行列、規則及訊息見 `diagnostics.json`，五份 `*-probe.log` 保留未修改的建置輸出。115 個有 CTR 診斷的測試檔，依原路徑複製到 `test-problem-sources/development/WI-18-0004/analyzer-baseline/`；`manifest.json` 記來源提交、每檔 SHA-256 和診斷數。逐檔核對 archive 與原始碼 byte 相同。後續改動前以本快照對照，不覆寫；不能只拆測試方法或移動迴圈來消除診斷而丟失業務判準。

後續先逐案分辨：真正多重目的、單一業務流程中的合法多步驟、資料產生迴圈、集合比較錯誤及 CSR 職責邊界。合法多步驟依研究規則的明確豁免契約評估，不能以大面積豁免、降級或關閉規則代替修正。Infrastructure 掃描耗時須另外定位；兩個 analyzer 的可重現套件接入與正式建置門檻尚待完成。

掃描採用 CSharpRule 發佈組件 SHA-256 `b67e08d3c5abdcf24f8879a6ba6ac59b404bf05e2059a715a70e363ab2e709b6`、Contracts `12ff428c8304440db1f1379d0547eadbb02732f541df83dcb23a28943ebf2e51`；CSharpTestRule 原始碼提交 `81fa6e732394627699a08f8c632371ef7d6f67b7`，本機 Release Analyzer SHA-256 `2426a9b37436bced14de0c03935d26972be00f43e537401093ebd3046930a939`、Contracts `e3b4c019a0f2c394095572f4a5b769068951e74c2c6f1eadd3e5016f9c183f59`。研究專案原始碼未修改。
