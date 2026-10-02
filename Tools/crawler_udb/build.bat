@echo off
REM UDB Crawler 打包執行檔腳本
REM 使用 PyInstaller 將 Python 應用程式打包成 .exe

echo ========================================
echo   UDB Crawler 執行檔打包工具
echo   v2026.2.9
echo ========================================
echo.

REM 檢查是否已安裝 PyInstaller
echo [檢查] 檢查 PyInstaller 是否已安裝...
pip show pyinstaller >nul 2>&1
if %errorlevel% neq 0 (
    echo [安裝] PyInstaller 未安裝，正在安裝...
    pip install pyinstaller
    if %errorlevel% neq 0 (
        echo [錯誤] PyInstaller 安裝失敗！
        pause
        exit /b 1
    )
) else (
    echo [確認] PyInstaller 已安裝
)

echo.
echo [清理] 清理舊的編譯檔案...
if exist build rmdir /s /q build
if exist dist rmdir /s /q dist
if exist __pycache__ rmdir /s /q __pycache__

echo [打包] 開始打包執行檔...
echo.
for /f %%I in ('powershell -NoProfile -Command "Get-Date -Format yyyyMMdd_HHmmss"') do set PACKAGE_TIMESTAMP=%%I
set "PACKAGE_DIR=dist"
set "DEPLOY_PATH=\\140.125.180.162\OpenInfo\03.驗證網站\表冊數據異動檢測工具"
pyinstaller build_exe.spec --clean --noconfirm --distpath "%PACKAGE_DIR%"

if %errorlevel% equ 0 (
    echo.
    echo ========================================
    echo [完成] 打包成功！
    echo ========================================
    echo.
    echo 執行檔位置: %PACKAGE_DIR%\UDB_Crawler.exe
    echo.
    
    REM 設定網路部署路徑
    echo [部署] 正在部署到網路路徑...
    echo 目標位置: %DEPLOY_PATH%
    echo.
    
    REM 檢查網路路徑是否存在
    if not exist "%DEPLOY_PATH%" (
        echo [建立] 目標資料夾不存在，正在建立...
        mkdir "%DEPLOY_PATH%" 2>nul
        if %errorlevel% neq 0 (
            echo [警告] 無法建立目標資料夾，請檢查網路連線和權限
            echo [提示] 執行檔仍在 dist\ 資料夾中
            goto :skip_deploy
        )
    )
    
    REM 複製執行檔
    echo [複製] 複製執行檔...
    copy /Y "%PACKAGE_DIR%\UDB_Crawler.exe" "%DEPLOY_PATH%\UDB_Crawler.exe" >nul
    if %errorlevel% equ 0 (
        echo [完成] 執行檔已複製到網路路徑
    ) else (
        echo [警告] 執行檔複製失敗
    )
    
    REM 複製 .env 設定檔
    if exist .env (
        echo [複製] 複製環境設定檔...
        copy /Y .env "%DEPLOY_PATH%\.env" >nul
        if %errorlevel% equ 0 (
            echo [完成] .env 已複製到網路路徑
        ) else (
            echo [警告] .env 複製失敗
        )
    )
    
    REM 複製說明文件
    if exist README.md (
        echo [複製] 複製使用說明...
        copy /Y README.md "%DEPLOY_PATH%\README.md" >nul
    )
    
    if exist BUILD_README.md (
        copy /Y BUILD_README.md "%DEPLOY_PATH%\BUILD_README.md" >nul
    )
    
    :skip_deploy
    
    REM 也保留本地副本
    if exist .env (
        copy .env "%PACKAGE_DIR%\.env" >nul
        echo [完成] 已自動複製 .env 到本次封裝資料夾
    )
    
    echo.
    echo ========================================
    echo 部署完成！
    echo ========================================
    echo 本地位置: %PACKAGE_DIR%\UDB_Crawler.exe
    echo 網路位置: %DEPLOY_PATH%\UDB_Crawler.exe
    echo.
) else (
    echo.
    echo [錯誤] 打包失敗！請檢查錯誤訊息。
    echo.
)

pause
