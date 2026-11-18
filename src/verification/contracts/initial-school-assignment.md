# 整期學校與適用表冊的初次建立

WI-07-0021 提供 Application 用例、完整來源驗證及原子持久化契約；WI-07-0022 已加入[真正隔離 SQL 原子建立](initial-school-assignment-sql.md)。產品 HTTP／DI、正式名單與資料版本來源仍待接合。前輪 Application 使用 Repository 替身，SQL 原子性證據以後續容器測試為準。

## 目的與操作邊界

[進度名單](period-school-roster.md) 必須包含未回報與零適用學校。初次建立以可信來源的**完整期別集合**建立校級根、全部待檢表冊及完整性宣告；來源不能依操作者可見表冊或已有回報產生分母。

請求只有期別及選用的 requestId，沒有學校代碼、完成結果、核章狀態或解鎖旗標。requestId 沿用既有 UUID v4 規則。實際操作者沿用 IdentityServer 驗證後的 actor；新增能力 InitializeSchoolAssignments 必須由可信權限來源明確授予同一期別。與既有設定管理相同，學校角色禁止執行；其他角色仍需此項精確能力，不能由角色名稱推定管理權限。

初次建立不能覆蓋任何該期既有名單或校級事實，包括沒有目前名單指標的半成品。原子 Repository 須回 AlreadyInitialized，保留既有歷史。沒有 requestId 的重送也不能重新初始化。

這個操作不取代[期程開始後的適用集合調整](../../../external/as-is-candidates/verification/review/decisions-applicability-changes.md)：增減時保留其他檢核、新增為未開始、移除留歷史不計分母，受影響舊核章失效；已鎖定者仍須管理者確認並一併解鎖至截止。重新加入舊表的完成復用、期程調整／重開未決部分沒有加入初次建立的預設行為。

## 可信來源與完整性

| 層次 | 必要證據與檢查 |
|---|---|
| 整期 | 相同期別、非空來源版本、來源觀測時間、First 設定 ETag、完整學校數與完整集合 |
| 學校 | 同期 canonical schoolVerification 名稱、非空統計代碼、完整適用表冊數與集合；校鍵不能重複 |
| 表冊 | 同期 reportConfig 名稱及 ETag、合法 ReportId、非空、不透明字串 DataRevision；同校不能重複同表 |
| 跨校 | 同一設定對應相同 ReportId 與 ETag；同表不能對應多個 First 設定。各校資料版本可以不同 |
| 已知空集合 | 來源明確提供零筆與空集合才成立；缺來源／null／筆數不合都不是零校或零表 |

學校鍵與統計代碼分離，代碼保留前導零；同碼多校不在這個用例擅自合併。來源不得省略無回報學校。Application 只驗證結構與一致性，無法僅憑來源字串證明權威或映射正確；正式 adapter 仍須另取得完整性、學校鍵對照及資料版本證據。預設 Unconfigured 來源明確失敗，不內建 legacy 帳號查詢或測試資料。

來源最大年齡必須明確設定為正值。Application 在讀取後及最後一次授權後檢查，拒絕未來或過期觀測；複製完整集合，避免來源保留的可變列表在等待授權時被改動。Repository 還須在取得交易鎖後以 DB UTC 再檢查，不能沿用等待前的時效。測試中的一分鐘是合成測試配置，並非 X09 或正式來源 SLA 裁定。

## 執行與失敗語意

1. 驗證期別名稱、目前精確管理能力及 requestId；無權者不查回執與名單來源。
2. 先讀同 actor／operation／period／requestId 的有效成功回執；重驗目前權限後可回原始建立摘要，不要求當前來源仍存在。
3. 新請求讀完整來源、驗證並凍結集合，重新確認管理能力與來源時效，再交給單一原子寫入。
4. 回應是初次建立摘要：期別、名單版本 1、學校與表冊總數、來源版本、建立時間及 ETag；不是目前進度，沒有核章完成宣告。Committed 摘要必須吻合本次計畫；並行重播則保留原本摘要，不與更新後來源比較。

| 結果 | 語意 |
|---|---|
| InvalidRequest／Denied／AccessUnavailable | 請求錯誤、無權或無法確認權限；不寫入 |
| SourceUnavailable | 來源缺失、未配置、結構不完整、跨期、衝突或時效不合；不假回空成功 |
| AlreadyInitialized | 既有名單或校級事實需要恢復／調整流程，不覆寫 |
| StageMissing／PeriodEnded | 尚未建立 First 期程或已到截止，不開啟／延長期程 |
| ConfigurationChanged | 所引用設定已改變、缺失、不是 First、已 Close 或表冊不符；不採用過時來源 |
| SourceExpired | 交易等待後來源已不在有效時段；零寫入 |
| PersistenceUnavailable | 持久化依賴的明確可用性故障；不能當成功或零筆 |

來源例外與 Repository 例外分開處理，未分類故障不偽裝為其他依賴失敗。取消傳遞；Repository 異常回傳、跨期摘要、錯誤計數或未知結果不能被標成功。

## 原子 Repository 責任

以下責任的隔離 SQL 實作與容器驗證見[後續 SQL 成果](initial-school-assignment-sql.md)，不代表正式資料或外部來源已驗收：

- 同一交易再次查回執並序列化同一期初始化；檢查尚無名單、校級根及依附歷史，不能依「目前名單為 null」判為可覆寫。
- 鎖定 First 期程及所引用的設定，核對實際 ETag、表冊、階段及 OPEN 狀態，以 DB UTC 檢查截止與來源年齡。允許期程開始前準備，也允許開始後首次建立；不得越過截止或 Close。
- 建立 RequirementRevision=1 的校級根、全部 PENDING 檢核（回報版次 0、無個人完成／歷史），完整適用集合版本 1，再建立完整期別名單版本 1；最後切換目前指標。
- 來源版本、完整筆數、統計代碼、真實 actor 的稽核及選用回執與上述資料同交易提交。任何中途錯誤全部回滾；並行重送只能產生一份初始集合。
- 不產生「查無核章」外部證據，不將沒有新系統指標解讀成舊系統沒有附件。核章證據來源未接合時，有適用表冊的進度仍依現行 Reader 拒絕未知證據；已知零適用可呈現無需檢核。後續核章接合須提供真實、精確版本的證據。
- 所有寫入只在經 guard 驗證的遷移容器；正式資料庫保持唯讀。SQL 原子性、故障回滾、並行、重播與查詢接續已另以真正容器測試交付；正式入口仍未驗證。

本輪來源／授權／回執與回傳檢查的測試證據見 [WI-07-0021](../../../external/as-is-candidates/verification/implementation-evidence/WI-07-0021.json)。未接 HTTP，不宣稱 Google API 入口合規、正式來源、實際驗收或獨立複核已完成。
