# WI-01 基線審查交付與剩餘界線

整理輪次：WI-01-0010；起始版本 `ff74f948e9034903b09a7cefa4f80f11b05e630d`。本文件是審查入口，執行狀態仍以 [state.json](../state.json) 為唯一來源；**WI-01 未結案，Phase 0 未通過，WI-02 尚未開始**。

前輪已有實際唯讀來源與隔離容器，歷史分析文件中「尚未取得現行 DB」等文字是當輪限制，不應再當作目前缺口。新系統以已確認需求與合理設計為準；舊行為、表結構、狀態值及 SQL 只作對照，不直接當新系統正確性判準。

## 逐項交付對帳

| WI-01 要求 | 可審查的成果與證據 | 尚不足以證明的部分 |
|---|---|---|
| 確認可讀來源及範圍 | `slnOpenInfo/Web.config:IP_Conn` 與 IPEntities 指向同一 IP_114_PRODUCTION；已以 DB_NAME 驗證；使用者允許唯讀，禁止現行寫入。見[存取邊界](database-access-boundary.md)、[實際擷取](../read-only/README.md)。 | Repository 設定及連線成功不證明目前部署版本／窗口／維護責任人。 |
| 四 Qa Controller、Service、驗證與執行流程 | [逐入口契約](../review/01-legacy-contracts.md)、[來源錨點](../review/sources.json)、[W01–W06 與依賴圖](writer-analysis.md)。共用主檔鏈見 [SW01–SW09](shared-dependencies.md)，動態表冊與序號見[動態依賴](dynamic-dependencies.md)。 | 靜態呼叫／繼承不證明執行時授權或交易；未執行現行寫入。掃描到 165 個檔案不等於逐一完成全部語意審查。 |
| 入口及全部寫入者 | 掃描母體 5,215 個受版控來源，W01–W06、9 組共用維護鏈、共用序號、匯出唯讀消費者；[額外 catalog 模組](../read-only/module-analysis.md)已辨識 7 View 與 1 個只查詢的 procedure。 | 動態 SQL、外部工具、人工 SQL、SQL Agent job 及真正部署可達性仍需維護方確認；不得把文字掃描未命中當成不存在。 |
| 21 個原始物件與新增依賴 | 初始 21，加 9 個共用 LOG、SYS_SEQ 共 31 個物件；29 表及 2 View 有實際 metadata。額外 8 個 module 分開列示，共用 Ulist 只記邊界。見 [snapshot](../read-only/snapshot.json)、[modules](../read-only/modules.json)。 | 範圍不是全庫；4 個指定 Qc Controller 仍排除。外部依賴完整性尚未簽認。 |
| DDL、索引、約束、trigger／SP／job／View | 已擷取欄位、型別、長度、NULL、IDENTITY、collation、PK／UK、default／computed／check／FK／trigger 與 module definition。31 物件範圍內 FK／trigger 為 0，另有 28 UK。完整 definition 留私有 capture，版控保存雜湊；[本地參考](../local-db/README.md)可重現模型欄位／PK 與 28 UK。 | 本地模型 DDL 不是完整現行還原；SQL Agent 查詢 error 229。只完成已知物件快照，未證明全部動態／外部相依。 |
| 重複、孤兒、期別及檔案關聯 | [前輪聚合](../read-only/README.md)記錄 Form 2 個自然鍵重複群組、Result 893 組（含 NULL 校鍵）、缺表冊 10 筆、缺校對應 2,218 筆（含 NULL 2,208）、核章缺 file metadata 9 筆、期別分布。 | 是各 SELECT 當時的歷史集合，不是同一交易快照；不能相加當不同異常件數。缺 metadata 不證明實體檔不存在。 |
| 狀態值分布 | 本輪 [state-profiles.json](../read-only/state-profiles.json)：12 SELECT 成功，固定已知分類＋NULL／OTHER；不匯出任意儲存字串。下節列結果。 | OTHER 是未列入本次辨識清單，不代表資料錯誤；狀態碼不能代替任務唯一性、資料版本或核章有效性。 |
| 舊站輸出與環境失敗基線 | 既有靜態 View／Controller 行為與[歷史檢查](checks.json)保留；舊 SQL [18 項原型](../simulation/README.md)與本地容器證據分開；使用者已指示不要求 Legacy 建置。 | 受控舊站正式入口輸出、真實檔案、故障回復與獨立預期值尚未完成。Legacy 免建置不等於正式入口驗收豁免。現行 DB 唯讀禁止透過舊站執行寫入測試。 |
| 維護方及獨立複核 | 本文件將來源、結論、限制與缺口交付審查；[資料設計原則](../review/04-data-and-acceptance.md)已記錄使用者「依合理設計遷移」。 | 尚無具名 Phase 0 通過紀錄；作者自查、測試通過與使用者設計方向均不代替獨立複核。 |

## 本輪狀態分布

範圍為歷史主表全部資料，沒有按當期或單校篩選。分類使用資料庫 collation 比對固定標籤，因此不是原始字串大小寫／尾端空白的完整分布。每個欄位分別查詢，不能由邊際總數推導彼此交集。

| 主表／欄位 | 聚合結果 | 判讀界線 |
|---|---|---|
| FORM.ACTIVE | Y 886 | 不等同 886 個目前開放作業。 |
| FORM.CHECK_STATUS | Processing 106；Finished 780 | 其他已列入的 Y、NULL、OTHER 本次未出現；程式可能寫入 Y 的靜態缺陷仍存在，不能因本次零筆宣告不可發生。 |
| FORM.SECTION | First 565；Second 321 | 有 Second 設定不證明已實作新規格的內部檢核流程。 |
| RESULT.ACTIVE／ERROR_ID | Y 69,230；已檢核 69,230 | 舊結果列數不是不同學校表冊任務的完成數，也不證明資料正確或已核章。 |
| SIGNATURE.ACTIVE／SECTION | Y 1,251；First 322；NULL 929 | NULL 階段不可直接猜為 First，須保留原始識別並依歷史映射政策處理。 |
| SIGNATURE.HAVE_FILE | Y 1,232；N 19 | 不證明檔案可讀、版本相符或已滿足目前核章義務。 |
| SIGNATURE.ENTITY_STATUS | Processing 147；OTHER 1,104 | 此欄本次只以已找到的 Processing 作已知類別；其他值未匯出，不宣告 1,104 筆異常。 |
| NOTIFY.ACTIVE／ITEM_TYPE | Y 264；OpenDataAudit 264 | 不等同郵件送達或成功接受次數。 |

重現：

```sh
python3 external/as-is-candidates/verification/read-only/verify_capture.py
python3 external/as-is-candidates/verification/read-only/capture.py --source legacy --profile-states --output external/as-is-candidates/verification/read-only/state-profiles.json
```

第一個命令只在原本隔離模型庫建立合成資料並 rollback，17 項檢查包含 NULL／已知／其他狀態、空集合及未知原文不外洩。第二個命令只對已確認的現行來源 SELECT；實際擷取不含個人明細。兩者均不是新 API 或正式入口驗收。

## 保留能力與改善差異的交接

| 必須保留的能力 | 舊方式的限制／風險 | 新設計判準與後續項目 |
|---|---|---|
| 同校共享檢核、保留備註及操作歷史 | 操作人目前組織決定舊查詢歸屬；舊 UK 允許同校同表多個結果鍵。 | 明確任務身分、目前有效回報與不可變歷史分開；BR01/02、AC01/10；WI-05/06/08。 |
| 兩階段作業、指定期別與學校母體 | 部分 View 固定當年度 First／Processing，群組成員展開可能重複。 | 期別／階段政策與適用任務集合，授權清單不污染全校分母；BR14/17/18、AC11/19/26/28；WI-06/07/14。Second 粒度待 X08。 |
| 多選完成、快速檢核與撤回 | 重複檢查散在不同入口，主資料與 LOG 分開 SaveChanges，不能由程式名推定原子性。 | 單筆核心規則、版本與逐筆原子交易、可對帳批次結果；BR15/16/18、AC08/22–25/29/30；WI-08/09。 |
| 核章後結束、管理解鎖與異動校重驗 | HAVE_FILE、附件存在與完成混用；刪附件路徑可能繞過預設鎖定。 | 核章要求／提交綁版本，上傳成功即結束；解鎖範圍與精準再檢核獨立；BR03–08/10/12/13、AC02–07/09/16–18/23；WI-08/11–13。 |
| 即時進度與三色狀態 | 歷史列數、跨期 join、個人可見清單或備註字樣不能代表全校完成。 | API 由同一任務集合推導數字與核章，未上傳仍黃；BR17、AC26/27；WI-07/19/20，時效門檻待 X09。 |
| 核章總表、資料下載與催辦 | 預製檔案、文字年度、固定收件人／副本與先累加次數。 | 可追溯期別／版本、檔案持久可讀、通知嘗試及接受狀態分開；AC12/13/17；WI-10/11/15，版面／收件政策仍依 Q05–Q07。 |

本表只交接既有 BR／AC，不核定新的表結構、不把原子交易實作綁在舊基類，也不自行完成後續 WI。舊問題的資料修正仍由資料單位另行處理。

## 已完成的來源分類收尾

WI-01-0011 已將全部 165 個命中檔案建立 [14 類處置與 530 個來源錨點](reference-dispositions.md)，補上 W07 登入／帳號的共用使用者寫入鏈，並區分未實作 stub、匯出、測試 SQL、宣告及外部功能相依。只因引用共用學校／期別表而命中的外部模組不做整套功能搬移，四個 Qc Controller 的排除範圍不變。

這完成既有清單的本地分類，仍未證明實際部署的全部寫入者，也未受獨立複核。後續依下列外部證據回覆補齊，不重做已完成盤點。

## 仍需外部證據或安排的最小清單

| ID | 所缺的具體內容 | 可接受交付與解除條件 | 對應責任 |
|---|---|---|---|
| READY-01 | SQL Agent job 清冊：現行查詢被 error 229 拒絕 | 維護方代做唯讀查詢，提供相關 job／step／執行子系統／時間與物件引用，命令敏感內容先遮罩；包含間接呼叫 SP／腳本的關係。禁止為此更改現行帳號權限。 | DBA／維運 |
| READY-02 | 實際部署版本、所有匯入／直接 SQL／外部工具寫入者，以及 W06 是否仍使用 | 維護者對已列 W01–W07、SW01–SW09、序號與匯出消費者逐項確認「使用中／僅歷史／另有替代」，並附可追溯版本或執行紀錄；外部項目補入口、責任及受影響物件。 | 舊站與供數維護者 |
| READY-03 | 受控舊站輸出、核章／匯出檔案可讀性及獨立預期值 | 既有去識別化輸出與受測版本／日期／期別／案例來源，或可用的隔離舊站與測試身分。寫入／故障測試只在另行確認的隔離環境；現行唯讀裁定不變。 | QA／維運／報表與檔案維護者 |
| READY-04 | 維護方確認與獨立審查結論 | 指定未參與產出的審查者，使用本入口與來源驗證器審核覆蓋、差異及缺口；記錄 reviewer、版本、結論與未解項。若採第二 agent，仍待使用者回覆先前的授權選項；其技術複核不能代替維護方的部署／外部事實確認。 | 維護方／獨立審查者 |

上述不是再次詢問已確認業務，也不要求使用者猜技術答案。既有待回覆的 job／審查安排問題仍有效；本輪不重問。後續 Q01–Q10 各自依原有切片門檻處理，不能因 Phase 0 的外部缺口就假造裁定，也不能在 WI-01 未結案時跳到下一項。

## 審查步驟與成功條件

1. 依 state 核對 branch、前輪 trailer、規格 SHA-256 與來源版本；對照本表每項證據的範圍。
2. 重跑來源錨點、共用依賴及動態依賴檢查；若 source digest 有差異先解釋，不覆蓋舊證據掩蓋改版。唯讀擷取與合成測試分開判讀。
3. 補 READY-01–03 或明確由相應責任者提供等效可審查證據；確認已知母體與所有必要入口沒有未說明缺口。
4. 維護方與獨立審查者記錄 Phase 0 結論。未符合 [WI-01 成功條件](../work-items/items.json) 時維持 PARTIAL／BLOCKED，不以本文件或一次 commit 代替通過。

收到證據後先對帳再續作；缺口未變且沒有新的可驗證成果時，不再重做表格盤點、擴張 legacy 對照庫或製造空提交。新 API 的實作仍依核定工作順序、合理設計原則與已確認業務規則推進。
