# 校期是否曾核章的持久事實

WI-08-0002；schema v8，延續[核章前轉移規則](pre-upload-check-policy.md)。此輪提供內部歷史事實及新初始化寫入，不新增核章、解鎖或 Respond／Withdraw API。

## 狀態與權威

SchoolVerification 的 `HasSubmittedSignature` 為可空布林值，對應這個學校、期別的第一階段檢核作業生命週期：

| 儲存值 | 意義 | 命令使用界線 |
|---|---|---|
| null | 歷史尚未確認 | 不建立「未曾提交」事實，不得以核章前規則放行 |
| false | 新建作業尚未發生成功核章提交 | 可以繼續驗證目前權限、版本、適用集合、期間與 Close；本值本身不授權 |
| true | 曾經成功提交核章 | 轉交具範圍的解鎖／來源異動規則；不能當成永遠禁止修改 |

這是「曾發生提交」的事實，不是目前核章有效性、進度綠色或可編輯旗標。舊核章過期、檔案暫時不可讀、移除適用表冊或 CurrentSignatureEvidenceId 清空，都不能把 true 改回 false。零適用免核章不等於刪除既有核章歷史。

後續正式上傳必須在整組檔案與 metadata 成功提交的交易中設為 true；解鎖、回報、撤回、集合與來源異動不得重設它。尚未接合這些寫入用例，不宣稱已實作上傳鎖定或解鎖。資料庫欄位並非不可竄改歷史的替代物，可信服務寫入及正式最小權限仍須驗證。

此值不由客戶端提供，也不由一般進度證據反推。完整回報交易讀取時必須同時核對校期要求版本、目前集合與相關歷史；遇到矛盾事實回報不可用，不把任何 null 轉成 false。既有讀取用例的核章驗證不變，新增 false 不會憑空建立已驗證的檔案或核章觀測證據。

## 升版與初始化

`008-school-submission-history.sql` 僅新增 nullable 欄位，沒有 default、回填、表格重建或清理歷史。v1–v7 script 保持原雜湊；v7 的所有舊校期都維持 null，包括看起來有有效核章、只有舊核章或沒有核章指標者。升版不以未經確認的觀測資料認定完整歷史，也不使舊列取得核章前修改資格。

新 InitializeSchoolAssignments 已有禁止採納／覆寫既有作業事實的交易檢查。只有當該流程建立全新的 SchoolVerification 時，在同一 INSERT 明確寫入 false；包括本期目前零適用的學校。零校名單不製造學校列。此流程仍只建立新待檢作業，不承接 legacy 核章歷史；歷史匯入／切換在 WI-17／21 對帳，不能借初始化洗掉舊狀態。

false 與校期、表冊、完整名單、稽核及 receipt 一起提交。若後段失敗則整次回滾；原 requestId 重送回當時初始化結果，不重新寫入 false，也不改後續的核章事實或校期 rowversion。換新 requestId 仍被既有作業保護拒絕重新初始化。

## 驗證

[本輪證據](../../../external/as-is-candidates/verification/implementation-evidence/WI-08-0002.json) 區分：

- 非空 v7 → v8：全部舊欄位、rowversion、回報／核章歷史及前七筆 migration 紀錄不變；新增欄位全為未知，沒有 default。
- DDL 故障：新增欄位後注入錯誤，欄位與第八筆 migration 紀錄均回滾；移除測試故障後可再升版。重複 Apply 不改資料；非空庫拒絕 RevertEmpty。
- 隔離 SQL 初始化：0／3／150 校、目前零適用校、未知／未曾提交／已提交三態、receipt 重送及新請求不重設、後段 audit／receipt 故障回滾與恢復。
- 既有 SQL 功能回歸與一般測試；沒有以這些測試宣稱新 Respond／Withdraw 入口已完成。

測試只寫入受防護的本地 VerificationMigration 容器；不存取現行或 legacy 資料庫。既有升版測試的最高版本改為 8，舊欄位保存比較使用當時欄位清單，避免把新增 nullable 欄位當成舊事實被修改。

下一步在校期交易鎖內讀取此事實，接合完整核章前 Respond／Withdraw、不可變歷史、要求版本、稽核、冪等與錯誤恢復，隨後完成授權命令與 HTTP。正式外部來源、上傳並行、管理者解鎖、獨立複核及整體業務驗收仍待相應工作項目。
