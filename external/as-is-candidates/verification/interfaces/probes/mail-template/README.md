# 催辦樣板隔離查證

目的：驗證原始`OpenDataVerifyUndoNotify.DownloadFile`讀取／寫入行為，作為WI-02外部通知介接風險證據。PASS表示確認舊例外，**不是寄信成功**。

在repository根目錄執行（本輪Linux／.NET SDK 10.0.402）：

```sh
dotnet build external/as-is-candidates/verification/interfaces/probes/mail-template/MailTemplateProbe.csproj --nologo --ignore-failed-sources
dotnet run --project external/as-is-candidates/verification/interfaces/probes/mail-template/MailTemplateProbe.csproj --no-build
```

程式有兩個獨立斷言：getter與setter均應拋出`System.NotImplementedException`。任何一項不符，程式以1結束；不會靠捕捉所有錯誤宣稱通過。若legacy來源日後改變，必須重新判斷該事實，不為讓探針通過而還原bug。

csproj只連結三個原始來源檔：樣板、IEmailNotification、ContactInfo。`EmailService`及其憑證完全不編譯；不引用舊專案或套件、不啟動舊網站。ConfigurationStub是編譯替身，存取AppSettings會立即失敗；測試顯式使用合成寄件者及example.invalid地址，不讀正式設定。

這是在現代runtime下對原始樣板的局部characterization，並非.NET Framework完整build／test，也不驗證SMTP、檔案系統、資料庫、API或正式入口。新服務的正常無附件通知應另有成功測試，不能沿用此探針作為新服務驗收。
