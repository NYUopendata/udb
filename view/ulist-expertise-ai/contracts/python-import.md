# Python 成果承接契約（B04／W11）

依 D15、D19、AC13。W11a 固定連案與 report 指紋，W11b 核對 manifest 與逐檔 hash，W11c 核對原生 prepared／run 簽章；W11d 已核分類 request／response／result，W11e 已核逐項備註；W11f 已接成果陣列／journal 與逐案檔案；W11h 已合併唯讀 SQL report；W11j 已完成產品提交／重入及缺檔修復；W11k 已接 CLI 與歷史查詢／匯出；正式 manifest 尚未驗收，不構成 B04 全部完成。

凍結 Python `prepared.samples` 以 `qc_key` 識別案件，未保存 `QC.RPT_SEQ`。批次來源另有 `target_table`、`provider`、`batch_id`；operation 來源有 `current_period_key`、`source_row_id`。缺少欄位保持未知，不新增 ROW_MAP／OPERATION 或使用教師鍵推測 QC。

| 條件 | report 判準 |
|---|---|
| QC 鍵無對應／多筆對應 | MissingQc／AmbiguousQc；先檢查整個 QC 鍵集合，不用教師或原文縮小歧義。 |
| 唯一 QC 的教師鍵、年度、學校代碼或雙方已知來源不同 | IdentityMismatch；有舊來源但現況為 NULL 則 UnverifiableSource。 |
| 唯一且同案，去年／今年原文改變，或已非 ACTIVE=Y、CHECK_STATUS=N | Stale，可保留歷史成果，但不得視為現行建議；不改人工狀態。 |
| 同案且上述條件未發生 | Ready，可進入後續檔案及成果驗證。 |
| 不同 case_id 指向同一 QC.RPT_SEQ | 全部 DuplicateTarget，不取第一筆、不覆寫；即使其中一筆身份不符也不得默默承接另一筆。 |
| 重複 case_id／重複候選 RPT_SEQ、無效必要欄位或 hash | 拒絕報告；不得產生可提交的核對指紋。 |

鍵值、原文採精確比較，不 trim 或正規化。未提供的舊來源保持 NULL；已知來源必須核對，不猜舊 NULL 批次。來源快照與候選集合先複製，依 case_id／RPT_SEQ 排序；報告以版本、manifest hash、舊規則 hash、來源 hash、候選 hash 及判定產生 ReportHash。歧義候選的異動也使指紋改變。

report 只列 case_id、QC.RPT_SEQ、狀態與 hash，不輸出教師鍵或原文。Eligible 包含 Ready 與 Stale；Stale 是 Eligible 子集。`Eligible + Exceptions = Total`；Eligible 不是已匯入成功數。commit 必須重讀檔案及 QC，重建 report 並核對 ReportHash，才可進入寫入。

承接須驗證 manifest 與每個檔案 hash、Python 結果／規則與原文一致性、缺檔及成本不完整、重送與中斷恢復；僅寫 AI 表，零 HTTP。舊備註完整保留，不套新生成的 75 字限制或裁切；缺用量標 LegacyPython／Incomplete，不補造 ATTEMPT。正式 manifest 未到位時，可用合成包驗實作，但不得宣稱正式承接完成。

W11b manifest（schemaVersion=1）固定 baselineCommit=`096546cfc6bd17f29f9f9f1825c03f3f88916daf`；prepared、run、decisions 為必要檔案參照，remarks、remarkJournal 可空。每個參照含 path／sha256，cases 每項含 caseId／artifacts。清單不可有重複 caseId、重複路徑、未知或重複 JSON 欄位。只接受受控目錄內相對路徑，禁止符號連結與越界，不自動搜尋未列檔案。

逐檔串流核對為 Verified／Missing／HashMismatch／Unreadable；共用檔失效列全部案例例外，單案檔失效只影響該案。VerifiedCases 加 Exceptions 等於 manifest 案例數；此處僅指檔案核對，非模型成功或可提交數，尚須與 prepared.samples 總數及內容比對。核對前後重讀同一 manifest hash；ReportHash 綁定 manifest 及各檔預期／觀察 hash 和狀態。後續解析／commit 必須重新以原參照驗 hash，不把先前核對視為檔案鎖。原文、201 字舊備註及 journal 原位元組均保留；此層不推論 usage 或產生 attempt。

W11c 重新以原檔 hash 讀取 prepared／run，只承接 production／openai 與凍結 choice／predicate v1。依 Python 原格式重算 source_hash（operation_id 及移除 case_id 的原始 rows）與 run.signature（prepared、mode、model、protocol_version=1、length_check_version=2；predicate 另含方法及 threshold）。模型、門檻或準則變動不得只更新檔案 hash 後混用舊簽章；mock／backtest 拒絕。

prepared.pending_count、順序 case_id 與 manifest 案例全集須一致。準則、換行、NULL 及原文原樣保留；單案必要來源不完整列 SourceIncomplete，不猜補空字串或來源表。operation 未保存 target_table 時維持未知。此層尚未驗證分類／備註結果或 usage，不能代替 B04 成果驗收。Python JSON 的 Unicode 排序、不跳脫非 BMP、整數／浮點與負零格式，以凍結 Python 函式產出的獨立向量核對；不套用新 RUN 的 .NET 正規 JSON hash。

W11d 分類核對先依原 prepared、方法／模型與舊遮蔽規則重建 request，再由原 response 重算分類與 K 合併，逐欄比對 Python result（含 model_result、code_sources、usage 及 response_id）。case／method／mode／executor 與時間欄格式須合法；額外欄位、重複 JSON 欄位或內容差異拒絕。舊版請求僅作離線核對，不以此重新發送；新 API 流程仍沿用新版遮蔽。

Verified 只表示原始證據與 Python 成果一致；分類仍可能為 error／refusal，不能當作完成。解析失敗仍獨立保留原 response 的 usage，缺 usage 保持未知。舊程式未保留完整 HTTP 重試歷程，因此本層一律標 CostSource=LegacyPython、CostStatus=Incomplete，不建立 ATTEMPT，不推估缺失用量／費用。缺 response 為 MissingResponse；來源不完整、request 不符、result 不符及格式錯誤分別列例外。呼叫端必須提供 W11b 已核對且重新按原 hash 讀取的檔案；本層不取代檔案或 SQL 提交核對。

W11e 備註逐 job 核對 single／per-option v1、case_id、job_id、code 與 request_signature；分類證據須為同案、同 RUN 簽章且分類成功，不能借用其他案件的驗證結果。依舊原文／準則重建請求；single 簽章只含 payload，per-option 含 payload／method／version。K 的字數在內嵌 JSON 中保留 Python 整數／浮點格式，包含 ASCII 字母時可能為 36.0，不以 36 取代。

舊備註解析獨立於現行生成流程，依凍結 1–200 Unicode 碼點與引用／複核規則核對，保留舊符號及非 BMP；201 碼點仍依舊程式判錯，原 response 不裁切。request／result 全欄比對，拒答／解析失敗保留原狀態與 raw usage；成本維持 LegacyPython／Incomplete。獨立測試同一份 76／200 字或含舊符號的回應，確認現行生成仍拒絕。成果陣列、journal 與逐案檔案由 W11f 整合驗證；SQL 接線仍待完成。

W11f 僅讀 manifest 宣告檔案，按原 hash 重新讀取並核對成果。分類重複／缺失、備註重複及無法對應的 job 列案內例外；無法歸案的結果或不同備註方法／模型列全部案例例外。跨案 artifact 不得借用；已宣告但未能對應成果的檔案列例外。可選 length-check 檔須與已驗證分類的內嵌結果一致。

journal 依 Python splitlines 與實際行序處理，同 job 最後有效行覆蓋先前成果，不按 timestamp 排序。JSON 語法不完整的行保留行號及原行 SHA256；可解析但無法歸案的行不得略過。per-option 依分類順序彙整，未執行且未宣告證據的 job 保持 pending；single 保留原備註，不加代碼前綴。

EvidenceReport 的 VerifiedCases 表示證據一致；CompletedCases 另要求分類及備註均為 ok。DecisionRecords／RemarkRecords 計算通過核對的個別紀錄，案件後續失敗時仍可保留已核對部分，不代表已匯入。VerifiedCases + Exceptions = Total。EvidenceHash 綁定逐檔報告指紋、備註設定、案例判定及略過行指紋；報告含內部原始快照，不得直接作 stdout 公開輸出。取消須拋出取消結果，不回傳部分核准；提交仍須重新驗證檔案及 QC。

W11g SQL 目標查詢以參數化 QC 鍵集合開始，不套 ACTIVE／CHECK_STATUS、年度、教師或批次篩選；重複 QC 鍵的各 RPT_SEQ 均保留。可序列化交易內讀取正常／WRONG 原文、period、學校及既有 ROW_MAP；缺失或重複 JOIN 來源保留 QC 身分並列 TargetSourceIncomplete／TargetSourceAmbiguous，不當成 MissingQc。已知 QC 批次優先限制既有來源映射，不新增或回填歷史關聯；沒有映射時 Provider 保持未知。

QC 請求鍵以 binary collation 及長度比對，JOIN 後另核原始教師／學校／period／ROW_MAP 鍵，避免資料庫不分大小寫誤用其他身分。每案 observation hash 保留全部候選觀察，snapshot hash 綁定請求鍵全集；來源歧義的內容變化也須失效。查詢只讀 QC／來源，零 HTTP、零人工或 AI 寫入。此快照供後續完整 report 使用，尚未整合 W11f 的證據、唯一連案、可提交數或 commit，不能獨立當承接核准。

W11h report 合併 manifest 原檔證據、W11g 全部 SQL observation 與唯一連案。每案分列 EvidenceStatus、MappingStatus、Eligible 與 Completed；只有證據 Verified 且連案 Ready／Stale 才為 Eligible。Stale 是可承接歷史子集，不作現行建議；Completed 另須分類／備註都為 ok，不把 pending、error 或 refusal 當完成。Eligible + Exceptions = Total；目前沒有成功寫入數。

先核完整候選集合，再判來源及身分。來源不完整或證據失敗的案件，仍使用可辨識的原 qc_key 保留唯一候選 RPT_SEQ；多案指同一目標全部列 DuplicateTarget，不因一案缺原文或缺檔而放行另一案。沒有可辨識來源時可產全案例外，不為此要求資料庫連線。

公開 report 只含 case_id、QC.RPT_SEQ、狀態、計數與 hash，不包含教師鍵、原文、備註或 request／response。MissingFiles／HashMismatchFiles 是檔案數；IncompleteCostCases 是 Eligible 中成本不完整案件數，不代表例外案件已知費用。保留 LegacyPython／Incomplete，不補造 attempt 或金額。ReportHash 綁定 manifest、成果證據、全部 SQL observation、來源連案與各案判定；未改判定但候選內容改變也須失效。commit 必須在寫入交易前重讀檔案，交易內重讀 SQL 後重建相同 report 核對，不把先前報告當鎖。

W11i 承接快照使用 Origin=LegacyPython、schemaVersion=1，保存在既有 RUN／RESULT JSON 欄位；不偽裝為可執行的 PreparedReview。RunKey 由來源種類、版本與 manifest hash 決定；RUN 的 InputHash 綁定整份承接快照及投影，Python 原 source_hash／run.signature 保留於原生 prepared／run。Scope 保留 manifest 與 report；Settings 保留原方法／模型，無備註設定維持 NULL。RulesHash 仍按 Python 原規則計算。

RESULT 的 LocalJson 分開保存舊來源與匯入時 TargetAtImport、Stale 及 report hash；ModelJson 保留驗證過的分類、逐項備註、原生結果、usage 與彙整。PREVIOUS_TEXT／CURRENT_TEXT 使用舊原文，不以現況覆蓋。Stale 強制 NEEDS_REVIEW；備註 76／200 字依歷史契約保留，費用 LegacyPython／Incomplete，不建立 ATTEMPT。只有 Eligible 寫入快照，例外保留於 report；零 Eligible 不產生空 RUN。快照讀回核對整份 hash、JSON 結構、原生身份、來源連案及所有投影欄位。

一般 RUN 讀取與 lease 取得遇到 LegacyPython 均回 LegacyRunNotExecutable；已有 lease 的 origin 若改變即失去資格，不能繞過正常入口派工。專用歷史讀取器可讀回既有 SQL 欄位並核快照，一般 RUN 不誤認為歷史資料。本邊界的 SQL 快照由測試 fixture 寫入，尚未實作產品 commit、重送／修復／提交不明或 CLI status／export 的歷史分支，不構成 B04 提交完成。

W11j commit 重新依 manifest hash 讀取證據；取得 manifest 對應 applock 與既有 AI 寫入鎖後，在 Serializable 交易內重讀 SQL、重建 report，必須符合使用者提交的 ReportHash。寫入前再核 manifest／逐檔報告指紋；任何差異停止，不使用外部傳入的快照直接寫入。RUN／RESULT 同交易，零 HTTP、零 ATTEMPT，不寫 QC／QCT／人工狀態。

相同 manifest 使用同一 RunKey。首次只新增 Eligible 案件；重送相同案件保留 RESULT_ID、內容與 rowversion。缺檔恢復至原 hash 後可使用新 report 追加原先被排除案件；既有結果的原文、模型成果及匯入時目標不覆寫。已匯入案件改映射其他 QC、內容衝突或新案指向既有目標，回 LegacyImportConflict 並完整回滾。修復保留各次 report，Scope.Actions 紀錄實際新增的 actor、UTC 匯入時間、report hash、新增與累計筆數；無新增的重送不改快照。既有無 Actions 的快照保持可讀，不補造舊操作紀錄。

提交收據 Imported 是此 manifest 累計已保存案件，Added 是本次新增；Imported + Exceptions = Total。既有成果不因後來缺檔而刪除，因此收據 Imported 可大於當次 report 的 Eligible，兩者不得混用。沒有 Eligible 且沒有既有成果時不建空 RUN。RUN 完成狀態由已保存案件全集及分類／備註狀態判定，不由最後一次 report 的當下缺檔數決定。

COMMIT 送出前失敗須回滾；COMMIT 回應不明沿用 CommitOutcomeUnknown 與 RunKey，使用新連線查歷史讀取器對帳，再按 manifest 重送，不盲目增加成果。真實 TCP 故障測試涵蓋送出前中斷、已提交但回應遺失，以及回應遺失且原端點無法重連；新建及修復的 RESULT 插入失敗均驗證整筆交易回滾。CLI import-python 與歷史 status／export 由 W11k 接入；正式 manifest 驗收仍待接續。

W11k CLI 參數、stdout 與退出碼見 [CLI契約](cli.md)。歷史摘要分開案例與 job；原始嘗試次數未知，不用零 ATTEMPT 代替。報表共用既有四工作表、純文字儲存及原子發布，使用原生快照，不轉造 PreparedReview、不查現況補姓名。保留超過新規則75字的既有備註；過期僅標示匯入時判定，所有歷史成果均不代表現行建議。status／export 不需要原始檔案或部署模型設定，run 拒絕歷史 RUN。

W12f正式成果相容：批次清單與逐案batch/provider/target_table完整、operation_id為NULL且原始source_hash與run.signature均通過時，接受歷史prepared將source誤標為ULIST_EXPERTISE_ROW_MAP/QC_TEACHER_EXPERTISE的批次成果。仍按批次模式驗證來源與SQL對應，保留原標籤與原始位元組，不重簽或修改來源；未知標籤及簽章不符仍拒絕。
