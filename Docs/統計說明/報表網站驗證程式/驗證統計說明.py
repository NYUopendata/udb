"""
驗證報表網站統計說明程式

比對原始公開網站與轉換 JSON 後的本地網站的統計說明內容是否一致
"""

import requests
from bs4 import BeautifulSoup
from datetime import datetime
import difflib
import html

def fetch_page_content(url):
    """獲取網頁內容"""
    try:
        response = requests.get(url, timeout=30)
        response.raise_for_status()
        response.encoding = 'utf-8'
        return response.text
    except Exception as e:
        print(f"錯誤：無法獲取網頁 {url}")
        print(f"詳細錯誤：{e}")
        return None

def extract_statistics_description(html_content):
    """從 HTML 中提取統計說明區塊的文字內容"""
    soup = BeautifulSoup(html_content, 'html.parser')
    
    # 尋找「統計說明」標題的父容器
    stat_section = None
    
    # 方法1: 尋找包含「統計說明」的標題元素（可能前面有年度，如「113統計說明」）
    headers = soup.find_all(['h2', 'h3', 'h4', 'div', 'span'])
    for header in headers:
        text = header.get_text(strip=True)
        if text == '統計說明' or text.endswith('統計說明'):
            stat_section = header
            break
    
    if not stat_section:
        return None
    
    # 獲取統計說明的內容 - 通常在標題的下一個元素
    content_element = stat_section.find_next_sibling()
    
    if not content_element:
        # 如果沒有找到 sibling，嘗試找父元素的下一個 sibling
        parent = stat_section.parent
        if parent:
            content_element = parent.find_next_sibling()
    
    if not content_element:
        return None
    
    # 提取純文字，保留結構
    text = content_element.get_text(separator='\n', strip=True)
    
    # 清理空行
    lines = [line.strip() for line in text.split('\n') if line.strip()]
    
    return '\n'.join(lines)

def create_comparison_html(original_text, new_text, report_name):
    """創建 HTML 比對報告"""
    timestamp = datetime.now().strftime('%Y%m%d_%H%M%S')
    filename = f"comparison_{report_name}_{timestamp}.html"
    
    # 計算差異
    diff = difflib.unified_diff(
        original_text.splitlines(keepends=True) if original_text else [],
        new_text.splitlines(keepends=True) if new_text else [],
        lineterm='',
        fromfile='原始網站',
        tofile='新網站'
    )
    
    diff_html = []
    for line in diff:
        escaped_line = html.escape(line)
        if line.startswith('+++') or line.startswith('---'):
            diff_html.append(f'<div class="diff-header">{escaped_line}</div>')
        elif line.startswith('+'):
            diff_html.append(f'<div class="diff-add">{escaped_line}</div>')
        elif line.startswith('-'):
            diff_html.append(f'<div class="diff-remove">{escaped_line}</div>')
        elif line.startswith('@@'):
            diff_html.append(f'<div class="diff-info">{escaped_line}</div>')
        else:
            diff_html.append(f'<div class="diff-context">{escaped_line}</div>')
    
    # 生成 HTML
    html_content = f"""<!DOCTYPE html>
<html lang="zh-TW">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>統計說明比對 - {report_name}</title>
    <style>
        body {{
            font-family: 'Microsoft JhengHei', Arial, sans-serif;
            margin: 20px;
            background-color: #f5f5f5;
        }}
        .container {{
            max-width: 1400px;
            margin: 0 auto;
            background-color: white;
            padding: 20px;
            box-shadow: 0 0 10px rgba(0,0,0,0.1);
        }}
        h1 {{
            color: #333;
            border-bottom: 3px solid #4CAF50;
            padding-bottom: 10px;
        }}
        .info {{
            background-color: #e8f5e9;
            padding: 15px;
            margin: 20px 0;
            border-left: 4px solid #4CAF50;
        }}
        .comparison {{
            display: grid;
            grid-template-columns: 1fr 1fr;
            gap: 20px;
            margin: 20px 0;
        }}
        .column {{
            background-color: #fafafa;
            padding: 15px;
            border: 1px solid #ddd;
            border-radius: 4px;
            overflow-x: auto;
        }}
        .column h2 {{
            margin-top: 0;
            color: #666;
            font-size: 18px;
            border-bottom: 2px solid #ddd;
            padding-bottom: 8px;
        }}
        .content {{
            white-space: pre-wrap;
            word-wrap: break-word;
            font-size: 14px;
            line-height: 1.6;
        }}
        .diff-section {{
            margin-top: 30px;
            padding: 15px;
            background-color: #fff9e6;
            border: 1px solid #ffe082;
            border-radius: 4px;
        }}
        .diff-section h2 {{
            margin-top: 0;
            color: #f57c00;
        }}
        .diff-content {{
            font-family: 'Courier New', monospace;
            font-size: 13px;
            line-height: 1.4;
        }}
        .diff-header {{ color: #666; font-weight: bold; }}
        .diff-add {{ background-color: #c8e6c9; color: #2e7d32; }}
        .diff-remove {{ background-color: #ffcdd2; color: #c62828; }}
        .diff-info {{ background-color: #e3f2fd; color: #1565c0; }}
        .diff-context {{ color: #424242; }}
        .status {{
            padding: 10px;
            margin: 10px 0;
            border-radius: 4px;
            font-weight: bold;
        }}
        .status.match {{
            background-color: #c8e6c9;
            color: #2e7d32;
        }}
        .status.diff {{
            background-color: #ffcdd2;
            color: #c62828;
        }}
    </style>
</head>
<body>
    <div class="container">
        <h1>📊 統計說明比對報告</h1>
        
        <div class="info">
            <p><strong>報表名稱：</strong>{report_name}</p>
            <p><strong>比對時間：</strong>{datetime.now().strftime('%Y-%m-%d %H:%M:%S')}</p>
        </div>
        
        <div class="status {'match' if original_text == new_text else 'diff'}">
            {'✅ 內容完全相同' if original_text == new_text else '⚠️ 內容有差異'}
        </div>
        
        <div class="comparison">
            <div class="column">
                <h2>🌐 原始網站</h2>
                <div class="content">{html.escape(original_text) if original_text else '無法獲取內容'}</div>
            </div>
            <div class="column">
                <h2>🔄 轉換後網站</h2>
                <div class="content">{html.escape(new_text) if new_text else '無法獲取內容'}</div>
            </div>
        </div>
        
        <div class="diff-section">
            <h2>📝 詳細差異</h2>
            <div class="diff-content">
                {''.join(diff_html) if diff_html else '<div>無差異</div>'}
            </div>
        </div>
    </div>
</body>
</html>"""
    
    with open(filename, 'w', encoding='utf-8') as f:
        f.write(html_content)
    
    print(f"\n✅ 比對報告已生成：{filename}")
    return filename

def main():
    """主程式"""
    print("=" * 80)
    print("統計說明網站比對工具")
    print("=" * 80)
    
    # 設定 URL
    report_name = "StatStudent"
    category = "學生類"
    
    original_url = f"https://udb.moe.edu.tw/udata/DetailReportList/{category}/{report_name}/Index"
    new_url = f"http://localhost:44300/udata/DetailReportList/{category}/{report_name}/Index"
    
    print(f"\n📌 報表：{report_name}")
    print(f"📌 類別：{category}")
    
    # 獲取原始網站內容
    print(f"\n🔍 正在獲取原始網站內容...")
    print(f"   URL: {original_url}")
    original_html = fetch_page_content(original_url)
    original_text = extract_statistics_description(original_html) if original_html else None
    
    if original_text:
        print(f"   ✅ 成功獲取 ({len(original_text)} 字元)")
    else:
        print(f"   ❌ 無法提取統計說明")
    
    # 獲取新網站內容
    print(f"\n🔍 正在獲取轉換後網站內容...")
    print(f"   URL: {new_url}")
    new_html = fetch_page_content(new_url)
    new_text = extract_statistics_description(new_html) if new_html else None
    
    if new_text:
        print(f"   ✅ 成功獲取 ({len(new_text)} 字元)")
    else:
        print(f"   ❌ 無法提取統計說明")
    
    # 比對並生成報告
    if original_text or new_text:
        print(f"\n📊 正在生成比對報告...")
        filename = create_comparison_html(original_text or '', new_text or '', report_name)
        print(f"\n✨ 完成！請開啟 {filename} 查看結果")
    else:
        print(f"\n❌ 無法生成報告：兩個網站都無法獲取內容")
    
    print("\n" + "=" * 80)

if __name__ == "__main__":
    main()
