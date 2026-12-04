"""備註策略：建立工作、呼叫與解析、彙整；執行器不依賴Responses格式。"""
from typing import Protocol
from . import remarks
from .decision import DecisionError


def selected_codes(result):
    return result.get('codes', [result['code']] if result.get('code') else [])


class RemarkMethod(Protocol):
    name: str
    version: int
    mock_executor: str
    def jobs(self, row, result, context, options, *, model, standards=None) -> list: ...
    def mock_response(self, payload, row) -> dict: ...
    def post_request(self, payload, key) -> dict: ...
    def parse_response(self, raw, payload) -> dict: ...
    def aggregate(self, case_id, jobs, results) -> dict: ...


class SingleRemarkMethod:
    name = 'single'
    version = 1
    mock_executor = 'MOCK/remarks-v1'

    def jobs(self, row, result, context, options, *, model, standards=None):
        codes = selected_codes(result)
        if len(codes) != 1:
            raise DecisionError('single備註方法只接受單一選項，請使用per-option。')
        payload = remarks.make_request(row, dict(result, code=codes[0]), context, options,
                                       model=model, standards=standards)
        return [dict(job_id=row['case_id'], code=codes[0], payload=payload)]

    def mock_response(self, payload, row):
        return remarks.mock_response(payload, row)

    def post_request(self, payload, key):
        return remarks.post_request(payload, key)

    def parse_response(self, raw, payload):
        return remarks.parse_response(raw, payload)

    def aggregate(self, case_id, jobs, results):
        return results.get(jobs[0]['job_id'])


class PerOptionRemarkMethod(SingleRemarkMethod):
    name = 'per-option'
    mock_executor = 'MOCK/remarks-per-option-v1'

    def jobs(self, row, result, context, options, *, model, standards=None):
        return [dict(job_id=f"{row['case_id']}__{code}", code=code,
                     payload=remarks.make_request(row, dict(result, code=code), context, options,
                                                  model=model, standards=standards))
                for code in selected_codes(result)]

    def aggregate(self, case_id, jobs, results):
        items = [dict(results.get(j['job_id'], dict(status='pending', note='尚未生成備註',
                      needs_review=True, category_supported=None, evidence=[])), code=j['code']) for j in jobs]
        statuses = {i['status'] for i in items}
        status = next((s for s in ('error', 'pending', 'refusal') if s in statuses), 'ok')
        supported = (False if any(i.get('category_supported') is False for i in items) else
                     True if all(i.get('category_supported') is True for i in items) else None)
        return dict(case_id=case_id, status=status, items=items,
                    note='\n'.join(f"{i['code']}：{i['note']}" for i in items),
                    category_supported=supported, needs_review=any(i.get('needs_review', True) for i in items),
                    evidence=[dict(e, code=i['code']) for i in items for e in i.get('evidence', [])],
                    executor='；'.join(sorted({i.get('executor', '') for i in items} - {''})),
                    response_id='；'.join(i.get('response_id', '') for i in items if i.get('response_id')),
                    elapsed_seconds=round(sum(i.get('elapsed_seconds', 0) for i in items), 3),
                    timestamp=max((i.get('timestamp', '') for i in items), default=''))


REMARK_METHODS: dict[str, RemarkMethod] = {'single': SingleRemarkMethod(), 'per-option': PerOptionRemarkMethod()}


def get_remark_method(name, decision_method):
    if name == 'auto': name = 'per-option' if decision_method == 'predicate' else 'single'
    if name == 'single' and decision_method == 'predicate':
        raise ValueError('predicate為多標籤，備註請使用auto或per-option。')
    try:
        return REMARK_METHODS[name]
    except KeyError:
        raise ValueError(f'未知備註方法：{name}') from None
