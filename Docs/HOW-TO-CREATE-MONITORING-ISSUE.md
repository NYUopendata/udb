# 如何建立 StatCardList 監控計畫 GitHub Issue

此文件說明如何將監控改善計畫發佈到 GitHub 進行同儕審查。

## 方法一：使用 PowerShell 腳本（推薦）

### 前置需求
1. 安裝 GitHub CLI：
   ```powershell
   winget install GitHub.cli
   ```

2. 登入 GitHub：
   ```powershell
   gh auth login
   ```

### 執行步驟

⚠️ **Repository、Title、Content 為必填參數**

1. **準備內容（由 AI 生成）**：
   ```powershell
   cd d:\E\repos\ip_web
   
   # 由 Copilot 或其他 AI 生成完整的 issue 內容
   $content = @"
   ## 📋 計畫概要
   StatCardList 載入失敗診斷與全端監控改善
   
   ## 🎯 目標
   - 診斷載入失敗根因
   - 建立前後端監控機制
   
   ## 📅 時程
   - Phase 1: 2 天
   - Phase 2: 3 天
   "@
   ```

2. **預覽模式**：
   ```powershell
   .\Tools\create-monitoring-issue.ps1 `
     -Repository "NYUopendata/udb" `
     -Title "[PLAN] StatCardList 監控改善" `
     -Content $content `
     -DryRun
   ```

3. **正式建立 issue**：
   ```powershell
   .\Tools\create-monitoring-issue.ps1 `
     -Repository "NYUopendata/udb" `
     -Title "[PLAN] StatCardList 監控改善" `
     -Content $content
   ```

4. **加入標籤和 assignees**：
   ```powershell
   .\Tools\create-monitoring-issue.ps1 `
     -Repository "NYUopendata/udb" `
     -Title "[PLAN] StatCardList 監控改善" `
     -Content $content `
     -Labels "enhancement,monitoring,needs-review" `
     -Assignees @("username1", "username2")
   ```

4. **指定 assignees 與 milestone**：
   ```powershell
   .\Tools\create-monitoring-issue.ps1 `
     -Repository "NYUopendata/udb" `
     -Title "[PLAN] Q1 監控改善" `
     -Assignees @("username1", "username2") `
     -Milestone "2026 Q1"
   ```

5. **使用自訂 template**：
   ```powershell
   .\Tools\create-monitoring-issue.ps1 `
     -Repository "NYUopendata/udb" `
     -Title "[PLAN] 自訂計畫" `
     -TemplatePath "d:\custom-template.md"
   ```

6. **自動化模式（跳過瀏覽器提示）**：
   ```powershell
   $issueUrl = .\Tools\create-monitoring-issue.ps1 `
     -Repository "NYUopendata/udb" `
     -Title "[PLAN] 自動建立" `
     -SkipBrowser
   Write-Host "Created: $issueUrl"
   ```

7. **直接提供內容（不使用 template）**：
   ```powershell
   $content = @"
   ## 問題描述
   緊急安全性問題需要立即處理
   
   ## 影響範圍
   - 所有公開頁面
   
   ## 建議措施
   1. 立即部署 hotfix
   2. 通知使用者
   "@
   
   .\Tools\create-monitoring-issue.ps1 `
     -Title "[SECURITY] 緊急修復" `
     -Content $content `
     -Labels "bug,security,critical"
   ```

---

## 方法二：使用 GitHub CLI 手動建立

### 基本指令
```powershell
cd d:\E\repos\ip_web

gh issue create `
  --repo NYUopendata/udb `
  --title "[PLAN] StatCardList 載入失敗診斷與全端監控改善" `
  --body-file .github\ISSUE_TEMPLATE\statcard-monitoring-plan.md `
  --label "enhancement,monitoring,user-experience,needs-review"
```

### 進階選項
```powershell
# 指定 assignees 與 milestone
gh issue create `
  --repo NYUopendata/udb `
  --title "[PLAN] 自訂標題" `
  --body-file template.md `
  --label "enhancement,monitoring" `
  --assignee "username1,username2" `
  --milestone "2026 Q1"
```

---

## 方法三：使用 GitHub Web UI

### 步驟
1. 前往 https://github.com/NYUopendata/cicd/issues/new

2. 點選 "Get started" 於 "StatCardList 載入失敗診斷與全端監控改善計畫" template

3. 或手動複製 `.github\ISSUE_TEMPLATE\statcard-monitoring-plan.md` 的內容貼到 issue body

4. 設定 Labels：
   - `enhancement`
   - `monitoring`
   - `user-experience`
   - `needs-review`

5. 點選 "Submit new issue"

---

## Issue 建立後的後續動作

### 1. 通知審查者
```powershell
# 在 issue 中加入 comment 提及審查者
gh issue comment <issue-number> --repo NYUopendata/udb --body "@username1 @username2 請協助審查此監控改善計畫"
```

或在 issue 頁面直接留言：
```markdown
@username1 @username2 請協助審查此監控改善計畫，特別關注：
- 安全性設計（IP 白名單、日誌脫敏）
- 效能影響評估
- 時程與資源配置
```

### 2. 設定 Milestone（如有）
```powershell
gh issue edit <issue-number> --repo NYUopendata/udb --milestone "2026 Q1 Monitoring Improvements"
```

### 3. 設定 Assignees
```powershell
gh issue edit <issue-number> --repo NYUopendata/udb --add-assignee username1,username2
```

### 4. 加入額外標籤
```powershell
gh issue edit <issue-number> --repo NYUopendata/udb --add-label "high-priority"
```

### 4. 連結相關 Projects（如有）
在 issue 右側 "Projects" 區塊手動加入

---

## 審查流程建議

### 審查期限
- **預設**：7 個工作天（建立日期 + 7 days）
- 可在 issue 中調整：`審查截止日期：YYYY-MM-DD`

### 審查重點（已列於 issue 中）
1. 架構設計
2. 安全性
3. 效能影響
4. 可維護性
5. 使用者體驗
6. 時程評估

### 回饋方式
- 在 issue 下方留言
- 使用 GitHub Review 功能（針對特定段落）
- 使用 Emoji reactions 表達同意/關注

### 決策機制
- 收集所有回饋後，更新 issue 內容
- 重大變更需要團隊共識（依 CHARTER.md）
- 批准後建立 implementation issue 或 PR

---

## 疑難排解

### 錯誤：GitHub CLI 未安裝
```
解決方式：winget install GitHub.cli
或從 https://cli.github.com/ 下載安裝
```

### 錯誤：未登入 GitHub
```
解決方式：gh auth login
選擇登入方式（HTTPS 或 SSH）
```

### 錯誤：權限不足
```
確認你的 GitHub 帳號有 NYUopendata/cicd repository 的 write 權限
或請 repository owner 邀請你為 collaborator
```

### 錯誤：找不到 template 檔案
```
確認路徑：.github\ISSUE_TEMPLATE\statcard-monitoring-plan.md
如果不存在，請先執行前面的建立 template 步驟
```

---

## 相關文件

- [CHARTER.md](../CHARTER.md) - 治理準則
- [PRINCIPLES.md](../PRINCIPLES.md) - 開發原則
- [CONTRIBUTING.md](../CONTRIBUTING.md) - 貢獻指南
- [GitHub CLI 文件](https://cli.github.com/manual/)

---

## 聯絡方式

如有問題，請聯絡：
- 專案負責人：[填入聯絡方式]
- 技術窗口：[填入聯絡方式]
