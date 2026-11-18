"""Verify historical test source bytes, issue locations, and repair patches without changing the worktree."""
import hashlib
import json
from pathlib import Path
import subprocess
import tempfile


def digest(data):
    return hashlib.sha256(data).hexdigest()


def main():
    archive = Path(__file__).resolve().parent
    repo = Path(subprocess.check_output(["git", "rev-parse", "--show-toplevel"], cwd=archive, text=True).strip())
    manifest = json.loads((archive / "manifest.json").read_text())

    def git(*args):
        return subprocess.check_output(["git", *args], cwd=repo)

    files = {item["path"]: item for item in manifest["files"]}
    assert len(files) == 3
    source_commit = manifest["source_commit"]
    for local, item in files.items():
        data = (archive / local).read_bytes()
        assert digest(data) == item["sha256"], local
        assert data == git("show", source_commit + ":" + item["source_path"]), local
        assert data == git("show", item["fix_commit"] + "^:" + item["source_path"]), local
        assert git("rev-parse", source_commit + ":" + item["source_path"]).decode().strip() == item["git_blob"]

    assert [issue["id"] for issue in manifest["issues"]] == [f"TP-{n:02}" for n in range(1, 14)]
    for issue in manifest["issues"]:
        lines = (archive / issue["file"]).read_text().splitlines()
        span = issue["method_span"]
        assert 1 <= span["start_line"] <= span["declaration_line"] <= span["end_line"] <= len(lines)
        assert "public async Task " + issue["method"] + "(" in lines[span["declaration_line"] - 1]
        for location in issue["problem_locations"]:
            assert span["start_line"] <= location["line"] <= span["end_line"]
            line = lines[location["line"] - 1]
            assert line == location["source_line"]
            start = location["column"] - 1
            assert line[start:start + len(location["matched_text"])] == location["matched_text"]

    with tempfile.TemporaryDirectory(prefix="verification-test-source-") as directory:
        staging = Path(directory)
        for local, item in files.items():
            target = staging / item["source_path"]
            target.parent.mkdir(parents=True, exist_ok=True)
            target.write_bytes((archive / local).read_bytes())
        for fix in manifest["fixes"]:
            patch = archive / fix["path"]
            assert digest(patch.read_bytes()) == fix["sha256"]
            expected = git("diff", "--binary", "--unified=0", fix["commit"] + "^", fix["commit"], "--", *fix["source_paths"])
            assert patch.read_bytes() == expected
            subprocess.run(["git", "apply", "--unidiff-zero", "--check", str(patch)], cwd=staging, check=True)
            subprocess.run(["git", "apply", "--unidiff-zero", str(patch)], cwd=staging, check=True)
        for item in files.values():
            fixed = (staging / item["source_path"]).read_bytes()
            assert digest(fixed) == item["fixed_sha256"]
            assert fixed == git("show", item["fix_commit"] + ":" + item["source_path"])

    print(json.dumps({"status": "PASS", "original_files": len(files), "issues": len(manifest["issues"]),
                      "methods": len({(x["file"], x["method"]) for x in manifest["issues"]}),
                      "patches": len(manifest["fixes"]), "source_commit": source_commit,
                      "verification_scope": "archive integrity and reconstruction; not historical test execution"}))


if __name__ == "__main__":
    main()
