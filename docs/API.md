# Example API usage

All examples use fictional identifiers. Replace sample IDs with actual values returned by your local API. Passwords and JWTs are placeholders; choose your own local password.

```http
POST /api/auth/register
Content-Type: application/json

{"firstName":"Demo Customer","phoneNumber":"+966500000203","password":"<local password>"}
```

Example response `201`: `{"userId":7}`.

```http
POST /api/auth/login
Content-Type: application/json

{"phoneNumber":"+966500000201","password":"<local password>"}
```

Copy the `accessToken` from response into Authorization for the appropriate role.

```http
POST /api/accounts
Authorization: Bearer <officer JWT>
Content-Type: application/json

{"customerUserId":7}
```

Example `201`: `{"accountId":5,"publicId":"123456"}`.

```http
POST /api/transactions/deposit
Authorization: Bearer <officer JWT>
Idempotency-Key: 11111111-2222-4333-8444-555555555555
Content-Type: application/json

{"publicId":"123456","amount":1000.00}
```

Example `201`: `{"transactionId":12,"isReplay":false}`. A matching retry returns `200` with `isReplay:true` and the same transaction ID.

```http
POST /api/transactions/transfer
Authorization: Bearer <customer JWT>
Idempotency-Key: 11111111-2222-4333-8444-666666666666
Content-Type: application/json

{"sourcePublicId":"123456","destinationPublicId":"654321","amount":300.00}
```

```http
GET /api/accounts/123456/statement?pageNumber=1&pageSize=20
Authorization: Bearer <customer JWT>
```

```http
GET /api/audit/reconciliation
Authorization: Bearer <auditor JWT>
```

The reconciliation report returns accounts with stored and calculated balances, and a list of unbalanced transactions. Example insufficient balance response: HTTP 409, `{"status":409,"title":"Insufficient balance.","traceId":"..."}`.
