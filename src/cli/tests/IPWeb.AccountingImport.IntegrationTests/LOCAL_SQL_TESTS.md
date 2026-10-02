# Self-contained local SQL tests

`SequenceCapacitySqlTests` and `FinancialSituationCapacitySqlTests` require `IPWEB_TEST_SQLSERVER_MASTER_CONNECTION` to explicitly point to `master` on `127.0.0.1` or `localhost`, optionally followed by a comma and TCP port. Supply credentials through the environment, never checked-in settings.

The account needs permission to create and drop databases on this disposable local test server. Each case creates a unique `IPWEB_TEST_<GUID>` database, builds its own documented schema and seed rows, and drops only that database on disposal. Connection pooling is disabled. Do not redirect a production connection through a local proxy. Tests do not read Excel, prior replay outputs, or an existing application database.

Without the variable, SQL cases explicitly skip; the negative-count pre-SQL case still runs. With the variable, creation, connection, schema or cleanup failures are failures, not skips. An interrupted process can leave its generated database behind; inspect ownership before manual cleanup.

The older report rollback/date/mixed tests use separate environment variables and shared acceptance databases. Do not run source replay/reset concurrently with those tests. Their fixture isolation limitations remain tracked in the test-delivery review.
