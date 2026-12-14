# MSTest projects

Framework-neutral guidance for projects whose existing test stack is MSTest. Keep MSTest where it is established;
do not convert suites to another framework as an incidental change.

- Classes carry `[TestClass]`, tests `[TestMethod]`; data-driven tests use `[DataRow]` (with `[DataTestMethod]` on
  older MSTest versions). Name tests `Method_Condition_ExpectedResult` and document them with a `<summary>`.
- Prefer `[TestInitialize]`/`[TestCleanup]` or constructor and `IDisposable` setup per test over
  `[ClassInitialize]` state shared between tests; shared mutable state makes tests order-dependent.
- Use one assertion style per project: MSTest `Assert`/`CollectionAssert`/`StringAssert`, or a fluent assertion
  library already referenced. Assert observable outcomes with messages that explain the expectation.
- Expect exceptions with `Assert.ThrowsException<T>`/`ThrowsExceptionAsync<T>` (or the newer `Assert.Throws`
  members of the installed version), not with `[ExpectedException]`, so the assertion targets the right call.
- Await asynchronous code in `async Task` tests; never use `async void` or `.Result`.
- Enable parallel execution only when tests are isolated (`[assembly: Parallelize(...)]`), and mark the rest with
  `[DoNotParallelize]`.
- Use `TestContext` for test output and attachments rather than writing to the console.
- Run the suite with the project's runner (`dotnet test`, including `--settings` for its run settings) and collect
  coverage the way the project's quality gate expects.
