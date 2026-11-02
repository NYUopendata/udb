"""Non-A profiles share the school config with explicit mutually exclusive selection."""
from pathlib import Path
import json
from jsonschema import Draft202012Validator

def test_non_a_config_uses_shared_schema_and_separate_exact_sheets():
 root=Path(__file__).resolve().parents[2]
 config=json.loads((root/'config/school-normalization.headers.json').read_text())
 schema=json.loads((root/'docs/contracts/schemas/school-normalization-config.schema.json').read_text())
 Draft202012Validator(schema).validate(config)
 assert {m['id']:m['sheetName'] for m in config['mappings'] if '-non-a-' in m['id']}=={'school-sird-assistances-higher-non-a-113-1':'工作表1','school-sird-assistances-technical-non-a-113-1':'工作表2'}
