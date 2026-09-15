"""GUI for the UDB banner screenshot tool."""

import os
import queue
import threading
import tkinter as tk
from pathlib import Path
from tkinter import filedialog, messagebox, ttk

from dotenv import dotenv_values

from main import application_directory, run


class BannerApp:
    def __init__(self, root: tk.Tk) -> None:
        self.root = root
        self.root.title("一覽表截圖工具")
        self.root.geometry("760x570")
        self.root.minsize(680, 500)
        self.log_queue: queue.Queue[str] = queue.Queue()
        self.running = False
        self.settings = dotenv_values(application_directory() / ".env")

        self.source_year = tk.StringVar(value=self.settings.get("YEAR_FROM", "114"))
        self.target_year = tk.StringVar(value=self.settings.get("YEAR_TO", "115"))
        self.source_date = tk.StringVar(value=self.settings.get("DATE_FROM", "2025"))
        self.target_date = tk.StringVar(value=self.settings.get("DATE_TO", "2026"))
        self.banner_path = tk.StringVar(value=self.settings.get("BANNER_PATH", ""))
        self.output_dir = tk.StringVar(value=self.settings.get("OUTPUT_DIR", ""))
        self.year_pages = tk.StringVar(value=self.settings.get("YEAR_REPLACE_PAGES", "23"))
        self.status = tk.StringVar(value="待命")

        self._build_layout()
        self.root.after(100, self._drain_log)

    def _build_layout(self) -> None:
        self.root.columnconfigure(0, weight=1)
        self.root.rowconfigure(1, weight=1)

        header = ttk.Frame(self.root, padding=(20, 18, 20, 8))
        header.grid(row=0, column=0, sticky="ew")
        ttk.Label(header, text="一覽表截圖工具", font=("Microsoft JhengHei UI", 16, "bold")).pack(anchor="w")
        ttk.Label(header, text="設定年度、Banner 與輸出位置後，按下開始即可產生整頁截圖。", foreground="#555555").pack(anchor="w", pady=(5, 0))

        body = ttk.Frame(self.root, padding=(20, 8, 20, 10))
        body.grid(row=1, column=0, sticky="nsew")
        body.columnconfigure(1, weight=1)
        body.rowconfigure(6, weight=1)

        self._field(body, 0, "來源年度", self.source_year, "例如 114")
        self._field(body, 1, "目標年度", self.target_year, "例如 115")
        self._field(body, 2, "原始年份", self.source_date, "例如 2025")
        self._field(body, 3, "新年份", self.target_date, "例如 2026")
        self._path_field(body, 4, "Banner 圖片路徑", self.banner_path, self._choose_banner)
        self._path_field(body, 5, "輸出資料夾", self.output_dir, self._choose_output)
        self._field(body, 6, "需換年度的圖號", self.year_pages, "例如 23 或 23,24")

        ttk.Label(body, text="輸出說明").grid(row=7, column=0, sticky="nw", pady=(15, 5))
        ttk.Label(
            body,
            text="輸出位置最後會自動加上執行日期，例如 \\20260907。\n圖 23 會替換頁面文字、頁籤、下載項目與版權中的年度。",
            foreground="#555555",
        ).grid(row=7, column=1, columnspan=2, sticky="w", pady=(15, 5))

        self.log = tk.Text(body, height=9, state="disabled", wrap="word", background="#f7f7f7")
        self.log.grid(row=8, column=0, columnspan=3, sticky="nsew", pady=(10, 0))
        body.rowconfigure(8, weight=1)

        footer = ttk.Frame(self.root, padding=(20, 8, 20, 18))
        footer.grid(row=2, column=0, sticky="ew")
        footer.columnconfigure(0, weight=1)
        ttk.Label(footer, textvariable=self.status).grid(row=0, column=0, sticky="w")
        self.start_button = ttk.Button(footer, text="開始產生截圖", command=self._start)
        self.start_button.grid(row=0, column=1, padx=(12, 0))
        ttk.Button(footer, text="關閉", command=self.root.destroy).grid(row=0, column=2, padx=(8, 0))

    def _field(self, parent: ttk.Frame, row: int, label: str, variable: tk.StringVar, hint: str) -> None:
        ttk.Label(parent, text=label).grid(row=row, column=0, sticky="w", pady=7)
        ttk.Entry(parent, textvariable=variable).grid(row=row, column=1, sticky="ew", padx=(12, 8), pady=7)
        ttk.Label(parent, text=hint, foreground="#777777").grid(row=row, column=2, sticky="w", pady=7)

    def _path_field(self, parent: ttk.Frame, row: int, label: str, variable: tk.StringVar, browse) -> None:
        ttk.Label(parent, text=label).grid(row=row, column=0, sticky="w", pady=7)
        ttk.Entry(parent, textvariable=variable).grid(row=row, column=1, sticky="ew", padx=(12, 8), pady=7)
        ttk.Button(parent, text="瀏覽...", command=browse).grid(row=row, column=2, sticky="e", pady=7)

    def _choose_banner(self) -> None:
        selected = filedialog.askopenfilename(
            title="選擇 Banner 圖片",
            filetypes=[("圖片", "*.jpg *.jpeg *.png *.webp"), ("所有檔案", "*.*")],
        )
        if selected:
            self.banner_path.set(selected)

    def _choose_output(self) -> None:
        selected = filedialog.askdirectory(title="選擇輸出資料夾")
        if selected:
            self.output_dir.set(selected + "\\{date}")

    def _start(self) -> None:
        if self.running:
            return
        error = self._validate()
        if error:
            messagebox.showerror("設定不完整", error)
            return
        self.running = True
        self.start_button.configure(state="disabled")
        self.status.set("執行中，請稍候...")
        self._write_log("開始產生截圖...\n")
        thread = threading.Thread(target=self._run_worker, daemon=True)
        thread.start()

    def _validate(self) -> str:
        if not self.source_year.get().strip() or not self.target_year.get().strip():
            return "請填寫來源年度與目標年度。"
        if not Path(self.banner_path.get().strip()).is_file():
            return "Banner 圖片不存在，請重新選擇。"
        if not self.output_dir.get().strip():
            return "請選擇輸出資料夾。"
        return ""

    def _run_worker(self) -> None:
        os.environ["BANNER_PATH"] = self.banner_path.get().strip()
        os.environ["OUTPUT_DIR"] = self.output_dir.get().strip()
        os.environ["YEAR_FROM"] = self.source_year.get().strip()
        os.environ["YEAR_TO"] = self.target_year.get().strip()
        os.environ["DATE_FROM"] = self.source_date.get().strip()
        os.environ["DATE_TO"] = self.target_date.get().strip()
        os.environ["YEAR_REPLACE_PAGES"] = self.year_pages.get().strip()
        os.environ["HEADLESS"] = "true"
        try:
            run(log=self._queue_log)
            self.log_queue.put("__SUCCESS__")
        except Exception as error:
            self.log_queue.put(f"__ERROR__{error}")

    def _queue_log(self, message: str) -> None:
        self.log_queue.put(message)

    def _drain_log(self) -> None:
        try:
            while True:
                message = self.log_queue.get_nowait()
                if message == "__SUCCESS__":
                    self.running = False
                    self.start_button.configure(state="normal")
                    self.status.set("完成")
                    messagebox.showinfo("完成", "所有截圖已處理完成。")
                elif message.startswith("__ERROR__"):
                    self.running = False
                    self.start_button.configure(state="normal")
                    self.status.set("發生錯誤")
                    messagebox.showerror("執行失敗", message.removeprefix("__ERROR__"))
                else:
                    self._write_log(message)
        except queue.Empty:
            pass
        self.root.after(100, self._drain_log)

    def _write_log(self, message: str) -> None:
        self.log.configure(state="normal")
        self.log.insert("end", message + ("\n" if not message.endswith("\n") else ""))
        self.log.see("end")
        self.log.configure(state="disabled")


def main() -> None:
    root = tk.Tk()
    try:
        ttk.Style().theme_use("vista")
    except tk.TclError:
        pass
    BannerApp(root)
    root.mainloop()


if __name__ == "__main__":
    main()
