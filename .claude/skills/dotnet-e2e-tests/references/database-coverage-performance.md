# Diagnose database and coverage overhead separately

Measure restore, build, collector startup, executed tests, SQL schema creation and teardown separately.
Lots of SQL output does not prove repeated database creation; inspect fixture lifetime and actual DDL.
Do not benchmark a coverage run against an uninstrumented run and attribute the whole difference to SQL.

When tests permit it, give each independently parallel test class its own uniquely named disposable database(s).
Initialize the schema once for that fixture, reset rows before each test, and drop databases on disposal, including
partially initialized fixtures. Await a shared initialization task so concurrent callers do not create schemas twice.
Do not share one mutable database across parallel classes merely to reduce startup time.
Choose reset semantics for the actual schema: truncate can reset identities but needs FK-aware handling; verify
all mapped state is cleared and the schema remains. Never run reset/drop logic against a developer's application DB.
Filter routine SQL command logs while retaining failures. Prove isolation and cleanup with behavior tests.

Typically one factory owns the API's event/projection database pair, while reporting-only fixtures keep separate
projection databases and a shared base class resets test data. Use the CI run settings rather than local settings
that enable live external-service tests. Do not convert existing xUnit/bUnit suites or introduce a second test stack incidentally.

Coverlet 10.1 on the observed .NET 10 Linux agent repeatedly traversed dependency resolution when shared-framework
DLLs were absent from test outputs. `src/.azdo/analysis/prepare-coverage.sh` links missing installed runtime DLLs into
disposable outputs, avoiding replacement of existing files. Treat this as a version-specific workaround: recheck
the resolver and installed runtimes before porting it, and do not alter production package references to fix collector lookup.
Build the CI graph once; generate OpenCover and Cobertura in one test execution. Bound collector startup with a task
timeout as well as an inactivity timeout for tests, which does not cover time before the test host starts.

Compare test results/skips, covered module and sequence-point counts, retained schema/reset behavior and leftover
databases before claiming a speedup. Keep local timing separate from CI timing and from agent variability.
