# API回應解析（W07a）

依固定Python 096546cfc及offline-equivalence契約解析原始UTF-8 JSON，輸出Domain分類／備註；純函式不呼叫HTTP、不寫SQL、不計費。原始回應與usage的先保存、請求建構、重試及派工由後續整合驗證，不以解析通過代替。

- choice驗答案數量及識別、選項完整不重複、機率與confidence有限且0..1、總和容差0.01；依Python只投影選中機率。拒答保留refusal/REVIEW。
- predicate先驗全部識別／順序，再驗各獨立機率；不限制總和。threshold拒絕bool且大於0.5、不超過1。部分拒答維持ok並標人工複核。
- Responses只接受completed envelope與message、唯一output_text；refusal保留。備註嚴格四欄，兩個布林不得由數字轉換，引文嚴格兩欄並驗連續原文。
- AI生成備註1至75個Unicode碼點且禁止表情符號，人工規則不變。接受文字、數字及一般標點；拒絕圖像／修飾符號、emoji組合控制碼與表情標點。非BMP漢字不因UTF-16長度被拒絕。不截斷或自動刪符號。
- 無效UTF-8、截斷JSON、封包形狀錯誤回傳固定診斷，不附原始內容或inner exception。解析不捏造usage／費用；既有RemarkResult語意欄位不是ATTEMPT計費資料。

111個wire/threshold案例直接使用原始oracle，其中107個維持Python預期、4個依使用者新備註規則驗刻意差異；另驗封包缺漏／未完成／多文字、型別、引文欄位、非法UTF-8及75字／表情符號。加上既有Domain測試，原160個oracle案例均有覆蓋，不宣稱4個差異與舊Python完全相同。
