"""Validate the candidate document only; this does not exercise an API server."""
import json
from pathlib import Path
from openapi_spec_validator import validate_spec

path = Path(__file__).resolve().parents[1] / 'contracts/first-stage-read.openapi.json'
document = json.loads(path.read_text())
validate_spec(document)
print(json.dumps({'status': 'PASS', 'scope': 'OPENAPI_DOCUMENT_ONLY',
                  'operations': [operation['operationId'] for path in document['paths'].values()
                                 for operation in path.values()],
                  'business_acceptance': 'NOT_RUN'}))
