# 研7 Legacy與CLI對照

| Legacy功能 | 新CLI | 等價與界線 |
| --- | --- | --- |
| FrmSirdSpinOutAndCooperativeInfo.Execute | cooperative import與CooperativeImporter | 從readonly normalized workbook建資料、補零、一pipeline寫主從 |
| CreateSpinOutAndCooperativeCommandHandler | CooperativeApplyBusinessRulesStage | 九欄無investment，category2/investment0；counts fallback與负值保留 |
| Form.FillInWithZero | CooperativeApplyBusinessRulesStage | 原source regex、既有校群filter、fixed113、FirstOrDefault、依校碼存在判斷 |
| SirdSpinOutAndCooperativeInfo/Employee | CooperativeShapeTargetStage | r6尾2 ID、serial1、四固定employee kinds及零值 |
| BatchInsertSpinOutAndCooperativeCommandHandler | CooperativePrepareWriteStage | 主14/從9欄，ACTIVE N、Robot、batch audit |
| SpinOutAndCooperativeRepository | 共用ISpinOutPersistence／SQL與JSON | 單一持久化邊界，SQL兩表同transaction；JSON new-file artifact |
| UniversityQueryService | 共用DapperSpinOutUniversityQueryService | 原ACTIVE與LEFT JOIN SQL、old/nonCURRENT保留 |

無web路由／分頁／下載遷移，本批是新.NET CLI表冊入口。讀取、商業、持久化模型分離。原Excel320列來自14profiles，原始來源各自保留非去重；不代表核准正式發布版本。

刻意差異：無學校參照與無法精確表示decimal(15,2)提前整批拒絕；warning非阻斷且晚期失敗保留；兩次bulk改同交易；ERD trx_user取代legacy TRX_USER_KEY；含衍生企業檔名拒絕未審混合類別；unsupported cell拒絕。新改善及離線fixture均已contract/root審核，正式schema/reference未核仍揭露。

驗證入口：cooperative/skeleton-red.md、architecture-review.md、acceptance.md、root各gate review。Scope/state以cooperative/delivery-files.json與shared-delta.patch核查；尚未stage/commit由root收尾。
