"""UDB banner replacement and full-page screenshot tool."""

import base64
import os
import re
import sys
from datetime import datetime
from pathlib import Path
from dotenv import load_dotenv
from playwright.sync_api import Page, TimeoutError as PlaywrightTimeoutError, sync_playwright


PAGE_PATTERN = re.compile(r"^PAGE_(\d+)_URL$")


def application_directory() -> Path:
    executable = sys.executable if getattr(sys, "frozen", False) else __file__
    return Path(executable).resolve().parent


def required_setting(name: str) -> str:
    value = os.getenv(name, "").strip()
    if not value:
        raise ValueError(f"缺少必要設定：{name}")
    return value


def page_urls() -> list[tuple[int, str]]:
    pages = []
    for name, value in os.environ.items():
        match = PAGE_PATTERN.match(name)
        if match and value.strip():
            pages.append((int(match.group(1)), value.strip()))
    return sorted(pages)


def output_directory() -> Path:
    template = required_setting("OUTPUT_DIR")
    date_text = datetime.now().strftime("%Y%m%d")
    return Path(template.replace("{date}", date_text))


def image_data_uri(image_path: str) -> str:
    path = Path(image_path)
    if not path.is_file():
        raise FileNotFoundError(f"找不到 banner 圖片：{path}")
    encoded = base64.b64encode(path.read_bytes()).decode("ascii")
    extension = path.suffix.lower().lstrip(".") or "jpeg"
    media_type = "image/jpeg" if extension in {"jpg", "jpeg"} else f"image/{extension}"
    return f"data:{media_type};base64,{encoded}"


def replace_banner(page: Page, banner_uri: str) -> int:
    return page.evaluate(
        """(bannerUri) => {
            const candidates = [...document.images].filter((image) => {
                const text = `${image.src} ${image.alt} ${image.className} ${image.id}`.toLowerCase();
                return text.includes('banner') || text.includes('header') || image.width > 600;
            });
            const targets = candidates.length ? candidates.slice(0, 1) : [...document.images].slice(0, 1);
            targets.forEach((image) => {
                image.src = bannerUri;
                image.removeAttribute('srcset');
                image.style.objectFit = 'cover';
            });
            return targets.length;
        }""",
        banner_uri,
    )


def replace_year(page: Page, source: str, target: str) -> int:
    return page.evaluate(
        """({source, target}) => {
            const replaceValue = (value) => value.split(source).join(target);
            let count = 0;
            const replaceText = (value) => {
                const replaced = replaceValue(value);
                if (replaced !== value) count += 1;
                return replaced;
            };

            document.title = replaceText(document.title);
            const walker = document.createTreeWalker(document.body, NodeFilter.SHOW_TEXT);
            while (walker.nextNode()) {
                const node = walker.currentNode;
                node.nodeValue = replaceText(node.nodeValue);
            }

            document.querySelectorAll("*").forEach((element) => {
                for (const attribute of [...element.attributes]) {
                    const replaced = replaceValue(attribute.value);
                    if (replaced !== attribute.value) {
                        element.setAttribute(attribute.name, replaced);
                        count += 1;
                    }
                }
                if ("value" in element && typeof element.value === "string") {
                    element.value = replaceText(element.value);
                }
            });
            return count;
        }""",
        {"source": source, "target": target},
    )


def replace_years(page: Page, replacements: list[tuple[str, str]]) -> int:
    total = 0
    for source, target in replacements:
        if source and target and source != target:
            total += replace_year(page, source, target)
    return total


def wait_for_page(page: Page) -> None:
    try:
        page.wait_for_load_state("networkidle", timeout=30000)
    except PlaywrightTimeoutError:
        page.wait_for_load_state("domcontentloaded", timeout=10000)
    page.wait_for_timeout(1000)


def screenshot_page(page: Page, url: str, output_path: Path, banner_uri: str, should_replace_year: bool, log=print) -> None:
    page.goto(url, wait_until="domcontentloaded", timeout=60000)
    wait_for_page(page)
    image_count = replace_banner(page, banner_uri)
    year_count = 0
    year_count = replace_years(page, [
        (os.getenv("DATE_FROM", "2025"), os.getenv("DATE_TO", "2026")),
        (os.getenv("YEAR_FROM", "114"), os.getenv("YEAR_TO", "115")),
    ])
    page.screenshot(path=str(output_path), full_page=True)
    log(f"[完成] {output_path.name} | banner={image_count} | 年度文字={year_count}")


def run(log=None) -> None:
    write_log = log or print
    load_dotenv(application_directory() / ".env")
    banner_uri = image_data_uri(required_setting("BANNER_PATH"))
    pages = page_urls()
    if not pages:
        raise ValueError("至少需要設定一筆 PAGE_<編號>_URL")

    output_path = output_directory()
    output_path.mkdir(parents=True, exist_ok=True)
    year_pages = {int(value) for value in os.getenv("YEAR_REPLACE_PAGES", "23").split(",") if value.strip()}
    browser_options = {"headless": os.getenv("HEADLESS", "true").lower() == "true"}
    bundled_browsers = application_directory() / "ms-playwright"
    if bundled_browsers.is_dir():
        os.environ["PLAYWRIGHT_BROWSERS_PATH"] = str(bundled_browsers)

    with sync_playwright() as playwright:
        browser = playwright.chromium.launch(**browser_options)
        context = browser.new_context(
            viewport={"width": 1440, "height": 900},
            device_scale_factor=1,
            ignore_https_errors=True,
        )
        for number, url in pages:
            filename = f"圖{number}.png"
            page = context.new_page()
            try:
                screenshot_page(page, url, output_path / filename, banner_uri, number in year_pages, write_log)
            except Exception as error:
                write_log(f"[失敗] {filename} | {url} | {error}")
            finally:
                page.close()
        context.close()
        browser.close()


if __name__ == "__main__":
    run()
