# 教1-5 raw＋技職 SQL 驗收候選

此為裁定前的隔離驗收計畫，保留歷史證據。114來源範圍的當前結果以[正式契約](../../../contracts/teacher-prepared-degree.contract.yaml)及[正式參照驗收](formal-acceptance-2026-10-07.json)為準。

Runner `.local/teacher-prepared-degree-acceptance-task.py` SHA `dcb408fd4d8a718993da4bf8348009abde1b1d4e3db568b13e35e1c5656b3096`，尚未獲准CREATE或執行DB。raw17欄header/58098列及三檔hash先核，只對技職426×14=5964格及raw產生27欄expected；STAT只核檔案hash，**不使用專科alias、不宣告STAT parity**，receipt明記PENDING_LABEL_MAPPING_NOT_ACCEPTED。

本次候選預期777groups×27全欄（10878numeric+10101metadata）、兩批TOTAL83298。DEGREE為D/M/B/B1/O或空碼；原CASE對不在M/D/B/B1者顯示其他，但identity保留O與空碼，不按顯示名稱合併。原view的sys.columns實27欄名/ordinal、SELECT投影、multiset及唯一key各自核對。

原SELECT body只替4來源identifier、可反向逐byte還原。typed CTE依真schema gate：EDUCATION varchar(5)、rank nvarchar(30)，各字串显式既有DB collation；8cases為原6參照邊界＋unknown空degree（顯示其他）＋明確O COUNT2與空碼COUNT3同時輸入產生兩組同名「其他」。每case全部27欄與multiplicity比對，不只總量。

只於原view不存在時CREATE；先source→DB/container/loopback→五表snapshot→schema/8CTE，再CREATE和全27欄。target116199列／SEQ116198及三references前後hash一致；不重匯/reset/發布/更新歷史。失敗保留attempt/view，無自動DROP/重試。正式reference及STATprofile決策均未完成，即使raw+tech/SQL通過仍不得整張CLI_DONE。
