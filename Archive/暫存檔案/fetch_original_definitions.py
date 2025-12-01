# -*- coding: utf-8 -*-
"""
抓取原始網站的統計說明內容
用於重建被誤刪的JSON定義
"""
import requests
from bs4 import BeautifulSoup
import json

def fetch_statistics_description(report_name, old_url="http://140.125.243.97:5375"):
    """抓取指定報表的統計說明"""
    url = f"{old_url}/Report/StatStudent/{report_name}"
    
    try:
        response = requests.get(url, timeout=30)
        response.encoding = 'utf-8'
        
        if response.status_code == 200:
            soup = BeautifulSoup(response.text, 'html.parser')
            
            # 查找統計說明區塊
            stat_explain = soup.find('div', id='divStatExplain')
            
            if stat_explain:
                content = stat_explain.get_text(separator='\n', strip=True)
                return content
            else:
                return "未找到統計說明區塊"
        else:
            return f"HTTP錯誤: {response.status_code}"
            
    except Exception as e:
        return f"錯誤: {str(e)}"

# 需要重建的報表列表
reports_to_rebuild = [
    "SirdGraudatedMasterAndDoctorateThesis",
    "SirdUniversityGraudatedMasterAndDoctorateThesis",
    "SirdUniversityPartTimeStipendSituation",
    "SirdUniversityAdjunctAssistantPaymentAmount"
]

print("開始抓取原始網站的統計說明...\n")

for report in reports_to_rebuild:
    print(f"=" * 80)
    print(f"報表: {report}")
    print("=" * 80)
    
    content = fetch_statistics_description(report)
    print(content)
    print("\n")
    
    # 儲存到文字檔
    output_file = f"c:\\code\\udb\\Docs\\統計說明\\報表網站驗證程式\\{report}_original.txt"
    with open(output_file, 'w', encoding='utf-8') as f:
        f.write(content)
    
    print(f"已儲存到: {output_file}\n")

print("完成!")
