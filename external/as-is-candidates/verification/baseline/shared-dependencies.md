# WI-01 第二輪：共用資料寫入與依賴邊界

status: candidate / PARTIAL；round: `WI-01-0002`；source revision: `bdd65a2665ef4dfb557c35f8ec93c3aafee0cd35`。

本輪接續 [第一輪清冊](writer-analysis.md)，追到 9 組共用資料的 Controller → Service → Repository 寫入鏈，以及 9 張額外 LOG 模型。這些是 Verification 的依賴，不表示要將舊系統帳號、學校及表冊設定模組全部移入新服務。IdentityServer 仍負責登入。

[機讀證據](shared-write-paths.json) 保存 34 個來源檔 SHA-256、109 個行號錨點、9 組繼承關係及新增 LOG 的 SSDL 欄位。以下僅能證明指定版本有這些程式結構；實際路由、部署、權限、交易及資料結果仍 NOT_RUN。

## 共用資料的寫入者與影響

| ID | 物件 | 寫入鏈：Controller → Service → Repository | 對檢核的影響 |
|---|---|---|---|
| SW01 | SYS_B_PERIOD | Period → SysPeriodService → SysPeriod | FORM、SIGNATURE、NOTIFY 的期別關聯；不得把期別識別表直接當作已核定的作業期程政策。 |
| SW02 | SBRD_UNIVERSITY_MTL | UniversityMtl → UniversityMtlService → UniversityMtl | 學校鍵、學校代碼及學校母體。Current 清單明確篩 ACTIVE、UNIVERSITY_STATE 與類別；新進度報表母體仍須定義適用期別。 |
| SW03 | SYS_B_USER | User → SysUserService → SysUser | 舊使用者識別與學校歸屬；另有 PermissionReset、UpdateErrorTimes、ClearErrorTimes 等呼叫 base.Update。不能把登入／密碼寫入流程當成本遷移要新增的 API。 |
| SW04 | SYS_B_USER_GROUP | UserGroup → SysUserGroupService → SysUserGroup | 表冊指派所依賴的群組。 |
| SW05 | SYS_B_USER_GROUP_MATCH | UserGroupMatch → SysUserGroupMatchService → SysUserGroupMatch | 群組成員變動，會影響舊表冊查詢的使用者關聯。 |
| SW06 | SBR_REPORT_DISPLAY | ReportDisplay → ReportDisplayService → ReportDisplay | 表冊定義、群組歸屬、顯示／匯出資訊。ReadData 依 GroupType 篩選；服務預設 OpenData。 |
| SW07 | SBR_REPORT_GROUP | ReportGroup → RptGeoupService → ReportGroup | 表冊分類與 GROUP_TYPE，影響讀取母體。舊類名的拼字保留作來源定位，不是新介面命名要求。 |
| SW08 | SBR_REPORT_OPERATOR | ReportOperator → ReportOperatorService → ReportOperator | 群組與表冊指派，影響學校的負責表冊清單及授權候選。 |
| SW09 | SBR_REPORT_DISPLAY_CONTACT | ReportDisplayContact → ReportDisplayContactService → ReportDisplayContact | 表冊聯絡人依賴；不是學校完成狀態。 |

各 Service 的四型別 ServiceBase 明列主表與對應 LOG；各 Repository 明列 RepositoryBase<T>。Controller 多數繼承共用 CRUD，不能因自身檔案未出現 Add／Update 就認定唯讀：

- Period、ReportGroup 使用 EditBaseController。
- UniversityMtl、User 使用 EditFormBaseController。
- ReportDisplay 使用 MasterFormBaseController，再繼承 EditFormBaseController。
- UserGroup 使用 MasterBaseController。
- UserGroupMatch、ReportOperator、ReportDisplayContact 使用 DetailBaseController。

上述基底的 Service.Add／Update／Delete 行號已收入機讀證據。它們最後進入第一輪已查證的 ServiceBase 主表與 LOG 分別保存流程；不因此宣稱外部交易不存在或故障回滾已驗證。SysFile 的寫入／刪除及其 LOG 已在第一輪 W03/W04 分析，本輪不重複計數。

## 授權與指派不能只靠登入

`ReportOperatorService.IsReportAuditOperator` 會 JOIN OPERATOR、DISPLAY、USER_GROUP、USER_GROUP_MATCH、USER。方法查詢篩選 OPERATOR.ACTIVE=Y 及 OPERATOR_TYPE=Group，最後按 REPORT_ID 與 USER_NAME 判斷 Any。OPERATOR_STATUS 雖被投影，該方法未再用它篩選 DataIdentifier。

這是該方法的靜態事實，不能推定其他 View／Controller 也採同一條件，更不能推定整個系統實際授權結果。新 API 必須以 WI-05 核定的資源授權契約處理學校、期別、表冊及階段。使用者／群組關聯變更後的同步、撤權及進度分母變動仍需 X02 與 Q01 的證據／裁定。

```mermaid
flowchart LR
    U[User / UserGroup / UserGroupMatch 維護] --> A[使用者與群組關聯]
    O[ReportOperator 維護] --> A
    D[ReportDisplay / ReportGroup 維護] --> F[表冊與分類母體]
    A --> Q[舊表冊查詢與授權候選]
    F --> Q
    P[Period 維護] --> V[期別關聯與檢核投影]
    S[UniversityMtl 維護] --> V
    Q --> V
```

## 額外資料物件

新追到的 9 張表均以 SSDL 模型存在性、欄位與 key 定義作證據；現行 DB 定義與資料仍未查證：

`SYS_B_PERIOD_LOG`、`SBRD_UNIVERSITY_MTL_LOG`、`SYS_B_USER_LOG`、`SYS_B_USER_GROUP_LOG`、`SYS_B_USER_GROUP_MATCH_LOG`、`SBR_REPORT_DISPLAY_LOG`、`SBR_REPORT_GROUP_LOG`、`SBR_REPORT_OPERATOR_LOG`、`SBR_REPORT_DISPLAY_CONTACT_LOG`。

已知物件聯集因此從 21 增為 30。原 [schema 清冊](../schema/static-evidence.json) 保留原樣，增量定義在本輪機讀證據，不以新數字宣稱已覆蓋全庫。這 9 張 LOG 的保存與一致性是外部維護流程的依賴，不能直接推導它們都要搬入新 Verification DB。

## 驗證、限制與下一步

```sh
python3 external/as-is-candidates/verification/baseline/verify-shared-evidence.py
python3 external/as-is-candidates/verification/baseline/scan-references.py --check
```

驗證檔案雜湊、Git 來源版本、行號錨點、9 組主表／LOG 型別關係、SSDL 欄位與本地連結；這是文件／靜態證據檢查。依使用者「Legacy 不需要建置」指示不重跑 legacy build，也不重跑已確認無法啟動的 legacy test；歷史失敗仍保留。新服務測試及實際等價驗收未豁免。

WI-01 仍未滿足成功條件。仍需追查原始供數／匯入對表冊資料的影響、共用序號與動態報表依賴、外部 job／直接 SQL／部署工具、現行 schema／去識別化資料剖析及維護方和獨立審查結論。先前詢問的已授權環境或快照來源尚未指定；不猜測正式 DB，不連線套用未確認的設定。

本輪沒有核定 Q01 指派／期程異動政策，沒有變更 M01–M20，也沒有擴張四個 Qc Controller 的分析範圍。下一輪仍為 WI-01。
