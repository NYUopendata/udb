# Skill Discovery Process 可行性評估

> **評估對象**: `skill-discovery-process.yaml` v1.0.0
> **評估日期**: 2026-01-17
> **評估者**: Claude (Sonnet 4.5)
> **結論**: ✅ **具備可行性，建議分階段實施**

---

## 執行摘要

這是一個**元層級（meta-level）的自動化設計**：讓 agent 學會「學習」固定模式，並將其轉化為可重用的能力。這種自我改進的機制是 AI 系統進化的關鍵。

**整體評分**: 7.5/10

| 評估面向 | 評分 | 說明 |
|---------|------|------|
| 結構完整性 | 9/10 | 狀態機、gates、decision table 設計完善 |
| 安全機制 | 9/10 | Human-in-the-loop 設計充分 |
| 技術可行性 | 6/10 | 需要額外的狀態儲存機制 |
| 實作複雜度 | 5/10 | 完整版需要較複雜的 NLP 能力 |
| 與現有系統整合 | 8/10 | 可利用 hookify 和 plugin-dev |

---

## 優點分析

### 1. 結構完整性 ✓

**完整的責任分工**：
- **Agent 負責**：模式分析、決策點標註、規格產出
- **Human 負責**：邊界定義、最終決策、補充資訊

**清晰的狀態機**：
```
Monitoring → Scoping → Drafted → Accepted/Rejected
    ↑                      ↓
    └──────── 補強 ────────┘
```

**明確的 Gates**：
- Gate-1: 確認固定模式達到門檻（Agent 驗證）
- Gate-2: 邊界與禁止事項已定義（Human 確認）
- Gate-3: 決策點與狀態可明確描述（Agent 驗證）

### 2. 安全機制 ✓

```yaml
forbidden:
  - 未經使用者同意即列為正式 skill
  - 無邊界條件即導出候選
```

這確保了：
- Agent 不會過度自主
- 所有 skill 都經過人工審核
- 邊界條件必須明確定義

### 3. 與現有系統契合 ✓

可整合現有元件：

| 現有元件 | 整合方式 |
|---------|---------|
| `hookify:conversation-analyzer` | 已經會分析對話，可複用模式辨識邏輯 |
| `plugin-dev:skill-reviewer` | 已經會評估 skill 品質，可用於候選驗證 |
| YAML 規格系統 | 輸出格式與現有 skill 結構一致 |

### 4. 決策表設計完善 ✓

```yaml
decision_table:
  - condition: 模式重複次數不足
    owner: Agent
    action: 暫不建議轉 skill
    next_state: Monitoring
    record: 重複次數
```

每個決策都有：
- 明確的條件判斷
- 責任歸屬
- 下一狀態
- 記錄要求

---

## 潛在挑戰

### 1. 技術實作面 ⚠️

#### 挑戰 A: 跨 Session 記憶
**問題**：Claude Code 目前沒有內建的持久化對話歷史機制。

**解決方案**：
```
.claude/skills/
├── candidates/
│   ├── monitoring/
│   │   ├── pattern-001.yaml  # 觀察中的模式
│   │   └── pattern-002.yaml
│   ├── drafted/
│   │   ├── excel-import-pattern.yaml  # 已草擬的候選
│   │   └── report-generation-pattern.yaml
│   └── metadata.json  # 狀態追蹤
```

**metadata.json 範例**：
```json
{
  "patterns": {
    "pattern-001": {
      "id": "pattern-001",
      "state": "Monitoring",
      "repetition_count": 2,
      "first_seen": "2026-01-15",
      "last_seen": "2026-01-17",
      "tool_sequence": ["Read", "Grep", "Edit"]
    }
  }
}
```

#### 挑戰 B: 狀態儲存
**問題**：Monitoring、Scoping 等狀態需要在檔案系統中持久化。

**解決方案**：
- 使用 YAML frontmatter 儲存狀態
- 利用 `.claude/skills/candidates/` 目錄結構
- 每次 SessionStart 時載入狀態

### 2. 模式辨識準確性 ⚠️

#### 挑戰：如何定義「重複模式」？

**建議分級實作**：

**Level 1 - 工具序列匹配**（簡單）：
```yaml
pattern:
  sequence: [Read, Grep, Edit]
  repetition: 3
  confidence: high
```

**Level 2 - 參數模式分析**（中等）：
```yaml
pattern:
  sequence: [Read, Grep, Edit]
  parameter_pattern:
    - tool: Read
      file_pattern: "*.cs"
    - tool: Grep
      pattern_type: "class definition"
    - tool: Edit
      operation: "add method"
  repetition: 3
  confidence: medium
```

**Level 3 - 語意層級分析**（複雜）：
```yaml
pattern:
  semantic_goal: "refactor class hierarchy"
  steps:
    - action: "identify base class"
    - action: "extract common methods"
    - action: "update derived classes"
  repetition: 2
  confidence: low  # 需要更複雜的 NLP
```

#### 建議起步方式：
**從 Level 1 開始**，逐步演進到 Level 2 和 3。

### 3. 觸發機制設計 ⚠️

#### 選項 A - 被動觸發（建議優先）

```bash
# 用戶主動要求分析
/speckit.discover-skill

# 或針對特定對話範圍
/speckit.discover-skill --last-n-messages 50
```

**優點**：
- 用戶完全掌控
- 避免干擾正常工作
- 清楚的邊界

**缺點**：
- 需要用戶記得執行
- 可能錯過一些模式

#### 選項 B - 主動觸發（未來演進）

```yaml
# SessionEnd hook 中靜默分析
hooks:
  - event: SessionEnd
    command: |
      analyze-patterns-silently
      if [ $PATTERN_FOUND ]; then
        echo "📊 發現 $COUNT 個可能的重複模式，執行 /speckit.discover-skill 檢視"
      fi
```

**優點**：
- 自動持續監測
- 不會遺漏模式

**缺點**：
- 可能產生干擾
- 需要更複雜的過濾邏輯

**建議**：
- **Phase 1**: 僅被動觸發
- **Phase 2**: 靜默監測 + 通知（不自動執行）
- **Phase 3**: 智能主動分析（高信心度才通知）

---

## 實作路徑建議

### Phase 1: MVP (最小可行產品) - Week 1-2

**目標**：證明概念可行

**交付物**：
1. **Slash command**: `/speckit.discover-skill`
2. **簡單模式匹配**：工具調用序列 + 頻率統計
3. **手動 YAML 填寫**：Agent 提供模板，Human 填寫細節
4. **基本狀態儲存**：單一 JSON 檔案

**範例使用流程**：
```bash
# 使用者執行
$ /speckit.discover-skill --last-n-sessions 5

# Agent 分析並回報
發現 2 個潛在模式：

Pattern-001 (重複 3 次):
  工具序列: Read → Grep → Edit
  檔案類型: *.cs
  信心度: High

Pattern-002 (重複 2 次):
  工具序列: Bash(dotnet test) → Read(test results) → Edit
  信心度: Medium

是否要為 Pattern-001 建立 skill 候選？[Y/n]
```

**技術範疇**：
- 讀取 conversation history（如果可用）
- 簡單的序列匹配演算法
- YAML 模板生成
- 基本的檔案 I/O

### Phase 2: 增強版 - Month 1-2

**目標**：實際可用的 skill 發掘系統

**交付物**：
1. **專用 agent**: `skill-discovery` (類似 conversation-analyzer)
2. **參數模式分析**：不只看工具序列，還分析參數
3. **自動狀態轉換**：達到條件時建議進入下一階段
4. **結構化儲存**：完整的目錄結構 + metadata

**agent 定義範例**：
```yaml
---
name: skill-discovery
description: |
  Analyze conversation patterns and identify reusable workflows
  for skill candidate extraction.
tools:
  - Read
  - Write
  - Grep
  - Glob
thoroughness: medium
---

# Instructions

1. Load pattern metadata from `.claude/skills/candidates/metadata.json`
2. Analyze recent tool usage patterns
3. Identify sequences repeated >= threshold
4. For each pattern:
   - Extract decision points
   - Identify boundary conditions
   - Generate YAML candidate
5. Update metadata with findings
6. Report to user for approval
```

**技術範疇**：
- 完整的 agent 實作
- 更複雜的模式匹配（含參數）
- 決策點自動抽取（啟發式規則）
- 完整的狀態機實作

### Phase 3: 成熟版 - Month 3-6

**目標**：智能化的 skill 演進系統

**交付物**：
1. **語意層級分析**：理解使用者意圖，而非僅工具序列
2. **主動監測**：SessionEnd hook 背景分析
3. **Skill 品質評估**：整合 skill-reviewer 自動評分
4. **使用統計追蹤**：監測已建立 skill 的使用頻率

**高級特性**：
```yaml
# 語意模式範例
pattern:
  semantic_goal: "implement CQRS command handler"
  abstraction_level: high
  steps:
    - "define command DTO"
    - "create handler class"
    - "implement validation"
    - "add repository operations"
    - "write unit tests"
  indicators:
    - file_patterns: ["*Command.cs", "*Handler.cs", "*Tests.cs"]
    - code_patterns: ["IRequest<", "IRequestHandler<", "[TestMethod]"]
  quality_metrics:
    reusability: 0.85
    clarity: 0.90
    completeness: 0.75
```

**技術範疇**：
- NLP 語意分析（可能需要額外 AI 模型）
- 程式碼 AST 分析（C# Roslyn）
- 使用統計收集
- 品質指標計算

---

## 與現有系統的整合點

### 1. hookify:conversation-analyzer

**可複用的能力**：
- 對話歷史讀取
- 問題模式辨識
- YAML 輸出格式

**整合方式**：
```bash
# conversation-analyzer 可增加新的分析維度
/hookify --analyze-for-skills
```

### 2. plugin-dev:skill-reviewer

**可複用的能力**：
- Skill 品質評估
- 描述清晰度檢查
- Best practices 驗證

**整合方式**：
```yaml
# 在 Drafted → Accepted 轉換前自動呼叫
gates:
  - id: gate-quality
    description: Skill 品質達標
    owner: Agent
    validator: skill-reviewer
```

### 3. plugin-dev:skill-development

**可複用的能力**：
- Skill 檔案結構
- Progressive disclosure 模式
- YAML schema

**整合方式**：
- 直接使用相同的 YAML 格式
- 產出的候選可直接進入 skill 開發流程

---

## 與治理文件的一致性檢查

### PRINCIPLES.md 符合性 ✓

| 原則 | 符合度 | 說明 |
|-----|--------|------|
| **Ask When Uncertain** | ✅ 完全符合 | 所有關鍵決策都有 Human gates |
| **Follow Existing Patterns** | ✅ 完全符合 | 輸出 YAML 格式與現有 skill 一致 |
| **Read Before Modifying** | ✅ 完全符合 | 分析現有互動歷程才產出候選 |

### Implementation-principle.md 符合性 ✓

| 指引 | 符合度 | 說明 |
|-----|--------|------|
| **Specification Documents Must Be Implementation-Agnostic** | ✅ 完全符合 | 產出的 YAML 描述行為，不含程式碼 |
| **Task Management & Workflow** | ✅ 部分符合 | 建議增加 TodoWrite 追蹤候選狀態 |

### CHARTER.md 符合性 ✓

| 價值 | 符合度 | 說明 |
|-----|--------|------|
| **Long-Term Maintainability** | ✅ 完全符合 | Skill 機制本身就是為了提升可維護性 |
| **Learning Culture** | ✅ 完全符合 | 系統會從互動中學習並改進 |

---

## 風險評估

### 高風險 🔴

**Risk-1: 過度自動化導致 Skill 氾濫**

**情境**：Agent 將太多模式轉為 skill，導致 skill 清單過長、難以管理。

**緩解措施**：
- 設定嚴格的重複門檻（建議 ≥ 5 次）
- 要求明確的邊界條件（Gate-2）
- 定期審查與合併相似 skill

**Risk-2: 模式辨識誤判**

**情境**：Agent 誤將偶然的操作序列識別為固定模式。

**緩解措施**：
- 多重驗證機制（gates）
- 人工最終決策（Human gates）
- 試用期機制（Experimental status）

### 中風險 🟡

**Risk-3: 狀態儲存衝突**

**情境**：多個 session 同時修改 metadata.json 導致資料損毀。

**緩解措施**：
- 檔案鎖定機制
- 原子性寫入
- 備份與恢復機制

**Risk-4: 語意分析不準確**

**情境**：Level 3 的語意分析可能產生不相關的建議。

**緩解措施**：
- 分階段實施（先做 Level 1, 2）
- 明確標示信心度
- 允許使用者調整敏感度

### 低風險 🟢

**Risk-5: 與現有 workflow 衝突**

**情境**：Skill discovery 干擾正常工作流程。

**緩解措施**：
- 預設為被動觸發
- 可設定「靜默模式」
- 清楚的開關機制

---

## 成功指標 (KPIs)

### 量化指標

| 指標 | 目標值 | 測量方式 |
|-----|--------|---------|
| **模式辨識準確率** | > 80% | (正確識別的模式數) / (總識別數) |
| **誤報率** | < 15% | (錯誤建議數) / (總建議數) |
| **候選接受率** | > 60% | (Accepted) / (Drafted) |
| **Skill 實際使用率** | > 50% | (被使用的 skill 數) / (建立的 skill 數) |
| **平均處理時間** | < 5 min | 從發現模式到產出候選的時間 |

### 質化指標

- **使用者滿意度**：Skill 候選是否符合實際需求？
- **品質一致性**：產出的 YAML 是否符合 skill-development 標準？
- **可維護性**：狀態檔案是否易於理解和修改？
- **學習效果**：系統是否持續改進辨識準確度？

---

## 實作優先級建議

### P0 (必須實作)
1. ✅ `/speckit.discover-skill` slash command
2. ✅ 工具序列匹配演算法（Level 1）
3. ✅ YAML 候選模板生成
4. ✅ 基本狀態儲存（metadata.json）
5. ✅ Human gates 確認機制

### P1 (高優先級)
6. ⬜ `skill-discovery` agent 實作
7. ⬜ 參數模式分析（Level 2）
8. ⬜ 完整目錄結構與狀態機
9. ⬜ 整合 skill-reviewer 進行品質檢查
10. ⬜ 使用統計追蹤

### P2 (中優先級)
11. ⬜ SessionEnd hook 靜默監測
12. ⬜ 語意層級分析（Level 3）
13. ⬜ 相似 skill 合併建議
14. ⬜ 視覺化儀表板（skill 使用統計）

### P3 (低優先級)
15. ⬜ 跨專案模式共享
16. ⬜ Skill 效能分析（執行時間、成功率）
17. ⬜ 自動 A/B 測試（不同 skill 版本）

---

## 下一步行動建議

### 立即可做（本週）

1. **建立 MVP 規格文件**
   ```bash
   Docs/Instructions/skill-candidates/skill-discovery-mvp.yaml
   ```

2. **設計 slash command 介面**
   ```bash
   .claude/commands/speckit.discover-skill.md
   ```

3. **定義 metadata.json schema**
   ```bash
   Docs/Instructions/skill-candidates/metadata-schema.json
   ```

4. **撰寫簡單的序列匹配演算法**（偽代碼即可）

### 短期目標（2 週內）

1. **實作 MVP 版本**
   - Slash command 可執行
   - 基本模式匹配可運作
   - 產出符合規格的 YAML

2. **使用者測試**
   - 至少 5 次實際使用
   - 收集反饋與改進建議

3. **迭代改進**
   - 根據反饋調整演算法
   - 優化 YAML 模板

### 中期目標（1-2 個月）

1. **開發完整 agent**
2. **增加參數模式分析**
3. **整合品質檢查機制**
4. **建立使用文件**

---

## 替代方案評估

### 方案 A: 純手動流程（現狀）

**優點**：
- 完全掌控
- 無技術成本

**缺點**：
- 容易遺漏模式
- 需要持續人工觀察

**適用情境**：初期探索階段

### 方案 B: 半自動化（本提案）

**優點**：
- Agent 協助辨識
- Human 保留決策權
- 平衡自動化與控制

**缺點**：
- 需要開發投資
- 系統複雜度增加

**適用情境**：成熟產品階段（建議採用）

### 方案 C: 全自動化

**優點**：
- 零人工介入
- 最大化效率

**缺點**：
- 風險極高
- 可能產生大量無用 skill
- 違反 PRINCIPLES.md（Ask When Uncertain）

**適用情境**：不建議採用

---

## 結論與建議

### 總體評估

**這個提案具備可行性，且設計考慮周全**。主要優勢在於：

1. ✅ **完整的安全機制**：Human-in-the-loop 確保品質
2. ✅ **清晰的狀態管理**：狀態機與 gates 設計完善
3. ✅ **與現有系統整合**：可複用多個現有元件
4. ✅ **符合治理原則**：與 PRINCIPLES.md 和 CHARTER.md 一致

### 關鍵成功因素

1. **起步要簡單**：從 MVP 開始，不要追求完美
2. **保持 Human-in-the-loop**：自動化是手段，決策權在人
3. **逐步驗證**：每個 phase 都要有實際使用反饋
4. **品質優先**：寧願少而精，不要多而濫

### 最終建議

**採用分階段實施策略**：

- **Phase 1 (MVP)**：證明概念，快速驗證（2 週）
- **Phase 2 (增強版)**：實際可用的系統（1-2 個月）
- **Phase 3 (成熟版)**：智能化與優化（3-6 個月）

**不要一次實作所有功能**，而是根據實際使用反饋逐步演進。

---

## 附錄

### A. 參考文件

- `skill-discovery-process.yaml` - 本提案規格
- `agent-skill-process-template.yaml` - Skill 規格模板
- `PRINCIPLES.md` - 核心工程原則
- `Implementation-principle.md` - 實作指引

### B. 相關 Agent/Skill

- `hookify:conversation-analyzer` - 對話分析
- `plugin-dev:skill-reviewer` - Skill 品質審查
- `plugin-dev:skill-development` - Skill 開發指引

### C. 術語表

| 術語 | 定義 |
|-----|------|
| **Skill Candidate** | 尚未正式成為 skill 的候選流程 |
| **Pattern** | 重複出現的操作序列或互動模式 |
| **Gate** | 狀態轉換前的檢查點 |
| **Human-in-the-loop** | 關鍵決策需人工確認的設計 |
| **Meta-level automation** | 系統學習如何改進自身的能力 |

---

**文件版本**: 1.0
**最後更新**: 2026-01-17
**下次審查**: 實作 MVP 後進行實證評估
**維護者**: AI Agent Governance Team
