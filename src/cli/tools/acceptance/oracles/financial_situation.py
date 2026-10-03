"""Independent expected rows for normalized financial-situation workbooks."""
from decimal import Decimal
import re
import openpyxl

KINDS = ['NONE', 'IMPROVE', 'REVISE', 'RECOVER', 'INQUIRY', 'OTHER']
HEADERS = ['未發現重大異常情形', '建議改進事項(件)', '更正事項(件)', '收回事項(件)', '查明事項(件)', '其他事項(件)']
LABELS = ['建議改進事項','更正事項','收回事項','查明事項','其他事項']

def expected_rows(path, lookup, sheet_name=None):
    book = openpyxl.load_workbook(path, data_only=True, read_only=True)
    try:
        if sheet_name is None:
            sheet = book.active
        elif sheet_name in book.sheetnames:
            sheet = book[sheet_name]
        else:
            matches = [name for name in book.sheetnames if name.strip() == sheet_name.strip()]
            if len(matches) != 1: raise ValueError('Missing or ambiguous worksheet')
            sheet = book[matches[0]]
        matrix = list(sheet.values)
    finally:
        book.close()
    headers = [str(v or '') for v in matrix[0]]
    private = '檢查年度' in headers
    data_source = next((value for pattern,value in [
        ('教.*育.*部','MOE'),('高.*教','HEDB'),('技.*專','TVEDB'),
        ('統.*計.*處','STAT'),('會.*計.*處','ACCOUNTING')] if re.search(pattern,path.name)), 'N/A')
    rows = []; source_count = 0
    for cells in matrix[1:]:
        if not any(v is not None for v in cells): continue
        source_count += 1
        values = {h: str(v).strip() if v is not None else '' for h,v in zip(headers,cells)}
        school = values['學校代碼'].zfill(4)
        year = int(values['檢查年度' if private else '查核年度'])
        detail = values.get('須持續追蹤改善明細', '') if private else values.get('本部持續追蹤改善結果說明','')
        result = values.get('持續追蹤改善結果說明','') if private else values.get('結果','') or detail
        base = dict(FINANCIAL_SITUATION_SERIAL_KEY=1,YEAR=year,DATA_SOURCE=data_source,UNIVERSITY_KEY=lookup.get(school,''),
            AUDIT_RANGE=values['受查範圍(學年度)' if private else '受查範圍(年度)'],RESULT=result or None,
            COMMENT=values.get('備註','') or None,HAVE_DATA='Y',ACTIVE='N',TRX_USER_KEY='Robot',TRX_USER_SERIAL_KEY=1)
        expanded = []
        def count(text):
            number = Decimal(text.replace('，',',').replace(',','').replace('−','-').replace(' ','').replace('\u3000',''))
            if number != number.to_integral(): raise ValueError('Nonintegral source count')
            return int(number)
        if private:
            expanded.append(('NONE', 1 if values.get('未發現重大異常情形','').upper() == 'V' else 0, None))
            total = count(values['須持續追蹤改善件數']) if values.get('須持續追蹤改善件數') else 0
            if total > 0:
                counts = [sum(int(x) for x in re.findall(label+r'[：:︰]?\s*(\d+)件',detail)) for label in LABELS]
                if sum(counts) == 0: counts = [total,0,0,0,0]
                if sum(counts) != total: raise ValueError('Private count mismatch')
                expanded.extend((kind,n,None) for kind,n in zip(KINDS[1:],counts) if n>0)
        else:
            expanded.extend((kind,count(values[h]),None) for kind,h in zip(KINDS,HEADERS) if values.get(h))
        if detail: expanded.append(('TRACE',0,detail if private else None))
        for kind,n,factor in expanded:
            rows.append(dict(base,RPT_SEQ=len(rows),SITUATION=kind,COUNT=n,FACTOR=factor,_school=school))
    return rows, source_count
