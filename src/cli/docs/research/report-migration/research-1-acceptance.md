# 研1 隔離來源驗收

判定：離線 simulated-reference PASS；正式 reference／正式 identity metadata 為 NOT_RUN／NOT_VERIFIED。Root 最終 review PASS_WITH_DISCLOSED_LIMITS；實作 commit `e8ceb3f7453be605b832f9e363533f671a05bc6b`（未 push），worklog／handoff 已透過 coding shared lineage 渲染。

驗收器：`src/cli/tools/acceptance/research_industry_acceptance.py`。Excel 正規化仍使用 `src/cli/tools/excel/normalize_excel.py`，兩者不互相 import。驗收器從原檔重新計算 expected，不採 CLI 值當 expected。

| 來源 | 原始列 | 每輪 target 列 | 兩輪 SEQ_RPT |
| --- | ---: | ---: | --- |
| 高教 113 第二次 | 85 | 1,020 | 0 → 1,020 → 2,040 |
| 高教 113 第三次 | 85 | 1,020 | 2,040 → 3,060 → 4,080 |
| 技專 113 第三次 | 74 | 888 | 4,080 → 4,968 → 5,856 |

三來源各 16 欄逐格正規化一致、原檔 SHA 前後一致，來源無公式／首 physical-blank 前無 text-only-blank。未宣稱其他 formula／blank 型態通用等價。JSON 全 15 欄、SQL 全 15 欄 ordered values 及十二桶 sums 通過；T/N 是獨立總經費欄，不強制其他桶加總等於 T/N。每輪全部既有列（包括 sentinel）均未改動。

Final review 修正 oracle 的空 inlineStr 邊界：`value=None` 不足以判定 physical blank，還須 datatype=n；text cell 的空值 fail-closed。Regression Red 1 failed／23 controls，修正後全 Python 245 passed（`/tmp/research-1-inline-blank-fullgreen`）。三原檔補查所有 cell datatype：兩高教檔各 s=356、n=1,020；技專 s=1,200（皆含 header），空 text cell／ambiguous row／formula 均為 0。重新讀原檔推導 expected 完全相同，無需 reset 或重跑已驗庫。追加收據 `source-cell-type-audit.json`。

真實 CHECK constraint 令 BulkInsert 在 Commit 失敗，成功階段止於 PrepareWrite；既有 5,857 列全部保持、SEQ_RPT 仍 5,856。移除 constraint 後同份高教第二次 retry 成功，新增 1,020 列，SEQ_RPT 6,876；最終 target 6,877 列（含 sentinel）。Identity gap 允許，不由 business key 反算。

## 隔離庫與 schema

- Container：`udb-acceptance-research-20261003`，`127.0.0.1:14346`；DB `IPWEB_RESEARCH_20261003`。
- Chinese_Taiwan_Stroke_CI_AS、codepage 950；實查 15 欄順序／型別／長度／nullable、RPT_SEQ IDENTITY(101,3)。正式 identity 未推定。
- 149 個 source school code 與 shared current/non-old 規則唯一對應 simulated `UT-` key。Public／Reg 是 fixture 值，不代表正式分類。
- 每個 CLI 子程序顯式覆写專屬 connection env；先驗 Docker loopback binding 與 DB_NAME，沒有正式 DB 連線。

## 收據

專屬 `.local/research-1-acceptance/`：`bootstrap/bootstrap-summary.json`、`schema-receipt.json`、`replay/receipt.json`、各 profile JSON／rows／summary。來源資料產物留在 ignored local，不納入 commit。Operations 收據在 `src/cli/.local/udb-acceptance-research-20261003/result.json`。無執行 reset SQL，無刪除或停止既有容器。

## 長期執行介面

`render-bundle` 必填 contract、output、endpoint、database、period、identity-seed、identity-increment。輸出路徑必須全新；只產生 schema／simulated seed，不建 container。生成 SQL／hash 先 review，再使用 core operations 建庫。

`verify-replay` 必填 bundle、normalized（每 profile 子目錄）、output、endpoint、database、identity-seed、identity-increment、container、settings、cli DLL。明示 isolated loopback／IPWEB database，輸出全新路徑；若 sentinel 已存在拒絕，不自動 reset。會寫入所指定驗收 target、建立並移除 rollback CHECK constraint，保留成功匯入資料供 review；不可指向正式 DB。
