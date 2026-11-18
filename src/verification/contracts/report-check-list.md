# 第一階段授權表冊清單用例

狀態：WI-07-0027 candidate。新增 ListReportChecks Application、集合授權與可信快照契約；本輪以儲存／權限替身及真實 AES token codec 驗證。SQL List adapter、排序來源 adapter、產品 HTTP／DI 尚未接合，OpenAPI ListReportChecks 保持 NOT_IMPLEMENTED。

## 來源與責任

既有 [API 審查契約](../../../external/as-is-candidates/verification/review/03-api-contract.md) 指定表冊清單預設群組順序、表冊順序、name。已核對 [legacy Service](../../../IP_Web.Service.ReportVerification/QaOpenDataStatFormAuditService.cs) 的 ReadData：GROUP_SEQ 後接 REPORT_SEQ；[已取得的唯讀 VIEW 定義](../../../external/as-is-candidates/verification/local-db/reference-schema.sql) 將這兩欄分別取自 SBR_REPORT_GROUP 與 SBR_REPORT_DISPLAY，不取 SBR_REPORT_OPERATOR.REPORT_SEQ。section 是 First／Second，不是報表群組。

本用例將有效排序明確建模為 GroupOrder、ReportOrder 與 OrderingRevision。排序欄位為有號整數，缺值是未知，不填零；兩者同值時以 canonical name 做 ordinal tie-break。OrderingRevision 必須涵蓋該次有效排序來源及對應關係的版本。這只是可信輸入契約，不宣稱已有正式目錄來源。

後續 adapter 必須將既有 ReportConfig.DisplayOrder 與目錄排序責任對帳：DisplayOrder 是已實作的設定欄位，不能無證據當成 legacy GROUP_SEQ／REPORT_SEQ 的等價來源，也不能忽略目標設定的用途。排序來源／版本未知時不回任意排序成功。這個界線綁定排序 adapter 接合，不阻止先驗證用例、授權與游標行為。

## 集合授權與完整性

parent 僅接受單一 `verificationPeriods/{period}/schoolVerifications/{school}`。新增 ListReportChecks 能力要求此 parent 的精確 grant，再從同校、同期的 ReadReportCheck grant 取得可讀表冊集合。學校角色仍需唯一學校對照；其他三種角色也需明確集合與個別讀權。校級進度讀權、回報權或其他期校的 grant 不隱含清單讀權。

Repository 先建立**完整目前全校適用集合**，再傳回與可讀名稱交集完全相等的 rows。Membership 包含 revision、預期數、全部成員 name、來源版本與建立時間；這些是服務內完整性證據，不是回給使用者的校級分母。用例核對成員個數、唯一性、同校同期，以及可見 row 沒有遺漏、重複、額外或跨範圍項目。

已知零適用集合或已知可讀交集為空，可回空清單，仍須有 First 期程與完整集合證據。個人零個別讀權不能免查完整性。沒有 visible rows 時無需排序來源；未知 Membership 不能變成成功空清單。已移除但仍持有讀權的表冊不加入目前結果，歷史保留。

所有 visible rows 使用與 [Get](report-check-read.md) 相同投影，核對校期要求版本、目前回報、資料版本、設定及歷史。先驗證整份可讀交集，再套 filter；不能靠篩選排除不完整列而回部分成功。Close、截止與資料異動依既有 Get 規則呈現，不由讀取改寫完成。

讀取後再次核對集合能力與個別讀權；集合撤權回 Denied，個別範圍改變要求重新查詢。已知 parent 實體不存在回 NotFound，未知／不完整快照回 DataUnavailable。取消優先於成功或已知儲存故障；未分類例外不吞掉。

## 篩選與排序

候選 query 使用已綁定契約的白名單等值條件與大寫 AND，不宣稱完整 Google filter 語言：

- section 只接受 `first`；此集合不提供第二階段。
- state 接受 PENDING、COMPLETED、RECHECK_REQUIRED。
- reportConfig 使用完整 canonical name；有效但屬於其他期別的參照不改變 parent，結果為空。
- 重複欄位、OR、未知欄位／操作、非法參照回 InvalidRequest。

orderBy 預設 `groupOrder,reportOrder,name`，也接受 `name`、`name desc`；其他順序回 InvalidRequest。即使以 name 排序，也要求可讀資料具備已確認排序來源，避免同一清單資料完整性隨 query 改變。

## 分頁與變動

沿用明確的 ConfigurationListPolicy 與 SchoolProgressReadPolicy，不新增硬編碼正式頁數／時效。pageSize=0 使用已配置預設；超過最大值截至最大；負數回 InvalidRequest。回傳 Checks 與 NextPageToken，空 token 才表示結尾。

沿用 AES-GCM codec，token 的用途 context 區分 ReportCheckList，綁定 actor、parent、正規化 query、可讀範圍及固定有效期限。游標同時綁定完整集合版本／成員與可見排序 tuple／設定參照／來源版本。個人 scope、集合、排序或來源版本變動時回 InvalidRequest，不默默從頭開始。pageSize 可在續頁調整；有效期限不因續頁延長。

每頁重新讀取並驗權，token 不授予權限。資料／回報狀態異動而集合及排序未變時，續頁呈現目前事實；不是固定歷史快照。state filter 隨目前事實變化，跨頁不保證固定結果總數。

設計參考 [AIP-132](https://google.aip.dev/132) 與 [AIP-158](https://google.aip.dev/158)，查閱日期 2026-11-18。AIP-132 建議成功 List 使用者看見相同集合；本專案依既有規格採個別表冊讀權交集，延續校級清單已記錄的差異，不能聲稱此點符合一般 AIP-132。分頁採 opaque token、重新驗權、可調頁數及明確終頁；沒有自行核定50／200等正式預設。

## 驗證界線

[本輪證據](../../../external/as-is-candidates/verification/implementation-evidence/WI-07-0027.json) 保存 69 項有效 RED 與後續結果：同校交集、完整集合、狀態投影、排序／篩選、分頁調整、游標竄改／到期／權限與來源變動、已知空集合／未知差異、取消及錯誤分類。

本輪 SQL 測試只屬既有功能回歸；尚無 List 的真實 SQL 一致性或 HTTP 驗收。正式排序與集合來源、IdentityServer、獨立複核及業務驗收未完成，WI-07 維持 PARTIAL。

## SQL 接合進度（WI-07-0028）

已新增[隔離 SQL adapter 與排序來源契約](report-check-list-sql.md)：群組順序由具版本目錄提供，表冊順序取本期設定 DisplayOrder；完整目前集合及檢核列以單次 Serializable 讀取，釋放 SQL 連線後才查外部目錄。0027 的 Application 證據不變，新增真實 SQL 證據另記於0028；產品 HTTP／DI、正式來源及獨立複核仍待完成。
