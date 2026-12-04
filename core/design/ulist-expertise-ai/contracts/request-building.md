# API請求建構（W07b）

- 請求只取已保存RUN的設定、規則與案件快照；模型不得另設預設值。Decision輸入僅準則與遮蔽後去年／今年專長；不外送來源識別、人工欄位或分類備註／機率。
- choice選項排序後移除K並加REVIEW；predicate每案一個請求，內含排序後各類問題。共享context移除K段落，與凍結Python比對8個一般／Markdown／CRLF／末段／多段變體；不改原規則快照。
- 備註只為合法最終選項建構；single多選、分類未成功、未知／未選選項或未超長卻要求K均拒絕。K備註帶原文計算的local_length_check；其他選項不帶。此層無HTTP依賴，真正派工零HTTP由後續執行器另驗。
- Responses維持store=false、reasoning=none、max_output_tokens=1200與strict四欄JSON。instructions及remark的schema description明示1至75個Unicode碼點、純文字、禁止表情符號／裝飾圖案；本地解析強制檢查，不依賴模型自律。無新增公開參數或開關。
- 姓名、來源識別、校名之後再遮蔽教師鍵；原文保持不變，API投影及其hash保存遮蔽結果。建構前核對投影與遮蔽結果；不符只拒絕，不偷改快照或引用基準。
- 既有protocolVersion遞增為2，以區分新指令及遮蔽規則，參與settings hash／RUN_KEY。部署未填時用2；正式prepare入口及請求建構拒絕1。版本1只保留既有快照重建／讀回語意，不自動升級或重新派工；新prepare另建版本2 RUN。SQL測試驗舊RUN可原樣讀取且兩版本不合併。

證據為原replay.json的choice／predicate／remark請求、另由凍結Python產生的context.json，以及敏感值、白名單、Unicode／空白、非法job與協定相容測試。比對JSON欄位語意，非HTTP封包位元；未呼叫付費API，不宣稱正式模型權限、相容性或HTTP恢復完成。

官方格式核對：[Decisions](https://developers.openai.com/api/docs/guides/decisions)、[Structured Outputs](https://developers.openai.com/api/docs/guides/structured-outputs)。後者只支援JSON Schema子集；本邊界保留既有schema結構，以description及本地驗證表達新備註限制。
