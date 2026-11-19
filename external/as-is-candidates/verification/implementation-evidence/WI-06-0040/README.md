# 既有主鍵的交易內原子取號

來源查核：QaOpenDataStatFormController 繼承 MasterBaseController；其新增的 SetSystemValue 對 KeyAttribute 使用 ISysSeqService.GetsysKey("SEQ_RPT")。SysSequenceService／SysSeqService 將序號轉大寫十六進位並補至 12 位。舊流程先讀 NOW_VALUE、再更新，不能當作並行安全判準。

新增 internal LegacySequenceAllocator，接受伺服器指定序號 ID 與既有 SQL 交易，單一 UPDATE NOW_VALUE=NOW_VALUE+1 OUTPUT INSERTED.NOW_VALUE 完成分配，回傳相同 X12 格式。ID 使用參數且精確位元組比對；序號不存在、NULL、負值、已達 MAX_VAL、ID_LEN 不相容皆明確失敗，不初始化未知序號或繞回。保留 int.MaxValue 上限以相容仍使用 Convert.ToInt32 的 legacy 寫入者；不能在此功能擅自把整個系統的共享序號擴為更大範圍。

呼叫端擁有交易，之後 FORM／LOG 建立失敗必須一併 rollback；分配元件不自行 commit。尚未接入 CreateAsync，不能稱 POST 建立完成。此元件只保證採用它的寫入者原子分配；未改舊服務的讀後寫流程，正式新舊並行仍須修正全部共享寫入者或在切換時禁止舊新增，不能以本輪測試宣稱混合舊寫入已安全。

## 驗證

- 兩個獨立連線並行提交取號，取得不同且相鄰的 12 位舊格式鍵。
- 取號交易 rollback 後，下一個交易可取得該保留值。
- 合成 MAX_VAL 已達上限時失敗，NOW_VALUE 不變、不繞回。

runner 以當次唯一 ID 建立專用 SYS_SEQ 合成列，沒有消耗 SEQ_RPT。結束依 ID／執行標記清理，並核對無殘留、schema 與故障觸發器恢復；中斷恢復清單加入該序號 ID。

命令：`dotnet build src/verification/Verification.Sql.slnx --no-restore -m:1 --verbosity quiet`、`python3 src/verification/tools/run_consolidated_sql_tests.py`、`dotnet build /tmp/wi0640-analyzer-xuczou4s/Target.csproj -m:1 --verbosity quiet -p:UseSharedCompilation=false`，均 exit 0。見 build.log、sql.log、analyzer.log；新版 CSR/CTR 範圍見 analyzer-scope.csproj，非全專案驗收。

WI-06 PARTIAL。下一步把原子取號接入建立交易，並處理 Create 稽核／回執與現有 Close 專用欄位的語意差異；目錄資格、階段、UK、資源 ID、排序與時間必須在同一交易驗證。現行庫未寫入，正式資料補正、身份與獨立複核未完成。
