# Test evidence

## Previously executed by the project owner in SSMS (7 Dec 2026)

The existing local database (LedgerCoreLiteDB) returned four users, three accounts, three successful transactions, six ledger entries, five initial audit records, and one replay of transaction 2 with no extra posting. Final balances were cash 800 SAR, Ahmed 500 SAR, Sara 300 SAR. Reconciliation showed zero differences for all three accounts and no unbalanced transactions. The owner supplied screenshots/results of these runs.

Negative tests returned 51115 (insufficient balance on transfer), 51114 (ownership), and 51106 (unauthorized auditor operation). The subsequent nine-test script returned 9 PASS / 0 FAIL: frozen/unfrozen account, idempotency conflict, overflow rollback, transaction/ledger/audit immutability, balance protection and financial integrity. These are historical manual results for the earlier SQL implementation, not automated results for this archive. The overflow rollback test is not a substitute for the exact debit-to-credit failure injection now supplied in LC-T07.

## Automated tests — local execution, 8 December 2026 (Saudi Arabia)

| Suite | Passed | Failed | Skipped |
|---|---:|---:|---:|
| Unit tests | 19 | 0 | 0 |
| SQL integration tests | 12 | 0 | 0 |
| **Total** | **31** | **0** | **0** |

Visual Studio reported a total elapsed test-run time of 1.4 seconds. This is one observed run, not a performance benchmark or code coverage measurement.

| ID | Scenario | Result |
|---|---|---|
| LC-T01 | Deposit and balanced ledger entries | PASS |
| LC-T02 | Transfer and balance checks | PASS |
| LC-T03 | Insufficient withdrawal | PASS |
| LC-T04 | Concurrent transfers with distinct request keys | PASS |
| LC-T05 | Sequential and concurrent idempotency | PASS |
| LC-T06 | Conflicting request key | PASS |
| LC-T07 | Failure injection between balance updates and rollback | PASS |
| LC-T08 | Ownership and frozen account validation | PASS |
| LC-T09 | Reconciliation with fractional amounts | PASS |
| Additional | Auditor cannot deposit | PASS |
| Additional | Read contracts and access scope | PASS |
| Additional | User repository contracts | PASS |

The unit suite includes 15 validation cases, three transaction service tests and one password hashing test.

![Visual Studio Test Explorer — 31 passing tests](images/test-results.png)

## Manual API verification

- Registration returned 201; a new customer was persisted.
- Login, role-based authorization, account creation, deposit, withdrawal and transfer were exercised locally.
- Replaying a transfer returned HTTP 200, the original transaction ID (7), and `isReplay: true`. Using the same key with a different amount returned HTTP 409.
- Reconciliation returned five balanced accounts, zero differences and no unbalanced transactions. Internal cash and aggregate customer balances were both SAR 1,600.

## Scope of evidence

Results are based on the project owner's supplied screenshots and responses, not independently rerun by the documentation author. The integration fixture creates a temporary SQL database from the repository scripts. These tests are not an exhaustive load test, automated HTTP end-to-end suite, or production security review. Local Windows authentication does not exercise the restricted database login. No code coverage percentage is claimed.
