# Self-contained local SQL tests

Accounting rollback, financial date/mixed-write and capacity SQL tests require `IPWEB_TEST_SQLSERVER_MASTER_CONNECTION` to explicitly point to `master` on `127.0.0.1` or `localhost`, optionally followed by a comma and TCP port. Supply credentials through the environment, never checked-in settings.

The account needs permission to create and drop databases on this disposable local test server. Each case creates a unique `IPWEB_TEST_<GUID>` database, builds its own documented schema and seed rows, and drops only that database on disposal. Connection pooling is disabled. Do not redirect a production connection through a local proxy. Tests do not read Excel, prior replay outputs, or an existing application database.

Each owned database explicitly uses `Chinese_Taiwan_Stroke_CI_AS`, matching the accounting test database contract rather than inheriting the server default. The schema regression verifies database and column collation and Chinese `varchar` preservation.

Without the variable, SQL cases explicitly skip; the negative-count pre-SQL case still runs. With the variable, creation, connection, schema or cleanup failures are failures, not skips. An interrupted process can leave its generated database behind; inspect ownership before manual cleanup.

Each rollback case creates its own occupied row and sequence, preserving the full-state rollback oracle without prior replay. Financial mixed-write success commits before verification from a new connection; its failure trigger belongs to the transaction and disappears on rollback. The date case also checks restored state from a new connection. The old per-report connection variables are not used.

Source-to-database acceptance remains separate: it uses real workbooks and explicit acceptance run directories. Regression fixtures do not establish real-source acceptance or production readiness.

The CLI report allocator defaults to `IP_114_PRODUCTION.dbo.SYS_SEQ`. Existing local capacity/rollback fixtures explicitly inject `database: null` to use their GUID-owned transaction database; this is a test composition choice, not a CLI setting. `SharedReportSequenceSqlTests` owns separate sequence and target databases and verifies cross-database allocation, rollback/retry, concurrent allocation, missing-source rejection and preflight consistency while preserving a decoy sequence in the target. No test points at production.
