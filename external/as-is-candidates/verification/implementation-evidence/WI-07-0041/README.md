# WI-07-0041 單校適用集合管理 API

本輪將 `ChangeSchoolApplicability` Application 命令、精確校級授權、隔離 SQL writer 與 Google AIP 風格自訂方法接合。路由、請求、回應與錯誤碼見 `src/verification/contracts/school-applicability-change-http.md` 及 OpenAPI。`VerificationApplicability` 預設未配置，未接可信正式來源時拒絕變更；只以已 guard 的本機容器驗證寫入。

## 可重現證據

下述 `.log` 原始輸出均封存在 `verification-logs.tar.gz`。

- 前輪 `WI-07-0040` 的 trailer、parent 與 changed paths 均對上 HEAD `7a4775230cb8d8de8b4d09eb18498c65394706e1`；分支與規格輸入雜湊吻合。
- 有效 RED：以帶有隔離 SQL 資料的產品 HTTP 測試呼叫 `:changeApplicability`，在實作前均得到 405，期待 200／403。首次未帶容器環境變數的失敗只屬測試設定，不計 RED。
- `sql-http-final.log`：產品 HTTP、合成 token／session 與授權來源、實際隔離 SQL；驗證單校新增與重送、缺校級管理授權、過期 ETag，以及前輪已核定的移除後重新加入列待檢且保留舊歷史。均通過。測試數量只供執行範圍對帳，不是品質指標。
- `api-build.log`：API 專案建置通過。
- `api-tests-polling.log`：完整 API 測試以 `DOTNET_USE_POLLING_FILE_WATCHER=1` 通過。原始 `api-tests.log` 和 `api-tests-clean-env.log` 的整套測試因系統 inotify instance 上限出現環境失敗；單獨失敗案例可通過，未將原失敗冒稱通過。
- `openapi-validation.log`：已安裝文件 validator 於 `/tmp` 後驗證所有候選 OpenAPI 結構；這只屬文件檢查。
- `ctr-build.log`：新測試曾有 CTR002；原碼保存在 `test-problem-sources/development/WI-07-0041/`。`ctr-build-after.log`：新測試檔無 CTR 診斷；測試專案既有診斷仍使分析器建置失敗。依使用者指示略過另案處理中的 CSR 長時間掃描問題。

## 尚缺條件

可信正式供數 adapter、實際 IdentityServer 部署接合、並行核章上傳與集合異動的組合驗證、完整業務驗收與獨立複核均未完成。正式資料庫仍唯讀，沒有 push。WI-07 維持 PARTIAL。下輪先補隔離 SQL 並行核章情境，再查正式來源接合；期程調整／重開的未決規則不猜測。
