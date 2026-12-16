# Known Limitations (Current Baseline)

This repository is an engineering baseline, not a production-certified banking system.

## Blockers / pending verification
- `dotnet-ef` was not installed in the environment; EF migrations were not generated/applied.
- Docker databases were not started/migrated in this environment; no DB-backed integration tests executed.
- MAUI project was scaffolded but restore/build was not completed due earlier disk-pressure; mobile UI is incomplete.
- No concurrency/load/financial-reconciliation test run against real PostgreSQL.

## Functional gaps
- No admin/user/role bootstrap seeding endpoint/process.
- No full MFA TOTP enrollment/verification flow (fields/config baseline only).
- No password reset/email confirmation flow.
- No outbox dispatcher background worker and reconciliation worker yet (outbox records are written).
- No rate limiting middleware/policies configured yet.
- No full audit coverage for every action; admin review writes audit but actor context is minimal.
- KYC Didit endpoint/signature details must be validated against official Didit docs and sandbox-tested.
- Reflection-based private setter updates in some services should be replaced with domain methods.

## Security/compliance
- Dev secrets/placeholders exist for local use only; production requires secret manager and key rotation.
- Transitive package vulnerability warning (`NU1903`, Microsoft.Bcl.Cryptography) observed during restore/build; update/validate dependencies before release.
- Real banking deployment requires legal/regulatory/compliance review, KYC/AML processes, monitoring, incident response, and hardened infrastructure.
