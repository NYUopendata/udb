---
name: StatCardList 載入失敗診斷與全端監控改善計畫
about: 針對使用者反應的頁面載入問題，建立完整的監控與診斷機制
title: '[PLAN] StatCardList 載入失敗診斷與全端監控改善'
labels: ['enhancement', 'monitoring', 'user-experience', 'needs-review']
assignees: ''
---

## 問題描述

**使用者反應：** StatCardList.cshtml 頁面顯示永久 loading icon，DOM 未正常替換為卡片內容

**影響範圍：** 統計資訊一覽頁面（公開網站）

**計畫目標：**
- 建立三層（前端/後端/資料庫）監控機制定位根因
- 改善使用者體驗（失敗時提供個別卡片重試功能）
- 確保公開網站安全性（避免暴露可濫用的 API）

---

## 已確認需求

- ✅ 監控資料保存策略：採用預設設定，觀察效果後再調整
- ✅ 監控範圍：聚焦 StatCardList 頁面與 HEIP 資料庫
- ✅ 告警條件：失敗率 > 5% 或 P95 延遲 > 3 秒時發送 email
- ✅ 安全優先：不暴露公開日誌 API，避免 log bombing / DDoS 風險
- ✅ UX 改善：失敗時允許個別卡片重試，無需重新整理整頁

---

## 實作計畫

### Phase 1: 基礎監控（Week 1）

#### Step 1: 建立前端最小化追蹤（1 天）
**檔案：** `slnOpenInfo/Views/OpenData/StatCardList.cshtml`

**變更內容：**
- 在現有 `$.ajax()` 加入 `error` handler 與 `timeout: 10000`
- 錯誤時顯示使用者友善訊息（不發送額外請求）
- **不建立新的公開日誌 API**
- 使用 `console.error()` 記錄（開發環境除錯用）

**安全考量：**
- 避免暴露可被 log bombing 攻擊的 API 端點
- 後端透過現有 ActionTimeAttribute + Serilog 記錄完整 context

---

#### Step 2: 實作 Prometheus metrics 端點（2 天）
**新增專案：** `IP_Web.Monitoring`

**變更檔案：**
- `slnOpenInfo/Global.asax.cs` - 註冊 `/metrics` 路由
- `slnOpenInfo/Controllers/ReportBase/ReportBaseController.cs` - 加入 metrics

**安裝套件：**
```bash
Install-Package prometheus-net.AspNet
```

**Metrics 定義：**
- `statcard_load_duration_seconds{report_name, status}` - Histogram
- `statcard_load_total{report_name, result}` - Counter

**安全措施：**
- IP 白名單過濾器（僅允許內網監控伺服器）
- 敏感標籤使用 hash（避免洩漏 UNIVERSITY_KEY）

**審查重點：**
- [ ] IP 白名單範圍是否適當？
- [ ] Metrics 標籤是否有個資疑慮？
- [ ] Histogram buckets 設定是否合理？

---

#### Step 3: 升級日誌系統為 Serilog（2 天）
**變更檔案：**
- `slnOpenInfo/Web.config` - Serilog 設定
- `slnOpenInfo/Global.asax.cs` - 初始化 Logger
- `slnOpenInfo/Controllers/ReportBase/ReportBaseController.cs` - 結構化日誌
- `OpenDataInputModel/Shared/Services/StatCardAppService.cs` - 加入 try-catch

**安裝套件：**
```bash
Install-Package Serilog.AspNet
Install-Package Serilog.Sinks.File
Install-Package Serilog.Sinks.Seq  # 若有 Seq 伺服器
```

**日誌策略：**
- Production: `minimumLevel: Warning`（避免 Debug 日誌洩漏）
- 記錄 `CorrelationId`、`ReportName`、`ExecutionTimeMs`
- Parameter 只記錄 hash 值（不記錄完整 JSON）

**審查重點：**
- [ ] 日誌是否包含敏感資料？
- [ ] 日誌保留策略是否明確？
- [ ] 效能影響評估？

---

### Phase 2: 資料庫監控與告警（Week 2）

#### Step 4: 監控 HEIP DbContext 連線池（2 天）
**變更檔案：**
- `IP_Web.DataAccess.Repository/ContextManager.cs` - 連線池追蹤
- `IP_Web.DataContext/HEIPEntities.cs` - 啟用 Database.Log
- `IP_Web.DataContext/App.config` - 設定 CommandTimeout

**Metrics 定義：**
- `dbcontext_connections_active{context=HEIP}` - Gauge
- `heip_query_duration_seconds{operation}` - Histogram

**變更內容：**
- 替換所有硬編碼 `CommandTimeout = 50000000` 為統一設定 `30` 秒
- 在 DbContext dispose 時更新 gauge

**審查重點：**
- [ ] 連線池上限設定是否合理？
- [ ] CommandTimeout 30 秒是否適當？
- [ ] 是否影響現有查詢邏輯？

---

#### Step 5: 設定 Grafana dashboard 與告警（3 天）
**產出：**
- Grafana Dashboard JSON（可匯入）
- Email notification channel 設定文件

**Dashboard 面板：**
1. StatCard 成功率（時間序列）
2. StatCard P95 延遲（時間序列）
3. 失敗卡片分布 Top 10（Bar chart）
4. HEIP 連線池使用率（Gauge）

**Alert Rules：**
- 失敗率 > 5% 持續 2 分鐘 → Warning email
- P95 延遲 > 3 秒持續 2 分鐘 → Warning email

**安全措施：**
- Grafana 設定 IP 白名單或 VPN-only access
- 告警訊息不包含完整 URL 或參數

**審查重點：**
- [ ] 告警閾值是否合理？
- [ ] Email 收件者清單？
- [ ] Grafana 存取權限控管？

---

### Phase 3: 診斷流程與 UX 改善（Week 3-4）

#### Step 6: 建立診斷 runbook（2 天）
**產出檔案：** `Docs/Troubleshooting/StatCardList-Loading-Failure.md`

**內容包含：**
- 症狀識別與診斷步驟（Grafana → Serilog → HEIP → Routing）
- 常見根因與解決方案表格
- 權限需求說明
- 安全測試檢查清單

**安全測試項目：**
- `/metrics` 端點公網隔離驗證
- Grafana 存取控制驗證
- Serilog 日誌不含敏感資料驗證

**審查重點：**
- [ ] 診斷流程是否完整？
- [ ] 權限控管是否明確？
- [ ] 是否有遺漏的測試項目？

---

#### Step 7: JavaScript 現代化與 UX 改善評估（5-7 天）
**測試分支：** `feature/statcard-modern-js`

**實作兩版本：**

**版本 A：jQuery 改良版（保留 jQuery + 加入重試）**
- 在 AJAX error handler 顯示「重新載入」按鈕
- Exponential backoff 策略（2^n 秒）
- 最多重試 3 次

**版本 B：原生 JavaScript 版（fetch + Promise.all + 重試）**
- 使用 `fetch()` + `AbortController` 實作 timeout
- 使用 ES6 Class 封裝 StatCardLoader
- `Promise.allSettled()` 並列載入，個別處理錯誤

**評估項目：**

| 項目 | jQuery 版 | fetch() 版 | 權重 |
|------|----------|------------|------|
| 效能（LCP） | 基準值 | 需測試 | 高 |
| 記憶體使用 | 基準值 | 需測試 | 中 |
| IE11 相容性 | ✅ | ❌ 需 polyfill | 高 |
| CSP 相容性 | ⚠️ | ✅ | 高 |
| 無障礙（WCAG AA） | 需改善 | 需改善 | 必須 |
| 程式碼可維護性 | 中 | 高 | 中 |

**決策標準：**
- 若不需支援 IE11 且效能改善 ≥10%，採用 fetch() 版
- 若需支援 IE11 或效能差異 <10%，採用 jQuery 改良版

**無障礙要求（WCAG 2.1 AA）：**
- 重試按鈕可用鍵盤操作（Tab + Enter/Space）
- 提供 ARIA labels（`aria-label`、`role="status"`、`aria-live`）
- 錯誤訊息顏色對比度 ≥ 4.5:1

**審查重點：**
- [ ] 效能測試計畫是否完整？
- [ ] 瀏覽器相容性需求是否明確？
- [ ] 無障礙測試涵蓋哪些工具？
- [ ] CSP 實作細節？
- [ ] 是否有回滾計畫？

---

## 時程規劃

```
Week 1: Phase 1 (Steps 1-3) - 基礎監控
Week 2: Phase 2 (Steps 4-5) - 資料庫監控與告警
Week 3: Phase 3 (Step 6) - 診斷流程與安全測試
Week 4+: Phase 3 (Step 7) - JavaScript 現代化評估（選做）
```

**關鍵里程碑：**
- Day 5: Prometheus + Serilog 上線，可收集初步數據
- Day 10: Grafana 告警啟用，email 通知測試通過
- Day 15: 診斷 runbook 完成，安全測試通過
- Day 20+: JavaScript 改良版上線（或評估報告完成）

---

## 成功標準

### 監控系統上線標準
- [ ] Grafana 可顯示即時 StatCard 成功率與延遲
- [ ] 失敗率 > 5% 或 P95 > 3 秒時，5 分鐘內收到 email 告警
- [ ] Serilog 可用 CorrelationId 串聯完整請求路徑
- [ ] HEIP 連線池使用率可視化
- [ ] `/metrics` 端點僅內網可存取（安全測試通過）

### UX 改善上線標準
- [ ] 卡片載入失敗時顯示重試按鈕
- [ ] 重試成功率 > 80%（測試環境驗證）
- [ ] 重試機制不會造成伺服器過載（exponential backoff 生效）
- [ ] 無障礙測試通過（鍵盤操作、ARIA、螢幕閱讀器）
- [ ] 效能測試顯示載入體驗改善（或至少不劣化）

### 最終驗收標準
- [ ] 監控數據收集 2 週，確認告警準確度（無誤報/漏報）
- [ ] 使用者反饋：載入失敗時不再感到「卡住」
- [ ] 診斷 runbook 經過至少 1 次實際問題排查驗證
- [ ] 安全稽核通過（無公網可存取的敏感端點）
- [ ] 技術文件完整（包含監控架構圖、告警處理 SOP）

---

## 風險與緩解措施

| 風險 | 影響 | 機率 | 緩解措施 |
|------|------|------|----------|
| Prometheus 資料量爆增 | 磁碟空間不足 | 中 | 設定 retention period 15 天；監控磁碟使用率 |
| Serilog 寫入效能影響 | 請求延遲增加 | 低 | 使用 async sink；Production 只記錄 Warning+ |
| Email 告警疲勞 | 告警被忽略 | 中 | 設定 2 分鐘持續門檻；告警訊息明確可操作 |
| IP 白名單設定錯誤 | 監控失效 | 低 | 測試階段驗證；文件化 IP 清單 |
| jQuery 改良版效能不佳 | 使用者體驗變差 | 低 | 先在測試環境驗證；保留原版作為 rollback |
| fetch() 版相容性問題 | IE11 使用者無法使用 | 中 | 檢查 Analytics 確認 IE11 比例；評估 polyfill 可行性 |
| 重試機制造成伺服器過載 | 雪崩效應 | 低 | Exponential backoff + 最多 3 次上限；監控後端負載 |

---

## 待審查問題

### 技術決策
1. **IP 白名單範圍**：目前設定為 `10.0.0.0/8`, `172.16.0.0/12`, `140.125.243.0/24`，是否需調整？
2. **Serilog Seq 伺服器**：是否已有 Seq 伺服器？或只用 File sink？
3. **CommandTimeout**：統一設定為 30 秒是否適當？是否有特殊查詢需要更長時間？
4. **IE11 支援**：目前 IE11 使用者比例？是否需繼續支援？

### 資源與時程
5. **人力配置**：預計由哪位成員負責各 Phase？是否需要外部支援（如 Grafana 專家）？
6. **測試環境**：是否有獨立的測試環境可部署 Prometheus + Grafana？
7. **生產環境部署**：是否需要停機維護？或可採用 blue-green deployment？

### 安全與合規
8. **個資保護**：監控資料是否包含個資？是否需要 DPO 審查？
9. **稽核需求**：監控系統本身是否需要稽核日誌？
10. **存取權限**：Grafana / Seq 的角色權限如何劃分？

---

## 參考資料

- **相關檔案：**
  - [StatCardList.cshtml](slnOpenInfo/Views/OpenData/StatCardList.cshtml)
  - [ReportBaseController.cs](slnOpenInfo/Controllers/ReportBase/ReportBaseController.cs)
  - [StatCardAppService.cs](OpenDataInputModel/Shared/Services/StatCardAppService.cs)
  - [AGENTS.md](AGENTS.md) - 架構概覽
  - [CHARTER.md](CHARTER.md) - 治理準則
  - [PRINCIPLES.md](PRINCIPLES.md) - 開發原則

- **外部文件：**
  - [Prometheus Best Practices](https://prometheus.io/docs/practices/naming/)
  - [Serilog ASP.NET Integration](https://github.com/serilog/serilog-aspnet)
  - [WCAG 2.1 Guidelines](https://www.w3.org/WAI/WCAG21/quickref/)

---

## 行動呼籲

請同儕審查以下項目：

1. **架構設計**：監控三層架構是否遺漏關鍵指標？
2. **安全性**：IP 白名單、日誌脫敏是否充分？
3. **效能影響**：Serilog + Prometheus 是否會影響請求延遲？
4. **可維護性**：診斷流程是否清晰？新成員能否快速上手？
5. **使用者體驗**：重試機制設計是否符合預期？
6. **時程評估**：4 週時程是否合理？是否有被低估的工作項？

**審查截止日期**：預計 7 個工作天後開始實作（{{DATE + 7 days}}）

**回饋方式**：請在此 issue 下方留言，或使用 GitHub Review 功能標註特定段落

---

## 附錄：技術細節範例

<details>
<summary>A. Prometheus Metrics 實作範例</summary>

```csharp
// ReportBaseController.cs
private static readonly Histogram CardLoadDuration = Metrics.CreateHistogram(
    "statcard_load_duration_seconds",
    "StatCard load duration in seconds",
    new HistogramConfiguration {
        LabelNames = new[] { "report_name", "status" },
        Buckets = Histogram.ExponentialBuckets(0.1, 2, 10)
    }
);

public ActionResult TourCard(string Card, string Parameter)
{
    var reportName = ControllerContext.RouteData.Values["controller"].ToString();
    
    using (CardLoadDuration.Labels(reportName, "loading").NewTimer())
    {
        try
        {
            var card = _statCardAppService.GetTourCard(Card, Parameter);
            CardLoadTotal.Labels(reportName, "success").Inc();
            return PartialView("_PartialStatCard", card);
        }
        catch (Exception ex)
        {
            CardLoadTotal.Labels(reportName, "error").Inc();
            Log.Error(ex, "TourCard failed");
            throw;
        }
    }
}
```

</details>

<details>
<summary>B. jQuery 重試機制實作範例</summary>

```javascript
// StatCardList.cshtml
function loadStatCard($container, reportName, url, retryCount = 0) {
    const maxRetries = 3;
    
    $.ajax({
        url: url,
        type: "GET",
        timeout: 10000,
        success: function (html) {
            $container.html(html);
        },
        error: function (xhr, status, error) {
            var canRetry = retryCount < maxRetries;
            var retryHtml = `
                <div class="card border-warning">
                    <div class="card-body">
                        <h2 class="card-title text-warning">載入失敗</h2>
                        <p>${status === 'timeout' ? '請求逾時' : '伺服器錯誤'}</p>
                    </div>
                    <div class="card-footer">
                        <button class="btn btn-retry" 
                                data-report="${reportName}"
                                data-url="${url}"
                                data-retry="${retryCount}"
                                ${!canRetry ? 'disabled' : ''}
                                aria-label="重新載入統計卡片">
                            ${canRetry ? '重新載入' : '已達重試上限'}
                        </button>
                    </div>
                </div>
            `;
            $container.html(retryHtml);
        }
    });
}

// 重試按鈕事件
$(document).on('click', '.btn-retry', function () {
    var $btn = $(this);
    var retryCount = parseInt($btn.data('retry')) + 1;
    var delay = Math.pow(2, retryCount) * 1000; // Exponential backoff
    
    setTimeout(function () {
        loadStatCard($('#' + $btn.data('report')), 
                     $btn.data('report'), 
                     $btn.data('url'), 
                     retryCount);
    }, delay);
});
```

</details>

<details>
<summary>C. Grafana Alert Query 範例</summary>

```promql
# Alert 1: 失敗率 > 5%
(
  sum(rate(statcard_load_total{result="error"}[5m])) 
  / 
  sum(rate(statcard_load_total[5m]))
) > 0.05

# Alert 2: P95 延遲 > 3 秒
histogram_quantile(0.95, 
  rate(statcard_load_duration_seconds_bucket[5m])
) > 3
```

</details>

---

_此計畫遵循 [CHARTER.md](../CHARTER.md) 與 [PRINCIPLES.md](../PRINCIPLES.md) 治理準則。_
