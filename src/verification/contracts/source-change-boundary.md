# WI-13 供數異動接收邊界與來源缺口

狀態：來源查證完成一部分；隔離 SQL 的異動套用與資料重開已有實作，正式來源介接及正式驗收尚未完成。本文件界定接收端可依已確認規則準備的行為，不指定尚未核定的供數權威或版本格式。

## 已查證的範圍

| 證據 | 可支持的結論 | 不能推導的結論 |
|---|---|---|
| 現行唯讀 [schema snapshot](../../../external/as-is-candidates/verification/read-only/snapshot.json) 的 FORM、RESULT、SIGNATURE 欄位及 [擷取說明](../../../external/as-is-candidates/verification/read-only/README.md) | FORM 有期別／階段／表冊設定，RESULT 有可空的學校鍵且須經 FORM 才知期別，SIGNATURE 有期別／學校；這三張表的欄位沒有供數批次識別或逐校逐表資料版本。 | 不能證明其他供數系統沒有異動紀錄，也不能把 `TRX_DATE`、`*_SERIAL_KEY` 當內容異動版本。擷取不是全庫同時點交易快照。 |
| [Result Controller](../../../slnOpenInfo/Areas/Backend/Controllers/Verification/QaOpenDataStatAuditResultController.cs)、[Result Service](../../../IP_Web.Service.ReportVerification/QaOpenDataStatAuditResultService.cs)、[Form Service](../../../IP_Web.Service.ReportVerification/QaOpenDataStatFormAuditService.cs) | 已分析的檢核讀寫路徑以表冊設定與回報為中心；`HasSameData` 只檢查學校與表冊已有回報。 | 這些路徑不能證明哪一校的原始供數內容變動；以舊回報是否存在或使用者時間戳推定異動會誤判。 |
| [Form Controller `DefinitionFindAssembly`](../../../slnOpenInfo/Areas/Backend/Controllers/Verification/QaOpenDataStatFormController.cs) | `GetVersion(bool)` 的結果放入 `ViewData["Definition"]`，屬統計定義呈現路徑。 | 不可將這個名稱相似的方法當作逐校資料版本或供數事件來源。 |
| [初始指派來源契約](../src/IP.Verification.Application/Catalog/InitialSchoolAssignmentSource.cs) | 新服務已要求完整的校期／表冊快照，並攜帶 `SourceRevision` 與逐表 `DataRevision`；目前無已配置的正式來源，預設來源明確回不可用。 | 初始快照不足以證明後續哪些配對實際異動、版本先後、衍生表冊影響或資料已可讀。 |
| [SQL 行為原型](../../../external/as-is-candidates/verification/simulation/behavior-prototype.sql) | 原型以明確 `(Period, Report, School)` 單筆參數演示精準重開。 | 原型沒有來源鑑別、版本鏈、去重、批次原子性或正式 API；不能用來通過 WI-13。 |

這些觀察限已列出的四個 Qa Controller、必要依賴與當次唯讀 schema。四個排除的 Qc Controller 不納入分析。現行資料庫保持唯讀，來源資料修正另由資料單位處理。

## 接收端必須取得的來源證據

1. **來源身分與權責**：由哪個既有系統／資料單位確認實際內容異動、產生批次及負責衍生表冊配對；Verification 僅驗證並套用，不自行比較檔名、時間戳或舊回報推測內容。
2. **精準配對**：批次明列期別、第一階段表冊、學校三元組及完整筆數。每一筆須能對到目前適用的校期表冊；不可把兩份學校／表冊清單交叉組合，不可把某校某表異動擴成整校全部表冊。
3. **版本鏈**：批次唯一識別、前後版本、同一配對的順序與來源重送識別須可驗。版本不能排序時停止套用；同批同內容重送不新增一輪，同批不同內容拒絕；舊版不能覆蓋新版。
4. **可見時點**：來源須明示資料提交後，新的表冊內容已可被檢核讀取端按該版本讀到。若事件先於資料可見，保持不可套用；不得讓學校對尚不可讀的版本重驗。
5. **業務範圍**：來源需說明新增、修正、移除資料與衍生表冊的影響如何判定；與管理者調整「適用表冊集合」是不同事件，不套用後者的全校分母變更規則。

上述是接收端啟用寫入前的證據門檻，不預設其傳輸協定、版本字串格式或由哪個系統提供。來源未定時，不能開放可自行聲稱異動配對的公開 API。

## 套用後應維持的不變式與驗收

可信批次的某個 `(期別, 學校, 表冊)` 實際異動，才更新該表目前 `DataRevision`、使其回報待重驗並增加受影響校的核章要求；原回報、稽核與歷史核章保留。其他表冊、其他學校、其他期別與第二階段內部任務不變。已核章的受影響校轉為待新核章，學校完成目前全部適用表冊後重新取得總表並上傳；資料提供者不能代校完成。截止前學校仍可依授權修改其他有權表冊，修改使核章失效；供數異動只決定自動重開範圍，不因先前核章限制學校修改，也不能靠刪除附件取得額外權限。

| 情境 | 必驗結果 |
|---|---|
| 同表 150 校已完成，可信來源只列甲、乙兩校 | 僅甲乙該表轉待重驗；其餘 148 校、甲乙其他表及其他期不變；受影響校舊核章不再滿足新要求。 |
| 相同批次重送、不同內容同 ID、版本倒序 | 分別為無重複效果、拒絕、拒絕；不得悄悄跳過失敗配對或留下半批結果。 |
| 來源事件早於資料可讀、與學校回報或核章上傳競爭 | 不開放錯誤版本回報；完成的舊總表不能滿足新要求；提交結果不確定先對帳。 |

WI-13 的正式完成仍需實際來源契約、真實配對與版本鏈證據、隔離 150 校及故障測試、正式介接驗收和獨立複核。此文件不代表上述結果已通過。
