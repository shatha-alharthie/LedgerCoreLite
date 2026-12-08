# Portfolio release checklist

- [x] Five projects built successfully in Visual Studio.
- [x] Core financial flows exercised manually in Swagger.
- [x] 19 unit tests and 12 SQL integration tests passed in the reported local run.
- [ ] Remove the temporary `System.Diagnostics.Debug.WriteLine(ex.ToString());` from `LedgerCoreLite.API/Infrastructure/ApiErrors.cs` if still present. Keep the sanitized logger.
- [ ] Verify final package pins and audit transitive dependencies (`dotnet list package --vulnerable --include-transitive`). Review the output; do not blindly upgrade major versions.
- [ ] Run final build and tests after cleanup. Set `LEDGERCORE_TEST_SQL` to a disposable local test server connection with permission to create and drop test databases.
- [ ] Check that the six SQL scripts live in the root `Database` directory and the integration project copies them to its output directory.
- [ ] Verify no JWT keys, connection credentials, tokens, real customer information or private machine data are committed. Only synthetic demo data is intended.
- [ ] Verify `.gitignore` and staged files, then publish to GitHub.

Known limits: no automated HTTP end-to-end suite, no production load testing, no refresh-token flow, and local development identity is not a least-privilege production SQL login. This repository is a simulated ledger, not a real payment or banking system.
