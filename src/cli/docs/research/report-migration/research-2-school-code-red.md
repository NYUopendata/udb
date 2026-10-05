# 研2 學校 reference 識別碼補正 RED

狀態：ROOT_VALID_RED_PASS。Root 已讀 packet/test、核三SHA與runner，核准1positive assertionfail＋2controls PASS後填充。school metadata 四碼 ASCII 英數保留字面，不 uppercase/數值化；短 unsigned 校碼仍 zfill；raw/teacher 原 unsigned 限制不變。來源162校實有1R02–1R09八所宗教校，不能刪除。下列SHA保留RED時點。

`test_r16_religious_source_identifier_preserved` 以1R02驗完整分類字典與原名；既有 guard 拋 ValueError，由測試轉成空觀察結果後 assertion mismatch，並非環境錯誤。兩項 controls：空碼與五碼拒絕。

cwd research worktree；PYTHONPATH=/home/cys/.local/lib/python3.10/site-packages。先 py_compile setup/test exit0，再使用 Agent venv pytest 對 classification test 檔 `-k 'religious_source or identifier_control'` collect-only exit0（3案），實跑 `-vv --junitxml=/tmp/research-2-religious-code-red/results.xml` exit1。完整 discovery/runner/JUnit 位於同目錄。結果：新增 positive 1 assertion fail、2既有拒絕 controls pass、0error/skip；無意外 green。

|快照|SHA256|
|---|---|
|research_derived_bootstrap.py|ba569c3a9eca4f5b1df25fe49fd8bb61e535469fe4105523f0dd43955cf44239|
|test_research_derived_classification.py|25635d4d7cc7dde88bd9a4336e5de9f3ca41f2d0e50149c48de20a3741b6baed|
|research-2.contract.yaml|cc2ff377ff1efb53e08e1069c072358e0929008b46e248f685d058470150cc33|
|results.xml|b2bb75c5fb825c792cbe3299e2fa3be82160a3e84a52de51895a1613584092fe|
|runner.log|eac2424bb84c477d6790498ee110eee695449963dd4c36079be2b7259fc612e1|

append attempt2 在任何 write 前因 guard 停止；實核六 SQL SHA 仍全等 base manifest 且無 derivedExtension，未執行 SQL。修正核准後可沿此 base 延伸，但契約更新需刷新 renderer 的 contract hash 綁定。
