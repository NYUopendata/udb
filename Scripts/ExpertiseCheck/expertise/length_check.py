"""在模型判定前，以原始專長文字執行35字上限檢核。"""
VERSION = 2
LIMIT = 35


def reporting_length(text):
    # 不trim、不正規化、不先遮罩；避免改變原始填報內容的字數。
    return sum(0.5 if 'a' <= c <= 'z' or 'A' <= c <= 'Z' else 1 for c in (text or ''))


def check_length(row):
    length = reporting_length(row['current_text'])
    return dict(version=VERSION, reporting_length=length, limit=LIMIT, exceeded=length > LIMIT)


def merge_length_result(result, check):
    """保留模型原判及狀態，合併本地K；模型失敗仍可重試。"""
    result = dict(result, length_check=check, classification_source='decisions')
    if not check['exceeded']:
        return result
    original = dict(result)
    codes = list(result.get('codes', [result['code']] if result.get('code') else []))
    codes = [c for c in codes if c not in ('A', 'K')]
    if result['status'] != 'ok' and 'REVIEW' not in codes:
        codes.append('REVIEW')
    codes.append('K')
    probabilities = dict(result.get('probabilities', {}))
    if result.get('code') and result.get('probability') is not None:
        probabilities[result['code']] = result['probability']
    result.update(codes=codes, code=codes[0] if len(codes) == 1 else '',
                  model_result=original, probabilities=probabilities, probability=None, confidence=None,
                  classification_source='decisions+local_length_check',
                  code_sources={c: 'Python' if c == 'K' else 'Decisions' for c in codes},
                  note=result.get('note', '')+f"；Python字數檢核：{check['reporting_length']:g}中文字當量，超過{LIMIT}字（K）。")
    return result
