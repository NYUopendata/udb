import requests
from bs4 import BeautifulSoup
import time
from datetime import datetime
import os
from difflib import unified_diff
import html

# 只驗證上次有差異的24個報表
reports_to_validate = [
    "StatUniversityRegularTeacherYearRatio",
    "StatUniversityPartTimeTeacher",
    "StatUniversityPartTimeTeacherHourlyFee",
    "StatForeignTeacher",
    "StatForeignTeacherUniversity",
    "StatUniversityTeacherStudentRatio",
    "MoePrivateUniversityInsideRegularTeacherPayAndRate",
    "MoeUniversityOutsideRegularTeacherPayAndRate",
    "SirdActualTeachingMoreThanBasicTeachHours",
    "SirdEmplotmentCounselor",
    "SirdPrivateUniversityBackPay",
    "SirdReduceTeachingHours",
    "SirdUniversityActualTeachingMoreThanBasicTeachHours",
    "SirdUniversityAdjunctTeacherAppointedReasons",
    "SirdUniversityBasicTeachHours",
    "SirdUniversityFullTeacherLvUpAndRate",
    "SirdUniversityOutsideTeacherAndRate",
    "SirdUniversityOutsideTeacherAndRate_New",
    "SirdUniversityPartTimeTeacherEmploymentSituation",
    "SirdUniversityPartTimeTeacherNotRehireReasons",
    "SirdUniversityPaymentOfAcademic",
    "SirdUniversityReduceTeachingHours",
    "SirdUniversityRetirePrivateSchool",
    "SirdUniversityUnqualifiedAcadDirector",
]

# 來源網站和驗證網站的URL
source_base_url = "http://140.125.243.97:5375/udata/DetailReportList/%E6%95%99%E8%81%B7%E9%A1%9E"
validation_base_url = "http://140.125.243.118:5375/udata/DetailReportList/%E6%95%99%E8%81%B7%E9%A1%9E"

timeout = 15
retry_sleep = 2

def fetch_statistics_description(base_url, report_id):
    """抓取統計說明內容"""
    url = f"{base_url}/{report_id}/Index"
    try:
        response = requests.get(url, timeout=timeout)
        response.raise_for_status()
        soup = BeautifulSoup(response.text, 'html.parser')
        
        # 取得整頁文字
        text = soup.get_text()
        
        # 找到「統計說明」開始的位置
        stat_start = text.find('統計說明')
        if stat_start == -1:
            return None
            
        # 找到「資料來源」結束的位置（統計說明區塊的結尾）
        source_start = text.find('資料來源', stat_start)
        if source_start == -1:
            return None
        
        # 找到資料來源後的第一個「:::」標記（頁尾開始）
        footer_start = text.find(':::', source_start)
        if footer_start == -1:
            # 如果沒有:::，就找到資料來源後300字元
            end_pos = source_start + 500
        else:
            end_pos = footer_start
        
        # 提取統計說明區塊
        stat_text = text[stat_start:end_pos].strip()
        
        # 清理多餘空白，但保留結構
        lines = [line.strip() for line in stat_text.split('\n') if line.strip()]
        return '\n'.join(lines)
        
    except requests.exceptions.Timeout:
        return "TIMEOUT"
    except requests.exceptions.RequestException as e:
        return f"ERROR: {str(e)}"

def create_html_diff(source_text, validation_text, report_id, timestamp):
    """建立HTML格式的差異報告"""
    source_lines = source_text.split('\n')
    validation_lines = validation_text.split('\n')
    
    diff = list(unified_diff(source_lines, validation_lines, lineterm=''))
    
    html_content = f"""<!DOCTYPE html>
<html>
<head>
    <meta charset="UTF-8">
    <title>{report_id} 差異比對</title>
    <style>
        body {{ font-family: "Microsoft JhengHei", Arial, sans-serif; margin: 20px; }}
        h1 {{ color: #333; }}
        .info {{ background: #f0f0f0; padding: 10px; margin: 10px 0; border-radius: 5px; }}
        .status {{ padding: 10px; margin: 10px 0; border-radius: 5px; font-weight: bold; }}
        .status.match {{ background: #d4edda; color: #155724; }}
        .status.diff {{ background: #fff3cd; color: #856404; }}
        .comparison {{ display: flex; gap: 20px; }}
        .column {{ flex: 1; }}
        .column h2 {{ color: #555; }}
        .content {{ background: #f8f9fa; padding: 15px; border: 1px solid #dee2e6; border-radius: 5px; white-space: pre-wrap; font-family: monospace; }}
        .diff-section {{ margin-top: 20px; }}
        .diff-content {{ background: #f8f9fa; padding: 15px; border: 1px solid #dee2e6; border-radius: 5px; font-family: monospace; white-space: pre; }}
        .diff-add {{ background: #d4edda; color: #155724; }}
        .diff-remove {{ background: #f8d7da; color: #721c24; }}
        .diff-context {{ color: #666; }}
        .diff-header {{ color: #856404; font-weight: bold; }}
        .diff-info {{ color: #004085; background: #cce5ff; padding: 2px 5px; }}
    </style>
</head>
<body>
    <h1>📊 {report_id} 統計說明比對報告</h1>
    <div class="info">
        <p><strong>報表ID：</strong>{report_id}</p>
        <p><strong>比對時間：</strong>{timestamp}</p>
    </div>
    
    <div class="status {'match' if source_text == validation_text else 'diff'}">
        {'✅ 內容完全一致' if source_text == validation_text else '⚠️ 內容有差異'}
    </div>
    
    <div class="comparison">
        <div class="column">
            <h2>🌐 原始網站</h2>
            <div class="content">{html.escape(source_text)}</div>
        </div>
        <div class="column">
            <h2>🔄 轉換後網站</h2>
            <div class="content">{html.escape(validation_text)}</div>
        </div>
    </div>
    
    <div class="diff-section">
        <h2>📝 詳細差異</h2>
        <div class="diff-content">
"""
    
    for line in diff:
        if line.startswith('---') or line.startswith('+++'):
            html_content += f'<div class="diff-header">{html.escape(line)}</div>'
        elif line.startswith('@@'):
            html_content += f'<div class="diff-info">{html.escape(line)}</div>'
        elif line.startswith('+'):
            html_content += f'<div class="diff-add">{html.escape(line)}</div>'
        elif line.startswith('-'):
            html_content += f'<div class="diff-remove">{html.escape(line)}</div>'
        else:
            html_content += f'<div class="diff-context">{html.escape(line)}</div>'
    
    html_content += """
        </div>
    </div>
</body>
</html>
"""
    
    return html_content

# 建立輸出目錄
timestamp = datetime.now().strftime("%Y%m%d_%H%M%S")
output_dir = f"比對報告_教職類/{timestamp}"
os.makedirs(f"{output_dir}/正確", exist_ok=True)
os.makedirs(f"{output_dir}/差異", exist_ok=True)
os.makedirs(f"{output_dir}/錯誤", exist_ok=True)

print(f"開始驗證教職類差異報表 (共{len(reports_to_validate)}個)")
print("=" * 80)

correct_count = 0
diff_count = 0
error_count = 0

for i, report_id in enumerate(reports_to_validate, 1):
    print(f"\n[{i}/{len(reports_to_validate)}] 處理報表: {report_id}")
    
    # 抓取來源網站
    print("  [來源] 抓取中...", end="")
    source_text = fetch_statistics_description(source_base_url, report_id)
    if source_text and not source_text.startswith("ERROR") and source_text != "TIMEOUT":
        print("OK")
    else:
        print(f"FAIL: {source_text}")
    
    time.sleep(retry_sleep)
    
    # 抓取驗證網站
    print("  [驗證] 抓取中...", end="")
    validation_text = fetch_statistics_description(validation_base_url, report_id)
    if validation_text and not validation_text.startswith("ERROR") and validation_text != "TIMEOUT":
        print("OK")
    else:
        print(f"FAIL: {validation_text}")
    
    # 比對結果
    current_time = datetime.now().strftime("%Y-%m-%d %H:%M:%S")
    
    if source_text == "TIMEOUT" or validation_text == "TIMEOUT" or \
       (source_text and source_text.startswith("ERROR")) or \
       (validation_text and validation_text.startswith("ERROR")):
        # 錯誤情況
        error_count += 1
        status = "[X] 錯誤"
        folder = "錯誤"
        print(f"  {status}")
    elif source_text == validation_text:
        # 完全一致
        correct_count += 1
        status = "[O] 正確"
        folder = "正確"
        print(f"  {status}")
    else:
        # 有差異
        diff_count += 1
        status = "[!] 差異"
        folder = "差異"
        print(f"  {status}")
    
    # 產生HTML報告
    html_report = create_html_diff(source_text or "", validation_text or "", report_id, current_time)
    report_filename = f"{report_id}_{datetime.now().strftime('%Y%m%d_%H%M%S')}.html"
    report_path = os.path.join(output_dir, folder, report_filename)
    
    with open(report_path, 'w', encoding='utf-8') as f:
        f.write(html_report)
    
    time.sleep(retry_sleep)

# 輸出統計結果
print("\n" + "=" * 80)
print("驗證結果統計")
print("=" * 80)
print(f"[O] 正確: {correct_count} 個")
print(f"[!] 差異: {diff_count} 個")
print(f"[X] 錯誤: {error_count} 個")
print(f"報告位置: {output_dir}")
print("=" * 80)
