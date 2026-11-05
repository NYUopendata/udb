# CLI 交付盤點（W12c）

依S01／S02使用者決議，本輪交付讀案、AI執行、保存、查詢、續跑及匯出能力。以下結論限Linux、隔離SQL及固定API回應；正式服務、正式資料、網站與部署未驗收。原始結果與逐測試名稱見 [證據索引](evidence/w12c-delivery-audit.json)，操作見 [作業說明](operations.md)。

## 適用要求與證據

| 要求 | 已核對結果 | 對應測試／證據 |
|---|---|---|
| D01–D02、D11；AC02、03、05 | 批次去重、筆數與期間檢查；正常／WRONG與同教師多案依QC區分；未知／歧義來源拒絕，原文完整保存。 | ReviewCaseDatabaseTests、ReviewAtomicPrepareDatabaseTests；W06b2／b3 |
| D03–D05、D17；AC01 | Python固定回應逐欄比對；35字、K合併、多分類、引文及備註策略。AI新備註75碼點純文字，人工規則不變。 | ExpertiseReviewRulesTests、ExpertiseRemarkRulesTests、ReviewResponseParserTests、ReviewRequestBuilderTests；W02／W05／W07a／b |
| D06；AC07、10 | API僅送允許欄位並遮蔽識別資料；無效回應不當成功；原文與金鑰不進stdout。 | ReviewRequestBuilderTests、ReviewAttemptExecutorTests、ReviewCliProcessRecoveryTests |
| D07–D09；AC06、15的執行部分 | 快照固定、重送不重建、單RUN單程序；有限重試、fatal停止、未知呼叫人工確認；保存後中斷可恢復且成功工作零新增HTTP。 | ReviewCliDatabaseTests、ReviewRunLeaseDatabaseTests、ReviewAttemptRecoveryDatabaseTests、ReviewCliProcessRecoveryTests；W06／W08c |
| D10、D12；AC08、09、12的SQL部分 | 唯一性、同案FK、可空歷史欄與無cascade；CLI不寫人工明細或完成狀態。未新增差異OPERATION／ROW_MAP。 | 隔離DDL 15項檢查；ReviewScaleDatabaseTests的QC／QCT斷言；W03a／W12a |
| D14；AC11 | Python報表13種案例逐欄、標黃與逐選項備註一致；Excel公式作文字，人工欄保留；覆寫明示並備份，export零HTTP。 | ReviewReportRowTests、ReviewWorkbookTests、ReviewCliDatabaseTests；W08b |
| D15；AC13的既有承接工具 | report／commit、部分例外修復、重送不重複；歷史status／export不依賴原檔且零HTTP，歷史run拒絕。 | LegacyPythonCliDatabaseTests；W11a–k。正式成果承接仍延後。 |
| AC14 | 37／16,720案實際CLI全流程、92／41,800 jobs；續跑零新增HTTP、四工作表、逐列ID／原文／多選及筆數守恆。 | ReviewScaleDatabaseTests；W12a原始TRX、耗時、負向刪列控制 |
| AC16 | 五個命令help、有效／非法參數、設定缺失／改動、JSON及退出碼；舊命令仍委派CliHost。 | ExpertiseReviewCommandTests、ReviewCliDatabaseTests、LegacyPythonCliDatabaseTests；本輪補根help漏列import-python |

## 六要素與執行邊界

- Outcome：上述CLI作業路徑已驗；不把AI完成當成人工核定。
- Verification Surface：實際子程序、隔離SQL、固定回應、Python oracle與Excel欄位斷言；原始TRX hash重新核對，不只引用通過總數。
- Constraints：AI備註限制、原文完整、來源不猜補、人工資料不改寫及既有命令委派均有對應證據。
- Boundaries：本輪僅修根help及文件；41項既有變更保留，40份既有hash不變；未推送、部署、正式寫入或付費呼叫。
- Iteration Policy：各工作包worklog保存失敗與修正；本輪由逐項盤點找出help缺口並修正、建置與回歸。
- Blocked Stop Condition：缺設定／來源歧義拒絕執行，未知呼叫須人工確認；作業說明列出狀態與下一步。

## 延後與證據限制

報價、費用／用量管理、收據新增工作、網站W09／W10、AC04歷史回填、AC17正式切換／退役及額外部署演練，依使用者指示不列本輪門檻。舊契約中相應條件不是待補功能。

AC15已驗跨程序中斷、未知狀態、hash不符與通用檔案寫入失敗；沒有實際填滿磁碟的環境證據，不將例外注入稱為實機磁碟滿驗收。這類額外環境演練依S02延後。正式模型、準則、資料庫結構及業務範圍仍須由實際作業提供；此交付不表示已執行正式批次。

本輪CLI執行範圍交付完成；延後項不標為通過，不因保留歷史契約再擴張工作。
