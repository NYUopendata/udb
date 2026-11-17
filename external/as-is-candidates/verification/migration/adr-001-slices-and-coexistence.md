# ADR-V001：切片順序與開發期共存

status: proposed-for-production / applied-to-isolated-preparation；layer: L2；round: WI-03-0001。

## 背景

四支Qa Controller共用登入／學校對應、群組表冊指派、期別、ServiceBase／Repository、稽核、序號與進度。核章另依賴檔案，催辦另依賴郵件，內容及說明另依賴報表版本；Second任務與發布仍有介接缺口。證據來自[共用寫入鏈](../baseline/shared-dependencies.md)、[授權鏈](../interfaces/authorization-mapping.md)及[外部介接](../interfaces/content-storage-notification.md)。不以Controller數量當服務數量。

## 決定及適用範圍

依既有WI依賴先建立可執行API契約／環境，再做IdentityServer消費端與資源授權、交易／版本／稽核，接續期程與進度、單筆檢核與撤回、批次、總表與核章、解鎖與精準重驗。Second、通知、發布、歷史接合依各自輸入接續；完整API驗收後才進入UI交付。

保留單一Verification服務能力邊界，API、應用流程、核心規則與外部adapter分工。核心不依賴HttpContext、使用者姓名、實體路徑、舊狀態碼或反射型別；舊schema作讀取／搬移對照。登入仍由IdentityServer管理；不把其帳號安全表搬成新服務可寫主檔。

開發期僅在已授權容器與合成附件／通知替身寫入。這已由使用者授權，可先實作已確認規則；不預設正式雙寫或以舊庫作新服務寫入庫。正式共存、增量同步、正本與回退仍以[十項切換模型](cutover-plan.md)待決項為準。

## 依賴圖與取捨

```mermaid
flowchart TD
  A[WI-04 契約與隔離環境] --> B[WI-05 身分及資源授權]
  B --> C[WI-06 交易／版本／稽核]
  C --> D[WI-07 期程／設定／進度]
  D --> E[WI-08 單筆／撤回]
  E --> F[WI-09 批次部分成功]
  E --> G[WI-10 總表與報表介接]
  F --> G
  G --> H[WI-11 核章保存及鎖定]
  H --> I[WI-12 解鎖]
  H --> J[WI-13 精準重驗]
  I --> J
  D --> K[WI-14 Second]
  E --> K
  J --> K
  D --> L[WI-15 通知]
  H --> L
  K --> L
  H --> M[WI-16 發布交接]
  J --> M
  K --> M
  C --> N[WI-17 歷史搬移]
  H --> N
  K --> N
  M --> N
  B --> O[WI-18 完整API驗收]
  N --> O
  L --> O
  O --> P[WI-19 學校UI]
  O --> Q[WI-20 管理／作業小組UI]
  P --> Q
  N --> R[WI-21 整合及切換演練]
  O --> R
  P --> R
  Q --> R
```

圖中WI-18節省重複邊，實際仍依items.json消費WI-05～17全部成果；[切片表](slices.md)逐項保留完整depends_on。共用身分和交易先做，避免每支Controller各自實作不一致的驗權／鎖定；高風險核章及外部派送在核心可執行後做故障切片，不拖到UI才發現一致性問題。

不採逐Controller整包照搬：會保留個人完成、錯誤計數與分散鎖定。不採先做UI再補API：違反使用者順序且無法由伺服器統一保護。暫不採正式雙寫：尚無正本／回退核定與一致性證據。這些取捨不增加新的平台或部署服務要求。

## 成功、失敗與回退

每片須有獨立預期值、正式API入口、持久化讀回、故障及兩輪新增／更新；從同一核心規則驗證單筆與批次。文件／合成測試通過只表示相應範圍，不是ACCEPTED。不可辨識的來源版本、越權或錯誤目標立即停止受影響操作。

程式可回退至前輪提交；隔離資料可從記錄的checkpoint恢復，仍須保存本輪證據。正式新寫入不因程式回退而自動可丟棄，必須先有CT08核定與演練。獨立複核及完整WI成功條件不因開始下游子成果而豁免。
