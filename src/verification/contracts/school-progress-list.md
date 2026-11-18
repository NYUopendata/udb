# 全校進度清單用例

WI-07-0017 提供 ListSchoolVerifications 的 Application 用例及來源契約；後續 [schema v6](period-school-roster.md) 已提供候選名單持久化；後續 [SQL List Reader](school-progress-list-sql.md) 已提供同交易名單與校級快照；HTTP／DI 尚未接合。單校 [Get](school-progress-http.md) 已提供；本輪把其進度投影抽成同一內部函式供 Get／List 共用，沒有複製計數或核章規則。

## 完整學校集合與完整表冊集合

兩種集合不能混用。schema v5 的 SchoolApplicabilityRevision 證明單校適用表冊集合，不能證明某期應呈現哪些學校。List 的來源須另建立可信的完整期別學校名單，包含沒有回報及明確零適用的學校；不得查回報歷史來推定全部學校。

`ISchoolProgressListRepository` 先依可靠來源確認完整期別名單，再依目前精確逐校讀權回傳該範圍。輸入只有 parent、可信讀權名稱及取消訊號，沒有個人表冊清單、完成數、分頁或客戶端角色。回傳：

- Parent、非空 RosterRevision、目前授權範圍內的 ExpectedSchoolCount、共同 SnapshotTime。
- 完整授權範圍內各校的 Name、StatisticalCode 與既有 SchoolProgressReadSnapshot。
- RosterRevision 在成員或統計代碼改變時更新；一般檢核進度更新不冒充名單版本改變。

來源 null、學校資料 null、筆數不符、重複、跨期／越權、缺統計代碼、未來／過期時間皆為 DataUnavailable。各校必須有相同觀測時間及相同 First 期程版本／內容；每校另以 Get 的規則驗證完整表冊、資料／回報版本與核章事實。明確證明的零筆授權名單可回空成功；來源未建立不能補成零筆。

型別、字串版本與筆數檢查不能獨自證明原始來源沒有漏學校；一致 SQL 交易已有後續隔離驗證；正式名單建立、來源權威及主檔對照仍是必要交付。目前沒有從學校鍵推造統計代碼、校名或正式主檔 URI。

## 集合與逐校讀權

新增精確期別 ListSchoolVerifications 能力；它不隱含 ReadSchoolProgress。四種角色均須有明確授權，School 的集合能力還要求唯一合法學校對照，逐校讀權另限其本校。授權集合依完整有效指派產生，跨期／不同資源型別不加入，重複名稱去重。

初次授權在查詢參數與資料讀取之前，來源只收到目前可讀名稱。讀取及投影完成後再次取得集合／逐校範圍：集合撤權回 Denied，查權限失敗回 AccessUnavailable，讀權範圍改變回 InvalidRequest 並要求重新查詢；不回傳舊範圍中的資料。分頁 token 永遠不能取代目前權限。

## 篩選、排序與分頁

依既有 [API 提案](../../../external/as-is-candidates/verification/review/03-api-contract.md) 與 [AIP-132](https://google.aip.dev/132)、[AIP-158](https://google.aip.dev/158) 的 List／分頁表示設計，查閱日 2026-11-18。逐校範圍過濾沿用本專案已確認的權限契約；不宣稱全面 Google 合規。

| 參數 | 本輪行為 |
|---|---|
| parent | 完整 VerificationPeriod 名稱；不接受校期或 Second 任務作為 parent |
| pageSize | 0 採明確配置；負值 InvalidRequest；超最大值截斷；下一頁可改大小 |
| filter | 僅 school、state 的等值及 AND；不得重複欄位；拒絕其他欄位／運算子 |
| school | 現有合法 SchoolId 參照鍵 |
| state | NOT_STARTED、IN_PROGRESS、COMPLETED、NOT_REQUIRED，對應 Get 的 progressState |
| orderBy | 預設 statisticalCode,name；另可 statisticalCode desc,name、name、name desc。省略 name 的統計代碼排序會補同碼時 name 升冪 |
| pageToken | 不透明且具完整性保護；無效、過期或上下文不同即 InvalidRequest |

統計代碼採來源提供的字串，以 ordinal 比較保留前導零，再以 name 破同碼排序。不猜測來源碼的數字轉換或主檔順序。缺代碼不悄悄退回 name 排序。

用例重用明確分頁政策與 IPageTokenCodec。測試使用真正 AES-GCM codec，token 綁定用途、操作者 issuer／subject／舊鍵、parent、正規化查詢、目前完整讀權範圍、名單版本及成員／統計代碼摘要。名單內容變動即使來源忘記更新版本也會拒絕舊 cursor。每條續讀鏈保留初次到期時間，不逐頁無限延長。沒有內建 pageSize、金鑰、時效或 X09 值；測試值不是正式配置。

## 快照及失敗界線

每次讀取須給一致且完整的當前名單／各校快照，投影後再查權限及快照年齡。各頁重新讀取；名單版本／排序鍵改變會拒絕 cursor，進度變更可出現在下一頁。因此不宣稱跨頁固定歷史快照。若使用 state 篩選，已翻過位置的學校在稍後轉入該狀態，使用者須重新查詢才能看到，不以續讀保證全時段無遺漏。

目前會驗證全部授權範圍的學校資料後再篩選／分頁。任一校資料不完整，整次回 DataUnavailable，沒有悄悄略過該校、回部分成功或輸出假綠。UI 保存最後成功畫面及失聯提示仍待後續。後續 SQL 已量測單次150校合成讀取；正式多用戶負載與外部來源延遲仍未驗證，不能據此宣稱已達即時要求。

| 結果 | 語意 |
|---|---|
| Success | 已驗權、一致且在明確時效內的資源頁；nextPageToken 空才表示結束 |
| InvalidRequest | 名稱／查詢／cursor 不合法，或續讀／讀取期間的範圍與名單變動 |
| Denied／AccessUnavailable | 無集合能力／來源無法驗權；不暴露存在性或資料 |
| PersistenceUnavailable | 已知讀取依賴不可用，不能冒充空集合 |
| DataUnavailable | 名單或任一校快照不足、不一致或過期；無資源頁、無續讀 token |

取消及未預期例外向上傳遞，後續 HTTP 必須使用既有安全處理。

## 驗證與剩餘工作

50 項初始案例先因缺 List 實作失敗；發現同期期程版本亦須一致後，另加混合期程版本案例，先失敗再修正。追加一般進度更新後可續讀新值的案例沒有個別 RED。測試涵蓋排序／重設頁大小、所有進度／零適用、與 Get 相同投影、集合及逐校權限、來源缺漏、cursor 跨操作者／範圍／查詢／名單、撤權及取消。

詳見 [WI-07-0017](../../../external/as-is-candidates/verification/implementation-evidence/WI-07-0017.json)。WI-07-0017 當時清單來源、授權及時鐘為合成；後續 WI-07-0019 已提供真正隔離 SQL 清單驗證，授權及核章來源仍為合成，HTTP 清單未提供。後續名單候選結構與 legacy 來源查核見 [schema v6](period-school-roster.md)；同一交易的 [List Reader](school-progress-list-sql.md) 已提供，下一步接合 HTTP 與部署配置；正式主檔、來源、核章、新鮮度及獨立複核仍是驗收門檻。
