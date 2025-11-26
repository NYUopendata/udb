using System;
using System.Runtime.InteropServices;
using System.Diagnostics;

namespace ExportExcel.Test
{
    /// <summary>
    /// Console 視窗輔助類別
    /// 用於 WPF 應用程式顯示 Console 輸出
    /// </summary>
    public static class ConsoleHelper
    {
        [DllImport("kernel32.dll")]
        private static extern bool AllocConsole();

        [DllImport("kernel32.dll")]
        private static extern bool FreeConsole();

        [DllImport("kernel32.dll")]
        private static extern IntPtr GetConsoleWindow();

        private static bool _isConsoleVisible = false;

        /// <summary>
        /// 顯示 Console 視窗
        /// </summary>
        public static void Show()
        {
            if (!_isConsoleVisible)
            {
                AllocConsole();
                _isConsoleVisible = true;
                Console.WriteLine("=== ExportExcel 測試控制台 ===");
                Console.WriteLine($"時間: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
                Console.WriteLine("=============================\n");
            }
        }

        /// <summary>
        /// 隱藏 Console 視窗
        /// </summary>
        public static void Hide()
        {
            if (_isConsoleVisible)
            {
                FreeConsole();
                _isConsoleVisible = false;
            }
        }

        /// <summary>
        /// 檢查 Console 是否可見
        /// </summary>
        public static bool IsVisible => _isConsoleVisible;

        /// <summary>
        /// 寫入分隔線
        /// </summary>
        public static void WriteSeparator(char ch = '=', int length = 60)
        {
            Console.WriteLine(new string(ch, length));
        }

        /// <summary>
        /// 寫入標題
        /// </summary>
        public static void WriteTitle(string title)
        {
            WriteSeparator();
            Console.WriteLine($"  {title}");
            WriteSeparator();
        }

        /// <summary>
        /// 寫入成功訊息
        /// </summary>
        public static void WriteSuccess(string message)
        {
            var originalColor = Console.ForegroundColor;
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"✓ {message}");
            Console.ForegroundColor = originalColor;
        }

        /// <summary>
        /// 寫入錯誤訊息
        /// </summary>
        public static void WriteError(string message)
        {
            var originalColor = Console.ForegroundColor;
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"✗ {message}");
            Console.ForegroundColor = originalColor;
        }

        /// <summary>
        /// 寫入警告訊息
        /// </summary>
        public static void WriteWarning(string message)
        {
            var originalColor = Console.ForegroundColor;
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"⚠ {message}");
            Console.ForegroundColor = originalColor;
        }

        /// <summary>
        /// 寫入資訊訊息
        /// </summary>
        public static void WriteInfo(string message)
        {
            var originalColor = Console.ForegroundColor;
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"ℹ {message}");
            Console.ForegroundColor = originalColor;
        }

        /// <summary>
        /// 等待使用者按鍵
        /// </summary>
        public static void WaitForKey(string message = "按任意鍵繼續...")
        {
            Console.WriteLine($"\n{message}");
            Console.ReadKey();
        }
    }
}
