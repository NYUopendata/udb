# 研7SQL驗收設計

只在新隔離14359庫执行以下已審範圍；正式環境零連線，任何其他container不reset。

1. Bootstrap後DB_NAME=IPWEB_RESEARCH7_20261005；兩target初始空；7張baseline存在、來源80學校逐碼coverage與模擬四邊界ready。
2. main14／child9逐ordinal欄名／SQL type／length／nullable／precision／scale／identity／codepage，與contract ERD／DataTable／records核對。
3. 空表schema可逆負向：audit欄名、nullable、precision、scale、identity五case，每次CLI應TargetSchemaMismatch且零新增，finally原样復原並snapshot全等。
4. 放入category1主與對應child sentinel，之後14份JSON不得寫DB；所有rows及7reference逐欄before/after全等。artifact只new-path且來自shared writer。
5. 原Excel獨立reader與normalized逐格相等；14來源逐profile兩輪append不reset。從實際reference SQL snapshot推導只讀lookup oracle，分來源/補零；主14／child9全欄、筆數、numeric主三欄與四employees各別合計、identity順序、audit clock皆核對。原檔SHA前後一致。
6. 第一輪與第二輪之間不執行DELETE/TRUNCATE或reseed；每次既有category1和前輪category2列與reference／SYS_SEQ保持。
7. 從表加CHECK禁止part-time，主bulk先成功、子bulk真547失敗；failure trace止於Commit之前五stage，兩表與reference全等、主identity前進證明主bulk已發生（identity gap不等於資料未rollback）。刪CHECK後同來源retry，全欄/數值仍驗；完整schema復原。

正式schema/reference狀態維持NOT_VERIFIED/NOT_RUN；本次離線source-to-DB證據Tier A不代表正式完整校群。所有命令、CLI stdout、snapshot、時窗與receipt保留.local，不提交敏感設定。
