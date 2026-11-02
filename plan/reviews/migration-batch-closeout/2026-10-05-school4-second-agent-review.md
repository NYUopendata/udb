# 校4 root 獨立審查

root於2026-10-05依使用者自主監控授權逐gate核准A契約與offline差異、B原RED與各增量RED、C完整green/真Roslyn、D全新loopback容器與明示synthetic schema/refs、E資料驗收。

已修finding：exact ID以BIN2與Unicode長度還原ordinal；name/current lookup分開authority；U202F在語系collation的TRIM未移除，真SQL failure與舊runtime SHA保留，核准最小TRIM輸入BIN2後17cases PASS。初RED源檔其後從generator重建與當時12檔SHA一致，誠實標記；原fill前有效RED順序不變。

root獨立openpyxl讀原件及SHA，12成功批每列業務欄位、key、clock、4完整rollback snapshots、四類refs、schema、identity、PK、sentinel、final4,912／SEQ4,912均PASS。腳本`root-independent-review.py`與結果封存。無剩餘阻擋finding；准CLI_DONE與scoped commit，未准push或開始校5。

限制：四個113/2與114/1平面來源、CP950/identity offline overlay、synthetic references；正式schema/identity/collation/reference未驗。校17歷史DONE尚須本輪新版SOP補驗。

提交前scoped41檔、git diff --cached --check及closeout skill build exit0；core.hooksPath未設定且無可執行pre-commit。coding session validate與worklog render成功；未stage其他slice。
