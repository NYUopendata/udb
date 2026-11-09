# 高教學10-2當期明細修正與驗收

2026-11-04；worktree `/home/cys/core/projects/udb`、`master`。本紀錄補充當期 HE-S22／公開學21，原有2026-05雙來源聚合格式驗收仍是歷史證據，不代表本次23欄原件可直接交給CLI。

來源為115年度交付檔「115【校庫】學生類.xlsx」的`(X)學10-2`，資料學年度為114，共17,053列。原件SHA256為`488b10833541487404892e30b6cf2d11f0a709638c2cab08c21b51682a9d3716`，作業前後一致。

Python依JSON mapping將23欄投影為既有15欄標準明細，保留逐列對照與原23欄；147列「五年制專科班」依來源代碼TB2及正式參照轉為「五專(日)」。Python不加總、不補數值、不排除列。CLI以明示`institution-details-v1`與`HEDB`驗證manifest、config與canonical逐格及雜湊，然後按年、校、系碼、系名、學制、行業六鍵彙總。

```text
student-internship-institution import --file <normalized.xlsx> --sheet 學21標準明細 --university-lookup dapper --source-profile institution-details-v1 --data-source HEDB --manifest <manifest.json> --config <normalization.json> --target json --output <preview.json>
```

Legacy的`Count`直接以`int.TryParse`處理缺值。此表呼叫路徑未執行`Count.Validate`，故新明細profile保留負數並警告，解析失敗補0並警告；逗號字串、小數、單值超出int範圍亦補0。聚合結果超出SQL int範圍則拒絕並輸出所有相關原列。原有strict聚合格式維持原規則。

原件沒有「實習機構數」。本次依Legacy將此欄補0，每一筆都輸出警告；未依機構名、統編或地址推估機構數，0不能解讀為實際沒有機構。其餘八項人次原件均為有效非負整數。九種學制完整對應，包含舊驗證映射可能漏掉的1筆學士後第二專長學位學程。

驗收以另一支直接讀原件的oracle完成，未使用受驗mapping建立預期值。canonical與flat各255,795格一致；CLI及SQL的3,182筆主檔、25,456筆明細全業務欄、群組原列對照均一致。

| 驗收 | 結果 |
| --- | --- |
| Release build | 成功，0 errors；既有37 warnings記錄於log |
| 相關測試 | unit36、functional20、architecture2通過；architecture執行於最後一式TryParse修訂前，架構未變 |
| 隔離SQL | 克隆正式schema/identity/collation/unique與實際參照；子表CHECK真實失敗使兩表回滾；retry新增28,638筆；repeat unique拒絕且資料不變；沒有清庫 |
| 最終binary | 全量preview再比對、既有隔離DB重匯拒絕及全欄回讀一致；與完整rollback/retry版本僅差不移除逗號的解析修正，本批無逗號數值 |
| 正式匯入 | HEIP_114_PRODUCTION，114/HEDB，新增28,638筆、ACTIVE=N；原27,678主檔及221,424明細逐列含識別值與audit維持不變 |
| ReportVerification | 直接執行既有`student_21.filed`八項全部一致；第一次CTE查詢逾時，改以session暫存表和索引限定相同批次後成功，保持既有校別及八項加總邏輯；未改正式schema |
| 警告 | 17,053筆缺機構數補0；canonical完整15欄透過ledger回復原件23欄與列號；無排除列 |

本機證據根目錄為`/home/cys/external/plan-work/匯入資料/11511/1103高教/學10-2修正匯入`：`程式驗證/`保留契約RED與58項測試、Observed Graph及root review；`輸入/`保留mapping、ledger、manifest；`隔離SQL/`、`正式匯入/`、`ReportVerification/`分開保留驗收。來源與完整資料列留在plan-work，不放入repository。

Observed Graph採有限來源綁定抽取及呼叫點審查，七階段與Expected一致，不冒稱完整Roslyn語意掃描。Release DLL SHA256：`d158ec35277082b0e30c247ab8dcc9b0d1c864f71f1ffdcb652c3f27f965d148`。

本次程式未stage、commit或發布。現有append契約下，已完成正式匯入不可當作upsert重跑；相同資料會違反唯一鍵而回滾。其他來源、年度、衍生view與真正機構數估算均不在本次驗收範圍。網路硬碟TCP445目前No route to host，交付檔先留本機並列待同步。

本次8項ReportVerification完成後，兩來源總覽累計899,148筆、388項檢驗；待匯入15張（技專6、高教9）。COE N15已結案，缺機構數資料提醒保留。驗證交付詳本機`交付本機核對.json`；網路交付尚未完成。
