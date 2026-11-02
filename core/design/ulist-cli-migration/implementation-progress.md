# 實作進度

使用者目標為完成整體遷移，並以功能與邏輯等價為主。以下是實作證據，沒有取代原本四命令與端到端驗收範圍。

## I1：WI01基礎與部分WI04純規則，已完成

- [獨立solution與操作說明](../../../src/ulist-cli/README.md)：SDK 10.0.402、鎖定套件、獨立verify／publish。
- 17個不可變class primitive及FieldResult；型別相等不包含來源座標，原文與品質問題保留。
- 五個純規則：系主管、院主管、年限／學分0、年限錯誤呈現資格、代理姓名。
- 四命令只有入口，尚未執行匯入、比較、投影或書冊；非help回NotImplemented／exit4。
- [證據摘要](evidence/implementation-foundation.json)：160個測試通過；13份legacy純類別在test-only oracle直接編譯執行；年限規則有效RED→GREEN。

重現：在repository根目錄執行`src/ulist-cli/scripts/verify.sh`。不會連線DB或讀真實教師資料。第一批來源／測試詳見新CLI README。期望值為程式行為或使用者已確認例外，沒有套用矛盾的Shared舊測試期待。

## I2：來源清洗與CLI唯讀校區比對，已完成本批邊界

- [Python轉換器](../../../tools/ulist-normalize/README.md)：114高教／技專兩個明示profile、12張標準表、manifest／provenance、原文與格式追溯、錯誤Excel、來源hash及非循環批次fingerprint。
- 使用者指定整格NULL清洗為`-`；不轉0、不截字，數值合法性仍留CLI判斷。13份原始檔共534格替換；107,074來源列含39標題／說明列，107,032列輸出、3列表示錯誤。獨立回放逐格核對2,441,092格及所有來源座標／守恆，原檔hash未變。
- [校區補值](campus-enrichment.md)依最新指示只放CLI。QueryService一個參數化SELECT讀最新公開SECOND，Lookup建字典一次，SchoolMustHaveSingleDeliveryCampus.Apply確保每校一Y其餘N。缺Y或多Y整校待處理，原文與舊鍵保留。
- `import --compare-campuses-only`已可讀標準Excel並產生受限權限JSON比較報告；不寫DB、不改原Excel。完整import及錯誤Excel整合仍未完成。
- 正式庫僅唯讀schema／基準；查得最新114學期1 SECOND、149校、231筆校區。三表49欄metadata含三個IDENTITY，據此建立[容器DDL](../../../docker/ulist-import-mssql/campus-schema.sql)。沒有正式DB寫入或功能驗收。
- 容器使用獨立資料庫及唯讀查詢帳號，驗證7筆固定情境與完整235筆校區。最新規則後147校通過；2校5列缺乏可確認Y。226列精確補值、4列由同校唯一Y推導N；逐筆獨立比對通過，容器測畢移除。
- 測試：Python18通過；.NET178通過、0失敗0跳過，xUnit2.9.3＋NSubstitute6.2.0已實際使用。175前的測試數及9筆待處理屬單校唯一Y規則之前，不作最後結論。
- [本批證據](evidence/implementation-normalization-campus.json)只存摘要及hash，不含教師原文、校區列或憑證。全量產物保留在受限暫存目錄，未加入Git。

## I3：前後空白、最新年度SECOND及核定跳過

- 前一commit為`1d889e774`。Python清洗版本升為trim-whitespace-null-to-dash-v2，375格去前後空白、534格NULL→「-」，共909格；原始值與分步紀錄保留。全量13檔、107,074列及2,441,092格獨立回放通過，3列原有表示錯誤仍保留。
- 校區QueryService先找最新年度，再篩SECOND；最新年度只有FIRST時明確回報缺基準，不回退前一年。容器先驗證舊行為RED再修正GREEN。
- 空大校區已匹配Y。使用者核定元培4筆校區跳過自動補值，CLI明示skip scope並保留全部來源列與原因，不擴張到該校其他資料。
- 最新容器結果：148校231列通過唯一Y規則；元培1校4列SkippedDataIssue；未核定Unresolved為0。全部資料庫驗收仍只在容器，未變更正式庫。
- Python20測試、.NET179測試、Release build／publish及容器全量比對通過。最新證據：[implementation-trim-latest-year.json](evidence/implementation-trim-latest-year.json)。I2證據保留為歷史基準，不作最新行為結論。

## I4：完整目標schema與交易配號

- 前一commit為`3b7202f0f`。正式庫唯讀取得19目標表＋7參照表、415欄、20個IDENTITY及PK／unique；26表沒有CHECK／FK／trigger。產生可重現的容器DDL並回讀比對，教師表歷史column_id缺號明示排除，保留有序欄名及其餘擷取屬性。
- 查明IPEntities.GetsysKey使用SYS_SEQ計數表，Int32遞增後轉12碼大寫十六進位。新SqlReportKeyAllocator參與呼叫端交易，UPDLOCK／HOLDLOCK避免並行重號；不讀或使用正式配號值，不自建缺少的計數列。
- 11項獨立xUnit容器測試通過：格式、並行800鍵、資料與計數共同回滾、容量、空批／負數／缺列／跨連線交易，以及SqlBulkCopy精度與專長長度。配號實作前5項失敗、3項精度探測通過；完成後補長度及連線邊界，11項全通過。
- 真實numeric(18,0)批次寫入1.25→1、1.50→2、-1.50→-2；教師450字／查詢250字可完整保存，超長明確拒絕。未將格式文件的小數規格覆蓋現行DB；後續匯入結果須揭露儲存精度變化。
- [本批證據](evidence/implementation-schema-key-allocation.json)及[容器重現步驟](../../../docker/ulist-import-mssql/README.md)。只完成schema與配號底層，未完成字典、ledger、全表匯入或其餘命令，整體目標仍active。

## I5：全表package接收與來源關聯回放

- 前一commit為`4dda66c2f`。完成.NET串流12表reader、內嵌既有契約、manifest／四產物hash、來源座標及disposition守恆、跨語言semantic hash與fingerprint核對；不把十進位缺值`-`轉0。
- 建立來源隔離的學校、衍生學院、學系、學制及三路教師關聯。原先暫以重複父ID為拒絕，對照原碼與legacy實跑後撤回：父物件依首筆建立、每筆來源仍保留參照；不將此去重套用到教師。兩個有效RED→GREEN固定此行為。
- 29項新測試含20項package及9項關聯；暫時注入教師ID去重後3項測試失敗，還原後全部通過。缺產物分類另有有效RED→GREEN。最終208項一般測試、Release build／publish通過。
- 全量讀107,074來源紀錄、107,032標準列、2,441,092格，與Python hash／fingerprint一致；3筆前處理拒絕仍在Origins。以未修改的legacy模型關聯方法核對每筆父參照：706學院，106,310列關聯成立、722列缺父資料，5筆重用父參照；58筆舊教師ID去重拒絕為使用者已確認例外。
- [本批證據](evidence/implementation-package-relations.json)及[重現命令](../../../src/ulist-cli/README.md)。新增LegacyOracle引用只存在測試，未將legacy編進產品；原始資料沒有加入Git。本批沒有DB操作，不重跑未變更的SQL容器測試。
- 這是輸入與關聯接線，不是完整import驗收。欄位型別／品質規則、字典、WRONG映射、ledger、結果Excel及單一交易仍待串接。

## 下一個完整功能邊界

1. WI03／WI04：schema、配號、全表reader及來源關聯已完成；繼續字典、typed欄位與業務規則、批次ledger、Application匯入協調、錯誤結果Excel及容器單一交易驗收。公函補值結果需接入同一批次候選列，不能另查每筆。
2. 處理3筆來源表示錯誤，並將元培已核定跳過範圍納入最終結果守恆；保留在結果集，不虛構有效資料或漏列。
3. WI05：全量、重送／替換、故障回滾、報告恢復，關閉相依QA發現。
4. WI06～WI08：差異、查詢資料、書冊逐一接線，保持四命令獨立。
5. WI09：完整原始回放、逐值DB對帳、書冊渲染、兩套CLI獨立建置及交付。

## 目前不可宣稱已完成的項目

完整匯入與錯誤Excel、19表交易／重送、其他三命令、書冊、所有primitive／規則及全部QA關閉。最新庫114 SECOND與測試來源114 FIRST的校區比對驗證的是指定最新基準的機制，不冒稱此組資料是跨年度驗收。整體目標維持active。
