# 現行 API 命令與舊表側表的接線差距

這是依目前程式入口核對的實作差距，不更改已確認業務規則。`ReportCheckCommandsController` → `ReportCheckCommandService` → **`IPreUploadCheckRepository`**；`PersistenceRegistration` 在 `IsolatedSql` 模式註冊 `SqlPreUploadCheckRepository`，資料仍寫 `VerificationMigration` 原型庫。`IReportRepository`／`SqlReportRepository` 只有其他 SQL 測試直接呼叫，沒有現行 API DI 註冊。因此本輪及前輪新增的 `LegacySqlReportRepository` 是舊 RESULT 交易核心的候選，**尚非現行 API 命令入口**，不能因其測試通過宣稱 API 已改用舊表。

| 現行 API 所需事實／操作 | 已有舊表或側表 | 還須完成 |
| --- | --- | --- |
| 第 1 階段檢核目前狀態、來源版本、ETag、回報歷史 | 舊 `QA_OPENDATA_STAT_AUDIT_RESULT`＋`verification_ext.CheckCurrent`／`ResponseHistory` | 實作 `IReportCheckReadRepository` 的一致快照與原資料來源版本對帳；未映射舊資料須 fail closed |
| 回報與撤回 | 舊 RESULT＋目前指標／歷史；本輪驗證再次回報保留舊列 | 實作 `IPreUploadCheckRepository` 的雙操作與同交易稽核／冪等；撤回不得新增舊 RESULT，應停用目前舊列並保留歷史 |
| 學校適用集合及僅受影響學校重驗 | `ReportBinding`、`SchoolBinding`、`SchoolState` 只有基礎身分／要求版號 | 適用集合版本、來源異動與移除再加入的完整歷史／當前指標；其他學校要求版號不可改 |
| 上傳後仍可修改、修改即核章失效 | 舊 `QA_OPENDATA_STAT_AUDIT_SIGNATURE` 與 `SYS_B_FILE` 的結構已知；目前側表未承接提交歷史 | 同庫核章證據、檔案組版本、刪單檔失效與管理解鎖；`PreUploadReportCheckPolicy` 的 `SchoolSubmissionHistory` 必須從可信持久化歷史取得 |
| 期程與管理 Close | `StageWindow` 與舊 FORM `CHECK_STATUS` | 將 Close 與命令寫入鎖定順序、截止時點與稽核一致化；不得由舊狀態字串直接推論全部新規則 |
| 實際 API 與授權 | 現行 Service 會在每次操作先呼叫 `ResourceAuthorizer` | 設計新 persistence mode 的全部相依 Repository 一致接到同一舊表庫；不能只切單一命令，造成讀寫兩套資料權威 |

次序：先將適用集合與核章提交歷史的舊表＋側表交易設計補齊，再以現行 `PreUploadReportCheckPolicy`／`IPreUploadCheckRepository` 實作第一階段回報和撤回；同時建立對應讀取快照，最後才在隔離配置中改接 DI。若新的 post-upload 裁定與現行 policy 不一致，先依[已確認核章規則](../../review/decisions-signature-replacement.md)修正 policy 並驗證，不能在 Repository 裡繞過。
