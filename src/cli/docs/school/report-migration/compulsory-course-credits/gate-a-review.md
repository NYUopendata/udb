# 校2 Gate A 審查

2026-10-05，root 依使用者本輪「subagent 執行、主 agent 自主監控」授權審查通過；不是使用者逐條核准。

範圍為 source-facts.json 的11410第三次、內容113學年度高教11496列及技專7061列，僅離線新隔離環境。核准契約所列 shared university v3、固定 zh-TW decimal、ReadSource 逐列 clock 與結構 guards；不得修改共用 lookup runtime。identity 僅 fixture，正式 schema/reference 未知，不能宣稱正式等價或發布完成。

來源學分高教 scale0/1、技專 scale2；不需捨入。CLI不改decimal精度，SQL numeric(10,2)轉型留給SQL。

Expected Graph 依契約建立並鎖定；實作後Observed不得反改Expected掩蓋drift。必要RED包含實體空白與缺格學分、name/code順序、missing university強制ISCED、nullable舊學系代碼、無MOE來源覆蓋。

contract SHA-256 `37aa3f1c0a1084d5fc8173448a0e7d64297fa115aa8e89f78a19704d16a8996e`

Expected SHA-256 `dac929257f8752f7c99c2125316ab769ecbee2374a2beba29910b1caf2fc8c90`
