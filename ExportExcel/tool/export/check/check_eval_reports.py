import sys
import os
sys.path.append('..')

from db_service import DatabaseConnection, DatabaseConfig
from dotenv import load_dotenv

load_dotenv('../config/config.env')

ip_config = DatabaseConfig(
    server=os.getenv('DATABASE_SERVER'),
    database=os.getenv('IP_DATABASE'),
    username=os.getenv('DATABASE_USERNAME'),
    password=os.getenv('DATABASE_PASSWORD')
)

conn = DatabaseConnection(ip_config)
conn.connect()

# 查詢所有第一階段的評鑑報表
query = """
SELECT s.REPORT_ID, s.REPORT_NAME 
FROM QA_OPENDATA_STAT_AUDIT_FORM q
JOIN SBR_REPORT_DISPLAY s ON q.FORM_KEY = s.REPORT_DISPLAY_KEY
WHERE q.SECTION = 'First' 
AND q.CHECK_STATUS = 'Processing' 
AND s.REPORT_NAME LIKE '評%'
ORDER BY s.REPORT_ID
"""

results = conn.execute_query(query)
conn.close()

print("第一階段的評鑑報表:")
print("=" * 80)
for r in results:
    print(f"{r['REPORT_ID']}: {r['REPORT_NAME']}")
print("=" * 80)
print(f"總共 {len(results)} 個評鑑報表")
