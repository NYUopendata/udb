# 校17第二agent review

請對本批JSON mapping→共用Python→CLI provenance→隔離SQL驗收作code review，先列findings並排序，核對回歸、stage邊界、來源/新檔保護及離線證據。

範圍：三raw與四flat共7profiles；原1195保留，兩精確問題列隔離留完整報告。legacy與SQLwriter未改。精確stage檔案由`git diff --cached --name-only`列出，僅限校17/common normalizer必要擴充、schemas/tests/acceptance/docs及本review。

已完成：build、5project .NET2977 PASS+1既有skip、Python557 PASS、Roslyn46/7/660 errors[]、root獨立XML oracle、21成功SQL批次+7完整rollback/retry、最終新DLL7JSON且DB全state不變。新增feature assertion RED各別保留；完整證據封存於校17flatten-evidence。

請特別確認：

1. 共用normalizer沒有校17名稱分支，未改其他既有mapping行為。
2. 不從新formula計算覆寫資料；shared formula須同sheet anchor/ref/同列算式及cache target2dp一致。
3. 原件、既有artifact、symlink與競態exclusive create保持原值。
4. projection manifest不容錯走舊raw/fallback，實際9欄/outputcount/originalrow/config驗證。
5. SQL無正式連線或reset/reseed，最後container停止保留data；仍有正式schema/reference未驗限制。
6. Python盤點4共用JSON、2專用轉換、12byte-copy，不誤報全部已flatten。
