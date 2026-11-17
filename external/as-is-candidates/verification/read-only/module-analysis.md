# 實際 catalog 額外模組責任補查

WI-01-0008；來源為 `IP_114_PRODUCTION` 的唯讀 metadata。這是 [前輪 31 物件基線](snapshot.json) 發現的額外依賴，不新增 Qc Controller 或 Ulist 遷移範圍。

[capture_modules.py](capture_modules.py) 固定擷取 8 個已知 module；[modules.json](modules.json) 保存 25 次 SELECT 的狀態、SQL 雜湊、欄位、依賴與 definition 雜湊。25 次查詢成功、8 份 definition 可見、現行資料寫入 0、procedure 執行 0、個人明細匯出 0。完整定義位於該 JSON 指定的本機私有檔，權限 0600；以下行號是私有 capture 中各 definition 字串的行號。

## 讀寫責任與影響

| Module | 實際責任／證據 | 遷移處理 |
|---|---|---|
| `QA_OPENDATA_STAT_FORM_AUDIT_RESULT` | View，37–46 行讀 Result、User、學校、字典、Form、Period、Report、Group；只取資料庫當年度、First、Processing。 | 檢核結果匯出的讀取模型，需保留行為比較與差異。 |
| `QA_OPENDATA_STAT_FORM_AUDITA_AND_UNAUDITA_RESULT` | View，60–87 行由表冊與群組／使用者展開學校，left join 前一個結果 View；缺資料時顯示「未檢核」。 | 舊報表的分派／未檢核口徑證據，不直接當作新任務清冊。 |
| `QA_OPENDATA_STAT_FORM_AUDIT_ERROR_RESULT_REPORT` | View，19–46 行串接各校的非空 COMMENT，排除 17 個字樣條件；47 行讀既有 CURRENT_STATUS View。 | 舊異常備註報表；文字排除不是新的業務驗證規則。 |
| `SYS_B_NOTICE_READ` | Stored procedure，17–21 行 SELECT Notice 與 User，按參數 ACTIVE 過濾、TRX_DATE 倒序；13、16 行 SET NOCOUNT ON。 | 只有查詢與 session 設定，定義中沒有 DML／動態 SQL／其他 procedure 呼叫；不是檢核資料寫入者。未執行它。 |
| `ULISTBOOK_UNIVERSITY_LIST` | View，34–72 行讀學校、Period、字典，多個 UNION ALL，固定 114 年與 SECOND 匯入資料。 | 共用 Period 的下游消費者；只記影響邊界。 |
| `ULIST_COMPLEX_QUERY_FOR_UNIVERSITY_REPORT_VIEW` | View，28–34 行讀學校、Period、地區及字典，固定 114 年與 SECOND。 | 同上，不推導為本次檢核第二階段。 |
| `ULIST_COMPLEX_QUERY_REPORT_VIEW` | View，35–48 行讀學校、Period、院系、學制、分類與字典，固定 114 年與 SECOND。 | 同上，不遞迴擴張至一覽表遷移。 |
| `ULIST_UNIVERSITY` | View，35–37 行讀學校與 Period，固定 114 年與 SECOND。catalog 另有下游 `ULIST_UNIVERSITY_STAT`。 | 記錄共用依賴邊界；該下游未做功能分析。 |

以上 7 個 View 的定義均為 SELECT 查詢，未發現執行資料寫入的敘述。這不等於宣告所有 View 都不能被外部 DML 存取，也不等於已找到所有外部寫入者。`SYS_B_NOTICE_READ` 的樣板註解含 Insert 字樣，已與實際可執行內容區分。

## 三個 Qa View 的重要語意

1. **年度與階段固定**：三者皆直接或透過相依 View 取資料庫 `GETDATE()` 的民國年度、First、Processing，沒有使用者選定的 period 參數。這不足以支援 M18–M20 的指定期別及 First／Second 管理；資料庫名稱也不能代替實際期別判定。
2. **學校來自操作人**：RESULT View 38–39 行與 ERROR_REPORT 25–28 行透過 `TRX_USER_KEY → SYS_B_USER.ORGAN_ID → 學校` 歸屬，未以 Result.UNIVERSITY_KEY 決定學校。非學校操作人、帳號組織異動、NULL／孤兒等情況可能影響讀取結果；本輪沒有查詢個人帳號或把可能性當作已發生事故。新模型仍遵守已確認的學校＋期別＋表冊責任，操作人另留稽核。
3. **未檢核母體與列數**：AUDITA_AND_UNAUDITA_RESULT 71–83 行展開表冊操作群組、成員、學校，僅排除 ORGAN_ID='N' 並要求 Current 學校；沒有 DISTINCT 去除同校多帳號／多群組。87 行只以 REPORT_ID＋學校代碼 join 結果，沒有再以 period/form key 區分。從語句可推導一對多或多對多展開的可能性，但本輪沒有執行資料列驗證，不能宣稱實際重複數。
4. **結果列與完成概念**：RESULT View 直接讀結果列，未在 View 中以學校＋表冊去重；ROW_NUMBER 只按 YEAR 排序，不能當穩定遷移識別碼。這三份定義也沒有以各來源 ACTIVE='Y' 作一致過濾。新系統的任務完成與問題備註仍應分開，不能把歷史結果列數當作任務數。
5. **備註字樣不是驗證**：ERROR_REPORT 排除含「確認」「正確」等字樣的備註；例如含否定意義但仍包含這些字的文字也可能被排除。以 FOR XML PATH 串接，分隔字串實際是 `/N`。本輪只記錄語意，不照搬字樣過濾作新檢核規則，也未改寫現行 View。

## Repository 入口對照

本輪對 Git 追蹤的 `.cs/.cshtml/.sql/.edmx/.tt/.config` 做完整名稱比對，排除四個 Qc Controller 與候選文件／證據目錄。共有 83 個命中行，大部分是 EF 自動產生映射，不能當成實際呼叫或排程證據。

- [ExportExcel MainWindow](../../../../ExportExcel/MainWindow.xaml.cs:20) 的 UI 事件呼叫 `Program.Export_AuditList()`；[Program](../../../../ExportExcel/Program.cs:161) 讀 `QA_OPENDATA_STAT_FORM_AUDIT_RESULT`，選取匯出欄位後 Distinct，按群組／表冊排序。188–205 行另讀 CURRENT_STATUS，按學校輸出 Excel 並寫檔案 log。這是已找到的匯出入口與檔案副作用，不是檢核資料庫寫入，未在現行環境執行。
- [EF Context](../../../../IP_Web.DataAccess.IP/IP.Context.cs:239) 具有 `SYS_B_NOTICE_READ` 的 ExecuteFunction wrapper；本輪名稱掃描沒有找到 wrapper 以外的 C# 呼叫。此結果不能證明沒有外部 SQL 呼叫。
- [Ulist ExportDoc](../../../../ImportExcel/Ulist/ExportDoc.cs:436) 的 `GetUniversityList()` SELECT `ULISTBOOK_UNIVERSITY_LIST`，僅確認既有唯讀消費者，不分析其餘 Ulist 功能。
- 其餘 Qa View 的 repository 命中屬 EF 映射，ERROR_REPORT 未有上述來源副檔名的文字命中；是否有維運 SQL／外部報表工具消費，仍待維護方確認。

## 證據限制與後續

本輪是實際 metadata 擷取＋靜態定義分析；沒有執行這些 View／procedure、沒有新 API 驗收、沒有執行檔案匯出，也沒有獨立複核。SQL Agent 清冊仍受前輪 error 229 阻擋；不能將未能讀取的 job 當成不存在。部署中的外部工具、實體核章檔及維護方確認仍待補齊。

後續可先在獨立 container 補上現行 28 個 unique constraint 的對照驗證，讓模型參考庫與實際欄位／鍵限制的差異可重現；不得以此替代 WI-01 的基線審查。原先空模型參考庫與已提交驗證證據須保持來源版本可追溯，不能將本輪推導當成已驗收的新 API 行為。

重現本輪 metadata 擷取：

```sh
python3 external/as-is-candidates/verification/read-only/capture_modules.py
```

此命令只對固定、已確認的現行連線執行內建 SELECT；不接受任意 SQL／連線字串，定義內容仍只存私有 capture。查詢失敗或定義缺少時回傳非零退出碼，不留下舊的成功結果。
