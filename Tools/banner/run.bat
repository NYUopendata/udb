@echo off
setlocal
cd /d "%~dp0"
if not exist ".env" (
    echo [錯誤] 找不到 .env，請先複製 .env.example 為 .env 並確認設定。
    pause
    exit /b 1
)
python -m pip install -r requirements.txt
if errorlevel 1 exit /b 1
python -m playwright install chromium
if errorlevel 1 exit /b 1
python gui.py
pause
