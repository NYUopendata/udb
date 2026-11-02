"""Fail closed before launching acceptance; --verify-only never connects to SQL."""
import argparse
import hashlib
import json
from pathlib import Path
import subprocess
import sys


def verify(repo, observed, manifests):
    facts = json.loads(observed.read_text())
    if facts.get('errors') != []:
        raise ValueError('Architecture gate must have an explicit empty errors array')
    for manifest in manifests:
        entries = json.loads(manifest.read_text())
        if not entries:
            raise ValueError('Empty hash manifest')
        for relative, expected in entries.items():
            actual = hashlib.sha256((repo / relative).read_bytes()).hexdigest()
            if actual != expected:
                raise ValueError('Artifact changed: ' + relative)


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument('--repo', type=Path, required=True)
    parser.add_argument('--observed', type=Path, required=True)
    parser.add_argument('--hash-manifest', type=Path, action='append', required=True)
    parser.add_argument('--verify-only', action='store_true')
    parser.add_argument('command', nargs=argparse.REMAINDER)
    args = parser.parse_args()
    verify(args.repo, args.observed, args.hash_manifest)
    if args.verify_only:
        print('PASS: architecture and immutable runtime/assembly hashes; SQL not invoked')
        return
    command = args.command[1:] if args.command[:1] == ['--'] else args.command
    if not command:
        parser.error('Acceptance command required')
    subprocess.run(command, cwd=args.repo, check=True)


if __name__ == '__main__':
    main()
