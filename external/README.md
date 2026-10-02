# External

`external/` 是外部輸入、交換文件與待整理材料的入口層。

這一層的內容可以是：

- issues
- obverses
- handoff packets
- meeting notes
- workshop / seminar materials
- raw transcripts
- third-party documents
- draft proposals 尚未升格為正式共識前的原始材料

規則：

- 保留來源鏈
- 可追加，不應覆寫原始事實
- 不直接作為正式 authority
- 必須經過 promotion / review 才能進入 `core/`

## Current External Families

- `external/issues/`
  - 保存目前仍在收斂、尚未升格的問題定義、需求與工作提案
  - 歷史或已轉移資料移到 `external/issues/archived/`
- `external/obverses/`
  - 保存尚未成為正式 issue 或 spec 前的觀點稿、治理觀察與待討論 framing
  - 此 family 仍是治理待確認（pending-review）
  - 已停用但需保留來源鏈的材料移到 `external/obverses/archived/`
- `external/handoffs/`
  - 保存目前仍作為接手入口的 handoff packet
  - 已完成或被取代的 handoff 移到 `external/handoffs/archived/`
