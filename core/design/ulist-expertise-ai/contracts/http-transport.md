# 單次HTTP傳送（W07c）

- 正式factory只POST至固定HTTPS Decisions／Responses端點，密鑰置於每次Authorization標頭；客戶端不把密鑰加入request body或收據欄位。停用自動轉址與cookie，保留正常TLS憑證驗證；不使用SDK自動重試。單次呼叫使用HTTP/1.1與Connection: close，不在此層加入重送迴圈。
- 傳送前複製request bytes，使用RUN指定timeout（1..600秒），時限涵蓋等待標頭及完整body讀取。此層沒有SQL或檔案操作；執行器必須先完成Started與lease檢查。
- Received只代表完整HTTP回應已收到，不代表模型成功。所有HTTP狀態均保留原始body、HTTP status、x-request-id、Retry-After及實測耗時；不先解析JSON，不把缺失usage／費用補0。429、5xx與拒答是否重試由後續執行器決定。
- 呼叫前已取消為NotSent／CancelledBeforeSend，且零dispatch。開始Send後取消、timeout、連線失敗或body中斷均保守標Unknown；保留已收到的部分body及已知標頭，不宣稱未計費、不自動重送。網路例外只轉固定錯誤碼，不回顯底層例外訊息。
- response收據增加可空http metadata；缺少此欄的舊收據仍可讀。原始body保持原樣；Received與Unknown均可保存metadata，收據本身不是解析／計價成功證明。由後續執行器先保存收據再解析並映射ATTEMPT。

驗證：假handler涵蓋兩端點、HTTP錯誤、日期型Retry-After、送出前／後取消、timeout、未知結果、非法輸入與caller buffer變動；本機TLS涵蓋301/302/303/307/308、回應前斷線、body不足與讀取中斷。測試只在loopback覆寫TLS驗證，不改正式factory。暫時啟用轉址時5個案例均到達trap並失敗，還原後均通過。

本邊界不宣稱Started→HTTP→receipt→Finish執行流程、usage／費用、有限重試、fatal停派工或跨程序恢復完成，也未呼叫正式API。

官方欄位與延遲依據：[API Overview](https://developers.openai.com/api/reference/overview)、[Error codes](https://developers.openai.com/api/docs/guides/error-codes)。保存Retry-After供後續排程使用，本層不解析或等待。
