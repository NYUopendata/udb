# Nginx 不中斷服務維護方案（GCP 雲端環境）

## 一、負載平衡器架構（推薦）

### 方案 1：使用 GCP Load Balancer + 多實例

**架構說明：**
```
                    GCP Load Balancer
                           |
        +------------------+------------------+
        |                  |                  |
   Nginx Instance 1   Nginx Instance 2   Nginx Instance 3
   (IP_Web Server)    (IP_Web Server)    (IP_Web Server)
```

**不中斷維護步驟：**

1. **準備階段**
   - 確認至少有 2 個以上的 Nginx 實例在 Load Balancer 後端
   - 確認 Health Check 正常運作
   - 備份 Nginx 配置檔案

2. **滾動更新（Rolling Update）**
   ```
   步驟 1: 將 Instance 1 從 Load Balancer 移除
   步驟 2: 等待現有連線結束（約 30-60 秒）
   步驟 3: 更新/維護 Instance 1
   步驟 4: 測試 Instance 1 正常運作
   步驟 5: 將 Instance 1 加回 Load Balancer
   步驟 6: 重複步驟 1-5 處理 Instance 2, 3...
   ```

3. **GCP Console 操作**
   ```
   1. 進入 Compute Engine > Instance groups
   2. 選擇目標 Instance Group
   3. 點擊「Edit」> 「Rolling update」
   4. 設定：
      - Maximum surge: 1
      - Maximum unavailable: 1
      - Update interval: 60 seconds
   5. 開始滾動更新
   ```

**優點：**
- ✓ 完全零停機
- ✓ 自動流量切換
- ✓ GCP 原生支援
- ✓ 易於管理與擴展

---

## 二、單實例不中斷方案

### 方案 2：Nginx 平滑重啟（Graceful Reload）

**操作指令：**
```bash
# 測試配置檔案
sudo nginx -t

# 平滑重啟（不中斷服務）
sudo nginx -s reload

# 或使用 systemctl
sudo systemctl reload nginx
```

**原理說明：**
- Nginx 收到 reload 信號後，會啟動新的 worker process
- 舊的 worker process 繼續處理現有連線
- 新的連線由新 worker process 處理
- 舊 worker 處理完所有連線後自動關閉
- **連線不會中斷**

**限制：**
- 僅適用於配置更新
- 不適用於 Nginx 版本升級
- 不適用於系統重啟

---

## 三、藍綠部署（Blue-Green Deployment）

### 方案 3：使用 GCP Load Balancer 切換

**架構說明：**
```
                 GCP Load Balancer
                        |
        +---------------+---------------+
        |                               |
    藍色環境                          綠色環境
 (目前線上服務)                    (新版本測試)
    Nginx Blue                       Nginx Green
```

**部署步驟：**

1. **部署綠色環境**
   ```bash
   # 在新的 GCP Instance 上部署新版本
   gcloud compute instances create nginx-green \
       --image-family=debian-11 \
       --zone=asia-east1-a
   
   # 安裝並設定 Nginx
   # 完整測試綠色環境
   ```

2. **切換流量**
   ```bash
   # 方式 1: 使用 Load Balancer 權重調整（逐步切換）
   - Blue: 100% -> 80% -> 50% -> 20% -> 0%
   - Green: 0% -> 20% -> 50% -> 80% -> 100%
   
   # 方式 2: 使用 DNS 切換（需要 TTL 時間）
   # 方式 3: 使用 GCP Cloud Load Balancing Backend Service
   ```

3. **回滾方案**
   - 如果綠色環境有問題，立即切回藍色環境
   - 藍色環境保持運作至綠色環境穩定為止

**優點：**
- ✓ 完全零風險
- ✓ 可快速回滾
- ✓ 可進行充分測試

**缺點：**
- ⚠ 需要雙倍資源（暫時）
- ⚠ 成本較高

---

## 四、GCP 特定功能應用

### 方案 4：使用 Managed Instance Group (MIG)

**設定步驟：**

1. **建立 Instance Template**
   ```bash
   gcloud compute instance-templates create nginx-template \
       --image-family=debian-11 \
       --machine-type=e2-medium \
       --metadata-from-file startup-script=install-nginx.sh
   ```

2. **建立 Managed Instance Group**
   ```bash
   gcloud compute instance-groups managed create nginx-mig \
       --base-instance-name=nginx \
       --size=3 \
       --template=nginx-template \
       --zone=asia-east1-a
   ```

3. **設定自動修復（Auto-healing）**
   ```bash
   gcloud compute instance-groups managed set-autohealing nginx-mig \
       --health-check=nginx-health-check \
       --initial-delay=300
   ```

4. **執行滾動更新**
   ```bash
   # 更新 Template
   gcloud compute instance-templates create nginx-template-v2 \
       --image-family=debian-11 \
       --metadata-from-file startup-script=install-nginx-v2.sh
   
   # 滾動更新
   gcloud compute instance-groups managed rolling-action start-update nginx-mig \
       --version=template=nginx-template-v2 \
       --max-surge=1 \
       --max-unavailable=1
   ```

**優點：**
- ✓ 完全自動化
- ✓ 支援自動擴展
- ✓ 自動修復故障實例
- ✓ GCP 原生整合

---

## 五、監控與驗證

### Health Check 設定（關鍵）

**Nginx Health Check 端點：**
```nginx
# /etc/nginx/conf.d/health.conf
server {
    listen 80;
    
    location /health {
        access_log off;
        return 200 "healthy\n";
        add_header Content-Type text/plain;
    }
}
```

**GCP Health Check 設定：**
```bash
gcloud compute health-checks create http nginx-health-check \
    --port=80 \
    --request-path=/health \
    --check-interval=10s \
    --timeout=5s \
    --unhealthy-threshold=3 \
    --healthy-threshold=2
```

### 監控指標

**必須監控的項目：**
1. **連線狀態**
   - Active connections
   - Requests per second
   - Response time

2. **錯誤率**
   - 4xx errors
   - 5xx errors
   - Timeout errors

3. **系統資源**
   - CPU 使用率
   - Memory 使用率
   - Disk I/O

**GCP Monitoring 設定：**
```bash
# 安裝 Ops Agent（用於收集 Nginx 日誌）
curl -sSO https://dl.google.com/cloudagents/add-google-cloud-ops-agent-repo.sh
sudo bash add-google-cloud-ops-agent-repo.sh --also-install

# 設定 Nginx 日誌收集
sudo vi /etc/google-cloud-ops-agent/config.yaml
```

---

## 六、維護清單（Checklist）

### 更新前檢查
- [ ] 確認至少有 2 個以上實例運作
- [ ] 備份目前的 Nginx 配置
- [ ] 測試新配置在測試環境正常
- [ ] 確認 Health Check 正常
- [ ] 確認 Load Balancer 運作正常
- [ ] 準備回滾方案

### 更新中檢查
- [ ] 監控連線數變化
- [ ] 監控錯誤率
- [ ] 監控回應時間
- [ ] 確認舊連線正常結束
- [ ] 確認新連線正常處理

### 更新後檢查
- [ ] 驗證所有實例正常運作
- [ ] 驗證 Health Check 全部通過
- [ ] 檢查錯誤日誌
- [ ] 效能測試
- [ ] 使用者回饋確認

---

## 七、緊急回滾程序

**快速回滾步驟：**

1. **Load Balancer 層級回滾**
   ```bash
   # 立即將有問題的實例從 backend 移除
   gcloud compute backend-services remove-backend nginx-backend \
       --instance-group=nginx-mig-new \
       --global
   
   # 確認舊版本 backend 承接流量
   gcloud compute backend-services describe nginx-backend --global
   ```

2. **Instance 層級回滾**
   ```bash
   # 停止問題實例
   gcloud compute instances stop nginx-new-1 --zone=asia-east1-a
   
   # 從快照恢復
   gcloud compute instances create nginx-restored \
       --source-snapshot=nginx-backup-snapshot \
       --zone=asia-east1-a
   ```

3. **配置檔案回滾**
   ```bash
   # 使用 Git 管理配置
   cd /etc/nginx
   git log --oneline
   git checkout <commit-hash> -- nginx.conf
   sudo nginx -t
   sudo nginx -s reload
   ```

---

## 八、最佳實務建議

### 建議採用方案

**對於 IP_Web / HEIP_Web 系統：**

1. **生產環境（推薦）：方案 1 + 方案 4**
   - 使用 GCP Load Balancer
   - 至少 3 個 Nginx 實例
   - 使用 Managed Instance Group
   - 配置自動擴展和修復

2. **測試環境：方案 2**
   - 單實例平滑重啟
   - 成本較低

3. **重大更新：方案 3**
   - 藍綠部署
   - 降低風險

### 成本考量

**最小配置（約 $50-80/月）：**
- 2 個 e2-medium 實例
- 1 個 Load Balancer
- Health Check

**建議配置（約 $150-200/月）：**
- 3 個 e2-medium 實例（MIG）
- 1 個 Load Balancer
- Auto-scaling (min: 3, max: 6)
- Cloud Monitoring

---

## 九、相關文件連結

- GCP Load Balancing 文件：https://cloud.google.com/load-balancing/docs
- Nginx 平滑重啟文件：http://nginx.org/en/docs/control.html
- GCP Managed Instance Groups：https://cloud.google.com/compute/docs/instance-groups

---

**備註：**
- 本文件假設使用 GCP 雲端環境
- 建議搭配 CI/CD 工具（如 Cloud Build）自動化部署
- 定期演練回滾程序
- 保持配置檔案版本控制（Git）
