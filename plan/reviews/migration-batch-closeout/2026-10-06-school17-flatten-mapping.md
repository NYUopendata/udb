# 校17共用Python與legacy差異

| 功能 | 舊程式／先前CLI | 本次 |
| --- | --- | --- |
| 原始多工作表整理 | 舊WinForms讀第一個工作表；先前Python只byte-copy已平面來源 | JSON指定sheet／區塊／多層表頭，共用Python轉9欄 |
| 問題來源列 | 舊學校CURRENT篩選後嘗試比例解析；不能據停辦字樣推論 | 依使用者核准精確隔離114上1148及1R04，完整原列與原因寫報告 |
| 原始校碼 | 原值送lookup；平面檔已有人為1085來源差異 | raw1195保持1195，既有flat1085照原值，呈現機制處理新碼 |
| 比例 | 讀來源值乘100四捨五入；不重算 | 延續CLI既有parser；Python驗formula/cache一致但不改原cache |
| 主表／明細SQL | 每row一主列四明細、append交易 | 未改writer；7profile各自append，repeat不去重 |
| 來源manifest | 先前只允許相同bytes的專用manifest | 相容舊規格；新共用manifest驗SHA/config/headers/row mapping |

本次不改legacy、正式DB、校3、校15。兩identity與學校／期別參照為隔離模擬；不宣稱正式相容已驗。先前CURRENT/query/count語意差异保持既有揭露，沒有在本批冒稱全面legacy等價。
