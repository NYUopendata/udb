# FORM 建立交易元件

WI-06 子成果；尚未接入 IReportConfigCreationRepository／POST，不作完整建立驗收。

新增 LegacyFormCreationWriter，沿用既有 FORM／FORM_LOG：

- 先驗 canonical resource／legacy period與report編碼、既有request契約及完整稽核主體；序號由伺服器選取，預設 SEQ_RPT。隔離測試明確傳入 runner 的專用合成序號，不消耗 SEQ_RPT。
- 使用呼叫端交易原子取號，FORM serial 從1開始、Processing、ACTIVE Y，保存63字元資源ID、排序及SQL UTC建立／更新時間。
- 同交易 INSERT SELECT FORM_LOG，保存 Add、相同serial／rowversion／資源資料／時間、主體及可選request；前版本及關閉原因保持NULL。
- 元件不自行commit，也不吞SQL例外；目錄／階段與授權、重送檢查由後續repository及application接線。不得直接把此元件當公開入口。

沒有新表或欄位。此處取號序列與FORM的修改serial用途不同；後續異動必須遞增serial並依rowversion處理競爭，不能回到legacy讀後寫方式。

## 驗證

- `dotnet build src/verification/Verification.Sql.slnx --no-restore -m:1 --verbosity quiet` exit0，build.log。
- `python3 src/verification/tools/run_consolidated_sql_tests.py` exit0，sql.log。
  - 建立交易提交後重新開連線，FORM與不可變LOG的serial、版本、63字元資源名稱、排序、時間及稽核主體相符。
  - runner的受控稽核trigger對指定合成資源THROW51036，證明失敗發生在稽核INSERT而非先被UK擋下；FORM及LOG均無殘留，序號回復原值。
  - 既有Close、並行重送、HTTP拒絕與故障回滾情境繼續通過；runner精確清理並核對schema，正式庫未存取。
- `dotnet build /tmp/wi0642-analyzer-1ngqtg7h/Target.csproj -m:1 --verbosity quiet -p:UseSharedCompilation=false` exit0，analyzer.log。重現編譯清單與新CSR／CTR引用見analyzer-scope.csproj；僅此範圍掃描，不宣稱全repo檢查。

測試走查發現的夾具UK碰撞風險及原碼保存於 ../test-problem-sources/WI-06-0042；修正前尚未執行，未假稱實測失敗。測試未取代API正式入口、IdentityServer及獨立驗收。

## 下一步

實作建立repository：交易內重新驗目錄與階段、有效業務UK與資源UK、主體／期程範圍的冪等回執，呼叫本元件並提交。再接POST驗證重送、版本／目錄變動與故障行為。WI-06維持PARTIAL。
