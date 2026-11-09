# 研7當期高教補零驗收

依使用者「處理研7」授權承接本批缺值補零方案，範圍為HE-R06／原研23／業務研7、cooperative-current HEDB。契約見[研7補零規則](../../contracts/hedb-cooperative-zero-default-20261103.yaml)。

金額使用TryParse，失敗補0並記錄InvalidMoneyZeroed；人數及家數沿用既有TryParse失敗0與InvalidCountZeroed。成功解析的負數保留並警告；decimal(15,2)範圍及精度檢查、年度／學校識別驗證維持。新金額政策只適用current HEDB，歷史profile及技專不放寬，研6未修改。

學校參照由既有ACTIVE=Y快照選出該校碼唯一非舊制key，同key多筆join結果去重；無候選或多key分別拒絕。避免0007同名新舊學校因FirstOrDefault寫入舊key。沒有變更參照查詢SQL或已存資料。

架構維持ReadSource、Validate、ApplyBusinessRules、ShapeTarget、PrepareWrite、Commit、ProjectResult七階段。唯一產品實作變更位於CooperativeStages的ApplyBusinessRules；沿用每次Import獨立warning state及原有成功／失敗投影，SQL gateway、交易、配號、schema不改。warning包含normalized來源列、欄位及原值；完整最初原件列由主agent依映射回查匯出，不將CLI列號冒充原件位置。

有效RED：build及discovery成功；8個指定案例全執行，6個預期行為assertion失敗（金額解析4、學校key2），2個正常0／正數控制通過。主agent核對原始碼／測試／契約SHA與TRX後准許填充。最終Cooperative全套98個測試通過，0失敗／略過，含本次18案。

測試涵蓋空白、NULL、非數字、decimal解析溢位補0；正常數值維持；負值警告；小數精度及目標範圍拒絕；歷史及技專不放寬；唯一非舊制學校key及歧義／缺失拒絕；JSON含六欄補值警告且無DB副作用；後續Commit或規則失敗保留警告；同importer重用不殘留警告。

證據位於核准本機資料區：`/home/cys/external/plan-work/匯入資料/11511/1103高教/研7補零匯入/程式驗證/`，包含red-receipt、root-red-review、原始log、TRX、green-receipt與completion-receipt。

本執行agent未寫正式庫、未stage／commit／部署；原始74列、370筆目標資料的獨立oracle、正式補匯、合計驗證與網路交付由主agent另留證。未重跑隔離SQL rollback；本次Commit失敗保留以模擬persistence驗證，不冒稱SQL端回滾驗收。
