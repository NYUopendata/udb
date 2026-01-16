# ImportExcel Change Log

## 2026-01-16
- Refactor FrmInstituionalEvaluation bulk insert to use unit-of-work with commit/rollback.
- Add IntegrationTests using in-memory unit of work to verify institutional evaluation bulk persistence.
- Align SqlReportRepository bulk copy batch size with legacy behavior.
- Update processor/DI chain to inject a unit-of-work factory for InstitutionalEvaluation.
- Align institutional evaluation specification with current implementation behavior.
