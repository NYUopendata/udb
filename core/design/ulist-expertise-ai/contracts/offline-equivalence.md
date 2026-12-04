# 固定回應等價契約（W02）

權威需求：[設計D03–D06、D17](../migration-plan.md)、[AC01](../acceptance-spec.md)。Python基準commit為 `096546cfc`；合成資料與固定回應由該基準實際執行產生，不讀正式個資或呼叫API。

## 規則與判準

| 條件 | 固定行為 |
|---|---|
| 字數 | Unicode碼點計數，ASCII字母0.5，其他1，NULL為空；不trim或正規化；大於35才K。 |
| 未超長 | 模型狀態、分類、機率、note保持；增加字數檢查及decisions來源。 |
| 超長 | 移除A及舊K、保留其他順序；非ok補REVIEW，再加K。保存完整model_result及機率，頂層單選機率／confidence清空；note加原Python字數說明。 |
| choice | 一個答案且識別吻合；分類必須在選項內；機率各0..1有限數、非bool，集合完整不重複且總和與1差距不超過0.01；confidence合法。拒答為refusal／REVIEW。 |
| predicate門檻 | 大於0.5且不超過1，低界為1減高界取12位小數；答案順序與問題完全一致。 |
| predicate高界 | 非A／REVIEW機率大於等於高界選入；低界與高界之間為不確定（不含兩端，A除外）。 |
| predicate複核 | 部分類別拒答、不確定、REVIEW達高界、已選錯誤且A大於低界，均保留對應原因並加REVIEW。無錯誤且A未達高界亦需複核；無錯誤且無原因才A。各類機率獨立，不要求總和1。 |
| 備註 | 嚴格四欄：remark、category_supported、needs_review、evidence；備註非空且最多200碼點。引文為原欄位連續非空片段，不能拼接或換欄。 |
| 備註複核 | unsupported或REVIEW必須needs_review；支持非A／REVIEW錯誤須引用今年原文，唯一例外為B且今年空白。拒答保留refusal並需複核。 |
| 備註彙整 | 選項順序保留；狀態優先error→pending→refusal→ok；任何false使supported=false，全true才true，否則null；任一複核則整案複核。 |
| 遮蔽 | 按teacher_name、teacher_source_id、university順序將實際值替換為「[已隱去]」；API輸入仍須白名單投影，遮蔽不代替欄位限制。 |

Python允許200個非BMP碼點備註；SQL nvarchar(200)不能容納，這是人工寫入容量限制，AI原始結果保存完整，不能截斷。Python頂層單選code空字串保留為oracle相容欄位；產品權威分類為完整codes集合。模型來源標記「Python」保留於等價投影，不宣稱.NET仍執行Python。

## 可重現證據

- `src/ulist-cli/tests/ExpertiseReviewOracle/generate.py` 驗證基準commit及乾淨來源後，產生合成輸入、固定回應、來源SHA256與Python預期值／拒絕原因。
- `src/ulist-cli/tests/ExpertiseReviewOracle/replay.json` 含160案例：13字數、19合併、86 predicate、5門檻、7 choice、13備註、16彙整、1遮蔽。
- .NET實作須直接消費固定輸入並與Python預期比對；錯誤情境亦須拒絕，不能只比成功路徑。SQL容量、真實HTTP行為及網站端由後續工作包另驗。
- 產生器不能用.NET輸出更新oracle。改基準必須保留原證據並記明決策；本次不改判準。

方法／模型由部署設定提供；本契約固定支援行為，不替正式環境選定模型。固定回應比對無須網路或密鑰。

## W07a 使用者指定差異（2026-11-04）

AI生成備註改為1至75個Unicode碼點、純文字且禁止表情符號；一般標點與非BMP漢字保留，空白仍計字數。超長或含表情符號即拒絕，不截斷、不刪符號後當成功。人工既有200碼點／UTF-16容量不變；此要求優先於上表凍結Python的200字規則。

replay.json保持原始Python輸出。remark的200-codepoints、200-nonbmp由原本接受改為拒絕；201-codepoints及empty-note仍拒絕，但錯誤上限文字改為75字。其餘156個oracle案例保持原預期；新限制另有75／76字、表情符號及SQL驗證。B04舊成果與原始回應仍須完整保存，不可為符合新生成規則修改歷史內容；承接路徑須另驗。
