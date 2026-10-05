# 研5學校對照：現行規則核對

日期：2026-10-05。唯讀檢查；沒有正式DB連線、沒有變更共用服務，D01仍待使用者決定。

## 現行統一規則

`src/cli/docs/contracts/shared-university-lookup.contract.yaml:7` 明訂使用者核准統一current-school selection；第23–26行指出刻意取代舊first-row語意，不自動增歷史旁路。`DapperUniversityQueryService.cs:7–33` 的研4同樣使用方法如下：

- key來自 `SYS_B_UNIVERSITY.UNIVERSITY_KEY`，不是直接取SBRD key。
- 學校代碼以四碼字串匹配，master `ACTIVE='Y'` 且 `IS_OLD` 為null或非Y。
- `OPENDATA_B_SBRD_UNIVERSITY_MTL` 只提供狀態資格：原始master code匹配 `STAT_UNIVERSITY_ID`，去頭尾空白及轉大寫後狀態為CURRENT。
- DISTINCT消除相同key/name重複；仍有多個不同候選時QuerySingleOrDefault丟錯，不任選第一筆。
- 校務評鑑 `GetUniversityKeyByNormalizedId` 是既有另行核准例外（沒有CURRENT），不代表研5可任選較寬鬆方法。

研究worktree與main worktree的此服務SQL一致。研4 `IntellectualPropertyCommand.cs:50` 組合此服務，`IntellectualPropertyStages.cs:81–83` 透過共用UniversityCode後呼叫GetUniversityKey。英數代碼1R03保留，不強制數值化。

## 與研5舊程式差異

`ImportExcel/Public.cs:53–57` 無條件SELECT SYS_B_UNIVERSITY；`FrmSirdTeacherResearchSponsor.cs:157–171` 按原碼匹配並取第一列，沒有active/non-old/current條件，也沒有ORDER BY。無資料寫「-」。因此不能斷言舊SQL穩定選哪個重複key。

統一服務是「所有新CLI共用一個查詢邊界」；統一語意是「在該邊界採current/non-old政策」。現行契約同時規範兩者。保留服務名稱卻新增legacy旁路並不自動符合已核准統一政策；本次不新增方法。

## 兩份來源與現存正式參照快照

找到main worktree保存的正式來源快照，而非模擬fixture：

- `/home/cys/core/projects/udb/src/cli/.local/student-current-school-20261002/snapshot.json`，capturedAt=`2026-10-02T00:39:25.894165+00:00`、referenceMode=real、206 master/196 state，SHA256=`c911e542e6ced02b0548a2b7c6ec82bad776d0d190bfe79c54601526bbf4ffd8`。
- 同目錄 `university-lookup-snapshot.json` 是查詢欄位投影，SHA256=`663c20bc0c8f17ccb567bc3cad497e67bd462631c093bedf29d51a4e26c3992c`。
- 已獨立decode完整snapshot的SQL literal／hex rows。state投影逐列一致；master投影將部分ACTIVE／IS_OLD非Y空值正規為N，因此不是原始欄位byte parity；學校ID/key/name及「ACTIVE是否為Y／IS_OLD是否為Y」查詢資格206列皆一致，不把此投影說成原始無轉換備份。
- Provenance治理：main的 `src/cli/docs/student/report-migration/unified-university-lookup-2026-10-02.yaml`；此為既有2026-10-02快照，不是本次正式即時查詢，也不是研5正式全流程驗收。

研5來源高教67校、技專58校，共125個不同代碼。依該快照及現行SQL資格，有124校唯一合格key；差異如下：

| 代碼／學校 | 來源列／展開列 | 舊候選 | 現行規則 |
| --- | --- | --- | --- |
| 1195 馬偕學校財團法人馬偕醫學院 | 高教55／495 | key 0000000BA6D2，active=Y、old=N | state=Reorganized，不符合CURRENT，查無結果；若維持本表原missing處理會寫「-」。 |
| 0007 國立陽明交通大學 | 高教1150／10350 | 兩master：0000000A4983(old=Y)、00001820B2E6(old=N) | 唯一選00001820B2E6；不能斷言舊無排序查詢必选另一key。 |
| 1036 健行學校財團法人健行科技大學 | 技專6／54 | 0000000D0E24(清雲，inactive/old)、0000000D4799(健行，active/nonold) | 唯一選0000000D4799；state「Current 」經trim合格。 |

其餘122校各有一個合格候選。125校均存在master；不是缺失reference檔案造成1195漏seed。高教1R03也是合法四碼英數代碼，現行規則有合格key。

以上僅能判定2026-10-02快照的差異；無法推論2026-10-05正式DB是否變更。模擬資料不得用來推翻1195的真實快照差異，也不得把所有來源一律seed CURRENT後宣稱正式相容。

## 待決

現行current/non-old規則已有共用核准依據，不推薦增加legacy旁路。研5需裁定1195這55筆計畫的業務處置：建議整批明示失敗且零寫入，待合法參照／來源決策解決後重跑；若需歷史學校例外，必須另行核准範圍、key權威與驗收規則，不自行建立fallback。舊流程「-」只是差異說明，不是本次已核准處置，更不能略過55筆後宣稱完整驗收。

未決前Contract不鎖版；不擴充服務、不略過列、不補造正式key。D02警告政策與D03離線設定核准不代表此缺校策略已核准。
