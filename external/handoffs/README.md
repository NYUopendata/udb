# External Handoffs

`external/handoffs/` 用來保存暫停工作、角色交接、session 切換時仍作為目前入口的 handoff packet。

## Directory Layout

- `external/handoffs/`
  - 保存目前仍需接手、尚未封存的 handoff packet
- `external/handoffs/archived/`
  - 保存已讀取、已過去式或已被取代的 handoff 記錄

這一層的 handoff 文件用途是：

- 說明目前做到哪裡
- 指出下一步應接手什麼
- 列出未完成風險、限制與待驗證事項
- 導引接手者去看哪些正式 authority artifacts

規則：

- handoff packet 本身不是正式 authority
- handoff 應引用 `core/` 內正式 artifacts，而不應取代它們
- 若 handoff 中形成正式決策、正式規格或正式驗證結論，應升格到 `core/` 對應子目錄
- 已完成交接或已被新 handoff 取代的舊 handoff，應移入 `external/handoffs/archived/`
