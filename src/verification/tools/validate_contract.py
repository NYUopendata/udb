"""Validate candidate documents only; this does not exercise an API server."""
import json
from pathlib import Path
from openapi_spec_validator import validate_spec

results = []
for path in sorted((Path(__file__).resolve().parents[1] / 'contracts').glob('*.openapi.json')):
    document = json.loads(path.read_text())
    validate_spec(document)
    results.append({'document': path.name, 'operations': [operation['operationId']
                    for item in document['paths'].values() for method, operation in item.items()
                    if method in {'get', 'post', 'put', 'patch', 'delete', 'head', 'options', 'trace'}]})
if not results:
    raise RuntimeError('No OpenAPI documents found.')
print(json.dumps({'status': 'PASS', 'scope': 'OPENAPI_DOCUMENT_ONLY', 'documents': results,
                  'business_acceptance': 'NOT_RUN'}))
