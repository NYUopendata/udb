# WI-07-0043 正式來源接合邊界查證

本輪只查證指定現行唯讀 catalog、legacy 讀取路徑、新服務來源介面及產品註冊，交付 [來源接合邊界](../../../../../src/verification/contracts/school-applicability-source-boundary.md)。`source-boundary-checks.json` 保存檢查時的來源 snapshot SHA-256、檢查的欄位清單與產品預設註冊；不含個人明細或連線秘密。

查證結果：已檢查的 FORM、RESULT、報表設定、操作者、學校及期別物件沒有逐校逐表 `DataRevision` 欄位；FORM View 是使用者可見的 Processing 投影，不能代表完整學校分母。這只證明**已檢查物件不足**，不證明其他供數系統沒有版本來源。產品 `ISchoolApplicabilitySource` 與 `IAccessGrantSource` 目前預設未配置，缺正式來源時拒絕寫入。`ulist.web` 的 `AbstractAPIService` 及本專案 `NotificationApiRoutes` 證明容器注入 API 位置的既有做法；沒有由此猜出供數服務的 endpoint 或權限。

同步修正 `initial-school-assignment.md` 中已過期的「重新加入復用未決／上傳即鎖定」說法，連結新的來源界線。文件連結、規格輸入雜湊、前輪 commit trailer／parent／paths 及變更檢查的原始輸出封存在 `verification-logs.tar.gz`。這是**文件與來源查證**，不是正式 adapter、IdentityServer 部署、正式入口或業務驗收。現行資料庫沒有新增查詢或寫入。

WI-07 維持 PARTIAL；正式來源提供者、完整母體與逐校逐表版本、資料可見時點、容器設定及獨立複核仍缺。下一輪轉向 WI-11 已核定且不依賴該來源的截止前核章重傳情境，核對目前產品交易是否符合裁定。測試數量不作為品質指標。
