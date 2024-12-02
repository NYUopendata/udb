var open = 'Y'; // 'Y' 顯示彈窗, 'N' 隱藏彈窗
var currentUrl = window.location.href;

document.addEventListener('DOMContentLoaded', function() {
    if (open === 'N') {
        return; // 如果 'N'，不顯示彈窗
    }

    // 建立彈窗元素
    var modal = document.createElement('div');
    modal.classList.add('modal');

    // 樣式設定
    var style = document.createElement('style');
    style.innerHTML = `
      /* 自定義彈窗樣式 */
     .modal {
        display: none;
        position: fixed;
        z-index: 1100; /* 试着设置一个更高的值 */
        left: 0;
        top: 0;
        width: 100%;
        height: 100%;
        overflow: auto;
        background-color: rgba(0, 0, 0, 0.5);
        padding-top: 60px;
      }

      .modal-content {
          background-color: #fff;
          margin: 5% auto;
          border: 1px solid #888;
          width: 80%;
          max-width: 800px; /* 最大寬度 */
          max-height: 80%; /* 最大高度 */
          font-family: Arial, sans-serif;
          display: flex;
          flex-direction: column;
      }

      .modal-header {
          padding: 10px;
          background-color: #009dff;
          color: white;
          display: flex;
          justify-content: space-between; /* 標題和關閉按鈕分別放置 */
          align-items: center;
          font-size: 24px;
      }

      .modal-header .close {
          font-size: 30px; /* 加大關閉按鈕 */
          font-weight: bold;
          color: white;
          cursor: pointer;
          padding: 0 10px;
      }

      .modal-header .close:hover,
      .modal-header .close:focus {
          color: #000;
          text-decoration: none;
      }

      .modal-body {
          padding: 20px;
          font-size: 18px; /* 加大文本字體 */
          overflow-y: auto; /* 內容過多，允許滾動 */
          flex-grow: 1; /* 內容區域填滿剩餘空間 */
      }

      .modal-footer {
          padding: 10px;
          background-color: #f1f1f1;
          text-align: right;
      }

        /* 響應式設定 */
      @media (max-width: 600px) {
          .modal-content {
              width: 95%;
              margin: 20% auto;
          }

          .modal-body {
              font-size: 16px;
          }

          .modal-header {
              font-size: 20px;
          }

          .modal-header .close {
              font-size: 25px;
          }
      }
    `;
    document.head.appendChild(style);

    // 判斷當前網址是否包含 'ulist'
    if (currentUrl.includes('ulist')) {
        // 一覽表 彈窗的內容
        modal.innerHTML = `
            <div class="modal-content">
                <div class="modal-header">
                    <span class="modal-title">重要公告</span>
                    <span class="close">&times;</span>
                </div>
                <div class="modal-body">
                    <p>
                      近期收到主旨是【教育部 113 學年 大專校院 人員通訊錄】這封信件，疑似釣魚信件，此信件非大專校院一覽表作業小組寄出，請勿下載檔案！！！<br><br>
                      非檢核期間，大專校院一覽表作業小組不會主動寄送信件，請知悉。
                    </p>
                </div>
            </div>
        `;
    } else if (currentUrl.includes('udata')) {
        // 資訊公開 彈窗內容
        modal.innerHTML = `
            <div class="modal-content">
                <div class="modal-header">
                    <span class="modal-title">重要公告</span>
                    <span class="close">&times;</span>
                </div>
                <div class="modal-body">
                    <p>
                      近期收到主旨是【教育部 113 學年 大專校院 人員通訊錄】這封信件，疑似釣魚信件，此信件非資訊公開平臺作業小組寄出，請勿下載檔案！！！<br><br>
                      非檢核期間，資訊公開平臺作業小組不會主動寄送信件，請知悉。
                    </p>
                </div>
            </div>
        `;
    } else {
        // 整合頁 彈窗內容
        modal.innerHTML = `
            <div class="modal-content">
                <div class="modal-header">
                    <span class="modal-title">重要公告</span>
                    <span class="close">&times;</span>
                </div>
                <div class="modal-body">
                    <p>
                      近期收到主旨是【教育部 113 學年 大專校院 人員通訊錄】這封信件，疑似釣魚信件，此信件非資訊公開平臺作業小組寄出，請勿下載檔案！！！<br><br>
                      非檢核期間，大專校院校務資訊公開平臺暨大專校院一覽表作業小組不會主動寄送信件，請知悉。
                    </p>
                </div>
            </div>
        `;
    }
    
    // 加入 modal 到頁面
    document.body.appendChild(modal);

    // 關閉按鈕
    var closeBtn = modal.getElementsByClassName("close")[0];

    // 打開彈窗
    modal.style.display = "block";

    // 點擊 <span> (x)=>關閉彈窗
    closeBtn.onclick = function() {
        modal.style.display = "none";
    }

    // 點擊視窗外=>關閉彈窗
    window.onclick = function(event) {
        if (event.target == modal) {
            modal.style.display = "none";
        }
    }
});
