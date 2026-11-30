# Agent-friendly OpenAPI metadata

The development document at /openapi/v1.json exposes x-agent on all nine Account, Consent and Payment operations. Existing routes and operation IDs are unchanged.

The extension is a project-specific advisory contract, not an OpenAPI standard or an authorization mechanism. The permission strings express intended agent policy, not enforced OAuth scopes. The demo API key remains unchanged. Confirmation must be obtained by the caller; the server does not enforce it. Payment creation is not idempotent yet: never automatically retry a write after an ambiguous outcome. Follow-up operations require an identifier from a successful response.

| Operation | Side effect | Confirmation | Permission | Retry | Success | Follow-up |
|---|---|---|---|---|---|---|
| ListAccounts | read-only | false | accounts:read | safe-read | 200 | — |
| GetAccount | read-only | false | accounts:read | safe-read | 200 | — |
| GetAccountBalance | read-only | false | accounts:read | safe-read | 200 | — |
| ListAccountTransactions | read-only | false | accounts:read | safe-read | 200 | — |
| CreateConsent | consent-write | true | consents:write | no-automatic-retry | 201 | GetConsent |
| GetConsent | read-only | false | consents:read | safe-read | 200 | — |
| RevokeConsent | consent-write | true | consents:write | no-automatic-retry | 200 | GetConsent |
| CreatePayment | financial-write | true | payments:write | no-automatic-retry | 201 | GetPayment |
| GetPayment | read-only | false | payments:read | safe-read | 200 | — |

Idempotency and consent enforcement are separate future features. Do not use this demo for real financial transactions.
