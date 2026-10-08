# 教4-1 逐人明細匯入測試案例

範圍：114 學年度技專／高教第三次原件，`SIRD_TEACHER_STATISTICS` 逐人匯入；`ACTIVE=N`。本輪續做原件獨立 oracle、平面／manifest／CLI JSON 逐列逐欄對帳、隔離庫首匯及重匯／回滾重試；正式資料寫入與報表 view 平均不在本輪。

| ID | 案例與預期 | 依據 | 分類 |
| --- | --- | --- | --- |
| CH-01 | 只接受核定的技專 `教4-1`、高教 `教1` 原件與對應 SHA；不同檔名、工作表、版次或來源雜湊拒絕 | 已核定契約；[原件路徑與 SHA](contract-candidate.md)；SOP 來源版本與 manifest gate | unit／Behavior RED |
| CH-02 | 技專精確 20 欄表頭、高教精確 21 欄表頭，錯欄或同寬異名拒絕；高教表頭從原第 3 列取得 | [來源原件表頭](source-target-matrix.md)；SOP JSON mapping／Python gate | Python unit／Behavior RED |
| CH-03 | Python 平面產物保留全部來源值、列順與原列號；技專第 2 列及高教第 4 列各對應輸出第 2 列 | 來源原件；SOP 原列追溯與不得改業務值 | Python unit／Behavior RED |
| CH-04 | 高教 11 組逐欄同值來源列仍各有不同來源列號且輸出兩筆，不按值去重 | 來源原件第 4,935／4,943 等[11 對列號](source-target-matrix.md)；已核定全原列逐列寫入 | unit／Behavior RED |
| CH-05 | 來源 `0`／`0.00` 時數照原列保留並投影 `DECIMAL(10,2)` 的零值，不在匯入期按報表條件刪列 | 已核定全原列含零時數；來源原件第 18 欄 | unit／Behavior RED |
| CH-06 | 兩來源每筆目標 `ACTIVE=N`，預覽及寫入計畫相同；不得自動改 `Y` | 已核定 `ACTIVE=N`；legacy `FrmSirdTeacherStatistics.Execute` 逐列寫 N；目標 schema 非空欄 | unit／Behavior RED |
| CH-07 | 技專 `上` 與高教 `1` 對應相同學期；表頭別名、性別、專兼任、編制內外與任職狀態依核定規則映射 | 已核定舊程式預設及 114 表頭別名；來源原件；legacy `FrmSirdTeacherStatistics` | unit／Behavior RED |
| CH-08 | 高教無教師 ID 寫 `N`；其他缺欄按核定 `N`／`-` 補值；高教「教師聘任情形」映同義目標欄 | 已核定欄位政策；legacy `FrmSirdTeacherStatistics.Execute`；目標 schema 39 欄非空 | unit／Behavior RED |
| CH-09 | 同年度／學期／來源已有批次時整批拒絕且既存列不變；高教同版兩筆同值列不被誤判為跨批重複 | 已核定批次重複政策；來源原件；SOP 交易與重試 gate | unit／功能行為驗證 |
| CH-10 | manifest 的來源路徑、原檔 SHA、mapping SHA、轉檔工具/版本與中間檔 SHA、輸出 SHA、原列號在 CLI 查詢參照前核對；錯誤即拒絕 | SOP 前處理與 provenance gate；高教 XLS 來源格式 | Python unit／CLI unit |
| CH-11 | JSON 預覽不寫 DB；失敗 rollback，不吞例外；七階段狀態有可檢驗的資料流 | SOP 七階段及交易要求；已核定批次政策；legacy bulk 抑制交易僅作反例證據 | unit／功能行為驗證 |
| CH-12 | 正式表 `RPT_SEQ IDENTITY(1,1)` 由 DB 配號；BulkCopy DataTable／mapping 僅含其餘 44 欄，未啟用 `KeepIdentity`；`TEACHER_KEY` 仍取同交易 `SEQ_RPT` | [正式 schema 唯讀 metadata](formal-schema-readonly-check.json)；[SqlBulkCopyOptions 官方說明](https://learn.microsoft.com/en-us/dotnet/api/microsoft.data.sqlclient.sqlbulkcopyoptions?view=sqlclient-dotnet-core-7.0)；已核定序號行為 | unit／SQL 行為驗證 |

下列案例屬**本輪資料驗收**：從兩原件獨立取得逐列逐欄預期值並與平面產物、CLI JSON、隔離庫結果對帳；保留既存資料的兩次匯入、資料庫失敗回滾／重試；正式 schema／參照快照與隔離庫結果核對；不查正式表資料。報表 view 五職級平均屬另一工作範圍。

Behavior RED 證據須依 SOP 留編譯成功、測試 discovery、完整 stdout／stderr、實際測試 process exit、逐 test TRX 與 source SHA；審核通過後才填充實作。案例表是預期清單，非執行結果。
