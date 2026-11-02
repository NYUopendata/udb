# 校17 JSON mapping／共用Python匯入驗收工作紀錄

範圍：school worktree，基準`e28b17de185494173c52264d36e228d427f6c391`。使用者核准兩問題列精確隔離留完整報告、1195保留原碼；校3維持舊程式、校15維持已接受行為。

共用Python新增宣告式欄位區塊、投影、類別篩選、核准列隔離、公式快取與shared formula檢核。CLI接收共用manifest、驗證來源與設定雜湊、回復原始列號，拒絕非9欄flat輸出。新產物exclusive create，已有檔案與symlink不覆寫。

七份來源完整離線驗收與root獨立覆核、最終build/tests/Roslyn、七JSON唯讀複驗均通過。細節及執行命令／exit／原始log／TRX／XML／SQL state見[驗收](teacher-teaching-ratio/flatten-acceptance-2026-10-06.md)及封存。

校務Python盤點：4個表冊身分共用JSON mapping、2個專用轉換、12個只有平面檔複製與manifest，未擴大宣稱全部完成JSON flatten。正式環境未驗證；沒有push。
