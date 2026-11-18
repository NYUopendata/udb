# UI、即時填表進度與 legacy 操作對照

status: candidate / pending-review（設計）；M18–M20 為本輪使用者確認的需求。延續 M01–M17，不變更四個 Qc Controller 的排除範圍。這次只分析與回填規格，沒有建置新 UI 或執行舊網站。

## 本輪確認

| ID | 使用者需求與已確認範圍 |
|---|---|
| M18 | 報表即時呈現所有學校填表狀況；綠色全部完成、黃色進行中、紅色未開始（進度為 0）。另經確認：第一階段全部表冊已檢核但尚未上傳核章檔仍為黃色，上傳成功才轉綠 |
| M19 | 可以建立該期第一階段、第二階段表冊；功能包含檢核、正確無誤（快速檢核）、列印核章表、完成檢核（多選多筆）、作業完成；各功能仍受既有階段、角色、期程及鎖定規則限制 |
| M20 | UI 參考 legacy 的畫面與操作；保留可辨識的工作流程及用語，不照搬已知計數、授權、硬編碼或資料寫入缺陷 |

M18 補充原文：「黃色；核章上傳完成才轉綠（沿用 legacy 口徑）」。M19 不是開放學校進行第二階段檢核，也不是在核章上傳後增加一次學校確認完成；M15 與 M06 仍適用。

## 即時學校進度報表

報表由具跨校查詢權限者查看所選期別的全部適用學校，保留期別／階段上下文。零回報的學校也必須列出，不能只查有結果的資料；可分頁或虛擬捲動，不以目前一頁代替所有學校。學校帳號仍只能讀有權範圍。

建議欄位：期別、階段、學校代碼與名稱、應檢核數、已完成數、待檢／待重驗數、核章狀態、整體狀態、未完成原因、最後更新時間。催辦及解鎖保留依權限可用的操作。每列提供色彩、文字及數字，不只靠顏色辨識。

第一階段判定表，hit policy = unique，來源 BR01/03–05/11/12/15/16 及 M18：

| 規則 | 條件 | 顯示與語意 |
|---|---|---|
| UI-P01 | 應檢核數大於 0；已完成數等於應檢核數；本次核章要求已由有效整組上傳滿足 | 綠色／全部完成；依 M06 結束及鎖定，不等同已公開 |
| UI-P02 | 應檢核數大於 0；已完成數大於 0 但小於應檢核數；沒有與當前版本矛盾的有效核章 | 黃色／進行中，列出未完成／待重驗數 |
| UI-P03 | 應檢核數大於 0；所有表冊已完成；本次核章要求尚未滿足 | 黃色／進行中，原因「待核章上傳」；只有過期附件也適用此列 |
| UI-P04 | 應檢核數大於 0；已完成數為 0；本次核章要求尚未滿足 | 紅色／未開始，顯示 0／應檢核數；若因撤回／再檢核而歸零，另顯示原因與歷史，不聲稱從未操作 |
| UI-P05 | 應檢核數為 0 | 顯示「無需檢核」，不列紅／黃／綠且免核章；不得由0=0自動顯示綠色，也不能當作「有表但尚未開始」 |
| UI-P06 | 查詢失敗、資料不完整、完成數越界，或核章有效性與目前表冊版本矛盾 | 顯示資料異常／待更新及最後成功時間；不把未知值填 0 成紅色或冒稱即時綠色。這是資料品質提示，不新增業務完成狀態 |

「都是 0」指完成進度為 0，不是應檢核數和待檢數也必須為 0。這個區分防止有 10 張待檢的學校從報表消失；真正零適用表已依[Q01裁定](decisions-progress-and-close.md)免檢核、免核章。

第二階段以核定的內部任務集合計算進度，全部內部任務完成即結束／準備公開，核章顯示「不適用」。不得要求核章才完成，也不得把這個分母混入第一階段學校填表狀況；是否能以學校分組，須依 X08 確認的任務粒度，不能硬造校級任務。

即時要求包含回報、快速檢核、批次逐筆提交、撤回、核章上傳、資料異動及管理例外生效後的更新：

- 操作端只在服務確認提交後更新數字與狀態；批次受理或 Operation 尚未完成不代表全數完成。
- 管理者已開啟的畫面須自動取得其他帳號的已提交變更，不以人工重整、重新登入或每日批次作為唯一更新方式。
- API 提供同一版本口徑的數字、核章及狀態，避免把不同時間的計數拼成綠色；快照／更新時間要能驗證。
- 推播或輪詢、跨頁一致性、最大可接受延遲與失聯判準屬 K09/X09 待審查及量測。不得先假稱零延遲或自行核定秒數；正式驗收前必須有可量測門檻。
- 失聯時保留最後成功結果並清楚標示非即時，不以成功色掩蓋更新失敗。重新連線須重新驗權及讀取目前結果。

## 功能與角色對照

| 功能／畫面用語 | 第一階段學校端 | 管理者／第二階段內部端 | 對應能力與邊界 |
|---|---|---|---|
| 建立該期表冊 | 無建立管理權 | 管理者指定期別、既有表冊及 First／Second，建立作業設定 | C01／CreateReportConfig；不是建立資料庫表或重新實作表冊計算；建立後階段歸屬不可直接互換 |
| 檢核／開始檢核 | 查看資料及統計說明、填寫結果與問題備註 | 有權內部人員檢核自己的 Second 任務；管理者不能代校回報 | C02/C06/C09；參考 legacy「填寫檢核結果／明細資料」分頁 |
| 正確無誤（快速檢核） | 由操作者確認無問題後，直接完成指定表冊，不要求填寫問題備註 | Second 使用相應內部檢核能力，不借用校方回報 | 單筆操作的便捷入口，與一般檢核共用授權、版本、期限及鎖定；不是系統自動證明來源資料正確 |
| 完成檢核（多選多筆） | 對明確勾選的可操作表冊批次完成；成功保留、失敗逐筆補做 | 內部清單的選取只能指向 Second 任務，不能代校完成；內部批次契約須另審 | First 使用 BatchRespond；Second 選取與執行契約列 K10／X08，不因 UI 共用按鈕就擴大既有校方 API |
| 列印核章表 | 全校負責表冊都完成後，取得目前有效總表並列印 | Second 不要求核章；管理查閱能力另依授權 | Get／DownloadVerificationSummary；沿用可辨識的總表內容，版面仍依 Q06 對照 |
| 作業完成 | 本次核章上傳成功即呈現此狀態，沒有再按一次的完成命令 | legacy 同名按鈕對應表冊設定 Close；管理者可提前關閉該表冊作業範圍；未完成紀錄保留未完成 | CloseReportConfig 不等於學校完成，不補結果、不補核章、不發布；Second 全部任務完成後結束準備公開 |

快速檢核不得靜默清空既有問題備註或歷史；對已完成項目的再次處理仍依版本、撤回／修改許可。新回報可用空備註表達本次無問題，舊歷史保留。打開預覽或按列印不會自動完成檢核。

多選須顯示選取數及作用範圍；「全選」不能默認跨校、跨期或跨階段，也不能因前端未顯示就省略後端驗權。跨頁全選的交互方式是待審查 UI 設計，不自行解讀為目前查詢範圍全庫更新。First 多選的部分成功仍依 M17，不能把整組核章提交或管理者 Close 的交易語意一併改為部分成功。

## Legacy 查證

以下為目前 repository 檔案的靜態證據；精確來源、行號及 SHA-256 見 [UI 來源清單](ui-sources.json)。沒有使用 `.orig` 備份檔作為正式畫面，也沒有走查排除的 Qc Controller。

| 證據 | 舊畫面／行為 | 遷移採用與差異 |
|---|---|---|
| UI-L01 | [_QaOpenDataCurrentStatusList.cshtml](/home/cys/core/projects/udb/slnOpenInfo/Areas/Backend/Views/Verification/QaOpenDataCurrentStatus/_QaOpenDataCurrentStatusList.cshtml:58) 顯示年度、學校、完成／未完成數、催辦數、HAVE_FILE、STATUS；以 STATUS=Y 且 HAVE_FILE=Y 顯示 success，缺檔為 warning，其餘 danger | 採用進度清單及「全檢核＋核章才綠」概念；修正舊部分已檢核仍可能為紅的邏輯，依 M18 以黃色顯示進行中；增加明確期別及資料新鮮度 |
| UI-L02 | [_QaOpenDataStatFormList.cshtml](/home/cys/core/projects/udb/slnOpenInfo/Areas/Backend/Views/Verification/QaOpenDataStatForm/_QaOpenDataStatFormList.cshtml:19) 有全選、逐列勾選、第一／第二階段、表冊、狀態、備註與來源聯絡人；工具列有「檢核完成」、預覽及管理角色的「作業完成」 | 參考列表及工具列操作；已完成列的勾選策略須配合撤回、重驗、鎖定；不照搬硬編碼表冊排除與角色字串 |
| UI-L03 | [QaOpenDataStatFormAddNew.cshtml](/home/cys/core/projects/udb/slnOpenInfo/Areas/Backend/Views/Verification/QaOpenDataStatForm/QaOpenDataStatFormAddNew.cshtml:26) 選取 PERIOD_KEY、FORM_KEY、SECTION、CHECK_STATUS | 對應本期表冊作業建立；管理設定狀態與學校完成結果分開，拒絕建立即代校完成 |
| UI-L04 | [QaOpenDataStatFormEdit.cshtml](/home/cys/core/projects/udb/slnOpenInfo/Areas/Backend/Views/Verification/QaOpenDataStatForm/QaOpenDataStatFormEdit.cshtml:28) 有「填寫檢核結果」及「明細資料」，含報表資料與統計說明 | 採用檢核與明細可切換的資訊架構；報表介接依已授權版本，不搬任意 Controller／URL 轉送 |
| UI-L05 | Result 清單與新增畫面提供「填寫錯誤原因」、既有備註及操作人，新增 ERROR_ID 固定為「已檢核」 | 舊已檢核與備註保留；新 UI 明示「正確無誤（快速檢核）」入口。此已讀 Qa 畫面未發現該字樣的有效按鈕，不冒稱已找到可照搬的快速按鈕 |
| UI-L06 | [_QaOpenDataStatFormPreview.cshtml](/home/cys/core/projects/udb/slnOpenInfo/Areas/Backend/Views/Verification/QaOpenDataStatForm/_QaOpenDataStatFormPreview.cshtml:8) 有列印、校名年度、表冊、確認狀態、備註與資料來源 | 參考核章總表及列印操作，依新期程／版本／全校完成門檻控制 |
| UI-L07 | [Form Controller](/home/cys/core/projects/udb/slnOpenInfo/Areas/Backend/Controllers/Verification/QaOpenDataStatFormController.cs:194) 的 Commit 新增空備註已檢核；Close 逐筆把表冊設定 CHECK_STATUS 改為 Finished | 空備註批次是快速完成的舊能力依據；Close 是管理設定關閉，不是學校核章完成 |

「作業完成」管理能力已列入遷移範圍；已確認可在尚有學校未完成時提前關閉，未完成仍保留未完成。重開／期程調整仍追Q01，不從提前Close推導重開授權。作業中適用集合增減已依[裁定](decisions-applicability-changes.md)允許：管理者確認並一併解鎖受影響學校；保留其他表冊完成、更新分母與核章義務。UI 名稱相同不能混淆三種狀態：表冊設定關閉、學校上傳結束、Second 內部作業結束。

## 追溯及驗收

新增 BR17/18 與 AC26–AC32，分別回填 [02](02-requirements-and-flow.md)、[03](03-api-contract.md)、[04](04-data-and-acceptance.md)；相關提案與缺口見 [05](05-review-decisions.md)。工作項目保持 23 項，擴充 WI-04/07/08/09/10/11/14/18/19/20 的成果及條件，不新增未授權的實作工作。
