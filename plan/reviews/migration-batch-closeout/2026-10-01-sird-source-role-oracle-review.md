# SIRD source family：獨立 acceptance oracle review

日期：2026-10-02。範圍：sird-source/verify-acceptance.py、capture-db.py、source-manifests.json、before-text-loss-facts.json 與六個 Python adversarial tests。只讀 code／evidence，未修改 runtime、未執行寫入 harness／DB mutation。

## Verdict

**Oracle gate PASS。** 下列三項初次 P2 已修正並獨立覆核關閉。13 adversarial tests、三 profile 唯讀完整 oracle 均通過；沒有未解決的 oracle blocker。這不是本批 final closeout，actual negative／完整 staged handoff 尚須另行 review。

## 初次 findings（已全部 resolved）

1. **P2 — lookup TOP 1 空 key 行為與 SQL 不等價。** verify-acceptance.py:79 的 lookup_system 先濾掉 blank SYSTEM_DET_KEY 再取第一筆；實際 SQL 先 ORDER BY／TOP 1，該筆 key 空白則 name fallback。獨立反例：code 命中空 key 與 B，name 命中 A；oracle 回 B，runtime 應回 A。需先按原 key 排序選第一筆，再檢查 key／fallback；name lookup 亦不應先濾空 key。補 unsorted candidates／blank-first／missing-name controls，master TOP 1 ORDER 也應由 oracle 明確實作，不能依 snapshot 偶然排序。
2. **P2 — College before 例外未鎖定 frozen 已知 loss。** verify-acceptance.py:211 直接將 run-dir codepage-snapshot mapping 轉為任意文字置換，未核對 snapshot collation／codepage，亦未比對 canonical 已知三欄、各 original→encoded 與 2／33／7 cell counts。擴大 mapping 可使本來不允許的 before DB text corruption被誤認歷史例外。需以 canonical before-text-loss-facts 精確限定欄位／原文／結果／次數，核對 CP950／collation 和 snapshot 完整性；新增 unexpected mapping、wrong codepage／count drift guards。After 必須完全不使用此例外。
3. **P2 — source identity 未連回 repository pins。** verify-acceptance.py:183 選工作目錄 manifests，literal_rows 只重算該 manifest 自述 hashes；未核對 canonical source-manifests.json。替換 source 與 local manifest hashes 可失去本批 canonical source 約束。需固定六 config 的原／normalized SHA、sheet／range／headers／transform／checksum identity；portable path 可以不同，不可任意改來源 identity。補來源／sheet／range／hash drift 反例。

初次 review 曾暫不通過 oracle gate；下方 focused 重審已關閉三項 findings。本 findings 不否定 runtime architecture gate，也不宣稱初次實際資料錯誤。

## 已確認正確的能力

- 獨立 OpenXML lexical raw／normalized matrix，比較保留原文字；whole before／after writePlan metadata＋ordered rows exact，College after 僅三個 name 欄 NFKC。沒有 global `?` ban，合法 source 問號與非來源 replacement 分開判斷。
- Cooperation decimal 先 truncate 後上界驗證，原四種 target/source-major 次序、零值及 College 同列男女 fields 均獨立展開。現有來源的 school、system、master 依 actual reference snapshot 建期望，不從 runtime model 當 business oracle。
- validate_db_row 要求 exact SQL column set（含 TRX_DATE），逐欄比值，不容缺 nullable 欄、measure swap、extra replacement 欄；business hex keys、MAX RPT_SEQ 索引、SEQ 值與全 ordered DB rows 驗證。TRX_DATE 目前只核格式，精確固定時鐘值由既有 unit controls 承接。
- canonical SQL DDL 對 actual sys.columns exact type、nullable、byte length、precision／scale／順序，再對 DataTable／model CLR/nullability 與文字 maxLength；varchar／nvarchar 不會因 logical capacity 相同而混同。
- capture-db.py 只 SELECT，table allowlist、database／phase identifier guard、SQLCMDPASSWORD environment、sqlcmd -b，未印 credentials；complete exports INCLUDE_NULL_VALUES 並 ORDER BY RPT_SEQ。沒有 importer／DB mutation 能力。

獨立重跑六個 adversarial tests：6／6 PASS，涵蓋限定 NFKC、合法問號／replacement、truncate 邊界、nullable omission、男女交換、Unicode SQL type drift。上列三個新缺口尚不在原六 tests 內。主 agent 報告 CLI957／Python102／build0 warnings/errors；College two-round replay／actual negative 尚進行，本 review 未重播 DB 或升格 formal reference，正式 reference 仍 NOT_RUN。

## 同日 focused 重審：三項 P2 resolved

1. lookup_system 先按 SYSTEM_DET_KEY 排序取第一筆，再判 blank key／name fallback；name blank-first 不越過到後列。Master 同樣明示按 RPT_MST_KEY 排序。新增 code blank-first fallback、unsorted rows、missing／blank-name、master sorted controls，原獨立反例已正確回 A。
2. legacy_text_policy 對 canonical before-text-loss-facts 的 exact collation／CP950 header、全部原文→encoded mapping、mapping 無重複作 assertion；SQL expected 的例外 key 改成 `(column, original)`，不會套用其他 name 欄。validate_legacy_counts 逐例外核 source occurrence count，再核 DepartmentName 2／Chinese 33／English 7（42 cell）；After 不使用 legacy conversion。新增 extra mapping／wrong CP／duplicate、跨欄不誤轉及 count drift tests，皆通過。
3. local manifest field set 與 canonical pins exact，只排除可搬移 sourcePath／outputPath 與 generatedUtc；其餘 hash、sheet、range、headers、transforms、checksum 全核對，selected config 只能一份。新增 hash／sheet／range／header／transform／checksum drift 與 portable paths positive controls。

獨立執行 `python3 -m unittest discover -s src/cli/tests/python -p test_sird_source_acceptance_oracle.py -v`：**13／13 PASS**。再依保留 `/tmp/student-sird-source-role-20261001` 唯讀 exports，各跑三 kind 完整 oracle，皆 exit 0：

| Profile | Before rows | Two-run rows | Schema columns | source／whole plan／DB all fields／schema |
| --- | ---: | ---: | ---: | --- |
| Participation | 3436 | 6872 | 19 | PASS |
| Cooperation | 8824 | 17648 | 14 | PASS |
| College | 9101 | 18202 | 19 | PASS |

College after source-derived name changes：DepartmentName 4、ChineseDegree 33、EnglishDegree 7；其中 DepartmentName 四項 NFKC changes 與 before DB 實際 loss 兩 cell 是不同觀察，不可混寫。所有其餘 target fields 仍 exact。未重置 DB、未執行 importer／negative mutation 或修改 runtime；正式 reference 仍 NOT_RUN。Actual negative joint rollback、缺 reference fail-stop／restore、live DB 最終狀態與 staged bytes 的 final review 待主 agent handoff。
