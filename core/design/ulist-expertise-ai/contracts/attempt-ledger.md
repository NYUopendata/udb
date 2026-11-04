# attempt 與收據契約 v1（W06c2）

依 D07–D09、AC06／AC07／AC15。只使用既有 AI 三表及明示的 artifact 根目錄，不新增 ledger 表；此契約的各實作邊界與證據見 handoff。

- job 為 RESULT_ID＋Decision/Remarks＋option；Decision 的 option 為空，Remarks 為分類後的單一選項。attempt 從1遞增，最大次數取 RUN 凍結設定，不重新讀部署設定。
- request 收據包含版本、RUN、job、attempt、持有者識別、原始輸入hash、操作者、精確 HTTP body bytes，以及明示未知重試原因／可能重複費用確認。REQUEST_HASH只計 HTTP body；收據本身另計 SHA256。
- response 收據包含版本、RUN、job、attempt、request hash及原始 response bytes；即使JSON截斷、編碼或引文錯誤也先保存原始bytes。收據不是解析成功的證明。
- artifact 根目錄必須明示且已存在，不得使用檔案系統根目錄；只接受根目錄內無路徑穿越／symlink的相對路徑，跨平台均拒絕冒號（磁碟機／alternate stream）。新檔原子發布、相同內容重送沿用、不同內容拒絕；讀回重驗hash。Linux新檔600、新建子目錄700，不猜保存期限或自動清除正式證據。
- HTTP送出前，先保存 request 收據，再在同一持鎖 session 的短交易中記 Started。只有本次確定新建的 Started 才能派工；同自然鍵重送只回既存收據，不能再送 HTTP。提交不明以自然鍵及request收據對帳。
- 狀態為 Started、Succeeded、RetryableFailure、FatalFailure、Refused、InvalidResponse、Unknown、ArtifactPending。只有 RetryableFailure 可依有限次數另建attempt；延遲與Retry-After由執行器驗收。Succeeded／Refused等終態不覆寫；成功job零新增attempt。
- Started尚在同持有者執行時不得重送；新持有者須先對帳，未知重試須新request收據明載原因及可能重複費用確認，舊Started轉Unknown。ArtifactPending先補收據，不直接重送。
- Finish保存status、provider request ID、HTTP／錯誤碼、耗時、usage、成本／幣別／價格版本及response收據。未知值保持NULL；成本不得靜默四捨五入或截斷。原始回應先落盤，解析失敗仍保存usage與成本。
- Unknown／ArtifactPending可依可驗收據修復，已知欄位不得被矛盾值取代；相同終態重送冪等。attempt收據與結果彙整分離，後續彙整須以rowversion保護，不因重播而覆寫已成功結果。
- 所有寫入在原持鎖連線上重新查核所有權，鎖順序RUN→RESULT→ATTEMPT；失鎖後不另開連線補寫。HTTP與檔案發布不放進SQL交易。Started/Unknown恢復、成功job續跑及結果彙整須再由實際執行器驗收。

W06c2a交付收據檔案保存與讀回；Started與lease owner接線進度見W06c2b。Finish保存與對帳見W06c2c；派工及COMMIT斷線完整對帳仍待實作驗收。部署須保證root及既有祖先目錄受控；此元件不修改既有ACL，也不保證對抗具目錄寫權者並行置換symlink。原子發布保證讀者不見半檔，不宣稱已完成斷電／磁碟滿／HTTP中斷驗收。

W06c2b：Started登錄沿用SQL lease原session，OwnerId每次取得均不同。已存在自然鍵只有request body hash與收據路徑／hash都相同才回AlreadyRecorded；只有Created可交給執行器派工，送出前仍須查核lease。新attempt須符合RESULT rowversion、RUN／原文hash與備註選項；已成功RESULT、逐選項備註或attempt回JobComplete。Unknown確認記於新收據；舊Started轉Unknown與新Started同交易。既存Started收據在交易外讀取，交易內重查前筆identity，並行改變拒絕。W06c2b當時尚無Finish、計價、HTTP或Retry-After執行器，不以測試注入狀態代替終態保存驗收。

W06c2c驗收契約：Finish只更新該attempt，不改RESULT/QCT/QC。Succeeded、RetryableFailure、FatalFailure、Refused、InvalidResponse須已保存且可驗的response收據；Unknown／ArtifactPending可在收據未能保存時登錄已知metadata。status之外各欄位非NULL證據只允許相同值或補缺，不以NULL擦除；終態只接受結果相同的重送。Unknown／ArtifactPending轉已知終態必須驗response，保留原錯誤原因與第一次結束時間。usage須為JSON object；已知成本須有非空usage object、三碼大寫幣別及價格版本，符合decimal(20,8)且不得四捨五入。成本計算公式與provider usage來源仍由W07驗收；此層不猜usage或費率。Get以原持鎖連線讀回完整attempt供對帳。

恢復補充：任何歷次attempt已確認Succeeded，都阻擋同job新attempt；不得只看最新一次。已在飛行的其他attempt仍可保存各自回應與費用，不能刪除或抹掉。

W07c：response收據可帶http metadata（Received／NotSent／Unknown、耗時、HTTP status、request ID、Retry-After、固定傳輸錯誤碼）；舊收據缺此欄仍可讀。body未完成時保存已收到的bytes，不補造完整JSON。此資料供後續執行器對帳，不等於ATTEMPT已完成或usage已解析。
