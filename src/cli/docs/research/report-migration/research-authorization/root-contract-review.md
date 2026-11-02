# 研3 Contract 與 QA 獨立審查

日期：2026-10-05。審查者root；執行者research7_migration（本輪任務為研3）。候選1.0.0 SHA-256 `d9407b24db065439ae8b4cb4f899242e245f6d4879be18eb34a7b50624ed7ba9`。

判定：PASS_WITH_DISCLOSED_LIMITS，可鎖Contract並建立可建置骨架、有效RED與Expected。尚未授權在Expected關卡前填充業務實作。

使用者已明示選114最新來源及隔離建置建議，並核准無效件數整批拒絕。root直接重讀11410第三次技專/高教原Excel：61/62列、11欄、資料年度113，七項合計分別816/0/33/18/0/61/1與947/3/234/245/0/413/5，hash皆與候選相符；合計123來源、861目標列。獨立證據 `/tmp/research3-root-source-audit.json`。選定兩份是本輪驗收範圍，不代表17份歷史資料全部完成。

已讀Legacy Form、mapping、ResearchAuthorization、AuthorizationItem、Report及Public.GetUniversity、ERD。七measure順序、AddDataRowRange不去重、全校無篩選query、未知校dash、內容年度、多代表單位均需保留。欄名映射取代固定offset、件數解析失敗整批拒絕、先驗後配號、同交易bulk為明示行為修正。

接受原XML數值token精確判整數與Int32範圍，禁止G15或decimal先捨入；合法numeric 1.0/1e2與非法文字1.0/1e2分流。InvalidCount須在public outcome具有file/row/一基實體column/field/raw獨立欄位，raw不trim，晚期無效列使整批無artifact/DB/sequence變動。保持source、business、target、15欄persistence模型分離；per-import診斷不得跨次污染。

隔離identity(101,3)、CP950與source-derived SIM reference已獲使用者授權，仍不等於正式metadata。DB-owned RPT_SEQ不由業務key推算；同交易SEQ_RPT容量檢查及12位hex配置須有DB證據。正式schema/reference分別NOT_VERIFIED/NOT_RUN。

後續要求：Expected先鎖後填充；fresh semantic graph核入口、definition及dispatch；測試包含極小小數、上下限、無效批次不消耗配號、診斷定位、未知校及inactive/old回歸；原Excel→SQL15欄/七合計、兩輪不reset、真bulk失敗回滾sequence及既有列、retry。既有研2dirty與研7已提交檔不得混改。
