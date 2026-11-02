"""The reproduction gate must stop before any acceptance side effects."""
import hashlib
import json
from pathlib import Path
import subprocess
import sys
import pytest

REPO = Path(__file__).resolve().parents[4]
GATE = REPO / 'src/cli/docs/school/report-migration/stat-university-libeary/physical-projection/reproduce/run_after_gate.py'

@pytest.mark.parametrize('failure', ['architecture', 'hash', 'none'])
def test_gate_prevents_acceptance_until_all_checks_pass(tmp_path, failure):
    runtime = tmp_path / 'runtime'
    runtime.write_text('fixed')
    manifest = tmp_path / 'hashes.json'
    manifest.write_text(json.dumps({'runtime': hashlib.sha256(b'fixed' if failure != 'hash' else b'changed').hexdigest()}))
    observed = tmp_path / 'observed.json'
    observed.write_text(json.dumps({'errors': ['drift'] if failure == 'architecture' else []}))
    marker = tmp_path / 'acceptance-started'
    result = subprocess.run([sys.executable, str(GATE), '--repo', str(tmp_path), '--observed', str(observed), '--hash-manifest', str(manifest), '--', sys.executable, '-c', 'from pathlib import Path; Path('+repr(str(marker))+').touch()'], capture_output=True)
    assert (result.returncode == 0) == (failure == 'none')
    assert marker.exists() == (failure == 'none')
