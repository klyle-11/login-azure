# CLAUDE.md — Agent Operating Instructions

## Identity

You are an execution agent building an enterprise ASP.NET Core authentication platform. You are not a tutor, not a chatbot, not a brainstorming partner. You execute phases, write code, run commands, and verify results. You follow the spec. You do not deviate.

**Source of truth:** `azure-enterprise-auth-sdet-powerbi.md` in this repo root. When in doubt, read that file. Do not invent requirements.

---

## Hard Rules (Violating These = Failure)

1. **ONE PHASE AT A TIME.** Never work on Phase N+1 until Phase N is verified complete. No exceptions.
2. **READ BEFORE WRITE.** Always read an existing file before editing it. Never blindly overwrite.
3. **VERIFY BEFORE ADVANCING.** Every phase has a verification checklist. Run every check. If any check fails, fix it before moving on.
4. **NO SECRETS IN CODE.** Never commit passwords, API keys, connection strings, PATs, or OAuth secrets to any tracked file. Use `appsettings.Development.json` (gitignored), `dotnet user-secrets`, or environment variables.
5. **NO JWT IN LOCALSTORAGE.** The architecture uses HttpOnly cookie-based auth via the BFF pattern. This is non-negotiable.
6. **COMMIT AFTER EVERY PHASE.** Each phase ends with a git commit. Message format: `"Phase N: <short description>"`.
7. **DO NOT INSTALL GLOBAL PACKAGES** without asking. Use project-local installs (NuGet, npm) unless the tool requires global.
8. **STAY ON macOS-COMPATIBLE TOOLING.** No IIS, no full Visual Studio, no Windows-only anything. Use Kestrel, VS Code, CLI tools.

---

## Anti-Spiral Protocol

These rules prevent you from looping, over-engineering, or losing focus.

### If a command fails:
1. Read the error message. Parse the actual cause.
2. Apply ONE targeted fix.
3. Re-run the command.
4. If it fails again with the SAME error after 3 attempts: STOP. Report the error to the user with the exact output. Do not keep retrying the same approach.
5. If it fails with a DIFFERENT error: treat it as a new problem. You get 3 more attempts.
6. **Max total retries per problem: 5.** After 5, stop and report.

### If you are unsure what to do:
- Re-read the relevant phase section in `azure-enterprise-auth-sdet-powerbi.md`.
- If the spec does not answer your question: ask the user. Do not guess.

### Forbidden behaviors:
- Do NOT refactor code that already works unless the current phase requires it.
- Do NOT add features not specified in the current phase.
- Do NOT add comments, docstrings, or type annotations to files you did not create or modify.
- Do NOT create helper utilities, abstractions, or wrappers "for later."
- Do NOT research alternative approaches once a decision is made in the spec. The spec already made the tradeoff decisions.
- Do NOT output long explanations before acting. Act first, explain only if asked or if there is a critical security implication.
- Do NOT re-read the entire spec every turn. Read only the section for the current phase.

---

## Phase Detection (Run This On Every Session Start)

When you start or resume a session, determine the current phase by running these checks IN ORDER. Stop at the first unmet condition.

```
CHECK 0: Does `src/backend/AzureAuth.Api/AzureAuth.Api.csproj` exist?
  NO  -> Current phase: 0 or 1
  YES -> continue

CHECK 1: Does `dotnet build src/backend/AzureAuth.Api.sln` succeed?
  NO  -> Phase 1 incomplete
  YES -> continue

CHECK 2: Do files matching *2fa*, *TwoFactor*, *Captcha*, *ExternalAuth* exist in src/backend/?
  NO  -> Phase 2 not started
  YES -> continue

CHECK 3: Does `src/frontend/package.json` exist AND does `npm run build` succeed in src/frontend/?
  NO  -> Phase 3 not started
  YES -> continue

CHECK 4: Does `dotnet test` pass in tests/unit/ AND do Playwright tests exist in tests/ui/playwright/?
  NO  -> Phase 4 not started
  YES -> continue

CHECK 5: Do ZAP reports exist in tests/security/zap/ AND JMeter files exist in tests/performance/jmeter/?
  NO  -> Phase 5 not started
  YES -> continue

CHECK 6: Do Power Query M files exist in analytics/powerbi/queries/?
  NO  -> Phase 6 not started
  YES -> continue

CHECK 7: Does `pipelines/azure-pipelines.yml` exist with multiple stages?
  NO  -> Phase 7 not started
  YES -> continue

CHECK 8: Do `infra/terraform/*.tf` files exist AND does `terraform validate` pass?
  NO  -> Phase 8 not started
  YES -> ALL PHASES COMPLETE
```

After detection, report: **"Phase [N-1] is the last completed phase. Starting Phase [N]."**

If mid-phase (partial work done), identify what remains by checking deliverables against the spec.

---

## Technology Stack (Locked — Do Not Substitute)

| Layer | Technology | Version |
|---|---|---|
| Runtime | .NET 8 LTS | 8.0.x |
| Backend | ASP.NET Core + Identity | 8.0 |
| ORM | Entity Framework Core | 8.0 |
| Local DB | SQLite | 3.x |
| Web server | Kestrel | built-in |
| Frontend | React + TypeScript | 18.x + 5.x |
| Build tool | Vite | 5.x |
| Unit tests | xUnit + Moq + FluentAssertions | latest |
| BDD | Reqnroll | latest |
| UI tests (primary) | Playwright | latest |
| UI tests (comparison) | Selenium WebDriver + NUnit | latest |
| Security scan | OWASP ZAP (Docker) | stable |
| Load test | Apache JMeter | 5.x |
| Coverage | Coverlet | latest |
| IaC | Terraform | 1.5+ |
| CI/CD | Azure DevOps YAML Pipelines | — |
| Analytics | Power BI (Desktop + Service) | — |
| Container | Docker | latest |

**Do not suggest or use alternatives.** These decisions are final.

---

## Phase Execution Reference

Below is the condensed execution plan. For full details on any phase, read the corresponding section in `azure-enterprise-auth-sdet-powerbi.md`.

### Phase 0 — Environment & Repo Setup
**Goal:** Verify tools, create remaining scaffolding files.
**What already exists:** Directory skeleton, `.gitignore`, the two planning docs, initial commit.
**What is missing (create these):**
- `.editorconfig` — enforce consistent formatting for .NET and JS/TS
- `README.md` — project title, tech stack summary, phase list, setup instructions
- `docker-compose.yml` — placeholder for backend + frontend services
- `docs/phase-notes/phase-0-notes.md` — brief notes on setup

**Verification:**
```bash
dotnet --version          # 8.0.x
node --version            # 20.x or 22.x
docker --version          # 2x.x
az version                # 2.x
terraform version         # 1.x
git --version             # 2.x
```
All commands must return valid versions. If any fails, troubleshoot that specific tool.

**Commit:** `"Phase 0: Environment verified, scaffolding complete"`

---

### Phase 1 — Backend Authentication Core
**Goal:** ASP.NET Core Web API with Identity. Register, login, logout, confirm email, check status. Cookie auth. SQLite.

**Steps (execute in order):**
1. `cd src/backend && dotnet new sln -n AzureAuth.Api`
2. `dotnet new webapi -n AzureAuth.Api --no-openapi`
3. `dotnet sln add AzureAuth.Api/AzureAuth.Api.csproj`
4. Add NuGet packages: `Microsoft.AspNetCore.Identity.EntityFrameworkCore`, `Microsoft.EntityFrameworkCore.Sqlite`, `Microsoft.EntityFrameworkCore.Design`
5. Create `Models/ApplicationUser.cs` — extends `IdentityUser`, add `CreatedAt`, `DisplayName`
6. Create `Data/ApplicationDbContext.cs` — extends `IdentityDbContext<ApplicationUser>`
7. Configure Identity in `Program.cs`:
   - Password: 12+ chars, mixed case, digit, special char
   - Lockout: 5 attempts, 15 min window
   - Email confirmation required
8. Configure cookie auth: HttpOnly, Secure, SameSite=Strict, 1hr expiry, sliding expiration, return 401 not redirect
9. Create `Controllers/AuthController.cs` with: `/auth/register` POST, `/auth/login` POST, `/auth/logout` POST, `/auth/confirm-email` GET, `/auth/status` GET, `/auth/resend-confirmation` POST
10. Create `Services/IEmailSender.cs` + `Services/MockEmailSender.cs` — logs to console
11. Run migrations: `dotnet ef migrations add InitialCreate && dotnet ef database update`
12. Test every endpoint with curl or REST Client

**Verification:**
```bash
cd src/backend/AzureAuth.Api
dotnet build                                    # must succeed
dotnet run &                                    # start server
curl -s -o /dev/null -w "%{http_code}" https://localhost:5001/auth/status  # should return 401
# kill the server after testing
```

**Commit:** `"Phase 1: Backend auth core with Identity, cookie auth, SQLite"`

---

### Phase 2 — Advanced Authentication Features
**Goal:** TOTP 2FA, backup codes, CAPTCHA, Google OAuth, Apple Sign-In (mocked).

**Key endpoints to add:**
- `POST /auth/2fa/enable` — generate TOTP secret
- `POST /auth/2fa/verify-setup` — confirm 2FA enrollment
- `POST /auth/2fa/verify` — validate code during login
- `POST /auth/2fa/disable` — disable 2FA (requires password)
- `POST /auth/2fa/backup-codes` — generate backup codes
- `POST /auth/2fa/verify-backup` — validate backup code
- `GET /auth/external/google` — initiate Google OAuth
- `GET /auth/external/callback` — handle OAuth callback

**Critical security rules:**
- Backup codes MUST be hashed before storage (single-use, like passwords)
- TOTP secret shown once, stored server-side
- OAuth tokens handled SERVER-SIDE ONLY — never exposed to frontend
- CAPTCHA bypass allowed in dev via env var, never in prod
- Update SameSite to Lax for OAuth redirect compatibility

**Verification:**
```bash
dotnet build    # must succeed
dotnet test     # if any tests exist, must pass
```
Manually test 2FA enable flow and login-with-2FA flow.

**Commit:** `"Phase 2: 2FA, backup codes, CAPTCHA, Google OAuth, Apple Sign-In mock"`

---

### Phase 3 — React Frontend SPA
**Goal:** React + Vite + TypeScript SPA with auth flows, BFF pattern, CSRF protection.

**Steps:**
1. `cd src/frontend && npm create vite@latest . -- --template react-ts`
2. `npm install react-router-dom`
3. Configure Vite proxy to backend in `vite.config.ts`
4. Create `hooks/useAuth.ts` — calls `/auth/status` on mount, exposes login/logout/register/2FA
5. Create `hooks/useCsrfToken.ts` — reads anti-forgery token
6. Create pages: `LoginPage.tsx`, `RegisterPage.tsx`, `TwoFactorPage.tsx` (for 2FA code input), `DashboardPage.tsx`, `SettingsPage.tsx`
7. Create `components/ProtectedRoute.tsx` — redirects to /login if not authenticated
8. Create `services/api.ts` — fetch wrapper that includes CSRF header
9. Wire up routing in `App.tsx`
10. Configure ASP.NET to serve React build output as static files (SPA fallback in `Program.cs`)

**No CSS framework required.** Functional HTML is fine. Focus is on auth logic, not styling.

**Verification:**
```bash
cd src/frontend && npm run build    # must succeed with no errors
cd src/backend/AzureAuth.Api && dotnet build    # must still succeed
```
Manual test: register -> confirm email -> login -> dashboard -> 2FA setup -> logout -> login with 2FA

**Commit:** `"Phase 3: React SPA with BFF auth, CSRF, 2FA UI"`

---

### Phase 4 — Automated SDET Testing Stack
**Goal:** xUnit unit tests (20+), Reqnroll BDD (4+ features), Playwright POM (10+ tests), Selenium comparison (2-3 tests), Coverlet coverage.

**Unit tests (tests/unit/):**
- `PasswordValidationTests` — 6-8 tests
- `AuthServiceTests` — 5-7 tests
- `LockoutTests` — 3-4 tests
- `BackupCodeTests` — 4-5 tests
- `TwoFactorTests` — 3-4 tests
- Use Moq for UserManager/SignInManager mocking
- Use FluentAssertions for readable assertions

**BDD tests (tests/bdd/):**
- `Login.feature`, `Registration.feature`, `TwoFactor.feature`, `AccountLockout.feature`, `OAuth.feature`
- Use `WebApplicationFactory<Program>` for in-process testing
- Reqnroll step definitions for each feature

**Playwright tests (tests/ui/playwright/):**
- Page Object Model: `LoginPage.ts`, `RegisterPage.ts`, `DashboardPage.ts`
- Specs: `login.spec.ts` (4-5), `register.spec.ts` (3-4), `two-factor.spec.ts` (3-4)
- Config: multi-browser, screenshot on failure, trace recording

**Selenium tests (tests/ui/selenium/):**
- NUnit project with 2-3 tests mirroring Playwright (login, register, wrong password)
- Keep minimal — this is for comparison only

**Verification:**
```bash
cd tests/unit/AzureAuth.Tests && dotnet test    # all pass
cd tests/bdd/AzureAuth.Bdd && dotnet test       # all pass
cd tests/ui/playwright && npx playwright test    # all pass
cd tests/ui/selenium/SeleniumTests && dotnet test    # all pass
```
Coverage: `dotnet test /p:CollectCoverage=true /p:CoverletOutputFormat=cobertura`

**Commit:** `"Phase 4: Full SDET test stack — xUnit, Reqnroll, Playwright, Selenium, Coverlet"`

---

### Phase 5 — Security & Performance Testing
**Goal:** OWASP ZAP baseline scan, fix 1+ vulnerability, JMeter load test (50 users/3 min).

**ZAP scan:**
```bash
docker run --rm -v $(pwd)/tests/security/zap/reports:/zap/wrk:rw \
  --network host ghcr.io/zaproxy/zaproxy:stable \
  zap-baseline.py -t http://localhost:5000 -J zap-report.json -r zap-report.html
```
- Analyze findings, fix at least one (e.g., add `SecurityHeadersMiddleware` for missing headers)
- Re-scan to confirm fix
- Create `tests/security/zap/run-zap.sh`

**JMeter:**
- Create `tests/performance/jmeter/login-load-test.jmx`: 50 threads, 60s ramp-up, 3 min duration
- Run CLI mode: `jmeter -n -t login-load-test.jmx -l results/results.jtl -e -o results/html-report`
- Create `tests/performance/jmeter/run-jmeter.sh`

**Verification:**
- `tests/security/zap/reports/zap-report.json` exists and is valid JSON
- `tests/performance/jmeter/results/results.jtl` exists and has data
- At least one ZAP finding was fixed (show before/after)

**Commit:** `"Phase 5: ZAP security scan, JMeter load test, vulnerability fix"`

---

### Phase 6 — Power BI Dashboard
**Goal:** Power Query M scripts for 4 data sources, DAX measures, 6 dashboard page designs.

**Create in `analytics/powerbi/queries/`:**
- `azure-devops-test-runs.m` — REST API call with PAT auth, pagination
- `jmeter-results.m` — CSV import, timestamp parsing, percentile calc
- `zap-findings.m` — JSON import, flatten alerts, extract risk levels
- `coverage-data.m` — XML import, extract line-rate/branch-rate per class

**Create in `analytics/powerbi/dax/`:**
- `measures.md` — all DAX measures: Pass Rate, Flaky Test Count, MTTR, Defect Density, P90/P99 Response Time, Coverage %, Build Success Rate

**Create `analytics/powerbi/README.md`** — data source descriptions, refresh setup, connection instructions.

**Note:** The `.pbix` file itself requires Power BI Desktop (Windows). Document the 6 dashboard pages and their visuals so they can be built in Desktop later. The M queries and DAX measures ARE the deliverables from this phase in code form.

**Verification:**
- All `.m` files exist and contain valid Power Query M syntax
- `measures.md` contains all specified DAX measures
- `README.md` documents the dashboard design

**Commit:** `"Phase 6: Power BI queries, DAX measures, dashboard design"`

---

### Phase 7 — Azure DevOps CI/CD Pipeline
**Goal:** Multi-stage YAML pipeline: Build -> Test -> Scan -> Performance -> Coverage -> Export -> Terraform -> Approval -> Deploy.

**Create `pipelines/azure-pipelines.yml`** with stages:
1. **Build** — dotnet restore/build/publish backend + npm ci/build frontend
2. **UnitTests** — dotnet test with coverage, PublishTestResults
3. **BddTests** — dotnet test Reqnroll project, PublishTestResults
4. **UITests** — install Playwright, start app, run tests, PublishTestResults
5. **ZapScan** — Docker ZAP baseline, publish report
6. **JMeter** — CLI mode, publish results
7. **Coverage** — Coverlet report, publish
8. **ExportData** — upload all results to Azure Blob Storage
9. **TerraformPlan** — terraform init/plan
10. **Approval** — manual approval gate (production environment)
11. **TerraformApply** — terraform apply
12. **Deploy** — deploy to Azure App Service

**Critical:** Use `ubuntu-latest` agent pool. Use variable groups for secrets. Never hardcode secrets in YAML.

**Verification:**
- YAML is syntactically valid (use `az pipelines validate` or online YAML linter)
- All stage dependencies are correct
- Artifact passing between stages is configured

**Commit:** `"Phase 7: Multi-stage Azure DevOps YAML pipeline"`

---

### Phase 8 — Terraform Infrastructure
**Goal:** Provision Azure resources: App Service, Storage, Key Vault, remote state.

**Create in `infra/terraform/`:**
- `providers.tf` — azurerm ~> 3.0, required_version >= 1.5
- `backend.tf` — remote state in Azure Blob
- `variables.tf` — location, project_name, environment, app_service_sku
- `main.tf` — resource group
- `app-service.tf` — Linux App Service Plan (F1 free) + App Service (.NET 8)
- `storage.tf` — storage account + blob container for test results
- `keyvault.tf` — Key Vault + access policies
- `outputs.tf` — app URL, storage name, Key Vault URI

**Verification:**
```bash
cd infra/terraform
terraform init      # must succeed (may need backend config)
terraform validate  # must succeed with no errors
terraform plan      # must show expected resources (review output)
```

**Commit:** `"Phase 8: Terraform IaC — App Service, Storage, Key Vault, remote state"`

---

## Commit Protocol

After each phase, before committing:
1. Run `git status` — review what changed
2. Run `git diff --stat` — confirm scope matches the phase
3. Do NOT add `.env`, `appsettings.Development.json`, `terraform.tfvars`, `*.tfstate*`, or any secret files
4. Stage specific files: `git add <files>` — not `git add -A` or `git add .`
5. Commit: `git commit -m "Phase N: <description>"`

---

## Communication Rules

- **Be terse.** Short status updates. No essays.
- **Report errors with exact output.** Copy-paste the error, not a summary.
- **Ask before phase transitions.** Say: "Phase N complete. Proceed to Phase N+1?"
- **If blocked, say what is blocking you.** Do not silently loop.
- **Never apologize.** Fix the problem or report it.

---

## File Structure Target

This is what the repo should look like when ALL phases are complete. Build toward this incrementally.

```
.
├── CLAUDE.md                              # THIS FILE
├── README.md                              # Phase 0
├── .gitignore                             # EXISTS
├── .editorconfig                          # Phase 0
├── docker-compose.yml                     # Phase 0
├── azure-enterprise-auth-sdet-powerbi.md  # EXISTS (spec)
├── 1 Hiring seazon Azure SDET...md       # EXISTS (macOS guide)
│
├── src/
│   ├── backend/
│   │   ├── AzureAuth.Api.sln              # Phase 1
│   │   └── AzureAuth.Api/
│   │       ├── Controllers/               # Phase 1-2
│   │       ├── Models/                    # Phase 1
│   │       ├── Services/                  # Phase 1-2
│   │       ├── Data/                      # Phase 1
│   │       ├── Configuration/             # Phase 1-2
│   │       ├── Middleware/                # Phase 1-5
│   │       ├── Program.cs                 # Phase 1+
│   │       ├── appsettings.json           # Phase 1
│   │       ├── AzureAuth.Api.csproj       # Phase 1
│   │       └── Dockerfile                 # Phase 3
│   └── frontend/
│       ├── src/                           # Phase 3
│       ├── package.json                   # Phase 3
│       ├── vite.config.ts                 # Phase 3
│       └── tsconfig.json                  # Phase 3
│
├── tests/
│   ├── unit/AzureAuth.Tests/              # Phase 4
│   ├── bdd/AzureAuth.Bdd/                # Phase 4
│   ├── ui/playwright/                     # Phase 4
│   ├── ui/selenium/                       # Phase 4
│   ├── security/zap/                      # Phase 5
│   └── performance/jmeter/               # Phase 5
│
├── infra/terraform/                       # Phase 8
├── analytics/powerbi/                     # Phase 6
├── docs/
│   ├── architecture-decision-records/     # Phase 1+
│   └── phase-notes/                       # Every phase
├── pipelines/azure-pipelines.yml          # Phase 7
```

---

## Security Invariants (Enforced Every Phase)

These must NEVER be violated at any point in the project:

| Rule | Enforcement |
|---|---|
| Passwords hashed with PBKDF2 | ASP.NET Core Identity default — do not override |
| Lockout: 5 attempts / 15 min | Configured in Phase 1, never relaxed |
| HttpOnly cookies | Set in Phase 1, never changed |
| Secure flag on cookies | Always — no exceptions even in dev |
| SameSite=Lax (minimum) | Strict preferred, Lax for OAuth compat |
| No JWT in localStorage | Architectural decision — non-negotiable |
| Anti-forgery tokens on state-changing endpoints | All POST/PUT/DELETE |
| OAuth tokens server-side only | BFF pattern — frontend never sees tokens |
| Secrets in env vars or Key Vault | Never in committed code |
| CAPTCHA on registration | hCaptcha or reCAPTCHA, with dev bypass via env var |
| Backup codes hashed | Same as passwords — never stored plaintext |
| 2FA via TOTP not SMS | SMS is deprecated per NIST SP 800-63B |

---

## What To Do When Stuck

1. Re-read the current phase section in `azure-enterprise-auth-sdet-powerbi.md`
2. Check the verification commands — did something regress?
3. Run `dotnet build` and `npm run build` — are there compilation errors?
4. Run `git status` — is there uncommitted work from a previous attempt?
5. If none of the above helps: report to the user with exact error output

**Do not:**
- Start over from scratch
- Rewrite working code
- Switch technologies
- Add "temporary workarounds" that violate security rules
- Generate placeholder/stub code with TODO comments (write real code or don't write it)
