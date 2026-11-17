# 現況行為契約

status: observed-static / candidate；限定版本與排除範圍見 [入口](README.md)。下列 F、R、P、S、B、V、T 是本輪證據編號；原 O/D 編號仍有效。方法名稱是來源識別，不是新服務命名要求。

## 入口、驗證及回應

來源縮寫：F=`QaOpenDataStatFormController`、R=`QaOpenDataStatAuditResultController`、P=`QaOpenDataCurrentStatusController`、S=`QaOpendataStatAuditSignatureController`，皆位於 `slnOpenInfo/Areas/Backend/Controllers/Verification/`。MB／DB 為 `slnOpenInfo/Controllers/ReportBase/MasterBaseController.cs`／`DetailBaseController.cs`。精確路徑、方法行號與 hash 見 [sources.json](sources.json)。

| ID／入口 | 輸入、舊行為、輸出 | 驗證／寫入／遷移處置 |
|---|---|---|
| B01 MB.Index／Read | Index 接頁次；Read 接 FormDataRequest，呼叫 Initial，未產生清單才 GetAll；輸出 View／PartialView | Read 有分頁 validator；Index 無相同路徑。Read 捕捉例外後仍產生畫面。API 改成明確 List 契約 |
| B02 MB.AddNew GET／POST | GET 執行 BeforeAddorUpdate 但未依失敗阻擋；POST 依 AfterConfirm → 補系統值 → Service.Add → redirect 或 View | POST 有 anti-forgery，未見 ModelState.IsValid 判斷；GET 的完成檢查不能視為 POST 寫入前置驗證 |
| B03 MB.Edit 顯示／POST | 顯示依 PrimaryKey 查單筆，BeforeAddorUpdate 失敗回訊息；POST AfterConfirm → 系統值 → Update | POST 有 anti-forgery；顯示方法未標 HttpGet；單筆主鍵、學校權限與鎖定需逐路徑確認 |
| B04 MB.Delete GET／POST（DeleteConfirmed） | GET 檢查缺鍵400、找不到404；POST 補系統值直接 Delete | POST 有 anti-forgery，但未呼叫 AfterConfirm；不能期待其 Delete 分支防止鎖定後刪除 |
| B05 DB.Index 兩個 overload／Read／DetailRead | 有 PrimaryKey 的 Index 保留 Initial 的清單，否則按 master key 查；無 PrimaryKey 的 Index、Read 會以 GetAll 覆蓋 Initial 結果；DetailRead 以 master key 重查 | 查詢入口套用的篩選不同。R.Initial 的使用者篩選不代表所有查詢都保留它；須做路由與跨校負向實測 |
| B06 DB.AddNew GET／POST | POST AfterConfirm 成功後呼叫 ServiceAddNewCommit，JSON success 直接為 true；訊息放 TempData | anti-forgery 有；沒有將服務寫入結果完整映射到 JSON success |
| B07 DB.Edit GET／POST | GET 依鍵取得；POST AfterConfirm → Update，InnerResults 有任一成功則回 success=true | anti-forgery 有；沒有統一的學校／期別／表冊／核章檢查 |
| B08 DB.Delete GET／POST | 依鍵讀取，POST 補系統值後 ServiceDeleteCommit，以任一子結果成功判成功 | anti-forgery 有；不呼叫 AfterConfirm；SysFile 的副作用走此路徑 |
| B09 _MessageBox、List、GetMasterKey、SetSystemValue、Initial、BeforeAddorUpdate、AfterConfirm、MasterFieldExpression | 訊息、繼承 hooks、主鍵與系統欄位輔助；DB.List 丟 NotImplementedException | 多個輔助方法為 public，未標 NonAction；不宣稱全部已驗證可由路由呼叫，也不照搬成 API。新服務只公開已定義操作 |
| F01 Initial（經 Index／Read） | 用目前 user key 查 processing 表冊；學校僅 First；非學校仍 user scoped，可按 REPORT_NAME 包含字串篩選 | 舊清單不是學校共用結果；M01 改為學校完成歸屬，保留個人資源授權 |
| F02 BeforeAddorUpdate／AfterConfirm（經 CRUD） | 期別 ACTIVE=Y；報表 Current/Test 且 ACTIVE=Y；階段 First/Second；狀態 Processing/Finished；修改卻設 CHECK_STATUS=Y | 選項不等於後端值域驗證；`Y` 與清單 View 的 Processing 不同。不得把修改等同關閉或完成 |
| F03 Preview | user 的 First 清單；學校先問進度 Service；取第一筆結果的學校名稱，輸出核章總表 | 空清單可能解參考失敗；年度及期限常數寫死。保留總表能力，期別與期限改顯式資料來源 |
| F04 Close POST | PrimaryKey 逗號清單；逐筆改 CHECK_STATUS=Finished、時間／主機等，逐筆 Update | 無明示管理權限、anti-forgery 或批次交易；回應使用外層 result，未彙整各 Update 結果。這是全域表冊設定關閉，不是學校核章鎖定；新語意待 Q01 |
| F05 Commit POST | 同一操作者勾多個表冊，逐筆新增 ERROR_ID=已檢核、空 COMMENT、學校鍵、稽核；回整批是否有失敗 | 不走 R.AfterConfirm 重複檢查；可部分落地；無明示 anti-forgery。遷移依 M17／K02 共用單筆核心規則，逐筆交易並回報結果，允許部分成功 |
| F06 DefinitionFindAssembly／BeforeAddorUpdate | 用表冊 key 的 Contains 找第一個 definition，依 report/group 找統計說明組件 | 是舊說明取得策略，不是 API 讓客戶端指定可執行型別的契約；精確映射與缺項應有明確結果 |
| F07 Download | user 必須等於登入 Name，依 ORGAN_ID 查校名；AD 使用 AllReports；僅 xlsx/zip；讀預先存在的 Download/University 檔案 | 不負責產檔；無顯式期別，錯誤以文字輸出且可能含內部例外。來源包須補期別／版本，跨校包權限待身分映射 |
| F08 ProxyReportRead／Edit 畫面 | 依 reportId 與 filterParameters 組 iframe／RenderAction，交由報表 Controller 讀內容 | Verification 是報表消費者，不承接各報表計算；授權與輸入不能交給任意 URL。報表服務契約見 X04 |
| R01 Initial／GetMasterKey／MasterFieldExpression | 學校篩表冊鍵＋TRX_USER_KEY；主從鍵為 QA_OPENDATA_STAT_KEY | B05 部分入口覆蓋篩選；回報投影沒有填 UNIVERSITY_KEY；不能只靠畫面與投影辨識所有權 |
| R02 AfterConfirm（新增） | 學校帳號覆寫 UNIVERSITY_KEY；同校同表已有有效結果則警告一筆限制 | 修改／刪除無對應檢查；新增存在性檢查非 DB 唯一約束，且受帳號 ACTIVE join 影響 |
| R03 ServiceAddNewCommit | 先 Add，再以學校完成訊息取代結果；完成則 RedirectToMaster | 原失敗結果可能被進度訊息遮蓋；新回應須在成功提交後才標成功 |
| P01 Index／Read／GetAll | 進度 View 清單按學校統計代碼排序；Initial 未加篩選 | 無明確期別輸入；不假定非學校登入就是管理者 |
| P02 繼承 CRUD | AfterConfirm／BeforeAddorUpdate 直接 NotImplementedException | View 進度是查詢能力，不產生新 API 的進度 CRUD；B04 刪除不經 hook，仍須列入舊路由負向查證 |
| P03 SendUndoNotify POST | 按 UniversityId 先 AddAuditNotifyTimes，再寄送未完成通知；回訊息 | 次數在寄送前增加；更新分支未設定本次 TRX_USER_KEY；條件使用 OR，非空 result 即走 success=false 回應。無明示 anti-forgery |
| S01 Initial／BeforeAddorUpdate／AfterConfirm | 學校只見自己的 Processing；管理畫面見 active Processing；新增設 Processing；畫面依完成狀態阻擋；學校選單排除已有 Processing 核章的校 | 排除未限期別；新增 POST 未重做完成檢查；ActionTime 是計時，不是作業期限檢查 |
| S02 FileUpload POST | Request PrimaryKey＋多檔；同 DATA_KEY 同名拒絕；檔數等於5拒絕；單檔上限4194394 bytes；檢查既有總量後依期別／類別／校名存檔 | 既有總量未加本檔，等於5不等於大於等於5；未見副檔名白名單、所有權或本次狀態驗證；空檔集合也可能成功 |
| S03 AddNewFile／CheckFinishStatus | 存實體檔後，先更新 HAVE_FILE=Y，再新增 SYS_B_FILE；CheckFinishStatus 查學校進度 | 子步驟失敗未必反映在 FileUpload 的成功 JSON；多檔前面已存後面失敗會部分完成；新版成功必須代表整次核章結束 |
| S04 SysFile 清單／刪除 | 清單按 DATA_KEY；ServiceDeleteCommit 先刪實體檔，再刪 metadata；無剩餘檔案則更新核章 HAVE_FILE=N | 主檔 key 部分來自請求；未見當次核章／鎖定檢查。已上傳後不得藉此自行解鎖（M06）。已讀清單只顯示檔名與刪除，不把附件下載當作已確認舊入口 |

## Service 查詢與寫入語意

| ID／Service 方法 | 實際資料、條件、邊界與結果 | 規格影響 |
|---|---|---|
| T01 Form.ReadData／GetAll(predicate) | 查 FORM_VIEW，依 GROUP_SEQ、REPORT_SEQ 排序並先實體化；ReadData 接收 predicate 但未使用 | 新查詢必須套用明確條件；不可宣稱任意 predicate 查詢與舊方法等價 |
| T02 Form.GetSingle(string) | 用 HttpContext 登入 Name 查第一個 SYS_B_USER，再從 View 限 user key＋表冊鍵 | 無使用者時解參考；Service 暗依 HTTP；新操作將 caller 作為受信任執行 context |
| T03 Form.GetProcessingAuditForm | 全讀 RESULT、CONTACT，學校主檔限 Current；表冊依 user；結果依表冊＋TRX_USER_KEY，未篩結果 ACTIVE；學校名稱以統計代碼取第一筆 | 回報與備註保留；完成歸屬依 M01 修正；缺校、停用結果、重複資料都須 characterization |
| T04 Form.CreateUndoReportContent | 取學校第一個表冊使用者，取該人 First 且結果集合為空的表冊；Count 寫回可變屬性 UndoReportListCount | 催辦與進度來源不同；HTML Aggregate 的0/1/N行需測；新版使用同一學校期別進度結果 |
| T05 Result.ReadData／GetAll／GetSingle | RESULT inner join USER，兩者 ACTIVE=Y；傳入 predicate 有套用；GetSingle 取第一筆；未明確排序 | 停用操作人會讓已存在回報從此查詢消失；不應因此讓學校完成失效，列 K01 修正候選 |
| T06 Result.HasSameData | 經 T05 檢查同校＋表冊 Count>0 | 學校／表冊一筆是舊意圖，但非並行保證；API 設定唯一業務鍵與歷史版本 |
| T07 Status.GetAll／GetSingle／GetUniversityAuditCurrentStatus | GetAll 按學校代碼；GetSingle 按代碼取第一筆；完成判斷按 UNIVERSITY_KEY 取第一筆、看 STATUS Y/N | 沒有期別／階段參數，空集合或未識別狀態未完整處理；新查詢必須顯式選期與界定適用集合 |
| T08 Status.SendUndoReportNotify／CreateEmailContactInfo | 未完成表冊依 T04、核章依 View 第一筆 HAVE_FILE；全完成且有檔則不寄；否則寄信；收件者取 ORGAN_ID 第一帳號，固定 CC | 不等同所有承辦人；缺檔訊息在部分情況無條件加入。收件政策待 Q07，SMTP 成功不等於收件者已收信 |
| T09 Signature.ReadData／GetAll／GetSingle | 核章 join 學校＋期別；學校 ACTIVE=Y 且 Current，核章 ACTIVE=Y；按學校代碼排序 | 歷史／停用學校不在結果；新歷史可見政策需 Q08，不應把查不到當無歷史檔案 |
| T10 Notify.GetAll(predicate) | 通知 join 期別、學校，通知 ACTIVE=Y；投影帶年／學期／階段／次數；GetSingle(predicate) 仍走基類映射 | AddAuditNotifyTimes 先按學校＋年找第一筆，再按期別取得；不是明確的學校期別通知事件履歷 |
| T11 五個 Qa Service.Validation | 全部直接回 Success=true | Attribute、前端規則與資料庫約束沒有組成完整業務驗證；新 L4 不變式必須在每條寫入路徑執行 |
| T12 ServiceBase<TEntity,...,Log>.Add／Update／Delete／AddLog | Add/Update 主資料後寫 LOG；Delete 先寫 LOG 再刪主資料；catch DbEntityValidationException | Repository.Add/Update/ILog.Add 各自 SaveChanges；未見此呼叫鏈包覆交易。靜態上不能保證主資料與LOG原子提交；須真實路徑注入失敗確認 |
| T13 RepositoryBase 與 IPContextFactory | Add、Update 取新 context 並 SaveChanges；Delete 使用 ObjectSet 後 factory SaveChanges；GetAll 先實體化；GetQueryable AsNoTracking；Load 用 SingleOrDefault | IPContextManager 有 request/thread context，GetDbContext 另建 context；不等同全系統無交易，也不能因有 DbContextScope 類別就推定這條鏈使用它 |
| T14 QaOpendataStatAuditSignature.HasSignatureFile／SysFile.HasSignatureFile | 以學校＋Processing取第一個核章key，再以DATA_KEY查有無檔案；此鏈未限期別、未明確限ACTIVE | UI藏按鈕的依據本身也可能跨期；SYS_B_FILE_LOG是檔案Service實際依賴，已補到04，不視為先前20物件模擬已涵蓋 |

## 驗證與授權的已知邊界

- V01：Result VM 宣告表冊鍵必填且最多12、ERROR_ID必填且最多12、COMMENT最多200；Form VM 有期別／階段／FORM_KEY必填；Signature VM 有期別／學校／FILE必填、備註200。上述是宣告事實，MB／DB 寫入未見 ModelState.IsValid，不能斷言 HTTP 已可靠拒絕所有違規欄位。
- V02：R、S 有 Authorize；基類有 SessionExpireFilter、CreateMenu、ActionTime。CreateMenu 產選單；ActionTime 寫計時紀錄，兩者不是資源授權。SessionExpireFilter 實作尚未定位，屬外部骨幹證據缺口，不宣稱匿名或跨校攻擊已被實測證實。
- V03：UserExtended 由 PrimarySid 取得舊 USER_KEY；SysUserService.GetUserGroupUniversity 實際以 ACTIVE 使用者的 ORGAN_ID join 學校 STAT_UNIVERSITY_ID，第一筆 UNIVERSITY_KEY 非空便視為學校。名稱雖稱 GroupUniversity，實作不是群組所屬校查詢；也無多校代理的明確模型。
- V04：核章後隱藏修改按鈕是 UI 判斷；已讀回報 POST、批次、刪除未形成一致鎖定不變式。新 API 依 M06–M09 執行，不複製「藏按鈕就是授權」。
- V05：FORM_VIEW 和 CURRENT_STATUS 的現況 join／count 差異已記在 [schema](../schema/README.md) 與 [原分析](../analysis.md)。兩種完成算法都要留舊輸出證據；新正確口徑由 M01–M09 決定。

以上覆蓋靜態入口及主要呼叫鏈；沒有執行舊網站路由探測、ModelBinder、實體DB約束或SMTP。未讀外部DLL、所有報表計算及資料供應批次不標作已分析完成。
