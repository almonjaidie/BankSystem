# Bank System — Deployment & Run Guide (Phase 12 Baseline)

## Prerequisites
- .NET SDK 11.0.101+ (project currently targets `net11.0`; retarget to LTS for production policy if required)
- Docker Desktop (local dev SQL Server + PostgreSQL)
- SQL Server + PostgreSQL instances (managed/private in production)
- Didit account/API key/webhook secret (server-side only)
- Git (recommended)

## Local development
1. Copy `.env.example` to `.env` (do not commit) and set strong local secrets.
2. Start databases:
   ```powershell
   docker compose -f docker-compose.dev.yml up -d
   ```
3. Configure API connection strings/secrets via environment variables or user-secrets (preferred over committed files).
4. Apply schema/migrations (see `docs/deployment/migrations.md`).
5. Run API:
   ```powershell
   dotnet run --project src/Backend/BankSystem.Api/BankSystem.Api.csproj
   ```
6. Swagger (Development): `/swagger`.

## Production configuration (minimum)
- HTTPS only behind reverse proxy/WAF; HSTS enabled.
- Secrets from secret manager/env vars (DB passwords, JWT signing key, Didit API key/webhook secret).
- Separate SQL Server and PostgreSQL credentials with least privilege.
- Strong JWT signing key (64+ random bytes/chars), short access-token TTL, refresh-token rotation/revocation.
- Rate limiting and monitoring enabled (especially auth and webhooks).
- Centralized structured logging with redaction (no passwords/tokens/secrets/raw KYC documents).
- Backups/PITR for both databases; encryption at rest/TDE where supported.

## API hosting
- Publish:
  ```powershell
  dotnet publish src/Backend/BankSystem.Api/BankSystem.Api.csproj -c Release -o artifacts/api
  ```
- Run behind IIS/Kestrel+reverse proxy/container.
- Configure health checks (`/health/live`) for liveness; add readiness checks (DB connectivity) before production rollout.

## MAUI packaging (baseline notes)
- Project: `src/Mobile/BankSystem.Mobile/BankSystem.Mobile.csproj`
- Android: `dotnet build -f net11.0-android -c Release` (signing keystore required for publish)
- Windows: `dotnet build -f net11.0-windows10.0.19041.0 -c Release`
- iOS: requires macOS + Xcode + Apple Developer signing/provisioning (`dotnet build -f net11.0-ios -c Release` on macOS)
- Configure API base URL per platform (Android emulator: `10.0.2.2`; devices use reachable HTTPS endpoint).

## Operational checks before go-live
- DB migrations applied to SQL Server and PostgreSQL.
- Admin bootstrap/role seeding completed securely.
- Didit webhook endpoint publicly reachable over HTTPS with signature secret configured.
- Reconciliation worker/outbox dispatcher running.
- Security review, penetration testing, compliance/legal approval completed.
