"""Collect static candidates from tracked sources; never connect to a database.

Run at any cwd. --check compares current source bytes with the saved snapshot.
Identifiers are discovery hints, not proof of reachable code or of DB writes.
"""
import argparse
import hashlib
import importlib.util
import json
from pathlib import Path
import re
import subprocess

ROOT = Path(__file__).resolve().parents[4]
OUT = Path(__file__).with_name("repo-references.json")
SKILL = ROOT / ".agents/skills/erd-maintain/scripts/scan_code_tables.py"
EXCLUDED_CONTROLLERS = {
    "QcTeacherExpertiseController.cs", "QcTExpertiseErrorController.cs",
    "QcPublishedController.cs", "QcPublishedErrorController.cs",
}
EXCLUDED_PARTS = {
    "bin", "obj", "packages", "node_modules", "TestResults", ".git",
    "IP_Web.DataAccess.IP", "IP_Web.DataAccess.Heip", "IP_Web.Model",
    "external", "Docs", "research", "view", ".agents", ".codex",
}
SUFFIXES = {".cs", ".sql", ".cshtml", ".ps1", ".sh", ".py"}
SYMBOLS = [
    "QaOpenDataStatFormAuditService", "QaOpenDataStatAuditResultService",
    "QaOpendataStatAuditSignatureService", "QaOpenDataStatAuditNotifyService",
    "QaOpenDataCurrentStatusService", "SysFileService",
    "QaOpenDataStatAuditForm", "QaOpenDataStatAuditResult",
    "QaOpendataStatAuditSignature", "QaOpenDataStatAuditNotify",
    "SessionExpireFilter", "SessionExpireFilterAttribute",
    "CreateAuditResult",
]
SYMBOLS += ["I" + s for s in SYMBOLS if s.startswith(("Qa", "SysFile"))]
REVIEWED_DEPENDENCIES = {
    "IP_Web.Domain/Service/Report/BaseService.cs",
    "IP_Web.DataAccess.Repository/Repository/RepositoryBase.cs",
    "IP_Web.DataAccess.Repository/DbContextFactory/DbContextFactory.cs",
    "IP_Web.DataAccess.Repository/DbContextFactory/IPContextManager.cs",
    "slnOpenInfo/Controllers/ReportBase/MasterBaseController.cs",
    "slnOpenInfo/Controllers/ReportBase/DetailBaseController.cs",
}


def git(*args):
    return subprocess.check_output(["git", *args], cwd=ROOT)


def collect(revision):
    static = ROOT / "external/as-is-candidates/verification/schema/static-evidence.json"
    objects = sorted(set(json.loads(static.read_text())["objects"]) | {"SYS_B_FILE_LOG"})
    spec = importlib.util.spec_from_file_location("erd_scan", SKILL)
    scanner = importlib.util.module_from_spec(spec)
    spec.loader.exec_module(scanner)
    pattern = re.compile(r"\b(?:" + "|".join(map(re.escape, objects + SYMBOLS)) + r")\b")
    paths = sorted(p.decode() for p in git("ls-files", "-z").split(b"\0") if p)
    digest = hashlib.sha256()
    counts = {}
    matches = []
    excluded = []
    scanned = 0
    for name in paths:
        p = Path(name)
        if p.name in EXCLUDED_CONTROLLERS:
            excluded.append(name)
            continue
        if (p.suffix not in SUFFIXES or set(p.parts) & EXCLUDED_PARTS
                or p.name.lower().endswith((".designer.cs", ".generated.cs", ".edmx.cs"))):
            continue
        raw = (ROOT / p).read_bytes()
        content_hash = hashlib.sha256(raw).hexdigest()
        digest.update(name.encode() + b"\0" + content_hash.encode() + b"\n")
        scanned += 1
        counts[p.suffix] = counts.get(p.suffix, 0) + 1
        refs = {}
        # Keep comments/strings as candidates; do not label textual hits executable.
        for number, line in enumerate(raw.decode("utf-8-sig", errors="replace").splitlines(), 1):
            for token in sorted(set(pattern.findall(line))):
                refs.setdefault(token, []).append(number)
        if not refs and name not in REVIEWED_DEPENDENCIES:
            continue
        skill_refs = []
        if p.suffix == ".cs":
            skill_refs = [r for r in scanner.scan_file(str(ROOT / p), str(ROOT)) if r["table"] in objects]
        matches.append({"path": name, "sha256": content_hash,
                        "manually_traced_dependency": name in REVIEWED_DEPENDENCIES,
                        "identifier_candidates": refs, "skill_table_candidates": skill_refs})
    return {
        "schema_version": "verification.repository-references.v1",
        "status": "STATIC_CANDIDATES", "source_revision": revision,
        "live_database": "NOT_RUN", "runtime_reachability": "NOT_RUN",
        "all_writers_complete": False, "objects": objects,
        "symbol_candidates": SYMBOLS, "excluded_controllers": sorted(excluded),
        "scope": {"tracked_files_only": True, "suffixes": sorted(SUFFIXES),
                  "excluded_path_components": sorted(EXCLUDED_PARTS),
                  "scanned_file_count": scanned, "counts_by_suffix": counts,
                  "source_set_sha256": digest.hexdigest()},
        "limitations": [
            "Text candidates can include comments, dead code and strings; no AST or data-flow proof.",
            "Inherited/aliased/dynamic/assembled SQL and external writers may lack these identifiers.",
            "DB triggers, SPs, jobs, deployment-only tools and runtime routing require external evidence.",
            "Generated EF models are excluded as business references; use schema snapshot separately.",
            "Excluded Qc controllers are not read or analyzed; no completeness claim across that boundary.",
        ],
        "scanner_sha256": hashlib.sha256(SKILL.read_bytes()).hexdigest(),
        "schema_inventory_sha256": hashlib.sha256(static.read_bytes()).hexdigest(),
        "matched_file_count": len(matches), "files": matches,
    }


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--check", action="store_true")
    args = parser.parse_args()
    previous = json.loads(OUT.read_text()) if args.check else None
    revision = previous["source_revision"] if previous else git("rev-parse", "HEAD").decode().strip()
    result = collect(revision)
    if args.check:
        if result != previous:
            raise SystemExit("FAIL: tracked source population or references changed; review and recapture explicitly")
        checks_path = OUT.with_name("checks.json")
        if checks_path.exists():
            checks = json.loads(checks_path.read_text())
            for item in checks["artifact_hashes"]:
                if hashlib.sha256((ROOT / item["path"]).read_bytes()).hexdigest() != item["sha256"]:
                    raise SystemExit("FAIL: evidence artifact changed: " + item["path"])
            for anchor in checks["source_anchors"]:
                lines = (ROOT / anchor["path"]).read_text(encoding="utf-8-sig").splitlines()
                if anchor["text"] not in lines[anchor["line"] - 1]:
                    raise SystemExit("FAIL: source anchor changed: " + anchor["path"])
    else:
        OUT.write_text(json.dumps(result, ensure_ascii=False, indent=2) + "\n")
    print(json.dumps({"status": "PASS", "kind": "static snapshot consistency" if args.check else "static collection",
                      "objects": len(result["objects"]), "scanned_files": result["scope"]["scanned_file_count"],
                      "matched_files": result["matched_file_count"], "all_writers_complete": False}))
