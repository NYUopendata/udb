# 四個命令的行為契約

本頁為候選CLI介面，以下命令尚不存在；不能將範例當成已可執行工具。正式實作先鎖定Contracts與BDD。

## 共通

`ulist` 是獨立可執行檔。所有命令接收明示scope／batch，不從工作目錄、檔名或目前日期推定；`--connection-env` 的值是環境變數名稱，不是連線字串。stdout只輸出結構化結果，診斷走stderr；預設不印教師姓名、電話或連線內容。

結果目錄包含 `run-result.json` 與命令產物；資料集輸出都要記錄scope、來源hash、rules/profile/schema版本、程式SHA、開始結束時間、寫入狀態及已完成檢查。`success` 必須在所有必要IO完成後成立。

| Exit code（候選） | 語意 |
|---:|---|
| 0 | 完成且無待修正issue，或確認相同batch已完成 |
| 2 | 處理完成但有拒絕列／品質問題／身份待確認；JSON明示是否已提交 |
| 3 | 結構／參數／參照契約不成立，零資料寫入 |
| 4 | 技術失敗；未提交或已回滾 |
| 5 | 已提交但必要產物尚未完成，可恢復報告；不能重插資料 |
| 6 | batch內容、scope或並行版本衝突，未寫入 |

## import

```text
ulist import --input standard.xlsx --manifest manifest.json
  --mode validate|commit --connection-env ULIST_TEST_CONNECTION
  --result-dir <new-run-directory>
```

- `validate` 可以讀參照資料，但不得取號或寫DB；`commit` 寫已驗證的候選資料、錯誤資料與receipt。
- 僅讀標準12表及sidecar；不支援直接猜原始高教／技專格式。
- 所有列先完成結構、型別、關聯、規則判斷；結果分接受、明訂來源排除、拒絕列或候選品質問題，數量可對帳。明訂排除不是品質錯誤，本身不使exit變2。
- `import-result.xlsx` 具有 Summary、Accepted、Excluded、Rejected、Issues；每表單列表頭，附原始座標、來源列ID、規則ID、原因、處置與已提交鍵。成功沒有錯誤也必須輸出空Issues表。
- 關聯缺失的子列明示ParentRejected，不能被忽略。傳統WRONG表未涵蓋的錯誤保留Excel與ledger。
- 以完整batch為SQL交易邊界。`ACTIVE=N` 不發布；不呼叫 expertise-diff、create-material-view 或 creat-book。
- 重跑同一batch回既有receipt並補產必要產物；內容漂移回Conflict。

## expertise-diff

```text
ulist expertise-diff --current current-scope.json --baseline baseline-scope.json
  --policy expertise-policy-v1.json --mode report|commit
  --include-rejected-teachers --connection-env ULIST_TEST_CONNECTION
  --result-dir <new-run-directory>
```

使用者已指定此功能獨立命令。current與baseline各包含來源、年度、學期、批次、active條件和snapshot／batch ID；不保留硬編碼年份或TRX_DATE門檻。正常教師與錯誤教師分別取資料，不跨來源／期間誤配。預設report；commit只寫可唯一判定且符合政策的QC記錄。

依格式主要業務邏輯B13，無法匯入教師須視新資料、一律列入檢核報表，不因匹配不到前期而省略。正常教師才走下列歷史配對流程；WRONG教師有可追溯持久鍵時建立新資料QC候選，無安全鍵者仍列報表並回待補狀態，不能假稱QC已寫入。`--include-rejected-teachers`為預設啟用的契約，省略選項不代表排除WRONG路徑。

### 配對與結果決策

| 條件 | 分類 | QC處置 |
|---|---|---|
| 身份資料無效 | InvalidIdentity | 不建立QC，列錯誤 |
| 穩定外部ID的跨批次語意已被證明，唯一命中 | Compare | 比較專長 |
| 無穩定ID；核定舊相容鍵（學校／聘任層級／單位／姓名）唯一命中 | CompareWithFallback | 記錄fallback策略，不隱藏匹配依據 |
| 配對0筆 | NewTeacher | 依新教師納入政策建立QC，空歷史不冒稱Changed |
| 配對多筆或單位改名無對照 | Ambiguous | 不自動選一筆／不產多筆QC |
| 唯一配對、兩側均NULL | BothMissing | 品質問題，不冒稱相同有效專長 |
| 唯一配對、一側NULL另一側有值 | AddedValue／RemovedValue | null-safe差異 |
| 唯一配對、非NULL文字相同 | Unchanged | 不建立新的QC |
| 唯一配對、非NULL文字不同 | Changed | 建立QC候選 |
| 既有QC符合冪等身份 | AlreadyReviewed | 不重複插入；原CHECK_STATUS不得重置 |

先判身份狀態，再判配對筆數，再比較值，最後判既有QC；每層唯一命中。空字串、空白、「無」、NULL是否等價由policy逐項列明；預設保留區別，不替使用者裁定業務同義。

產物 `expertise-diff.xlsx` 包含 Summary、Changes、New、Unchanged、Ambiguous、Invalid；帶current／baseline來源鍵及比對理由。commit寫 `QC_TEACHER_EXPERTISE` 與ledger同交易；新的CHECK_STATUS=N／ACTIVE=Y。超過HIS_EXPERTISE儲存長度時拒絕該寫入計畫，不截字。

## create-material-view

```text
ulist create-material-view --scope scope.json --mode preview|commit
  --connection-env ULIST_TEST_CONNECTION --result-dir <new-run-directory>
```

遷移 `FrmTeacherQuery`，目標為填入 `SYS_RPT_TEACHER_QUERY`，不是建立SQL View。scope明示來源、年度、學期、批次、候選／已發布狀態；不能把舊碼註解掉的ACTIVE條件當契約。

TeacherMaterialService分別投影系、院、行政教師，保留來源路徑及單位身份；將Full/Part映成專任／兼任、保留POSITION、職級序、學系ISCED及前四碼。所有dictionary查找須可對帳，找不到職級不得因inner filter消失。合法多重聘任保留，重複join擴張拒絕或依明示identity去重。

preview產 `material-preview.xlsx` 與預期列／scope摘要，零寫入。commit以單一交易替換該scope的既有投影並保存receipt；若scope無預期資料，預設停止，不把意外空結果當成刪空授權。需清空的操作另以明示選項與預覽計畫支持。

新資料預設CHECK_STATUS=N／ACTIVE=N；此命令不等同發布。若替換會影響已發布或已人工檢核列，預設Conflict，另設受控遷移策略，不任意重設人工狀態。新連線驗證28欄投影及範圍外摘要，重跑結果不增加列數。

## creat-book

```text
ulist creat-book --scope scope.json --layout book-layout-v1.json
  --universities-per-file 10 --connection-env ULIST_TEST_CONNECTION
  --output-dir <new-book-directory>
```

名稱保留 `creat-book`。遷移 `FrmQueryBookByGemBox.cs`＋`ExportDoc.cs`；讀DB不寫DB。scope明示期間、批次及active條件，必要時指定學校範圍。出版名單與查詢資料實體化是兩種不同read model，不以後者替代前者。

- BookModel明示校序、名稱、校區／地址／聯絡、沿革與創校年月、簡史、行政主管、院系學制／主管、其他單位主管、代理標示。
- 預設每10校一DOCX，沿用範圍檔名與章節規則；以跨平台Path處理輸出路徑。0校回明確EmptyScope，不能成功卻沒有產物；1／10／11校與尾批都有案例。
- 排序須有穩定tie-breaker；ROWID不連續時檔名與manifest都列實際校序，不能假設是資料庫identity順序。
- `book-manifest.json` 列每檔包含學校、scope、來源snapshot、字型與renderer版本、章節計數、成功／失敗。先在暫存目錄完整產製，再發布新目錄；失敗不留下貌似完整的輸出集合。
- GemBox授權由外部設定載入；PMingLiU及中文字型可用性需實測。缺字、license限制、例外或截頁不能回成功。若使用替代字型，必須另核定版面baseline。
- 驗證DOCX內容／OOXML結構與實際渲染頁面；不以二進位相同作要求。PDF可作驗收視覺產物，正式命令以DOCX為必要輸出。

## 禁止隱含耦合

不提供會自動接著發布／改舊批次／寄信的隱含流程。未來若有批次腳本串命令，每步使用前一步receipt和明確scope，遇到待確認／技術失敗即依執行計畫停在對應邊界；不能忽略exit=2/5。
