"""Verify EF01 metadata identity and semantic bindings; not whole-role approval."""
import argparse
import hashlib
import json
from pathlib import Path
import subprocess

if not __debug__:
    raise SystemExit("EF01 verification requires assertions; disable Python optimization")

p = argparse.ArgumentParser(description=__doc__)
p.add_argument("--repo", type=Path, required=True)
p.add_argument("--before", type=Path, required=True)
p.add_argument("--after", type=Path, required=True)
p.add_argument("--output", type=Path, required=True)
a = p.parse_args()
base = "00bbda94f3c83bd6f77f4770cbfe08fec296f20f"
before = json.loads(a.before.read_text())
after = json.loads(a.after.read_text())
namespace = "IPWeb.AccountingImport.Cli.Accounting."
old = b'[Stage("ApplyBusinessRules")]'
new = b'[Stage("ApplyBusinessRules", StageBoundary.Effect)]'
assert not before["diagnostics"] and not after["diagnostics"]
bindings = lambda graph: [b for b in graph["stageBindings"] if b["pipelineType"].startswith(namespace)]
assert bindings(before) == bindings(after)
assert len(bindings(after)) == 70
types = {t["id"]: t for t in after["types"]}
before_types = {t["id"]: t for t in before["types"]}
sources = []
for b in bindings(after):
    if b["role"] != "ApplyBusinessRules":
        continue
    t = types[b["stageType"]]
    assert before_types[t["id"]]["boundary"] == "Pure"
    assert t["boundary"] == "Effect"
    path = t["file"]
    original = subprocess.check_output(["git", "show", base + ":" + path], cwd=a.repo)
    current = (a.repo / path).read_bytes()
    assert current.count(new) == 1 and original.count(old) == 1
    assert current.replace(new, old) == original
    sources.append(dict(file=path, before_sha256=hashlib.sha256(original).hexdigest(),
                        after_sha256=hashlib.sha256(current).hexdigest(), identity_except_annotation=True))
assert len(sources) == len({s["file"] for s in sources}) == 10
changed_runtime = subprocess.check_output(
    ["git", "diff", "--name-only", base, "--", "src/cli/src"], cwd=a.repo, text=True).splitlines()
unrelated_runtime = [path for path in changed_runtime if path not in {s["file"] for s in sources}]
# The pre-existing student review correction is explicitly outside EF01.
assert set(unrelated_runtime) <= {"src/cli/src/IPWeb.AccountingImport.Cli/Student/StatUniversityRegistrationRateStatisticsImportException.cs"}
calls = lambda graph: [c for c in graph["calls"] if c["file"].startswith("src/cli/src/IPWeb.AccountingImport.Cli/Accounting/")]
assert calls(before) == calls(after)
executions = [c for c in calls(after) if c.get("definitionArgument")]
assert len(executions) == 10 and all(c["definitionArgument"].endswith(".Definition") for c in executions)
result = dict(base_revision=base, branch=subprocess.check_output(["git", "branch", "--show-current"], cwd=a.repo, text=True).strip(),
              semantic_errors=0, accounting_pipelines=10, stage_bindings=70,
              bindings_and_calls_unchanged=True, executor_definitions=executions,
              sources=sources, unrelated_runtime_excluded=unrelated_runtime,
              raw_graph_sha256={name: hashlib.sha256(path.read_bytes()).hexdigest()
                                for name, path in [("before", a.before), ("after", a.after)]},
              whole_role_helper_signoff="NOT_COMPLETE", source_database_replay="NOT_RUN")
a.output.write_text(json.dumps(result, ensure_ascii=False, indent=2) + "\n")
print(json.dumps({k: result[k] for k in ("semantic_errors", "accounting_pipelines", "stage_bindings", "bindings_and_calls_unchanged")}))
