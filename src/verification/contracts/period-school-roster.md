# 期別學校名單持久化

WI-07-0018：schema v6 提供 [全校進度清單](school-progress-list.md) 所需的完整期別名單、版本及統計代碼。它是隔離容器中的候選結構；不代表正式名單已匯入、來源已核定或 SQL List／HTTP 已接合。

## 既有來源查核

本輪使用已留存的程式與 metadata，沒有重新查詢或寫入現行資料庫。

| 既有證據 | 可確認的事實 | 遷移界線 |
|---|---|---|
| [學校模型](../../../IP_Web.DataAccess.IP/SBRD_UNIVERSITY_MTL.cs)、[已擷取 DDL](../../../external/as-is-candidates/verification/local-db/reference-schema.sql) 的 SBRD_UNIVERSITY_MTL | UNIVERSITY_KEY、STAT_UNIVERSITY_ID 與名稱為不同欄位；STAT_UNIVERSITY_ID 是 varchar(12)，主鍵是 RPT_SEQ | 不將新 SchoolId 推算為統計代碼；代碼保留字串及前導零，不憑這個欄位宣稱唯一學校映射 |
| [進度 Service](../../../IP_Web.Service.ReportVerification/QaOpenDataCurrentStatusService.cs) GetAll／GetSingle | 依 STAT_UNIVERSITY_ID 排序／查詢，完成判斷另以 UNIVERSITY_KEY 查詢 | 採用統計代碼排序能力；明確區分資源鍵、來源學校鍵及統計代碼 |
| [既有進度 View DDL](../../../external/as-is-candidates/verification/local-db/reference-schema.sql) QA_OPENDATA_STAT_FORM_CURRENT_STATUS | 名單經期別、Processing／First 表冊、承辦群組與帳號 ORGAN_ID 關聯 Current 學校，另排除 air；完成及總數兩集合以統計代碼連接 | 這不是獨立的完整期別名冊；不照搬帳號／表冊決定學校是否出現，也不把舊 air 排除條件擅自提升成新業務規則 |
| [表冊 Service](../../../IP_Web.Service.ReportVerification/QaOpenDataStatFormAuditService.cs) GetProcessingAuditForm | 從 Current 學校以統計代碼取第一筆名稱，回報仍依個人 user key 篩選 | 第一筆及帳號篩選不能證明無歧義映射或全校名單完整 |

這些事實與既有 [P01／T03／T07 分析](../../../external/as-is-candidates/verification/review/01-legacy-contracts.md) 一致。正式期別名單建立仍須可靠來源、學校鍵對照、完整性與版本證據；本輪不新增自動擷取規則，不把缺名單當成沒有學校。

## 結構及責任

| 表 | 鍵及資料 | 責任 |
|---|---|---|
| PeriodSchoolRoster | PeriodId、可空 CurrentRosterRevision、rowversion | 保存本期目前名單版本；沒有根或目前指標都是尚未知，不是零校 |
| PeriodSchoolRosterRevision | 期別＋正整數 RosterRevision、非負 ExpectedSchoolCount、EstablishedAtUtc、非空 SourceRevision | 保存完整**未依操作者過濾**的名單宣告；時間及來源沒有猜測預設值 |
| PeriodSchoolRosterMember | 期別＋名單版本＋SchoolId、非空 StatisticalCode | 保存該版全部成員及排序碼；FK 同時限定同一期名單及 SchoolVerification |

名單來源能明確證明零校時，可以建立 ExpectedSchoolCount=0 且無成員的版本並設為目前。即使沒有任何 SchoolVerification，這筆已知空名單也是業務資料，不能被空庫回退刪除。

名單包含未回報與零適用表冊的學校；是否呈現為紅／黃／綠或無需檢核，另依各校完整進度證據判斷。SchoolVerification 存在不代表它已被納入完整名單；根表沒有直接依賴階段列，也不由名單建立動作開放期程。

同校同版只能一筆；同統計代碼不設唯一約束，依既有 List 契約以 name 破同碼排序。StatisticalCode 保存 Unicode 字串，不沿用舊 varchar(12) 作為新 API 業務限制；正式映射不靠截短、補零或數字轉換。資料庫基礎 CHECK 拒絕空字串／純空格；其他 Unicode 空白、來源真偽及名稱語法仍須 Application／Reader 核對，不能僅依 DDL 放行。

## 版本、完整性及權限

後續寫入路徑須在一致交易內建立新版本／全成員、核對來源與成員總數，最後切換目前指標；保留舊版成員及代碼，不能刪除學校進度或回報歷史。名單變動不代表適用表冊調整、核章失效或解鎖命令已實作；那些動作仍須遵守已確認的管理者確認及同交易規則。

後續 SQL List Reader 必須先核對目前**全名單**成員數與 header、版本／時間，再與可信逐校讀權取交集。Application 接收的 ExpectedSchoolCount 則是該授權範圍的完整筆數。兩者不可混用；不能因只看得到部分學校而把完整來源誤判為遺漏，也不能在權限過濾後掩蓋來源原本缺員。

DDL 的 FK 確保指標同期間且不懸空，不能證明 ExpectedSchoolCount 等於實際成員數、來源權威、時點合理、名單修訂只追加或校級快照一致。這些仍由後續交易與用例驗證。本地 migration 帳號為 db_owner，尚未提供正式不可變性／最小權限保證。

## 升版及驗證

v1–v5 腳本不改，v6 只增加三表及其中的 FK，不回填既有學校為完整名單。帶資料升版保留校期 rowversion、目前適用集合／核章指標、表冊完成、回報歷史及舊 migration 紀錄；版本6表初始全空。DDL 及版本紀錄同交易，建立成員表或新增目前指標 FK 時失敗會全部回滾，再次套用可恢復。

本輪新增 SQL 案例涵蓋未知／明確零校、零回報與零適用仍可列入、前導零及同碼多校、新版切換保留歷史、跨期／懸空／重複拒絕，以及即使只有名單根或空名單也禁止空庫回退。測試資料為合成，全部經現有容器防護限定 VerificationMigration，結束後清除自身 fixture。

初始 RED 是新案例要求 schema v6、現況僅 v5 的交付缺失，不是每項約束各自取得 RED。成果見 [WI-07-0018](../../../external/as-is-candidates/verification/implementation-evidence/WI-07-0018.json)。正式名單建立、完整來源與學校對照、SQL List／HTTP、實際時效與獨立複核仍未驗收，WI-07 保持 PARTIAL。
