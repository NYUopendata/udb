# 校1-2 主agent關鍵關卡審查

工作目錄：`/home/cys/core/projects/udb-research`；分支 `refactor/research`；起點 `95c06b49c`。執行者 `school12_migration`，審查者 `root`。正式資料庫連線禁止；僅校1-2專屬離線驗收環境。

## Gate A：契約與預期架構

已獨立讀取legacy `FrmMoeTuitionFeeStandard.cs`、13欄ERD、共享學校查詢3.0及兩份SOP。獨立ZIP/XML核來源：高教74列／16分類欄／1184實體fee；技專73列／14分類欄／285實體fee。原始hash與worker盤點一致。不得把缺席cell補成空字串展開。

第一版因Rules直接lookup、時間格式與legacy不符、DataModel層級不符而退回。修正版已將lookup與單次clock放ReadSource Effect；Rules／Shape／Prepare Pure，Commit Effect；保留slash19字時間格式。核可 byte-copy+雙hash manifest專屬adapter，理由是既有矩陣normalizer會丟失physical cell presence；不修改共用normalizer。核可actual emitted count取代legacy過配序號、明示fail-closed輸入限制、JSON／SQL13欄及兩來源獨立驗收。

核可範圍僅到可編譯stub與有效RED；Expected需於runtime前鎖定完整型別ID與hash。尚未核可fill、SQL或完成。

## 後續關卡

B有效RED、C實作／fresh Roslyn／GREEN、D離線庫寫入防護、E真來源雙輪／回滾重試、F提交收尾，均待實際證據審查。

## Gate B：有效 RED 核可

root 已逐讀新測試與 stub，獨立解析原始 TRX/XML：.NET 53 個 assertion failure、Python 5 個 assertion failure，無 error／skip／abort；build 實際 exit 0，discovery exit 0。全部快照 SHA 與目前 stub／測試一致。初次 pytest 缺模組啟動失敗排除，不作 RED 證據。

鎖定契約 SHA `4b42dfeff59ea960d5b28d98c270c26806fa6009fb7d762d8f48a05d0fa63430` 與 Expected SHA `efd4a41f984bf4ef579d8bf52d09e016e0f4978590d87e75d1815379591b9260` 保持不變。核可 fill；C 尚待 fresh Roslyn、完整 GREEN 與源碼檢查。D 尚未核可 SQL。

## Gate C 途中來源格式補核

root 獨立 ZIP/XML 確認高教 74 個學年度數值均為 114、內建 numFmtId 3（#,##0）；legacy 使用 DataFormatter.FormatCellValue。核准僅已審核的整數 format 3 以 Invariant N0 顯示，非整數拒絕，千分位不可任意移除；新增反例後修正，兩來源重新驗收。此為契約 unreviewed formats 禁止規則下的來源格式補核，locked contract／Expected 不變。

早期源碼審查另要求拒絕 parent symlink 及正確處理 styled physical blank，須保存 hardening RED／GREEN 證據。

## Gate D：離線庫範圍核可

已讀專屬 acceptance runner、scope、bootstrap manifest 及 target DDL。核准僅新建 `udb-acceptance-school12-20261005`、`127.0.0.1:14365`、`IPWEB_SCHOOL12_20261005`，名稱／port 已存在即停止；新容器 ID／loopback guard 證據必須先於 bootstrap。02 DDL 有 DROP，因此只准套用本次新空容器，既有容器不可 reset。密碼只環境變數／0600 local settings，CLI 用最高優先 env 明確覆寫。

13欄 CP950／identity(101,3)、模擬147所source-derived reference、sentinel與seq1、兩來源各JSON／兩轮no-reset／各real bulk rollback retry設計通過。要求replay前實跑schema不符零寫入負例並復原；C證據核可後才執行replay。正式identity與reference均未驗證，不能宣稱正式環境驗收。

## Gate C：實作與 GREEN 核可

root 獨立解析 final-full-results TRX：1989 PASS／1 NotExecuted（既有可選 SQL 測試）；Python final XML 447 testcase、零failure/error。校1-2 targeted 71 PASS。兩真來源 in-process JSON process exit0（技專285、高教1184）；高教先前格式拒絕的exit2保留歷史。

fresh repo ExecutionScanner provenance 的所有 runtime source SHA 與目前內容相同；27 types／7 bindings／270 calls、無semantic error及drift，非Expected反產。源碼直接確認Readonly lookup／單次clock位於ReadSource、Pure stages無IO、Commit persistence port；schema guard在序號UPDLOCK配置之前；來源路徑與原始內容保護、NBSP和稀疏欄行為符合核准範圍。Expected與contract鎖定SHA未變。核可開始D指定專屬庫的E驗收，未核可完成。

## Gate E：真來源與離線 SQL 驗收核可

SQL receipt SHA `a009d7fd8db3a437e7b45403cfa8aaf3ee04e6daccf6abde7b5beaaf40738a19`。兩JSON、兩轮no-reset（各285／1184）及各profile bulk CHECK真失敗後retry通過；FEE49 schema與負／溢位SEQ均在runtime拒絕且不寫入。identity(101,3)逐筆核對，允許bulk失敗空號；13欄及fee文本／分類數值總和比對通過。

root 另外直接讀原始XLSX ZIP/XML，從legacy抽19分類mapping，不引用worker oracle或runtime；六批共4407業務列全部 YEAR／DATA_SOURCE／UNIVERSITY_KEY／CLASSIFICATION／FEE逐列一致，business key依每批起始SEQ逐筆一致。獨立解析兩次rollback前後完整raw state，rows與SEQ完全相等；final4408列含既存sentinel，SEQ4408，原件hash未變。證據 `.local/school12-monitor/independent-final-source-comparison.json`。核可校1-2 CLI_DONE與F scoped closeout；尚待最終stage/hook/commit。

## Gate F：最終 scoped commit 核可

root 核對 staged 38檔均屬校1-2 runtime／test／tool／migration文件與review範圍，cached diff --check通過，沒有其他slice或原始Excel。repository未配置core.hooksPath且default pre-commit不存在，不宣稱有hook測試通過。build成功，排版後71項校1-2測試通過；Roslyn逐token確認排版未改語意，鏈式stage併行造成舊scanner的ordering drift已保留失敗證據並恢復每stage一行。最終review-scanner source SHA全match、graph PASS_STRUCTURAL_ONLY／0drift，locked Expected／contract未改。

封存191項、1,348,116 bytes，SHA `263eeeff3d532505b9e731481e38917501fa9512eac54a07117b51f89d365d8b`；root另核SHA與archive members，無absolute／parent traversal／symlink，未納入settings、credentials、原件或copy XLSX。最後此核可紀錄在archive產生後追加，以本tracked檔為準。

核准僅本地scoped commit，不push。校1-2 CLI_DONE指兩指定114平面來源的離線遷移完成；正式schema／identity／reference及其他年度、多列表頭仍不在本次驗收範圍。
