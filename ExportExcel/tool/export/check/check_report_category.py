# -*- coding: utf-8 -*-
import pyodbc

conn = pyodbc.connect('DRIVER={SQL Server};SERVER=.;DATABASE=IP_114_PRODUCTION;Trusted_Connection=yes;')
cursor = conn.cursor()

# 查詢範例報表的 REPORT_NAME
sql = """
SELECT REPORT_ID, REPORT_NAME 
FROM SBR_REPORT_DISPLAY 
WHERE REPORT_ID IN (
    'SirdRegularAdjunctTeacherRatio',
    'SirdCoursesAndRatio', 
    'SirdRegularTeacherClassHour',
    'SirdUniversityRegularTeacherClassHour',
    'StatRegularTeacher',
    'StatStudent'
)
ORDER BY REPORT_NAME
"""

cursor.execute(sql)
print("REPORT_ID | REPORT_NAME")
print("-" * 100)
for row in cursor.fetchall():
    print(f"{row.REPORT_ID:50s} | {row.REPORT_NAME}")

# 查詢所有報表的前綴分類
sql2 = """
SELECT 
    CASE 
        WHEN REPORT_NAME LIKE '校%' THEN '校務類'
        WHEN REPORT_NAME LIKE '教%' THEN '教職類'
        WHEN REPORT_NAME LIKE '學%' THEN '學生類'
        WHEN REPORT_NAME LIKE '研%' THEN '研究類'
        WHEN REPORT_NAME LIKE '評%' THEN '評鑑類'
        WHEN REPORT_NAME LIKE '財%' THEN '財務類'
        ELSE '其他'
    END AS Category,
    COUNT(*) AS Count
FROM SBR_REPORT_DISPLAY
WHERE REPORT_NAME IS NOT NULL
GROUP BY 
    CASE 
        WHEN REPORT_NAME LIKE '校%' THEN '校務類'
        WHEN REPORT_NAME LIKE '教%' THEN '教職類'
        WHEN REPORT_NAME LIKE '學%' THEN '學生類'
        WHEN REPORT_NAME LIKE '研%' THEN '研究類'
        WHEN REPORT_NAME LIKE '評%' THEN '評鑑類'
        WHEN REPORT_NAME LIKE '財%' THEN '財務類'
        ELSE '其他'
    END
ORDER BY Category
"""

print("\n\n分類統計:")
print("-" * 100)
cursor.execute(sql2)
for row in cursor.fetchall():
    print(f"{row.Category:10s} : {row.Count} 個報表")

conn.close()
