# Tools

本資料夾放置本倉庫的輔助腳本/工具。

## Run-ImportExcel-UnitTests.ps1

用途：在 Windows + Visual Studio 2022（或 Build Tools）環境下，完成指定測試專案（csproj）的還原、建置與測試執行，並輸出 TRX 與失敗摘要（純文字）。

### 需求

- Visual Studio 2022（或 Build Tools）含 MSBuild 與 VSTest
- 允許執行 PowerShell 腳本（可用 `-ExecutionPolicy Bypass`）

### 用法

在 repo root 執行：

- `powershell -NoProfile -ExecutionPolicy Bypass -File "Tools/Run-ImportExcel-UnitTests.ps1"`

可選參數：

- `-Configuration Debug|Release`（預設 `Debug`）
- `-Platform AnyCPU|x86|x64`（預設 `AnyCPU`）
- `-TestProjectPath <path>`（預設 `ImportExcel.UnitTests/ImportExcel.UnitTests.csproj`；可用 repo root 相對路徑或絕對路徑）
- `-TestDllPath <path>`（可選；當測試 DLL 名稱/位置無法由 csproj 正確推導時使用）

範例：

- `powershell -NoProfile -ExecutionPolicy Bypass -File "Tools/Run-ImportExcel-UnitTests.ps1" -Configuration Debug -Platform AnyCPU`
- `powershell -NoProfile -ExecutionPolicy Bypass -File "Tools/Run-ImportExcel-UnitTests.ps1" -TestProjectPath "ImportExcel.Specifications.UnitTests/ImportExcel.Specifications.UnitTests.csproj"`

### 輸出

- TRX：`TestResults/<TestProjectName>/<TestProjectName>_<Configuration>_<Platform>.trx`
- 失敗摘要（純文字）：同一路徑，副檔名為 `.failures.txt`
  - 若無失敗，內容為 `No failed tests.`

### 退出碼

- `0`：全部測試通過
- `1`：測試有失敗，或還原/建置/執行任一步驟失敗

## 覆蓋率產生（ImportExcel Functional / Unit）

### 需求

- Visual Studio 2022（含 `vstest.console.exe`）
- 已有測試 DLL（預設 Debug/AnyCPU）
- 已安裝的本機工具：`.tools/coverlet.exe`、`.tools/reportgenerator.exe`

### 產生 Cobertura（範例）

> 路徑請依實際 VS 版本調整；以下以 Community 版為例。

- Functional Tests

  ```powershell
  $vstest = "C:\Program Files\Microsoft Visual Studio\2022\Community\Common7\IDE\Extensions\TestPlatform\vstest.console.exe"
  .\.tools\coverlet.exe "ImportExcel.functionalTests\bin\Debug\ImportExcel.FunctionalTests.dll" `
    --target $vstest `
    --targetargs "`"ImportExcel.functionalTests\bin\Debug\ImportExcel.FunctionalTests.dll`" /InIsolation" `
    --format cobertura `
    --output "TestResults\coverage\importexcel.functional.cobertura.xml"
  ```

- Unit Tests

  ```powershell
  $vstest = "C:\Program Files\Microsoft Visual Studio\2022\Community\Common7\IDE\Extensions\TestPlatform\vstest.console.exe"
  .\.tools\coverlet.exe "ImportExcel.UnitTests\bin\Debug\ImportExcel.UnitTests.dll" `
    --target $vstest `
    --targetargs "`"ImportExcel.UnitTests\bin\Debug\ImportExcel.UnitTests.dll`" /InIsolation" `
    --format cobertura `
    --output "TestResults\coverage\importexcel.unit.cobertura.xml"
  ```

> 若看到 `BadImageFormatException` 針對外部組件（例：Microsoft.Web.Infrastructure），屬於警告，可忽略；覆蓋率仍會產出。

### 產生 HTML 報表

- 功能測試：

  ```powershell
  .\.tools\reportgenerator.exe `
    '-reports:TestResults\coverage\importexcel.functional.cobertura.xml' `
    '-targetdir:TestResults\coverage\functional' `
    '-reporttypes:HtmlSummary'
  Move-Item -Force TestResults\coverage\functional\summary.html TestResults\coverage\functional-tests-summary.html
  ```

- 單元測試：

  ```powershell
  .\.tools\reportgenerator.exe `
    '-reports:TestResults\coverage\importexcel.unit.cobertura.xml' `
    '-targetdir:TestResults\coverage\unit' `
    '-reporttypes:HtmlSummary'
  Move-Item -Force TestResults\coverage\unit\summary.html TestResults\coverage\unittests-summary.html
  ```

### 合併報表（可選）

```powershell
\.tools\reportgenerator.exe `
  '-reports:TestResults\coverage\importexcel.functional.cobertura.xml;TestResults\coverage\importexcel.unit.cobertura.xml' `
  '-targetdir:TestResults\coverage\report' `
  '-reporttypes:HtmlSummary'
```

輸出：`TestResults/coverage/report/summary.html`（合併版）；單獨版則為 `functional-tests-summary.html`、`unittests-summary.html`。
