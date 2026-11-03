# 教1-5 純函式與部分隔離驗證

以下為使用者裁定前的部分驗收紀錄；STAT對照核准後的RED/GREEN與完整114來源範圍驗收分別見[對照測試證據](approved-mapping-red-green-2026-10-07.json)及[正式參照驗收](formal-acceptance-2026-10-07.json)。

Root核17案真RED後填充13行degree oracle；鎖test SHA `7c034b8ac18b602abad6feb38dd002db6bb0d1405df05a177ee7e7952260312f` 未改，oracle SHA `10142b6229b7e0a711e09cae4c74e42cd2dcf9255c2f4e7a6cc922a57200a16e`。原age/total函式與兩份測試不變。

FullPython278 passed in 4.63s，runner exit0；本slice17案全PASS。Root獨立17案PASS，state-root `/tmp/teacher-degree-root-green-20261003`。完整本地event/build證據 `.local/teacher-prepared-degree-green/`；freshCLIbuild成功0diagnostics。重核12runtime sources SHA全相符，沿既有7bindings，不冒稱freshRoslyn。

Root另准不依STATalias的raw＋技職SQL驗收，777×27欄/實sys.columns序別、技職5964格與8typed CTE全PASS，五表before==after，原兩批TOTAL83298。receipt SHA `76a258ce1445690bed9521d49004a421678faa618170e0ac06e03b306aad05f1`；tracked `isolated-partial-acceptance.json`。

STAT專科／副學士profile比較尚未獲准，技術PASS不等於整張完成。正式reference仍NOT_RUN；尚未commit，下一張不能以本張部分成功直接跳過。

Root已独立唯讀複驗 raw＋tech source expectations、live777×27、catalog序別、8原SQL CTE及五表snapshots，全PASS，確認receipt SHA一致；判PARTIAL_PASS，等待使用者profile決策。Degree view已存在，禁止再跑CREATE或重匯；待答覆只補profile gate與最終closeout。
