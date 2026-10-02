from pathlib import Path
from decimal import Decimal
import importlib.util
import tempfile
import unittest

path = Path(__file__).resolve().parents[2] / 'docs/student/report-migration/stage-role-audit-2026-10-01/registration/verify-acceptance.py'
spec = importlib.util.spec_from_file_location('registration_oracle', path)
o = importlib.util.module_from_spec(spec)
spec.loader.exec_module(o)


class RegistrationOracleTests(unittest.TestCase):
    def test_original_count_forms_bounds_and_blank_policy(self):
        for raw, value in [('1.0', 1), ('1+', 1), ('1 +', 1), ('1,%', 1), ('-0', 0), ('0-', 0), ('2147483647.0', 2147483647)]:
            self.assertEqual(o.count(raw), value)
        self.assertEqual(o.count(''), 0)
        self.assertIsNone(o.count('', True))
        for raw in ['+ 1', '-1', '2147483648', '1e1', '1.5', '１２']:
            with self.assertRaises(AssertionError):
                o.count(raw)

    def test_percent_round_carry_and_capacity_after_original_round(self):
        for scale, raw, expected in [(2, '999999.994', '999999.99'), (4, '999999.99994', '999999.9999'), (4, '1.2e2%', '120')]:
            self.assertEqual(o.percent(raw, scale, True), Decimal(expected))
        for scale, raw in [(2, '999999.995'), (4, '999999.99995'), (4, '1e6')]:
            with self.assertRaises(AssertionError):
                o.percent(raw, scale, True)
        self.assertEqual(o.percent('1e6', 4, False), Decimal(1000000))

    def test_numeric_decoder_nul_c1_surrogate_and_supplementary(self):
        for raw, expected in [('&#0;', '\0'), ('&#128;', '\u0080'), ('&#x80;', '\u0080'), ('&#55296;', '&#55296;'), ('&#1114112;', '&#1114112;'), ('&#x1F600;', '😀'), ('&#X41;', 'A'), ('&#abc;', '&#abc;')]:
            self.assertEqual(o.features(raw, 'university', True), expected)
        self.assertEqual(o.features('&#x6578;&reg; O&#39;Brien', 'system', True), "數&reg; O''Brien")
        self.assertEqual(o.features('&#39;', 'system', False), '&#39;')

    def test_feature_raw_and_converted_capacity_utf16(self):
        for tag, length in [('system', 600), ('department', 800), ('university', 800)]:
            self.assertEqual(o.features('X' * length, tag, True), 'X' * length)
            for raw in ['X' * (length + 1), "'" * length, '😀' * (length // 2 + 1)]:
                with self.assertRaises(AssertionError):
                    o.features(raw, tag, True)

    def test_period_single_without_added_active_filter_or_first_selection(self):
        inactive = dict(YEAR=114, SEMESTER=1, PERIOD_KEY=' K ', ACTIVE='N')
        self.assertEqual(o.lookup_period('+0114', '01', [inactive]), 'K')
        for rows in [[], [dict(inactive, PERIOD_KEY=' ')], [inactive, dict(inactive, PERIOD_KEY='OTHER', ACTIVE='Y')]]:
            with self.assertRaises(AssertionError):
                o.lookup_period('114', '1', rows)

    def test_all_columns_and_values_not_only_count_or_sum(self):
        expected = dict(RPT_SEQ=3, REGISTER_COUNT=4, REGISTER_PERCENT=Decimal('5'), UNIVERSITY_KEY='U')
        for delta in [dict(RPT_SEQ=0), dict(REGISTER_COUNT=5), dict(REGISTER_PERCENT=Decimal('6')), dict(UNIVERSITY_KEY='X'), dict(EXTRA=1)]:
            with self.assertRaises(AssertionError):
                o.validate_row(dict(expected, **delta, TRX_DATE='2026/10/02 00:00:00'), expected)
        with self.assertRaises(AssertionError):
            o.validate_row(dict(expected, TRX_DATE='bad'), expected)
        with self.assertRaises(AssertionError):
            o.validate_row(dict(REGISTER_COUNT=4, TRX_DATE='2026/10/02 00:00:00'), expected)

    def test_source_self_rehash_cannot_override_repository_pin(self):
        canonical = dict(sourcePath='old', outputPath='old', generatedUtc='old', sourceSha256='PIN', sourceSheet='學12-1')
        relocated = dict(canonical, sourcePath='new', outputPath='new', generatedUtc='new')
        o.validate_manifest_pin(relocated, canonical)
        for change in [dict(sourceSha256='SELF_REHASHED'), dict(sourceSheet='學12-2'), dict(EXTRA='x')]:
            with self.assertRaises(AssertionError):
                o.validate_manifest_pin(dict(relocated, **change), canonical)

    def test_every_phase_requires_all_three_model_datatable_probes(self):
        with tempfile.TemporaryDirectory() as name:
            root = Path(name)
            for phase in ['before', 'after']:
                files = [root / (('before-' if phase == 'before' else '') + tag + '-schema-probe.json') for tag in o.TAGS]
                for file in files:
                    file.write_text('{}')
                o.require_schema_probes(root, phase)
                for file in files:
                    file.unlink()
                    with self.assertRaises(AssertionError):
                        o.require_schema_probes(root, phase)
                    file.write_text('{}')


if __name__ == '__main__':
    unittest.main()
