"""
批次驗證學生類所有報表的統計說明
每處理一個報表就生成一個 HTML 比對報告
"""

import requests
from bs4 import BeautifulSoup
from datetime import datetime
import difflib
import html
import os
from pathlib import Path

def fetch_page_content(url, retries=2):
    """獲取網頁內容（支援重試）"""
    import time
    
    for attempt in range(retries):
        try:
            response = requests.get(url, timeout=15)
            response.raise_for_status()
            response.encoding = 'utf-8'
            return response.text
        except Exception as e:
            if attempt < retries - 1:
                print(f"      ⚠️ 第 {attempt + 1} 次嘗試失敗，重試中...")
                time.sleep(2)
            else:
                print(f"      ❌ 錯誤：{e}")
                return None
    return None

def extract_statistics_description(html_content):
    """從 HTML 中提取統計說明區塊的文字內容"""
    if not html_content:
        return None
        
    soup = BeautifulSoup(html_content, 'html.parser')
    
    # 尋找「統計說明」標題（可能前面有年度）
    stat_section = None
    headers = soup.find_all(['h2', 'h3', 'h4', 'div', 'span'])
    for header in headers:
        text = header.get_text(strip=True)
        if text == '統計說明' or text.endswith('統計說明'):
            stat_section = header
            break
    
    if not stat_section:
        return None
    
    # 獲取統計說明的內容
    content_element = stat_section.find_next_sibling()
    
    if not content_element:
        parent = stat_section.parent
        if parent:
            content_element = parent.find_next_sibling()
    
    if not content_element:
        return None
    
    # 提取純文字
    text = content_element.get_text(separator='\n', strip=True)
    lines = [line.strip() for line in text.split('\n') if line.strip()]
    
    return '\n'.join(lines)

def create_comparison_html(original_text, new_text, report_name, output_dir):
    """創建 HTML 比對報告"""
    timestamp = datetime.now().strftime('%Y%m%d_%H%M%S')
    filename = os.path.join(output_dir, f"{report_name}_{timestamp}.html")
    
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
    
    return filename

def validate_report(report_name, correct_dir, diff_dir, error_dir):
    """驗證單個報表並生成比對報告"""
    print(f"\n{'='*80}")
    print(f"📋 報表：{report_name}")
    print(f"{'='*80}")
    
    category = "學生類"
    
    original_url = f"http://140.125.243.97:5375/udata/DetailReportList/{category}/{report_name}/Index"
    new_url = f"http://140.125.243.118:5375/udata/DetailReportList/{category}/{report_name}/Index"
    
    # 獲取原始網站內容
    print(f"   🔍 正在獲取原始網站...")
    original_html = fetch_page_content(original_url)
    original_text = extract_statistics_description(original_html) if original_html else None
    
    if original_text:
        print(f"      ✅ 成功 ({len(original_text)} 字元)")
    else:
        print(f"      ❌ 無法提取")
    
    # 獲取新網站內容
    print(f"   🔍 正在獲取轉換後網站...")
    new_html = fetch_page_content(new_url)
    new_text = extract_statistics_description(new_html) if new_html else None
    
    if new_text:
        print(f"      ✅ 成功 ({len(new_text)} 字元)")
    else:
        print(f"      ❌ 無法提取")
    
    # 判斷狀態
    if not original_text and not new_text:
        print(f"   ❌ 無法生成報告（兩邊都無法取得資料）")
        return None
    elif not original_text or not new_text:
        # 有一邊無法取得 -> 錯誤
        output_dir = error_dir
        status = 'error'
        if not original_text:
            print(f"   ❌ 錯誤：原始網站無法取得資料")
        else:
            print(f"   ❌ 錯誤：轉換後網站無法取得資料")
    elif original_text == new_text:
        # 完全一致 -> 正確
        output_dir = correct_dir
        status = 'match'
        print(f"   ✅ 內容一致")
    else:
        # 有差異 -> 差異
        output_dir = diff_dir
        status = 'diff'
        print(f"   ⚠️  內容有差異")
    
    # 生成比對報告
    filename = create_comparison_html(original_text or '', new_text or '', report_name, output_dir)
    rel_path = os.path.relpath(filename, Path(__file__).parent)
    print(f"   📄 報告：{rel_path}")
    
    return {
        'report_name': report_name,
        'status': status,
        'original_length': len(original_text) if original_text else 0,
        'new_length': len(new_text) if new_text else 0,
        'html_file': rel_path
    }

def main():
    """主程式"""
    print("=" * 80)
    print("批次驗證學生類報表統計說明")
    print("=" * 80)
    
    # 建立輸出目錄（加上時間戳記）
    timestamp = datetime.now().strftime('%Y%m%d_%H%M%S')
    base_dir = Path(__file__).parent / "比對報告_學生類" / timestamp
    base_dir.mkdir(parents=True, exist_ok=True)
    
    # 建立子目錄：正確、差異、錯誤
    correct_dir = base_dir / "正確"
    diff_dir = base_dir / "差異"
    error_dir = base_dir / "錯誤"
    correct_dir.mkdir(exist_ok=True)
    diff_dir.mkdir(exist_ok=True)
    error_dir.mkdir(exist_ok=True)
    
    print(f"\n📁 輸出目錄：{base_dir}")
    print(f"   ✅ 正確報告：{correct_dir}")
    print(f"   ⚠️  差異報告：{diff_dir}")
    print(f"   ❌ 錯誤報告：{error_dir}")
    
    # ⚠️ 只驗證有問題的報表（根據最新驗證結果）
    # 如需驗證所有報表，請將 USE_FULL_LIST 改為 True
    USE_FULL_LIST = False
    
    # 有差異或錯誤的報表清單（來自 20251128_082904 驗證結果）
    error_reports = [
        "StatDepartmentRegistrationRate",
        "StatSuspendStudent_New",
        "StatUniversitySuspendStudent_New",
        "SirdJointDualDegreeStudent108",
        "SirdJointDualTransnationalDegree108",
        "SirdGraudatedMasterAndDoctorateThesis",
        "SirdUniversityGraudatedMasterAndDoctorateThesis",
        "SirdUniversityPartTimeStipendSituation",
        "SirdUniversityAdjunctAssistantPaymentAmount",
        "SirdInternshipRightsProtection",
        "SirdJointDualDegreeStudent",  # 錯誤的報表
    ]
    
    # 學生類報表清單（完整版）
    all_student_reports = [
        # 基本統計
        "StatStudent",
        "StatStudentChina",
        "StatStudentOverseasHK",
        "StatForeignStudent",
        "StatOutlandStudent",
        "StatGraduateStudent",
        "StatForeignGraduateStudent",
        
        # 註冊率
        "StatDepartmentRegistrationRate",
        "StatFreshmenRegistrationRate",
        "StatGraduateStudentRegistrationRate",
        "StatSystemRegistrationRate",
        "StatUniversityRegistrationRate",
        
        # 休退學
        "StatDropOutStudent",
        "StatSuspendStudent",
        "StatDropOutStudent_New",
        "StatSuspendStudent_New",
        
        # 大學版本報表
        "StatUniversityStudent",
        "StatUniversityGraduateStudent",
        "StatUniversityForeignGraduateStudent",
        "StatUniversityDropOutStudent",
        "StatUniversitySuspendStudent",
        "StatUniversityDropOutStudent_New",
        "StatUniversitySuspendStudent_New",
        
        # 108學年度版本
        "StatForeignGraduateStudent108",
        "StatUniversityForeignGraduateStudent108",
        
        # SIRD 系列
        "SirdProlongedStudyStudent",
        "SirdContinuingEducationAndExchangeStudent",
        "SirdContinuingEducationAndExchangeStudent108",
        "SirdStudySituationInterscholastic",
        "SirdStudySituationMinor",
        "SirdStudySituationDoubleMajor",
        "SirdJointDualDegreeCase",
        "SirdJointDualDegreeCase108",
        "SirdJointDualDegreeStudent",
        "SirdJointDualDegreeStudent108",
        "SirdJointDualTransnationalDegree",
        "SirdJointDualTransnationalDegree108",
        "SirdParticipation",
        "SirdUniversityParticipation",
        "SirdGraudatedMasterAndDoctorateThesis",
        "SirdUniversityGraudatedMasterAndDoctorateThesis",
        "SirdUniversityAdjunctAssistant",
        "SirdUniversityPartTimeStipendSituation",
        "SirdUniversityAdjunctAssistantPaymentAmount",
        "SirdInternshipSituation",
        "SirdInternshipRightsProtection",
        "SirdStudentOutsideSchoolTraining",
        "SirdUniversityStudentOutsideSchoolTraining",
        "SirdFreshmanSource",
        "SirdCollegeGrandPeople",
        
        # 其他
        "StudbUniversityStudentSchoolAttendanceRate",
        "StudbChineseDegreeSuspensionStatus",
        "StudbChineseDegreeDropOutStatus",
        "StatForeignStudentGroupByIdentity"
    ]
    
    # 根據設定選擇要驗證的報表清單
    student_reports = all_student_reports if USE_FULL_LIST else error_reports
    
    if USE_FULL_LIST:
        print(f"\n🔍 驗證模式：完整驗證")
    else:
        print(f"\n🔍 驗證模式：僅驗證有問題的報表")
    
    print(f"📋 共有 {len(student_reports)} 個報表待驗證")
    
    results = []
    
    for i, report_name in enumerate(student_reports, 1):
        print(f"\n[{i}/{len(student_reports)}]", end=" ")
        result = validate_report(report_name, correct_dir, diff_dir, error_dir)
        if result:
            results.append(result)
        
        # 暫停一下，避免請求過快
        if i < len(student_reports):
            import time
            time.sleep(2)
    
    # 顯示摘要
    print("\n" + "=" * 80)
    print("驗證完成！")
    print("=" * 80)
    
    match_count = sum(1 for r in results if r['status'] == 'match')
    diff_count = sum(1 for r in results if r['status'] == 'diff')
    error_count = sum(1 for r in results if r['status'] == 'error')
    
    print(f"\n📊 統計：")
    print(f"   ✅ 完全一致：{match_count} 個")
    print(f"   ⚠️  有差異：{diff_count} 個")
    print(f"   ❌ 錯誤：{error_count} 個")
    print(f"   📄 總報告數：{len(results)} 個")
    
    if diff_count > 0:
        print(f"\n⚠️  有差異的報表：")
        for r in results:
            if r['status'] == 'diff':
                print(f"   - {r['report_name']}")
    
    if error_count > 0:
        print(f"\n❌ 有錯誤的報表：")
        for r in results:
            if r['status'] == 'error':
                print(f"   - {r['report_name']}")
    
    print(f"\n📁 報告位置：")
    print(f"   ✅ 正確：{correct_dir} ({match_count} 個)")
    print(f"   ⚠️  差異：{diff_dir} ({diff_count} 個)")
    print(f"   ❌ 錯誤：{error_dir} ({error_count} 個)")
    print("=" * 80)

if __name__ == "__main__":
    main()
