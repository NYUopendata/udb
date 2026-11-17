"""Verify disposition coverage and source anchors, not semantic/runtime correctness."""
import argparse
from collections import Counter
import copy
import hashlib
import json
from pathlib import Path

HERE = Path(__file__).resolve().parent
ROOT = HERE.parents[3]
MANIFEST = HERE / "reference-dispositions.json"
INVENTORY = HERE / "repo-references.json"


def digest(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()


def validate(manifest):
    inventory = json.loads(INVENTORY.read_text())
    assert manifest["source_inventory"] == str(INVENTORY.relative_to(ROOT)), "inventory path"
    assert manifest["source_inventory_sha256"] == digest(INVENTORY), "inventory hash"
    expected = {f["path"]: f for f in inventory["files"]}
    entries = manifest["entries"]
    paths = [e["path"] for e in entries]
    assert len(paths) == len(set(paths)), "duplicate disposition"
    assert set(paths) == set(expected), "candidate coverage"
    assert manifest["excluded_controllers"] == inventory["excluded_controllers"], "exclusion list"
    excluded_names = {"QcTeacherExpertiseController.cs", "QcTExpertiseErrorController.cs",
                      "QcPublishedController.cs", "QcPublishedErrorController.cs"}
    assert not any(Path(p).name in excluded_names for p in paths), "excluded controller"
    assert manifest["all_writers_complete"] is False, "unsupported writer completeness claim"
    assert manifest["independent_review"] == "NOT_RUN", "unsupported independent review claim"
    assert manifest["classification_complete"] is True, "classification incomplete"
    actual_counts = Counter(e["category"] for e in entries)
    assert dict(actual_counts) == manifest["counts"], "category counts"
    anchors = 0
    for entry in entries:
        path = ROOT / entry["path"]
        assert entry["category"] in manifest["categories"], "unknown category"
        assert entry["rationale"] and entry["review_scope"], "missing rationale/scope"
        assert entry["deployment_status"] == "NOT_VERIFIED", "unsupported deployment claim"
        assert entry["sha256"] == expected[entry["path"]]["sha256"] == digest(path), "source hash: " + entry["path"]
        assert entry["symbols"] == sorted(expected[entry["path"]]["identifier_candidates"]), "source symbols"
        lines = path.read_text().splitlines()
        numbers = [a["line"] for a in entry["anchors"]]
        assert len(numbers) == len(set(numbers)), "duplicate anchor"
        required = {n for values in expected[entry["path"]]["identifier_candidates"].values() for n in values}
        assert required <= set(numbers), "missing original reference anchor"
        assert numbers or entry["prior_evidence_refs"], "no source evidence"
        for anchor in entry["anchors"]:
            assert 0 < anchor["line"] <= len(lines), "anchor outside file"
            assert hashlib.sha256(lines[anchor["line"] - 1].encode()).hexdigest() == anchor["line_sha256"], "anchor content changed"
            anchors += 1
        for ref in entry["prior_evidence_refs"]:
            evidence = json.loads((ROOT / ref).read_text())
            assert any(f["path"] == entry["path"] and f["sha256"] == entry["sha256"] for f in evidence["sources"]), "prior evidence mismatch"
    return {"entries": len(entries), "anchors": anchors, "categories": len(actual_counts)}


def self_test(manifest):
    corruptions = []
    missing = copy.deepcopy(manifest)
    missing["entries"].pop()
    corruptions.append(("missing candidate", missing))
    duplicate = copy.deepcopy(manifest)
    duplicate["entries"].append(duplicate["entries"][0])
    corruptions.append(("duplicate candidate", duplicate))
    changed = copy.deepcopy(manifest)
    next(e for e in changed["entries"] if e["anchors"])["anchors"][0]["line_sha256"] = "0" * 64
    corruptions.append(("stale anchor", changed))
    overclaim = copy.deepcopy(manifest)
    overclaim["all_writers_complete"] = True
    corruptions.append(("unsupported completeness", overclaim))
    for label, value in corruptions:
        try:
            validate(value)
        except AssertionError:
            continue
        raise AssertionError("corruption not detected: " + label)
    return [label for label, _ in corruptions]


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--self-test", action="store_true")
    args = parser.parse_args()
    try:
        manifest = json.loads(MANIFEST.read_text())
        result = validate(manifest)
        if args.self_test:
            result["negative_cases"] = self_test(manifest)
        print(json.dumps({"status": "PASS", "scope": "static coverage and source integrity only", **result,
                          "all_writers_complete": False, "WI-01_acceptance": "PARTIAL"}))
    except (AssertionError, KeyError, OSError, ValueError) as error:
        print(json.dumps({"status": "FAIL", "error_type": type(error).__name__,
                          "message": str(error), "WI-01_acceptance": "PARTIAL"}))
        raise SystemExit(1)
