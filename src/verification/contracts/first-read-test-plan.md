# 首批讀取測試計畫

本輪只執行文件驗證、name parser與既有host測試。以下HTTP案例均為 NOT_RUN，供 WI-05／07／18落實；不能以文件合法或合成物件驗證替代。

| ID | 情境／獨立判準 | 受測入口與依賴 |
|---|---|---|
| READ-01 | 無token／失效session為401；不能取得清單 | 四個GET；真實驗證管線，測試簽章與session替身；另須正式Identity接合 |
| READ-02 | 學校A以學校B name或跨校token要求資料為403，不洩漏B是否存在 | Get／List；隔離SQL中A/B不同資料，明確授權 |
| READ-03 | 已授權A下不存在的檢核回404 | GetReportCheck；已驗權與隔離SQL |
| READ-04 | 名稱含額外片段、百分比編碼、大小寫或不合法ID不可繞過範圍檢查 | HTTP路由及解析；須驗證框架解碼後的實際行為 |
| READ-05 | 正分母完成0為紅；部分完成為黃；全檢核無核章為黃；全檢核及有效核章為綠 | List/GetSchoolVerification；明確四組資料；實際核章功能待WI-11 |
| READ-06 | 同一校期兩名填表人與重複群組不加倍分母；未回報學校仍列出 | List/Get；隔離SQL，至少兩校與多指派 |
| READ-07 | 負pageSize為400，0採預設，超上限截斷；末頁token空，中間空頁token不空仍續查 | List；數值核定後以邊界案例實測 |
| READ-08 | token過期或改parent/filter/orderBy/權限範圍為400；撤銷權限後不回資料；只改pageSize仍可續查 | List；可控時間、具簽章cursor及授權替身 |
| READ-09 | 未知filter/order欄位與運算子為400；合法查詢依約定穩定順序，不遺漏未開始者 | List；欄位綁定定稿後實測 |
| READ-10 | Second不經學校第一階段入口，作業小組經internalChecks；資料提供者不因角色取得Second檢核權 | 身分與路由；Second實作前不可標通過 |
| READ-11 | DB不可用為503且無敏感內文，沒有空清單偽裝成功；復原後可再查 | 四個GET；隔離SQL故障／恢復 |
| READ-12 | 跨頁異動、時效與零適用的輸出符合核定政策 | 尚缺K09/X01/Q01，不自訂數值或綠燈 |

正式驗收需記下程式及契約版本、Identity profile、隔離／正式來源、逐案預期與結果、故障及復原證據。異動既有DB或寄送郵件不在此計畫授權內。獨立複核尚未執行。
