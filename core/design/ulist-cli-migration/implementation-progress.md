# 實作進度

使用者目標為完成整體遷移，並以功能與邏輯等價為主。以下是實作證據，沒有取代原本四命令與端到端驗收範圍。

## I1：WI01基礎與部分WI04純規則，已完成

- [獨立solution與操作說明](../../../src/ulist-cli/README.md)：SDK 10.0.402、鎖定套件、獨立verify／publish。
- 17個不可變class primitive及FieldResult；型別相等不包含來源座標，原文與品質問題保留。
- 五個純規則：系主管、院主管、年限／學分0、年限錯誤呈現資格、代理姓名。
- 四命令只有入口，尚未執行匯入、比較、投影或書冊；非help回NotImplemented／exit4。
- [證據摘要](evidence/implementation-foundation.json)：160個測試通過；13份legacy純類別在test-only oracle直接編譯執行；年限規則有效RED→GREEN。

重現：在repository根目錄執行`src/ulist-cli/scripts/verify.sh`。不會連線DB或讀真實教師資料。第一批來源／測試詳見新CLI README。期望值為程式行為或使用者已確認例外，沒有套用矛盾的Shared舊測試期待。

## 下一個完整功能邊界

1. WI00／WI02：固定raw header profiles及manifest／provenance；BatchId獨立於workbook內嵌值，語意hash演算法避免循環；逐列SourceRowId不去重。實作Python轉換並重讀標準檔核對守恆。
2. WI03／WI04：依已有19表封存與SSDL核對identity／precision及配號，建立隔離測試庫；兩來源各一校完整匯入＋錯誤Excel＋單一交易。
3. WI05：全量、重送／替換、故障回滾、報告恢復，具體關閉相關QA發現。
4. WI06～WI08：差異、查詢資料、書冊逐一接線，保持四命令獨立。
5. WI09：完整原始回放、逐值DB對帳、書冊渲染、兩套CLI獨立建置及交付。

## 目前不可宣稱已完成的項目

完整profile／sidecar契約、Python converter、新SQL adapters與Docker schema、四命令業務、全部具名規則與primitive、完整QA缺口關閉、原始資料回放及書冊驗收。舊.NET Framework執行環境與.NET 10的所有差異也尚未驗證。目標維持active，不因本批測試通過而標完整遷移完成。
