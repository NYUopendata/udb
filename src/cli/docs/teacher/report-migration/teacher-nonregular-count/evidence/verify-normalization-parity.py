"""Read-only Gate 2 source worksheet XML versus normalized worksheet XML check."""

import json
import xml.etree.ElementTree as ET
from collections import Counter
from decimal import Decimal, ROUND_HALF_UP
from pathlib import Path
from zipfile import ZipFile

from openpyxl import load_workbook
from openpyxl.utils.cell import get_column_letter


ROOT = Path(__file__).resolve().parents[7]
LOCAL = ROOT / 'src/cli/.local/teacher-nonregular-count-gate2'
NS = '{http://schemas.openxmlformats.org/spreadsheetml/2006/main}'


def cells(path):
    with ZipFile(path) as archive:
        sheet = next(name for name in archive.namelist()
                     if name.startswith('xl/worksheets/sheet') and name.endswith('.xml'))
        root = ET.fromstring(archive.read(sheet))
    return {cell.get('r'): cell for cell in root.findall('.//' + NS + 'c')}


def xml_value(cell):
    if cell is None:
        return ''
    value = cell.find(NS + 'v')
    if value is not None:
        return value.text or ''
    inline = cell.find(NS + 'is/' + NS + 't')
    return inline.text or '' if inline is not None else ''


def main():
    result = {}
    for directory in sorted(LOCAL.iterdir()):
        manifest = json.loads(next(directory.glob('*.manifest.json')).read_text())
        source = load_workbook(manifest['sourcePath'], read_only=True, data_only=True)[manifest['sourceSheet']]
        source_cells = cells(manifest['sourcePath'])
        output_cells = cells(manifest['outputPath'])
        ratio_styles = Counter()
        lexical_diffs = []
        rounded_ratio_diffs = []
        checked = 0
        for row_number, row in enumerate(source.iter_rows(
                min_row=manifest['sourceDataStartRow'], max_row=manifest['sourceDataEndRow'],
                max_col=13), manifest['sourceDataStartRow']):
            output_row = row_number - manifest['sourceDataStartRow'] + 2
            for col, source_cell in enumerate(row, 1):
                source_addr = f'{get_column_letter(col)}{row_number}'
                output_addr = f'{get_column_letter(col)}{output_row}'
                raw_xml = source_cells.get(source_addr)
                expected = (xml_value(raw_xml) if raw_xml is not None
                            and raw_xml.get('t') not in ('s', 'str', 'inlineStr')
                            else '' if source_cell.value is None else str(source_cell.value))
                actual = xml_value(output_cells.get(output_addr))
                checked += 1
                if expected != actual:
                    lexical_diffs.append(source_addr)
                if col == 13:
                    ratio_styles[(source_cell.data_type, source_cell.number_format)] += 1
                    if Decimal(expected).quantize(Decimal('.01'), rounding=ROUND_HALF_UP) != \
                            Decimal(actual).quantize(Decimal('.01'), rounding=ROUND_HALF_UP):
                        rounded_ratio_diffs.append(source_addr)
        result[directory.name] = {
            'dataRows': manifest['dataRowCount'],
            'checkedCells': checked,
            'sourceDataStartRow': manifest['sourceDataStartRow'],
            'sourceDataEndRow': manifest['sourceDataEndRow'],
            'sourceRatioCellTypesAndFormats': [
                {'type': key[0], 'format': key[1], 'count': count}
                for key, count in sorted(ratio_styles.items())],
            'lexicalDifferences': lexical_diffs,
            'roundedRatioDifferences': rounded_ratio_diffs,
        }
    print(json.dumps(result, ensure_ascii=False, indent=2))
    if any(value['lexicalDifferences'] or value['roundedRatioDifferences']
           for value in result.values()):
        raise SystemExit(1)


if __name__ == '__main__':
    main()
