# Migrations / Schema Application

## Current baseline artifacts
- EF Core configurations exist for both contexts.
- SQL baseline scripts exist:
  - `database/sqlserver/scripts/001_initial_schema.sql`
  - `database/postgresql/scripts/001_initial_schema.sql`

## Preferred (EF Core migrations)
When `dotnet-ef` is installed and DBs are reachable:

```powershell
dotnet tool install --global dotnet-ef
dotnet ef migrations add InitialCreate --project src/Backend/BankSystem.Infrastructure.SqlServer --startup-project src/Backend/BankSystem.Api --context SqlServerDbContext --output-dir Migrations
dotnet ef migrations add InitialCreate --project src/Backend/BankSystem.Infrastructure.PostgreSql --startup-project src/Backend/BankSystem.Api --context PostgreSqlDbContext --output-dir Migrations

dotnet ef database update --project src/Backend/BankSystem.Infrastructure.SqlServer --startup-project src/Backend/BankSystem.Api --context SqlServerDbContext
dotnet ef database update --project src/Backend/BankSystem.Infrastructure.PostgreSql --startup-project src/Backend/BankSystem.Api --context PostgreSqlDbContext
```

## Fallback (manual SQL scripts)
- Apply `database/sqlserver/scripts/001_initial_schema.sql` to SQL Server `BankSystem`.
- Apply `database/postgresql/scripts/001_initial_schema.sql` to PostgreSQL `banksystem_ledger`.

## Notes
- PostgreSQL includes an immutability trigger for `transaction_entries` and a balance view.
- Do not use EF model diffs that remove immutability constraints without a reviewed replacement.
- Production migrations require backup, rollback plan, and maintenance window review.
