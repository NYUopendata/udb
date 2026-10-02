from __future__ import annotations

import hashlib
import json
import re
from pathlib import Path
from typing import Iterable


def normalize_header(value: str) -> str:
    return re.sub(r"\s+", "", value.strip().replace("（", "(").replace("）", ")").replace("：", ":"))


def pad_row(row: list[str], count: int) -> list[str]:
    return [row[index] if index < len(row) else "" for index in range(count)]


def ensure_columns(row: list[str], count: int) -> None:
    row.extend([""] * max(count - len(row), 0))


def trim_empty_tail(row: list[str]) -> list[str]:
    while row and not row[-1]:
        row.pop()
    return row


def trim_empty_tail_rows(rows: list[list[str]]) -> list[list[str]]:
    while rows and is_blank(rows[-1]):
        rows.pop()
    return rows


def is_blank(row: Iterable[str]) -> bool:
    return all(not value.strip() for value in row)


def is_metadata_row(row: Iterable[str], stop_before: Iterable[str] | None = None) -> bool:
    stop_markers = tuple(stop_before or ("統計說明", "備註", "資料來源"))
    first = next((value.strip() for value in row if value.strip()), "")
    return first.startswith(stop_markers)


def checksum_rows(rows: list[list[str]]) -> str:
    payload = json.dumps(rows, ensure_ascii=False, separators=(",", ":"))
    return hashlib.sha256(payload.encode("utf-8")).hexdigest()


def sha256_file(path: Path) -> str:
    digest = hashlib.sha256()
    with path.open("rb") as stream:
        for chunk in iter(lambda: stream.read(1024 * 1024), b""):
            digest.update(chunk)
    return digest.hexdigest()


def safe_name(value: str) -> str:
    return re.sub(r"[^\w.-]+", "_", value, flags=re.UNICODE).strip("_")
