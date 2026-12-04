# 業務規則重新比對清單（I33建立，I37更新）

比對基準：`8c988e538`（I32學院主管修正）。範圍為使用者列出的11組業務規則，加上全部網址可達性要求；不是重新執行整套legacy或全量資料驗收。本輪讀取舊Form的ImportUniversity／CheckUniversityComment、相關AppService，以及新版規則、關聯、品質投影與專長比較程式。

I34完成每校至少一名師資；I35完成學校本身為學院時兩欄須填無。I36完成全欄HTML編碼拒絕及核定完整編碼補強。目前為9組已有實作、3組仍有落差，已依使用者指示暫時擱置。I33原始靜態比對及版本基準保留如下，最新證據見[I36摘要](evidence/implementation-html-encoding-i36.json)。

## 已有實作的9組

| 規則 | 舊版與新版結果 | 依據 |
|---|---|---|
| 每校至少一個校本部 | 舊Where集合與null比較失效；I30新版有效檢查分類0，與公函Y／N分開 | [MainCampusCanNotBeEmpty](../../../src/ulist-cli/src/IPWeb.Ulist.Domain/Rules/MainCampusCanNotBeEmpty.cs) |
| 每校至少一筆沿革且含創校 | 舊CheckUniversityComment及新版均檢查空集合及Build是否存在 | [UniversityImportQuality](../../../src/ulist-cli/src/IPWeb.Ulist.Domain/Rules/OrganizationImportQuality.cs) |
| 每個提供的學系至少一筆學制 | 舊迴圈及新版均產「學系無任何學制」；以可匯入的關聯集合檢查 | [品質投影](../../../src/ulist-cli/src/IPWeb.Ulist.Application/ImportCandidateQuality.cs) |
| 學院主管 | I32已修正：院內至少一系有STATUS=Y學制、非不分院且無院主管就報錯；不依賴系主管或單位類別 | [CollegeManagerCanNotBeEmpty](../../../src/ulist-cli/src/IPWeb.Ulist.Domain/Rules/CollegeManagerCanNotBeEmpty.cs) |
| 學系主管 | 已遷移條件式檢查：無主管且任一學制STATUS=Y、單位類別為一般系所或院設班別/學位學程才報錯。不可再將它整組稱作「未實作」；也不是全面無條件必填 | [DepartmentManagerCanNotBeEmpty](../../../src/ulist-cli/src/IPWeb.Ulist.Domain/Rules/DepartmentManagerCanNotBeEmpty.cs) |
| 每校至少一名師資 | I34檢查三路已接受Teacher；主管、WRONG與拒絕列不計。無時一筆校級品質錯誤；有品質問題但仍保留的Teacher可計入 | [UniversityTeacherCanNotBeEmpty](../../../src/ulist-cli/src/IPWeb.Ulist.Domain/Rules/UniversityTeacherCanNotBeEmpty.cs) |
| 學校本身為學院時，學院識別碼及名稱填「無」 | I35沿用舊校名分類Col；逐一檢查正常衍生學院，兩欄未皆無時列品質錯誤，保留原值 | [CollegeSchoolFieldsMustBeNone](../../../src/ulist-cli/src/IPWeb.Ulist.Domain/Rules/CollegeSchoolFieldsMustBeNone.cs) |
| 所有欄位拒絕HTML編碼 | I36在轉型及關聯前逐欄檢查，保留原式並依核定補齊完整編碼；命中列拒絕，問題保存於ledger及Excel | [規則契約](html-encoding.md) |
| 全部網址可達性 | I31納入學校、行政單位、學系全部標準網址欄位及逐欄結果，包含之後被拒來源；實際網站全量連線仍待驗收 | [InspectImportUrls](../../../src/ulist-cli/src/IPWeb.Ulist.Application/InspectImportUrls.cs)、[網址契約](url-accessibility.md) |

## 暫時擱置的3組規則差異

I37（2026-11-03）：使用者指定將剩餘三組規則暫時擱置，已記錄於[ULIST-DEFERRED-01](../../../external/issues/ulist-all-departments-not-recruiting-issue.md)、[ULIST-DEFERRED-02](../../../external/issues/ulist-administrative-manager-count-issue.md)、[ULIST-DEFERRED-03](../../../external/issues/ulist-failed-teachers-mandatory-review-issue.md)。保留未完成狀態，待使用者明確指示才恢復；QA-01、B07／B09與最新全量回放不在本次擱置範圍。

以下是使用者提供文字與目前行為的落差，不全是漏搬legacy。未經新增指示，不自動覆蓋「程式優先、先等價」的既定邊界。

| 項目 | 狀態 | 舊版及目前新版行為 | 尚缺的部分 |
|---|---|---|---|
| 不可全校學系皆停招 | 暫時擱置；未實作 | 院系／學制局部使用STATUS；未見校級全部停招錯誤 | 按學校檢查至少一個仍招生學系 |
| 12位行政主管；不足時不得少於去年 | 暫時擱置；未實作 | 舊版及新版只判斷是否有Manager，並非12位，也沒有去年人數QueryService | 人數門檻及去年同範圍基準比較；「12」不是人數上限 |
| 無法匯入的教師視同新資料、一律檢核 | 暫時擱置；部分已有 | WRONG教師可參與比較，但仍套前期專長差異條件；相同值可能排除，缺有效學校關聯或QC容量超限也不會寫入QC | 尚未做到全部失敗教師一律送檢；未存入WRONG的拒絕來源也不在現行比較查詢集合 |

校級規則及學院存在性見[舊Form](../../../ImportExcel/Ulist/FrmRptQueryImport.cs)、[新版校級品質](../../../src/ulist-cli/src/IPWeb.Ulist.Domain/Rules/OrganizationImportQuality.cs)、[品質投影](../../../src/ulist-cli/src/IPWeb.Ulist.Application/ImportCandidateQuality.cs)。學院欄位處理見[來源關聯](../../../src/ulist-cli/src/IPWeb.Ulist.Application/ImportSourceRelations.cs)。HTML全面拒絕規則見[契約](html-encoding.md)，既有PersonName等局部品質規則保留。

教師比較見[SQL來源集合](../../../src/ulist-cli/src/IPWeb.Ulist.Infrastructure/Sql/ReadExpertiseComparison.sql)、[ExpertisePlanner](../../../src/ulist-cli/src/IPWeb.Ulist.Application/ExpertiseComparison.cs)與[差異規則](../../../src/ulist-cli/src/IPWeb.Ulist.Domain/Rules/ExpertiseDifference.cs)。本次沒有把既有多筆配對或SQL NULL語意自行改成新政策。

## 另外4件驗收收尾

1. B07：使用實際PMingLiU驗長名稱、多頁表格、換頁與截字。
2. B09：新舊書冊逐頁比對，包含聯絡欄、頁尾孤章及字型呈現；與B07部分共用證據。
3. QA-01：從原始來源獨立證明哪些列應選入／拒絕，不僅使用新版候選集合核對品質。
4. 最新全量回放：13份原始來源／149校、四命令，套入I30～I36規則並檢查全部真實網址；資料庫功能驗收只在隔離容器。

I36更新後70個現有驗收案例為68已證、1部分、1未證；這個數字不代表上述文字規則已全部實作。最近產品測試為I36的435一般／96容器通過；I33只有靜態比對，I34～I36新增核定規則並執行驗收。皆未存取正式資料庫或真實網站。

上述三項待使用者明確指示恢復；下一輪可依指示處理其餘驗收收尾，不自行重啟擱置規則。需要變更時先建立明確輸入與期望，保留舊碼結果及核定差異；正式寫入不在本輪授權範圍。
