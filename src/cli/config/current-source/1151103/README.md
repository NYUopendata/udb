# 115年度第一次來源：共用轉置設定

使用既有 `src/cli/tools/excel/normalize_excel.py`，由本目錄的 JSON 設定選欄、排序、來源文字別名與缺欄留空。原始 Excel → 共用 Python → 標準 Excel、manifest、validation-report → 既有 CLI 命令。

數值預設、負值規則、參照查詢、分組加總與資料庫寫入屬於 CLI。來源缺欄以 `missingColumns` 說明，不由 Python 補數字0。`NULL` 文字清理及來源別名須逐欄明定。

共48張設定（高教33、技專15），本機共用轉置與CLI計畫驗收48/48通過，另14張既有流程回歸通過；正式資料未重匯。`catalog.json` 記錄原件檔名、工作表、mapping-id、CLI 與業務選項。資料原件、原列及本機驗收證據不存入repository。

共用轉置範例：

```sh
python3 src/cli/tools/excel/normalize_excel.py \
  --source "$original_workbook" \
  --config src/cli/config/current-source/1151103/HE-S22.json \
  --mapping-id student-internship-institution-current-details \
  --out "$normalization_output"
```

CLI 的 `--file` 指向 manifest.outputPath，`--sheet` 使用 manifest.outputSheet；有支援 manifest/config 參數的命令須使用本次對應檔案。`--target json` 只產生匯入計畫，成功不代表已寫入資料庫。

歷史 `prepare_*`、`*_current.py` 與「格式轉接.xlsx」保留作舊批次追溯；本批次重跑入口使用原件與共用工具，不再依賴那些中介檔。

|代號|來源工作表|設定|
|---|---|---|
|TV-17|校1-1|[TV-17.json](TV-17.json)|
|TV-18|校2|[TV-18.json](TV-18.json)|
|TV-19|校3(剔30+)|[TV-19.json](TV-19.json)|
|TV-21|(X)校10_表7-5|[TV-21.json](TV-21.json)|
|TV-23|校13|[TV-23.json](TV-23.json)|
|TV-24|校14|[TV-24.json](TV-24.json)|
|TV-25|校15|[TV-25.json](TV-25.json)|
|TV-27|教7|[TV-27.json](TV-27.json)|
|TV-29|教13|[TV-29.json](TV-29.json)|
|TV-30|研1|[TV-30.json](TV-30.json)|
|TV-31|研3|[TV-31.json](TV-31.json)|
|TV-32|研4|[TV-32.json](TV-32.json)|
|TV-33|研5|[TV-33.json](TV-33.json)|
|TV-34|研6|[TV-34.json](TV-34.json)|
|TV-35|研7|[TV-35.json](TV-35.json)|
|HE-R01|11503_研9|[HE-R01.json](HE-R01.json)|
|HE-R02|11503_研12|[HE-R02.json](HE-R02.json)|
|HE-R03|11503_研13|[HE-R03.json](HE-R03.json)|
|HE-R04|11503_研4|[HE-R04.json](HE-R04.json)|
|HE-R05|11503_研22|[HE-R05.json](HE-R05.json)|
|HE-R06|11503_研23|[HE-R06.json](HE-R06.json)|
|HE-S01|(X)學20-1(含停辦)|[HE-S01.json](HE-S01.json)|
|HE-S02|學20-2(含停辦)|[HE-S02.json](HE-S02.json)|
|HE-S03|學20-3|[HE-S03.json](HE-S03.json)|
|HE-S10|學26|[HE-S10.json](HE-S10.json)|
|HE-S11|學8(上下)|[HE-S11.json](HE-S11.json)|
|HE-S12|學9(上下)|[HE-S12.json](HE-S12.json)|
|HE-S13|學6(上下)|[HE-S13.json](HE-S13.json)|
|HE-S14|研8|[HE-S14.json](HE-S14.json)|
|HE-S17|學19|[HE-S17.json](HE-S17.json)|
|HE-S19|(X)校21|[HE-S19.json](HE-S19.json)|
|HE-S20|(X)校22|[HE-S20.json](HE-S20.json)|
|HE-S21|(X)學10|[HE-S21.json](HE-S21.json)|
|HE-S22|(X)學10-2|[HE-S22.json](HE-S22.json)|
|HE-T01|教1|[HE-T01.json](HE-T01.json)|
|HE-T02|教3|[HE-T02.json](HE-T02.json)|
|HE-T03|(X)職3(上)|[HE-T03.json](HE-T03.json)|
|HE-T05|教7(上)|[HE-T05.json](HE-T05.json)|
|HE-T06|教10(下上)|[HE-T06.json](HE-T06.json)|
|HE-T07|教11(下上)|[HE-T07.json](HE-T07.json)|
|HE-T08|教12(下上)|[HE-T08.json](HE-T08.json)|
|HE-C01|校24|[HE-C01.json](HE-C01.json)|
|HE-C02|校14(上下)|[HE-C02.json](HE-C02.json)|
|HE-C03|校15|[HE-C03.json](HE-C03.json)|
|HE-C05|校10-2|[HE-C05.json](HE-C05.json)|
|HE-C07|校25|[HE-C07.json](HE-C07.json)|
|HE-C08|校26|[HE-C08.json](HE-C08.json)|
|HE-C09|校11|[HE-C09.json](HE-C09.json)|

## 教8-1年度新表（2026-11-04）

新增 [HE-T04.json](HE-T04.json) 與 [TV-28.json](TV-28.json)，由原件直接使用共用 Python 輸出相同五欄。設定總數為50；前述48張驗收數字保留為原批次歷史紀錄。

新命令 `teacher-professional-counselor import --source hedb|tvedb --file --manifest --config --target json|mssql`；JSON 預覽另需 `--output`。資料寫入 `SIRD_PROFESSIONAL_COUNSELOR`，全年期間為0，兼任來源已是折抵人數，不再除以576。舊教8保留歷史用途。契約見 [教8-1](../../../docs/contracts/teacher-professional-counselor.contract.yaml)。

正式高教68校、技專72校逐校比對資料表與新View一致；高教3格NULL依核定政策補0留警告。兩來源重跑0新增、配號未增加。新CLI及驗證程式尚未正式打包發版。
