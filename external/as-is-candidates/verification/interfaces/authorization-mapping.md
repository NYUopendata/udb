# WI-02 操作能力與資源指派接合

status: candidate / source-verified；round: WI-02-0004。業務角色依[主要使用者](../review/02-requirements-and-flow.md#primary-actors)；登入來源依[IdentityServer接合](identity-integration.md)。本輪讀取既有程式及已取得的唯讀 metadata 快照，沒有再連線現行資料庫。

## 查證結果

舊表冊授權不是單一角色字串。`QA_OPENDATA_STAT_AUDIT_FORM_VIEW` 的實際定義提供這條鏈：

```mermaid
flowchart LR
  A[期別與階段的表冊設定] --> B[SBR_REPORT_DISPLAY]
  B --> C[SBR_REPORT_OPERATOR：DataIdentifier]
  C -->|OPERATOR_KEY = USER_GROUP_KEY| D[SYS_B_USER_GROUP_MATCH]
  D -->|USER_KEY| E[SYS_B_USER]
  E -->|ORGAN_ID = STAT_UNIVERSITY_ID| F[學校識別：Service另查]
```

View只選設定ACTIVE=Y、CHECK_STATUS=Processing及OPERATOR_STATUS=DataIdentifier；沒有檢查帳號、群組關聯、operator、report display的ACTIVE，沒有檢查OPERATOR_TYPE，也沒有join群組主檔。這是快照定義的靜態事實，不代表已證實所有停用資料都在實際回傳中。完整定義仍保留於原私有metadata；[查證證據](authorization-mapping-evidence.json)保存其雜湊與查核結果，不複製帳號或token。

`QaOpenDataStatFormAuditService.ReadData`將View映射成表冊清單，`GetProcessingAuditForm`再依USER_KEY取表冊；Controller只對學校加First篩選。非學校分支可見依帳號匹配的其他階段，**不是「作業小組」責任或Second任務授權的證據**。

`ReportOperatorService.ReadData`有另一套條件：operator必須ACTIVE=Y、OPERATOR_TYPE=Group；`IsReportAuditOperator`也查這兩條，但最後只比對REPORT_ID與USER_NAME，沒有限定DataIdentifier。兩者均不能直接替代新服務逐操作、逐資源授權。

另有兩條不同用途的來源：

- 功能／選單：`SysUserService.GetAuthorizedUserFunctionList`以啟用帳號、群組關聯、群組、群組功能及功能相接；`CreateMenuModel`以group ID組出Controller／Action選單。選單存在不是寫入、跨校、解鎖或內部檢核許可。
- 學校對應：`SysUserService.GetUserGroupUniversity`由啟用帳號的ORGAN_ID對學校STAT_UNIVERSITY_ID取第一筆UNIVERSITY_KEY，並非查群組所屬學校。新接合應要求唯一有效對應，不能由帳號名稱、空對應或FirstOrDefault推得管理者權限。

## 能力與角色邊界

下列是已確認業務責任加上接合提案，不是現有IdentityServer permission清單，也不在本輪建立帳號或授權資料。

| 能力 | 已確認執行者／限制 | 必要資源範圍 | 接合狀態 |
|---|---|---|---|
| First檢核、快速檢核、批次完成、撤回 | 學校；管理者不得代校完成 | 本校＋期別＋First＋有操作權表冊 | 舊DataIdentifier群組鏈為候選來源；需加有效性、明確操作映射與負向驗證 |
| 已完成結果讀取 | 同校有讀權者共享結果，保留真正操作者 | 具讀權的學校／期別／表冊 | 結果歸屬與授權分離；不沿用TRX_USER_KEY作結果所有權 |
| 核章總表／附件 | 學校；全校負責表冊完成後下載及上傳 | 本校＋期別＋First，核章要求版本 | 不以個人可見表冊當全校分母；核章操作的實際授權映射需確認 |
| 建立First／Second作業、作業設定 | 具對應管理能力者 | 期別、階段及可管理範圍 | 作業小組／系統管理者的具體管理能力分派未定；不得由Administrator猜測 |
| 全校進度、催辦 | 具對應跨校查詢／通知能力者 | 期別及授權學校集合；讀取與寄送能力分開 | 既有選單及Controller不是完整操作授權證據 |
| 解鎖 | 具管理解鎖能力者；不取得代填權 | 明確學校＋期別＋單表／整期 | 操作與資源範圍須明確，期限及修改效果依既定規則 |
| Second內部檢核 | 作業小組；學校不參與、免核章 | Second＋對應期別與內部任務 | 執行者已確認；任務粒度／組內指派來源仍待X08，不沿用學校完成鍵補猜 |
| 供數與資料修正 | 表冊資料提供者；修正另行處理 | 可信供數批次及實際異動校期表冊配對 | 業務角色不等於API客戶端權限；權威來源待Q02／X03 |
| 登入及身分管理 | 既有IdentityServer | 已驗證issuer／sub及登入狀態 | 不在Verification新增登入或複製身分管理schema |

## 供後續實作的接合提案

消費端把身分、能力與資源分開解析：可信主體和user_key → 有效群組／操作授權 → 唯一學校或明確內部角色 → 當期、階段、表冊或任務指派。完成狀態不寫回授權表；帳號停用不得刪去既有校方完成與操作者稽核。

舊表冊鏈可提供First指派候選，但需核對Group類型及各關聯有效性；找不到、歧義或無法取得可信授權時拒絕操作。重複的同一有效指派去重，不能增加進度分母。只有可證明為同一校期表冊才合併；不同學校識別不得任選。群組主檔／功能授權不因此納入Verification的可寫schema。

「適用表冊集合」與「某人可操作集合」必須分離。全校完成分母以已建立的校期適用集合為準；使用者失去授權只影響其後續操作，不得讓表冊從該期完成義務自動消失。作業中改適用集合仍受Q01限制，不在此自行決定變更政策。

API不能將用戶傳入的school、actor或group當作可信授權。讀取、單筆、批次各筆、總表及附件必須檢查對應能力與資源，後續再驗期程／鎖定／版本。外部授權查詢失敗即拒絕，不使用「非學校」作為管理者的替代判定。

## 後續驗收案例與缺口

以下是WI-05／14要實作的案例，**本輪未執行產品測試**：

| 情境 | 預期 |
|---|---|
| 同校甲乙有同表讀權，甲完成；乙讀取 | 共用完成事實，操作者仍為甲 |
| 乙有讀權但沒有該表操作權 | 可讀授權範圍，拒絕完成／撤回；零資料異動 |
| 有效登入但帳號、群組關聯或表冊operator停用 | 不因舊View仍匹配就允許寫入；既有完成歷史保留 |
| operator不是Group或不是DataIdentifier | 不據此取得First檢核授權 |
| 同一人兩條等價群組路徑指向同表 | 不重複計數或新增兩次授權成果 |
| 帳號學校對應缺失或同代碼對應多校 | 拒絕學校操作，不升格管理者；不任選第一校 |
| 具管理選單或account.*權限但無檢核能力 | 拒絕代校檢核及核章操作 |
| 作業小組有對應Second任務權 | 僅能操作授權內部任務；不產生First核章義務 |
| 學校、僅資料提供者、僅系統管理者呼叫Second | 不因已登入或非學校而放行 |
| 授權依賴不可用、指派不存在、跨期／跨校／跨任務 | 拒絕越界操作，沒有先寫入再檢查的副作用 |

來源對照已可供契約與隔離實作使用；正式claim、去識別化真實授權例、管理能力分派、Second任務來源及正式依賴失效驗證仍未完成。這些缺口分別約束WI-05／14的對應放行，不阻擋已確認First核心規則的隔離準備。X08的執行者問題已解決，不再重問。
