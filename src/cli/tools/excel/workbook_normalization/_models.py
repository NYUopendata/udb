from __future__ import annotations

from dataclasses import dataclass


@dataclass(frozen=True)
class SheetInfo:
    name: str
    relationship_id: str
    path: str


@dataclass(frozen=True)
class NormalizedSheet:
    config_id: str
    headers: list[str]
    data_rows: list[list[str]]
    source_data_rows: list[list[str]]
    expected_data_rows: list[list[str]]
    source_header_rows: list[int]
    source_data_start_row: int
    source_data_end_row: int
    applied_data_row_transforms: list[str]
    projection_metadata: dict | None = None
    source_row_numbers: list[list[int]] | None = None
    column_mapping: list[int | None] | None = None
    value_transformations: list[dict] | None = None
    value_conversion_issues: list[dict] | None = None
    skipped_source_rows: list[dict] | None = None


@dataclass(frozen=True)
class MergedCellRange:
    start_row: int
    start_col: int
    end_row: int
    end_col: int


@dataclass(frozen=True)
class NormalizationRule:
    id: str
    file_name_pattern: str
    sheet_name: str
    source_headers: list[list[str]]
    headers: list[str]
    stop_before: list[str]
    file_name_prefix: str = ""
    report_name: str = ""
    allowed_data_row_transforms: list[str] | None = None
    year_type: str = "N/A"
    data_source: str = "N/A"
    year: int | None = None
    projection: dict | None = None
    unpivot: dict | None = None
    physical_projection: dict | None = None
    exclusive_group: str | None = None
    column_mapping: list[int | None] | None = None
    value_transforms: list[dict] | None = None
    skip_leading_source_rows: int = 0
    required_non_empty_fields: list[str] | None = None
    target_table: str | None = None
    missing_columns: list[dict] | None = None


@dataclass(frozen=True)
class NormalizationProfile:
    parser_description: str
    config_schema: str
    batch_schema: str
    manifest_schema: str
    validation_schema: str


class NormalizationError(ValueError):
    def __init__(self, code: str, message: str):
        super().__init__(message)
        self.code = code
        self.message = message
