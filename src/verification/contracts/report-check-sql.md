# 第一階段個別表冊 SQL 查詢

狀態：WI-07-0025 candidate。`SqlReportCheckReadRepository` 實作 [ReportCheck Get 用例](report-check-read.md) 的一致快照來源；僅供既有受限 SQL 容器。正式資料庫沒有寫入或部署，產品 HTTP／DI 與 List 尚未接合。

## 一致讀取與範圍

先驗證 canonical ReportCheck name 與取消請求，才開啟 `IsolatedSqlDatabase`。沿用該 factory 對 loopback 14339、VerificationMigration、指定登入、容器 MachineName 與可讀寫狀態的防護；新 repository 不新增正式連線入口，也不自動遷移 schema。

使用 Serializable 交易依下列順序讀取，與既有回報、Close 及校級讀取的鎖序相容：

1. 指定期別的 First 期程。
2. 指定期別的全部 First ReportConfig，以 ReportId 對應。Second 不參與配對。
3. 指定校期 root 的 RequirementRevision 與 CurrentApplicabilityRevision。
4. 指定 ReportCheck，保留原 row ETag、資料版本與目前回報指標。
5. root 指向的目前適用集合 manifest；計算同校、同期、同集合 revision 的**全部**成員筆數與目標是否為成員。
6. 目前回報指標指向的同校、同期、同表冊、同序號歷史，只讀序號、資料版本與時間。
7. 單一 SQL UTC 觀測時間，完成交易並釋放連線後回傳快照。

不接受個人可見表冊清單作為 SQL 參數，不以個人權限過濾集合筆數。全校十張表冊而個人僅能讀一張時，仍核對十張的 manifest 完整性；這些完整性事實不會成為對外全校分母輸出。

既有 [ReportConfigResource.From](../src/IP.Verification.Api/Controllers/ReportConfigsController.cs) 將 Config.Stage 映射為 API section；本查詢已限定 first，後續 Get HTTP 可沿用，不需額外假設報表群組來源。List 的群組排序則是另一項來源責任。

Query 使用型別化參數。成員 FK 與唯一鍵維持同校、同期、同表冊對應；舊集合不會混入目前集合。設定先於 school/check 讀取，因此單筆 Get 暫時保留全部 First 設定的讀鎖；目前不宣稱已完成正式負載或吞吐量驗收。

已知 school root 或 check 不存在才回 null。root 沒有目前集合指標、First 設定不存在或集合來源不完整時，保留 null／不一致欄位讓 Application 回 DataUnavailable，不建立零筆集合或有效完成。

## 版本與歷史

查詢不寫入核章證據，也不呼叫核章 verifier；個別表冊完成狀態不等於全校綠燈。CheckResponseHistory 的備註與 actor 不在查詢欄位中。讀取不遞增要求版本、不建立稽核或冪等回執。

原 check rowversion 以既有帶雙引號 base64 格式回傳，與 `SqlReportRepository.ReadAsync` 的 row ETag 相同。資料版本保留不透明字串。歷史指標對應舊資料版本時，Application 投影 RecheckRequired，其他學校與其他表冊不變。

已移除的 check 及歷史仍可存在於儲存快照；Application 根據完整目前集合回 NotFound，原歷史與舊集合成員保留。重加是否沿用完成、進行中集合調整／核章失效／確認解鎖的寫入流程仍待對應工作，本 repository 不實作這些命令。

## 失敗與恢復

SQL command timeout（-2）、deadlock（1205）、lock timeout（1222）與連線等級錯誤（Class >= 20）只在此 SQL 邊界轉為 PersistenceUnavailable。取消優先保留 OperationCanceledException；資料完整性、程式錯誤與容器目標防護失敗不改成查無資料。沒有內部自動重試，呼叫端須重新驗權並讀取新快照。

所有成功、查無、取消或例外路徑均由非同步釋放交易與連線。測試以 MaxPoolSize=1 實際連續兩次期程鎖逾時，再以同一 reader 成功讀取；另以 root 鎖等待取消後重用 reader，確認沒有遺留連線或鎖造成後續失敗。

## 本輪證據與界線

[WI-07-0025 證據](../../../external/as-is-candidates/verification/implementation-evidence/WI-07-0025.json) 記錄 37 項新 SQL 案例由缺實作的有效 RED 轉為通過，涵蓋：

- 完整集合、原 row ETag、有效歷史與不透明資料版本；不查核章、備註或 actor。
- 初始 Pending／撤回後 Pending、只異動單校單表重驗、移除全部或部分表冊保留歷史。
- 未知或不完整集合、缺 First 設定、空白來源／資料版本、未來歷史／Close／來源時間安全拒絕。
- 同校跨期與 Second 隔離，尚未開始、截止及 Close 不改完成事實。
- 真實交易的 root、check、集合同時變更；提交或回滾後查詢取得同一版本，不讀取未提交資料。
- 精確資源解析、取消與目標容器防護、真實鎖逾時及恢復。

並行案例先由合成 writer 持有校期 root 鎖並修改資料與集合，再啟動 reader；確認 reader 在釋放前沒有完成，釋放後核對完整提交／回滾事實。writer 是測試夾具，不代表集合調整產品命令已完成。逾時案例使用真實 SQL 鎖；未注入連線中斷或 deadlock，不能將錯誤分類分支當作這兩種故障的實際驗收。

SQL v1–v6 沒有變更，合成資料於測試後清理。Application 的權限來源仍是替身；正式 IdentityServer、來源權威、個別查詢 HTTP／DI、List、獨立複核與業務驗收尚未完成。
