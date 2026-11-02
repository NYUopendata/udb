# 研5 Contract 1.0.0 鎖版審查

日期2026-10-05。使用者已核准D01沿用既有共用 `GetUniversityKeyByNormalizedId`，D02無效Int32轉0／負值警告不中斷，D03研5專用離線identity101,3、CP950定序、模擬參照。Scope為113第三次高教及技專兩份來源。`contract.candidate.yaml`保留討論歷史，現行權威為`contract.yaml`。

查詢不修改：exact UNIVERSITY_ID、ACTIVE=Y、master IS_OLD非Y或NULL，不套SBRD CURRENT；來源master key保留，呈現mapping不移入CLI。多候選由既有QuerySingleOrDefault拒絕，絕不任選第一筆。來源碼沿UniversityCode：trim、純數字不足四碼補零、英數原樣；本批原始皆四碼（含1R03），沒有自創舊新校轉碼。無候選沿legacy寫「-」並不略過來源；驗收另要求這兩份核准參照覆蓋125碼，不能以缺seed滿足筆數。此missing行為承接初始legacy contract；多候選不是missing。

七階段責任按contract固定。ReadSource只驗證與物化source/reference；Validate結構；Rules轉型／主持人映射／警告；Shape每筆展開九資助者；Prepare精確20欄模型／容量／clock；Commit唯一persistence port；Project結果。warning immutable且每次import獨立，下游失敗保留；不改kernel。

數值：舊模型與DDL皆int，來源盤點全部合法Int32。原始numeric若可精確表示Int32，轉為整數文字（例如科學記號整數）；不能表示則保留token供TryParse失敗轉0及警告。text不做numeric改寫，1.5、1.0、逗號／溢位等依既有Int32 parsing失敗，無rounding、無double語意擴張。單筆int、驗收合計wide integer。來源辨識以hash-bound原檔完整路徑判斷高教／技專，不看normalized人工檔名。

QA review：BDD各自聚焦一個業務結果；schema／接線／executor另列technical guards。第一輪只建立可建置型別、接線與NotImplemented骨架，行為測試應因缺實作失敗，不能以編譯失敗算RED。Expected依本契約建圖，Roslyn核對骨架後鎖定；填充前交主agent審查。

正式schema identity/collation與今日reference未驗證；10月2日正式快照只作來源查詢差異證據。模擬驗收的125來源學校不等於正式lookup驗收。原Excel唯讀、其他dirty保留、不commit/push。
