/**
 * StatCardLoader - 現代化統計卡片載入器
 * 使用 fetch API + AbortController 實作 timeout 與錯誤處理
 * @version 1.0.0
 */
(function (window) {
  "use strict";

  // Polyfill for crypto.randomUUID (IE11/舊瀏覽器支援)
  const generateUUID = () => {
    if (window.crypto && window.crypto.randomUUID) {
      return window.crypto.randomUUID();
    }
    // Fallback UUID v4 implementation
    return "xxxxxxxx-xxxx-4xxx-yxxx-xxxxxxxxxxxx".replace(
      /[xy]/g,
      function (c) {
        const r = (Math.random() * 16) | 0;
        const v = c === "x" ? r : (r & 0x3) | 0x8;
        return v.toString(16);
      },
    );
  };

  // Polyfill for fetch (降級到 XMLHttpRequest)
  const fetchPolyfill = (url, options) => {
    if (window.fetch) {
      return window.fetch(url, options);
    }

    // XMLHttpRequest fallback
    return new Promise((resolve, reject) => {
      const xhr = new XMLHttpRequest();
      const timeout = options.timeout || 30000;
      let timeoutId;

      xhr.open(options.method || "GET", url, true);

      // 設定 headers
      if (options.headers) {
        Object.keys(options.headers).forEach((key) => {
          xhr.setRequestHeader(key, options.headers[key]);
        });
      }

      xhr.onload = function () {
        clearTimeout(timeoutId);
        resolve({
          ok: xhr.status >= 200 && xhr.status < 300,
          status: xhr.status,
          statusText: xhr.statusText,
          text: () => Promise.resolve(xhr.responseText),
          headers: {
            get: (name) => xhr.getResponseHeader(name),
          },
        });
      };

      xhr.onerror = function () {
        clearTimeout(timeoutId);
        reject(new Error("Network request failed"));
      };

      // Timeout 處理
      timeoutId = setTimeout(() => {
        xhr.abort();
        reject(new Error("Request timeout"));
      }, timeout);

      // Abort controller 模擬
      if (options.signal) {
        options.signal.addEventListener("abort", () => {
          xhr.abort();
          reject(new Error("Request aborted"));
        });
      }

      xhr.send(options.body || null);
    });
  };

  class StatCardLoader {
    constructor(options = {}) {
      this.timeout = options.timeout || 30000; // 30 秒
      this.maxRetries = options.maxRetries || 3;
      this.retryDelay = options.retryDelay || 2000; // 初始 2 秒
      this.concurrency = options.concurrency || 3; // 並發請求數限制
      this.correlationId = generateUUID();

      // 請求池狀態
      this.activeRequests = 0;
      this.queue = [];
      this.completedCount = 0;
      this.totalCount = 0;
    }

    /**
     * 載入單一卡片（內部方法，不含重試）
     * @param {HTMLElement} cardElement - 卡片 DOM 元素
     * @param {string} url - API endpoint URL
     * @returns {Promise<void>}
     * @private
     */
    async _loadCardOnce(cardElement, url) {
      const reportName = cardElement.id;
      const startTime = performance.now();

      const controller = new AbortController();
      const timeoutId = setTimeout(() => controller.abort(), this.timeout);

      const response = await fetchPolyfill(url, {
        method: "GET",
        headers: {
          "X-Correlation-Id": this.correlationId,
          "X-Requested-With": "XMLHttpRequest",
        },
        signal: controller.signal,
        timeout: this.timeout,
      });

      clearTimeout(timeoutId);

      if (!response.ok) {
        throw new Error(`HTTP ${response.status}: ${response.statusText}`);
      }

      const html = await response.text();
      const duration = performance.now() - startTime;

      // 成功：替換 HTML
      cardElement.innerHTML = html;

      // 結構化日誌（開發環境）
      this._logSuccess(reportName, url, duration);
    }

    /**
     * 載入單一卡片（包含自動重試）
     * @param {HTMLElement} cardElement - 卡片 DOM 元素
     * @param {string} url - API endpoint URL
     * @returns {Promise<void>}
     */
    async loadCard(cardElement, url) {
      const reportName = cardElement.id;
      const startTime = performance.now();

      try {
        await this._loadCardOnce(cardElement, url);
      } catch (error) {
        const duration = performance.now() - startTime;
        this._logError(reportName, url, error, duration);
        
        // 啟動自動重試機制
        await this.retryCard(cardElement, url, 0);
      }
    }

    /**
     * 載入所有卡片（使用並發控制池）
     * @param {string} selector - CSS 選擇器
     * @param {Function} onProgress - 進度回調函數 (completed, total)
     * @returns {Promise<void>}
     */
    async loadAllCards(selector = ".partialContents", onProgress = null) {
      const cardElements = document.querySelectorAll(selector);
      const tasks = [];

      // 建立任務列表
      cardElements.forEach((card) => {
        const url = card.getAttribute("data-url");
        if (url && url.length > 0) {
          tasks.push({ card, url });
        }
      });

      this.totalCount = tasks.length;
      this.completedCount = 0;
      this.queue = [...tasks];

      // 啟動並發池
      const workers = [];
      for (let i = 0; i < this.concurrency; i++) {
        workers.push(this._worker(onProgress));
      }

      // 等待所有 worker 完成
      await Promise.all(workers);

      console.log(`[StatCardLoader] All ${this.totalCount} cards loaded`);
    }

    /**
     * Worker 函數 - 從 queue 取出任務並執行
     * @private
     */
    async _worker(onProgress) {
      while (this.queue.length > 0) {
        const task = this.queue.shift();
        if (!task) break;

        this.activeRequests++;

        try {
          await this.loadCard(task.card, task.url);
        } catch (error) {
          // 錯誤已在 loadCard 中處理
        } finally {
          this.activeRequests--;
          this.completedCount++;

          // 呼叫進度回調
          if (onProgress && typeof onProgress === "function") {
            onProgress(this.completedCount, this.totalCount);
          }

          // 記錄進度
          this._logProgress();
        }
      }
    }

    /**
     * 記錄載入進度
     * @private
     */
    _logProgress() {
      const percentage = Math.round(
        (this.completedCount / this.totalCount) * 100,
      );
      console.log(
        `[StatCardLoader] Progress: ${this.completedCount}/${this.totalCount} (${percentage}%) | Active: ${this.activeRequests}`,
      );
    }

    /**
     * 重試載入卡片（exponential backoff）
     * @param {HTMLElement} cardElement - 卡片 DOM 元素
     * @param {string} url - API endpoint URL
     * @param {number} retryCount - 當前重試次數
     * @returns {Promise<void>}
     */
    async retryCard(cardElement, url, retryCount = 0) {
      if (retryCount >= this.maxRetries) {
        this.renderError(
          cardElement,
          url,
          new Error("Max retries exceeded"),
          true,
        );
        return;
      }

      // Exponential backoff: 2^n * retryDelay
      const delay = Math.pow(2, retryCount) * this.retryDelay;

      // 顯示重試訊息
      this._showRetryMessage(cardElement, retryCount + 1, delay);

      await new Promise((resolve) => setTimeout(resolve, delay));

      try {
        await this._loadCardOnce(cardElement, url);
      } catch (error) {
        await this.retryCard(cardElement, url, retryCount + 1);
      }
    }

    /**
     * 渲染錯誤 UI
     * @param {HTMLElement} cardElement - 卡片 DOM 元素
     * @param {string} url - API endpoint URL
     * @param {Error} error - 錯誤物件
     * @param {boolean} maxRetriesExceeded - 是否已達最大重試次數
     */
    renderError(cardElement, url, error, maxRetriesExceeded = false) {
      const reportName = cardElement.id;
      const errorMessage = maxRetriesExceeded
        ? "載入失敗，已達最大重試次數。請稍後重新整理頁面再試。"
        : "載入失敗，請稍後再試。";

      const errorHtml = `
                <div class="card h-100 card-error" role="alert">
                    <div class="card-body">
                        <h2 class="card-title">
                            <i class="fa fa-exclamation-triangle" aria-hidden="true"></i>
                            <strong>載入錯誤</strong>
                        </h2>
                        <p class="card-text" aria-live="polite">${errorMessage}</p>
                        ${
                          !maxRetriesExceeded
                            ? `
                            <button class="btn btn-outline-primary btn-sm retry-btn" 
                                    data-report="${reportName}" 
                                    data-url="${this._escapeHtml(url)}"
                                    tabindex="0"
                                    aria-label="重新載入 ${reportName}">
                                <i class="fa fa-refresh" aria-hidden="true"></i> 重新載入
                            </button>
                        `
                            : ""
                        }
                    </div>
                </div>
            `;

      cardElement.innerHTML = errorHtml;

      // 綁定重試按鈕事件
      if (!maxRetriesExceeded) {
        const retryBtn = cardElement.querySelector(".retry-btn");
        if (retryBtn) {
          retryBtn.addEventListener("click", () =>
            this._handleRetry(cardElement, url),
          );
          retryBtn.addEventListener("keydown", (e) => {
            if (e.key === "Enter" || e.key === " ") {
              e.preventDefault();
              this._handleRetry(cardElement, url);
            }
          });
        }
      }
    }

    /**
     * 處理重試按鈕點擊
     * @private
     */
    _handleRetry(cardElement, url) {
      // 顯示 loading
      cardElement.innerHTML =
        '<div class="loader keyframes loader-style"></div>';
      
      // 手動重試：直接嘗試載入，不延遲
      this._loadCardOnce(cardElement, url).catch(() => {
        // 如果失敗，啟動自動重試機制
        this.retryCard(cardElement, url, 0);
      });
    }

    /**
     * 顯示重試訊息
     * @private
     */
    _showRetryMessage(cardElement, retryCount, delay) {
      const seconds = Math.ceil(delay / 1000);
      const messageHtml = `
                <div class="card h-100">
                    <div class="card-body text-center">
                        <div class="spinner-border text-primary mb-3" role="status">
                            <span class="visually-hidden">載入中...</span>
                        </div>
                        <p class="card-text" aria-live="polite">
                            正在重試... (${retryCount}/${this.maxRetries})<br>
                            <small class="text-muted">${seconds} 秒後重試</small>
                        </p>
                    </div>
                </div>
            `;
      cardElement.innerHTML = messageHtml;
    }

    /**
     * 記錄成功日誌
     * @private
     */
    _logSuccess(reportName, url, duration) {
      console.log(
        JSON.stringify({
          level: "info",
          message: "StatCard loaded successfully",
          reportName: reportName,
          url: this._sanitizeUrl(url),
          correlationId: this.correlationId,
          duration: Math.round(duration),
          timestamp: new Date().toISOString(),
        }),
      );
    }

    /**
     * 記錄錯誤日誌
     * @private
     */
    _logError(reportName, url, error, duration) {
      console.error(
        JSON.stringify({
          level: "error",
          message: "StatCard load failed",
          reportName: reportName,
          url: this._sanitizeUrl(url),
          correlationId: this.correlationId,
          errorMessage: error.message,
          errorType: error.name,
          statusCode: error.status || "N/A",
          duration: Math.round(duration),
          timestamp: new Date().toISOString(),
        }),
      );
    }

    /**
     * URL 脫敏（移除敏感參數）
     * @private
     */
    _sanitizeUrl(url) {
      try {
        const urlObj = new URL(url, window.location.origin);
        // 移除完整 Parameter，只保留路徑
        urlObj.search = "";
        return urlObj.pathname;
      } catch (e) {
        return url.split("?")[0]; // fallback
      }
    }

    /**
     * HTML 轉義
     * @private
     */
    _escapeHtml(text) {
      const map = {
        "&": "&amp;",
        "<": "&lt;",
        ">": "&gt;",
        '"': "&quot;",
        "'": "&#039;",
      };
      return text.replace(/[&<>"']/g, (m) => map[m]);
    }
  }

  // 全域暴露
  window.StatCardLoader = StatCardLoader;
})(window);
