# Enterprise Azure Authentication Platform

## ASP.NET Core + React + SDET Automation + Azure DevOps + Terraform + Power BI

**Version:** 2.0
**Platform:** macOS (primary), Windows (supported)
**Last Updated:** February 2026

---

## Table of Contents

1. [Project Purpose and Scope](#1-project-purpose-and-scope)
2. [What This Project Demonstrates](#2-what-this-project-demonstrates)
3. [Platform Compatibility Deep Dive](#3-platform-compatibility-deep-dive)
4. [Architecture Overview](#4-architecture-overview)
5. [Project File Structure](#5-project-file-structure)
6. [Technology Stack Reference](#6-technology-stack-reference)
7. [Security Design Principles](#7-security-design-principles)
8. [How to Use This Document with Claude Code](#8-how-to-use-this-document-with-claude-code)
9. [Phase 0 — Environment and Repository Setup](#phase-0--environment-and-repository-setup)
10. [Phase 1 — Backend Authentication Core](#phase-1--backend-authentication-core)
11. [Phase 2 — Advanced Authentication Features](#phase-2--advanced-authentication-features)
12. [Phase 3 — React Frontend SPA](#phase-3--react-frontend-spa)
13. [Phase 4 — Automated SDET Testing Stack](#phase-4--automated-sdet-testing-stack)
14. [Phase 5 — Security and Performance Testing](#phase-5--security-and-performance-testing)
15. [Phase 6 — Power BI Test Analytics Dashboard](#phase-6--power-bi-test-analytics-dashboard)
16. [Phase 7 — Azure DevOps CI/CD Pipeline](#phase-7--azure-devops-cicd-pipeline)
17. [Phase 8 — Terraform Infrastructure as Code](#phase-8--terraform-infrastructure-as-code)
18. [Tradeoff Discussion Requirements](#tradeoff-discussion-requirements)
19. [Resume and Interruption Protocol](#resume-and-interruption-protocol)
20. [Appendix A — Glossary](#appendix-a--glossary)
21. [Appendix B — Cost Breakdown](#appendix-b--cost-breakdown)
22. [Appendix C — Credential and Secret Inventory](#appendix-c--credential-and-secret-inventory)

---

## 1. Project Purpose and Scope

This project builds a **production-style enterprise authentication system** from the ground up, incorporating every layer a senior SDET or cloud engineer would encounter in a real organization. It is not a toy login form. It is a deliberate demonstration of how authentication, test automation, CI/CD, infrastructure, and analytics interconnect in a modern software delivery lifecycle.

### What You Are Building

- A **secure ASP.NET Core 8 Web API** with ASP.NET Core Identity for user management
- A **React single-page application** that communicates with the API using the Backend-for-Frontend (BFF) pattern
- **Multi-factor authentication** including TOTP, backup codes, Google OAuth, and Apple Sign-In
- A **full SDET test automation stack** spanning unit tests, BDD, UI automation, security scanning, and performance testing
- An **Azure DevOps CI/CD pipeline** that builds, tests, scans, and deploys the entire system
- **Terraform-provisioned Azure infrastructure** including App Service, Key Vault, Storage, and remote state
- A **Power BI analytics dashboard** that ingests test data from every stage and presents executive-level QA metrics

### What This Is Not

- Not a tutorial on HTML/CSS
- Not a beginner .NET walkthrough
- Not a copy-paste exercise — you write the code by hand after Claude scaffolds the approach
- Not dependent on paid Azure tiers (designed for Azure Free Tier where possible)

---

## 2. What This Project Demonstrates

When complete, this project provides portfolio evidence of:

| Skill Domain | Evidence |
|---|---|
| Secure authentication design | Identity, OAuth, 2FA, CAPTCHA, cookie security |
| Modern SPA architecture | React + BFF, no JWTs in localStorage |
| Backend engineering | ASP.NET Core, EF Core, middleware, dependency injection |
| SDET / Test automation | xUnit, Reqnroll, Playwright, Selenium, ZAP, JMeter |
| CI/CD automation | Azure Pipelines multi-stage YAML, approval gates, artifact publishing |
| Infrastructure as code | Terraform with remote state, Key Vault, App Service |
| Data-driven QA | Power BI dashboards, DAX measures, scheduled refresh, API data extraction |
| Cloud platform fluency | Azure App Service, Blob Storage, Azure SQL, Azure DevOps APIs |
| Cross-platform development | macOS-first, Linux containers, no Windows-only dependencies |
| Enterprise thinking | Tradeoff documentation, security rationale, cost awareness |

---

## 3. Platform Compatibility Deep Dive

### macOS as Primary Development Platform

This project assumes **macOS** as the primary development machine. Every tool selection has been validated for macOS compatibility. Where a tool is Windows-only, an alternative or workaround is documented.

#### Tools That Work Natively on macOS

| Tool | Install Method | Notes |
|---|---|---|
| .NET 8 SDK | `brew install dotnet` | Full ASP.NET Core support, Intel and Apple Silicon |
| Node.js 20 LTS | `brew install node` | React toolchain, no platform differences |
| Docker Desktop | `brew install --cask docker` | Required for containerized builds and ZAP |
| Azure CLI | `brew install azure-cli` | `az login` works identically |
| Terraform | `brew install terraform` | HashiCorp binary, no platform differences |
| Git | Pre-installed or `brew install git` | — |
| VS Code | `brew install --cask visual-studio-code` | Primary editor for this project |
| Playwright | npm install | Chromium, Firefox, WebKit all supported on macOS |
| xUnit / NUnit | NuGet packages | Run via `dotnet test` |
| Reqnroll | NuGet package | SpecFlow successor, cross-platform |
| Apache JMeter | `brew install jmeter` | Java-based, fully cross-platform |
| OWASP ZAP | Docker image `ghcr.io/zaproxy/zaproxy` | Preferred method on all platforms |
| GitHub CLI | `brew install gh` | Optional but useful |

#### Windows-Only Tools and Their Replacements

| Windows-Only Tool | What It Does | Replacement for This Project |
|---|---|---|
| IIS (Internet Information Services) | Windows web server | **Kestrel** — ASP.NET Core's built-in cross-platform server. Azure App Service Linux uses Kestrel anyway, so this is closer to production. |
| Visual Studio (Full IDE) | .NET IDE with designer surfaces | **VS Code + C# Dev Kit extension**. The extension provides IntelliSense, debugging, test explorer, and solution management. JetBrains Rider is an excellent paid alternative. |
| Visual Studio for Mac | Deprecated .NET IDE | **Do not use.** Microsoft deprecated it. Use VS Code. |
| Power BI Desktop | Author .pbix dashboard files | **Workaround required.** See Power BI section below. Use Power BI Service (web) for viewing and light editing. For full .pbix authoring, use a Windows VM via Parallels/UTM, or borrow a Windows machine for Phase 6. |
| LoadRunner Professional | Enterprise performance testing | **Apache JMeter**. Open source, cross-platform, widely accepted. Document the substitution in your README. |
| SQL Server Management Studio | Database GUI | **Azure Data Studio** (cross-platform) or VS Code with SQL extensions. For this project, SQLite is used locally so this is rarely needed. |

#### Power BI on macOS — Detailed Strategy

Power BI Desktop is a Windows-only application. Here is the exact approach for macOS:

1. **During development (Phases 0–5):** No Power BI needed. Test data accumulates in files and Azure.
2. **Phase 6 (Dashboard creation):** You need Power BI Desktop once to author the `.pbix` file. Options:
   - **Option A (Recommended):** Install a Windows 11 VM using UTM (free, Apple Silicon compatible) or Parallels (paid). Install Power BI Desktop inside the VM. Author the dashboard, publish to Power BI Service.
   - **Option B:** Use a friend's or library Windows machine for a single session.
   - **Option C:** Use Power BI Service (app.powerbi.com) entirely — you can create reports in the browser, but the experience is more limited than Desktop.
3. **After publishing:** All subsequent interaction is via Power BI Service in your browser. Scheduled refresh, sharing, and viewing all work on macOS.

#### VS Code Extensions (Required)

Install these before starting:

```
C# Dev Kit (Microsoft)
.NET Install Tool (Microsoft)
Playwright Test for VS Code
REST Client (Huachao Mao)
Docker (Microsoft)
Azure Tools (Microsoft)
GitLens (GitKraken)
Terraform (HashiCorp)
ESLint
Prettier
Thunder Client (optional — API testing)
```

---

## 4. Architecture Overview

### System Diagram

```
┌─────────────────────────────────────────────────────────┐
│                      USER BROWSER                       │
│                                                         │
│   ┌─────────────────────────────────────────────────┐   │
│   │              React SPA (Vite)                    │   │
│   │  - Login / Register forms                       │   │
│   │  - 2FA input screen                             │   │
│   │  - Dashboard (post-login)                       │   │
│   │  - Auth state managed via API calls             │   │
│   │  - NO tokens stored in localStorage             │   │
│   └──────────────────────┬──────────────────────────┘   │
│                          │ HTTP (same-origin)           │
└──────────────────────────┼──────────────────────────────┘
                           │
                           ▼
┌──────────────────────────────────────────────────────────┐
│              ASP.NET Core 8 Web API (Kestrel)            │
│                                                          │
│   ┌────────────────────┐  ┌───────────────────────────┐  │
│   │  BFF Auth Proxy    │  │  API Controllers          │  │
│   │  - /auth/login     │  │  - /api/user/profile      │  │
│   │  - /auth/logout    │  │  - /api/user/settings     │  │
│   │  - /auth/register  │  │  - /api/health            │  │
│   │  - /auth/2fa       │  │                           │  │
│   │  - /auth/external  │  │                           │  │
│   └────────┬───────────┘  └───────────┬───────────────┘  │
│            │                          │                  │
│   ┌────────▼──────────────────────────▼───────────────┐  │
│   │          ASP.NET Core Identity                    │  │
│   │  - UserManager<ApplicationUser>                   │  │
│   │  - SignInManager                                  │  │
│   │  - RoleManager                                    │  │
│   │  - Token providers (TOTP, email confirm)          │  │
│   └────────────────────┬─────────────────────────────┘  │
│                        │                                 │
│   ┌────────────────────▼─────────────────────────────┐  │
│   │          Entity Framework Core                    │  │
│   │  - ApplicationDbContext                           │  │
│   │  - Identity tables                               │  │
│   │  - Migrations                                    │  │
│   └────────────────────┬─────────────────────────────┘  │
│                        │                                 │
│   ┌────────────────────▼─────────────────────────────┐  │
│   │       SQLite (local) / Azure SQL (deployed)      │  │
│   └──────────────────────────────────────────────────┘  │
│                                                          │
│   Middleware Stack (order matters):                       │
│   1. Exception handler                                   │
│   2. HTTPS redirection                                   │
│   3. Static files (React build output)                   │
│   4. CORS (development only)                             │
│   5. Authentication                                      │
│   6. Authorization                                       │
│   7. Anti-forgery (CSRF)                                 │
│   8. Rate limiting                                       │
│   9. Routing + Controllers                               │
└──────────────────────────────────────────────────────────┘
```

### BFF Pattern Explained

The **Backend-for-Frontend** pattern means the React SPA never directly handles OAuth tokens, JWTs, or authentication secrets. Instead:

1. The React app sends credentials (username/password) to the ASP.NET backend.
2. The backend validates credentials via Identity and issues an **HttpOnly, Secure, SameSite=Strict cookie**.
3. The browser automatically attaches this cookie to subsequent requests.
4. The React app calls `/auth/status` to check if the user is logged in.
5. OAuth flows (Google, Apple) redirect through the backend — the frontend never sees the OAuth access token.

**Why this matters:**
- XSS attacks cannot steal HttpOnly cookies
- No tokens in localStorage or sessionStorage
- The server is the single authority on session state
- Logout is server-side revocation, not just clearing browser state

### Why NOT JWT in localStorage

Many tutorials store JWTs in localStorage. This is insecure for browser-based SPAs:

- localStorage is accessible to any JavaScript on the page, including XSS payloads
- JWTs cannot be revoked server-side once issued (unless you build a revocation list, which defeats the purpose)
- Refresh token rotation in the browser is complex and fragile
- Cookie-based sessions with HttpOnly, Secure, SameSite provide stronger defaults

This project explicitly avoids this pattern and documents why.

### Data Flow for Power BI Analytics

```
┌──────────────────────────────────────────────────────────┐
│                   Azure DevOps Pipeline                  │
│                                                          │
│  Build ──► Unit Tests ──► BDD Tests ──► UI Tests         │
│    │            │              │             │            │
│    │            ▼              ▼             ▼            │
│    │       xUnit XML      Reqnroll      Playwright       │
│    │       results         results       results         │
│    │                                                     │
│    ├──► ZAP Scan ──► ZAP JSON Report                     │
│    ├──► JMeter   ──► JMeter CSV/JTL                      │
│    └──► Coverlet ──► Coverage XML                        │
│                                                          │
│    All results exported to:                              │
│    ┌─────────────────────────────────────┐               │
│    │  Azure Blob Storage  OR  Azure SQL  │               │
│    └──────────────────┬──────────────────┘               │
│                       │                                  │
└───────────────────────┼──────────────────────────────────┘
                        │
          ┌─────────────▼──────────────┐
          │     Power BI Service       │
          │                            │
          │  Dataflows / DirectQuery   │
          │  Scheduled daily refresh   │
          │                            │
          │  Dashboards:               │
          │  - Test Execution          │
          │  - Defect Analytics        │
          │  - Pipeline Health         │
          │  - Performance Metrics     │
          │  - Security Posture        │
          │  - Code Coverage & ROI     │
          └────────────────────────────┘
```

---

## 5. Project File Structure

This is the complete target file structure. You will build this incrementally across phases.

```
azure-enterprise-auth/
│
├── src/
│   ├── backend/
│   │   ├── AzureAuth.Api/
│   │   │   ├── Controllers/
│   │   │   │   ├── AuthController.cs          # Login, register, logout, 2FA
│   │   │   │   ├── ExternalAuthController.cs  # Google, Apple OAuth callbacks
│   │   │   │   ├── UserController.cs          # Profile, settings
│   │   │   │   └── HealthController.cs        # Health check endpoint
│   │   │   ├── Models/
│   │   │   │   ├── ApplicationUser.cs         # Extended IdentityUser
│   │   │   │   ├── LoginRequest.cs
│   │   │   │   ├── RegisterRequest.cs
│   │   │   │   ├── TwoFactorRequest.cs
│   │   │   │   └── BackupCode.cs
│   │   │   ├── Services/
│   │   │   │   ├── IEmailSender.cs
│   │   │   │   ├── MockEmailSender.cs         # Development email sender
│   │   │   │   ├── ICaptchaService.cs
│   │   │   │   ├── CaptchaService.cs
│   │   │   │   └── BackupCodeService.cs
│   │   │   ├── Data/
│   │   │   │   ├── ApplicationDbContext.cs
│   │   │   │   └── Migrations/
│   │   │   ├── Configuration/
│   │   │   │   ├── IdentityConfig.cs          # Password policies, lockout
│   │   │   │   ├── AuthenticationConfig.cs    # Cookie, OAuth setup
│   │   │   │   └── CorsConfig.cs
│   │   │   ├── Middleware/
│   │   │   │   ├── RateLimitingMiddleware.cs
│   │   │   │   └── SecurityHeadersMiddleware.cs
│   │   │   ├── Program.cs
│   │   │   ├── appsettings.json
│   │   │   ├── appsettings.Development.json
│   │   │   ├── AzureAuth.Api.csproj
│   │   │   └── Dockerfile
│   │   │
│   │   └── AzureAuth.Api.sln
│   │
│   └── frontend/
│       ├── src/
│       │   ├── components/
│       │   │   ├── LoginForm.tsx
│       │   │   ├── RegisterForm.tsx
│       │   │   ├── TwoFactorForm.tsx
│       │   │   ├── OAuthButtons.tsx
│       │   │   ├── ProtectedRoute.tsx
│       │   │   └── Layout.tsx
│       │   ├── pages/
│       │   │   ├── LoginPage.tsx
│       │   │   ├── RegisterPage.tsx
│       │   │   ├── DashboardPage.tsx
│       │   │   └── SettingsPage.tsx
│       │   ├── hooks/
│       │   │   ├── useAuth.ts
│       │   │   └── useCsrfToken.ts
│       │   ├── services/
│       │   │   └── api.ts                     # Axios/fetch wrapper
│       │   ├── App.tsx
│       │   ├── main.tsx
│       │   └── vite-env.d.ts
│       ├── public/
│       ├── index.html
│       ├── package.json
│       ├── tsconfig.json
│       ├── vite.config.ts
│       └── Dockerfile
│
├── tests/
│   ├── unit/
│   │   ├── AzureAuth.Tests/
│   │   │   ├── AuthServiceTests.cs
│   │   │   ├── PasswordValidationTests.cs
│   │   │   ├── LockoutTests.cs
│   │   │   ├── BackupCodeTests.cs
│   │   │   └── AzureAuth.Tests.csproj
│   │   └── AzureAuth.Tests.sln
│   │
│   ├── bdd/
│   │   ├── AzureAuth.Bdd/
│   │   │   ├── Features/
│   │   │   │   ├── Login.feature
│   │   │   │   ├── Registration.feature
│   │   │   │   ├── TwoFactor.feature
│   │   │   │   ├── AccountLockout.feature
│   │   │   │   └── OAuth.feature
│   │   │   ├── StepDefinitions/
│   │   │   │   ├── LoginSteps.cs
│   │   │   │   ├── RegistrationSteps.cs
│   │   │   │   ├── TwoFactorSteps.cs
│   │   │   │   ├── LockoutSteps.cs
│   │   │   │   └── OAuthSteps.cs
│   │   │   ├── Hooks/
│   │   │   │   └── TestHooks.cs
│   │   │   └── AzureAuth.Bdd.csproj
│   │   └── AzureAuth.Bdd.sln
│   │
│   ├── ui/
│   │   ├── playwright/
│   │   │   ├── tests/
│   │   │   │   ├── login.spec.ts
│   │   │   │   ├── register.spec.ts
│   │   │   │   ├── two-factor.spec.ts
│   │   │   │   └── oauth.spec.ts
│   │   │   ├── fixtures/
│   │   │   │   └── auth.fixture.ts
│   │   │   ├── pages/
│   │   │   │   ├── LoginPage.ts              # Page Object Model
│   │   │   │   ├── RegisterPage.ts
│   │   │   │   └── DashboardPage.ts
│   │   │   ├── playwright.config.ts
│   │   │   └── package.json
│   │   │
│   │   └── selenium/
│   │       ├── SeleniumTests/
│   │       │   ├── LoginTest.cs
│   │       │   └── SeleniumTests.csproj
│   │       └── SeleniumTests.sln
│   │
│   ├── security/
│   │   ├── zap/
│   │   │   ├── zap-baseline.conf
│   │   │   ├── run-zap.sh
│   │   │   └── reports/                      # .gitignore this
│   │   └── README.md
│   │
│   └── performance/
│       ├── jmeter/
│       │   ├── login-load-test.jmx
│       │   ├── run-jmeter.sh
│       │   └── results/                      # .gitignore this
│       └── README.md
│
├── infra/
│   └── terraform/
│       ├── main.tf
│       ├── variables.tf
│       ├── outputs.tf
│       ├── providers.tf
│       ├── app-service.tf
│       ├── storage.tf
│       ├── keyvault.tf
│       ├── sql.tf                            # Optional, for Azure SQL
│       ├── terraform.tfvars                  # .gitignore this
│       └── backend.tf                        # Remote state config
│
├── analytics/
│   └── powerbi/
│       ├── dashboard.pbix                    # Authored on Windows
│       ├── queries/
│       │   ├── azure-devops-test-runs.m      # Power Query M code
│       │   ├── jmeter-results.m
│       │   ├── zap-findings.m
│       │   └── coverage-data.m
│       ├── dax/
│       │   ├── measures.md                   # DAX measure definitions
│       │   └── calculated-columns.md
│       └── README.md
│
├── docs/
│   ├── architecture-decision-records/
│   │   ├── ADR-001-bff-pattern.md
│   │   ├── ADR-002-no-jwt-localstorage.md
│   │   ├── ADR-003-playwright-over-selenium.md
│   │   ├── ADR-004-jmeter-over-loadrunner.md
│   │   └── ADR-005-sqlite-local-dev.md
│   ├── setup-macos.md
│   ├── setup-windows.md
│   └── phase-notes/                          # Your session notes go here
│       ├── phase-0-notes.md
│       ├── phase-1-notes.md
│       └── ...
│
├── pipelines/
│   └── azure-pipelines.yml
│
├── .gitignore
├── .editorconfig
├── docker-compose.yml
├── docker-compose.override.yml
├── azure-enterprise-auth-sdet-powerbi.md     # THIS FILE
├── claude.md                                 # Claude Code agent instructions
└── README.md
```

---

## 6. Technology Stack Reference

### Backend Stack

| Technology | Version | Purpose | License |
|---|---|---|---|
| .NET SDK | 8.0 LTS | Runtime and build toolchain | MIT |
| ASP.NET Core | 8.0 | Web API framework | MIT |
| ASP.NET Core Identity | 8.0 | User management, auth, roles | MIT |
| Entity Framework Core | 8.0 | ORM and migrations | MIT |
| SQLite | 3.x | Local development database | Public domain |
| Azure SQL | Latest | Production database (optional) | Paid (Azure) |
| Kestrel | Built-in | Web server | MIT |

### Frontend Stack

| Technology | Version | Purpose | License |
|---|---|---|---|
| React | 18.x | UI library | MIT |
| TypeScript | 5.x | Type safety | Apache 2.0 |
| Vite | 5.x | Build tool and dev server | MIT |
| React Router | 6.x | Client-side routing | MIT |

### Testing Stack

| Technology | Purpose | License | Platform |
|---|---|---|---|
| xUnit | Unit testing framework | Apache 2.0 | Cross-platform |
| Reqnroll | BDD framework (SpecFlow successor) | BSD | Cross-platform |
| Playwright | Primary UI automation | Apache 2.0 | Cross-platform |
| Selenium WebDriver | Secondary UI automation (comparison) | Apache 2.0 | Cross-platform |
| OWASP ZAP | Security scanning (DAST) | Apache 2.0 | Docker |
| Apache JMeter | Performance/load testing | Apache 2.0 | Cross-platform |
| Coverlet | Code coverage collection | MIT | Cross-platform |

### DevOps and Infrastructure

| Technology | Purpose | License | Platform |
|---|---|---|---|
| Azure DevOps | Repos, Pipelines, Boards, Test Plans | Free tier available | Web |
| Terraform | Infrastructure as code | BSL | Cross-platform |
| Docker | Containerization | Apache 2.0 | Cross-platform |
| Azure CLI | Azure management | MIT | Cross-platform |
| Azure App Service | Hosting (Linux) | Azure Free Tier | Cloud |
| Azure Key Vault | Secret management | Azure pricing | Cloud |
| Azure Blob Storage | Test result storage | Azure pricing | Cloud |

### Analytics

| Technology | Purpose | License | Platform |
|---|---|---|---|
| Power BI Desktop | Dashboard authoring | Free (Windows) | Windows only |
| Power BI Service | Dashboard hosting and viewing | Free tier available | Web |
| DAX | Measure calculations in Power BI | Part of Power BI | — |
| Power Query M | Data transformation in Power BI | Part of Power BI | — |

---

## 7. Security Design Principles

These principles govern every phase. Claude must enforce them and explain violations.

### Authentication Security

1. **Passwords are hashed with PBKDF2** (ASP.NET Core Identity default). Never store plaintext. Never use MD5 or SHA-256 alone for passwords.
2. **Account lockout** after 5 failed attempts, 15-minute window. This prevents brute force.
3. **Email confirmation required** before account is fully active. Use a mock SMTP sender in development.
4. **2FA via TOTP** (RFC 6238) using authenticator apps (Google Authenticator, Authy). Not SMS — SMS is vulnerable to SIM swapping.
5. **Backup codes** generated at 2FA enrollment. Single-use, hashed before storage.
6. **CAPTCHA on registration** to prevent automated account creation. Use hCaptcha or Google reCAPTCHA v3.

### Session and Cookie Security

1. **HttpOnly** flag on all auth cookies — JavaScript cannot read them.
2. **Secure** flag — cookies only sent over HTTPS.
3. **SameSite=Strict** (or Lax for OAuth redirect compatibility) — prevents CSRF via cross-site requests.
4. **Anti-forgery tokens** on all state-changing endpoints.
5. **No JWT in localStorage.** This is a firm architectural decision. Document why in ADR-002.

### OAuth Security

1. OAuth access tokens are handled **server-side only** (BFF pattern).
2. Client secrets are stored in **environment variables or Key Vault**, never in source code, never in the frontend.
3. State parameters and PKCE are used to prevent CSRF and authorization code interception.
4. **Apple Sign-In** requires an Apple Developer account ($99/year). If you don't have one, mock the flow and document it. The interface and callback handling code should still be implemented.

### Infrastructure Security

1. **Secrets in Key Vault**, not in `appsettings.json` for production.
2. **Terraform state** stored remotely in Azure Blob with state locking.
3. **Approval gates** in the pipeline before production deployment.
4. **No secrets in YAML pipeline files.** Use Azure DevOps variable groups or Key Vault integration.

### What NOT to Implement (and Why)

- **Security questions** (e.g., "What is your mother's maiden name?"): These are phishable, guessable, and static. Modern auth systems use 2FA instead. Claude should document this tradeoff if asked.
- **Password hints**: Similar risk — leaks partial password information.
- **"Remember me" with persistent tokens in cookies**: Acceptable if properly implemented with sliding expiration and server-side revocation, but out of scope for this project's initial phases.

---

## 8. How to Use This Document with Claude Code

### Workflow

```
┌─────────────────────────────────────┐
│  1. Open this .md file              │
│  2. Copy ONE phase section          │
│  3. Paste into Claude Code          │
│  4. Claude scaffolds + explains     │
│  5. You write the code by hand      │
│  6. Save Claude's output to         │
│     /docs/phase-notes/phase-N.md    │
│  7. Commit your code changes        │
│  8. Close Claude Code if needed     │
│  9. When returning, Claude inspects │
│     the repo and picks up where     │
│     you left off                    │
│  10. Repeat for next phase          │
└─────────────────────────────────────┘
```

### Rules for Claude Code

When this document (or sections of it) are provided to Claude Code, Claude must:

1. **Act as a senior staff-level engineer.** Explain architecture decisions, not just syntax.
2. **Work one phase at a time.** Never jump ahead.
3. **Explain before coding.** State the problem, the approach, the tradeoffs, and alternatives.
4. **Provide scaffolding, not dumps.** Give folder structure, file names, commands, and focused code snippets (20–40 lines). Do not generate complete 200-line files unless explicitly asked.
5. **Call out security implications** for every auth-related decision.
6. **Document paid vs free** for every tool. If a paid tool is used, explain the free alternative and what is lost.
7. **Optimize for learning.** The human is writing code by hand to build understanding.
8. **On resume:** Inspect the repository to determine the last completed phase. Ask before advancing.

### Claude Code Agent File (claude.md)

The repository root contains a `claude.md` file that reinforces these rules. If both this document and `claude.md` are present, this document provides the detailed phase content and `claude.md` provides behavioral instructions. They are complementary.

---

## Phase 0 — Environment and Repository Setup

### Goal

Verify all required tools are installed and working. Initialize the repository skeleton. Establish the development workflow.

### Prerequisites Check

Claude must guide you through verifying each tool. Run these commands and confirm output.

#### macOS Setup

```bash
# Install Homebrew if not present
/bin/bash -c "$(curl -fsSL https://raw.githubusercontent.com/Homebrew/install/HEAD/install.sh)"

# Install core tools
brew install dotnet node git terraform azure-cli jq gh

# Install Docker Desktop (GUI app)
brew install --cask docker

# Install VS Code (GUI app)
brew install --cask visual-studio-code

# Install JMeter
brew install jmeter
```

#### Windows Setup

```powershell
# Install Chocolatey if not present
# (Run PowerShell as Administrator)
Set-ExecutionPolicy Bypass -Scope Process -Force
[System.Net.ServicePointManager]::SecurityProtocol = [System.Net.ServicePointManager]::SecurityProtocol -bor 3072
iex ((New-Object System.Net.WebClient).DownloadString('https://community.chocolatey.org/install.ps1'))

# Install core tools
choco install dotnet-8.0-sdk nodejs git terraform azure-cli jq gh docker-desktop vscode -y

# Install JMeter
choco install jmeter -y
```

#### Verification Commands (Both Platforms)

```bash
dotnet --version          # Expected: 8.0.x
node --version            # Expected: 20.x or 22.x
npm --version             # Expected: 10.x
docker --version          # Expected: Docker version 2x.x
az version                # Expected: azure-cli 2.x
terraform version         # Expected: Terraform v1.x
git --version             # Expected: git version 2.x
jmeter --version          # Expected: Apache JMeter 5.x
```

If any tool fails, Claude must troubleshoot before continuing.

### Repository Initialization

```bash
mkdir azure-enterprise-auth
cd azure-enterprise-auth
git init
```

### Create Initial Files

Claude should guide creation of:

1. **`.gitignore`** — Must include:
   - `bin/`, `obj/` (.NET build output)
   - `node_modules/`
   - `*.db`, `*.db-shm`, `*.db-wal` (SQLite)
   - `appsettings.*.json` (except `appsettings.json`)
   - `terraform.tfvars`, `.terraform/`, `*.tfstate*`
   - `tests/security/zap/reports/`
   - `tests/performance/jmeter/results/`
   - `.env`
   - `analytics/powerbi/dashboard.pbix` (optional — binary, may use Git LFS)

2. **`.editorconfig`** — Enforce consistent formatting across .NET and JS/TS.

3. **`README.md`** — Initial project description with:
   - Project title
   - Tech stack summary
   - Phase list
   - Setup instructions link

4. **`claude.md`** — Agent behavior file (content provided in this document's section 8).

5. **Directory scaffolding:**

```bash
mkdir -p src/backend src/frontend
mkdir -p tests/unit tests/bdd tests/ui/playwright tests/ui/selenium tests/security/zap tests/performance/jmeter
mkdir -p infra/terraform
mkdir -p analytics/powerbi/queries analytics/powerbi/dax
mkdir -p docs/architecture-decision-records docs/phase-notes
mkdir -p pipelines
```

### Initial Commit

```bash
git add -A
git commit -m "Phase 0: Repository scaffold and environment setup"
```

### Azure DevOps Repository (Optional Now, Required by Phase 7)

If you want to set up Azure DevOps now:

1. Go to https://dev.azure.com
2. Create a free organization (if you don't have one)
3. Create a new project called `azure-enterprise-auth`
4. Under Repos, get the remote URL
5. Add it as a remote:

```bash
git remote add origin https://dev.azure.com/YOUR_ORG/azure-enterprise-auth/_git/azure-enterprise-auth
git push -u origin main
```

This can also be deferred to Phase 7 — the project works locally until then.

### Deliverables for Phase 0

- [ ] All tools installed and verified
- [ ] Repository initialized with directory structure
- [ ] `.gitignore`, `.editorconfig`, `README.md`, `claude.md` created
- [ ] Initial commit made
- [ ] (Optional) Azure DevOps remote configured
- [ ] Phase notes saved to `docs/phase-notes/phase-0-notes.md`

### Claude Checkpoint

Claude should ask: **"Phase 0 is complete. Ready to proceed to Phase 1 — Backend Authentication Core?"**

---

## Phase 1 — Backend Authentication Core

### Goal

Create a working ASP.NET Core Web API with ASP.NET Core Identity. Users can register, log in, confirm email, and get locked out after failed attempts. No frontend yet — test via HTTP client (Thunder Client, curl, or REST Client extension).

### Context Claude Must Explain

Before writing any code, Claude should explain:

1. **What is ASP.NET Core Identity?**
   - A membership system that handles users, passwords, roles, claims, tokens, and email confirmation
   - Uses `UserManager<T>` and `SignInManager<T>` as the primary service interfaces
   - Stores data via EF Core (pluggable — can use any database)
   - Default password hashing: PBKDF2 with HMAC-SHA512, 100,000 iterations, 128-bit salt

2. **Why Identity over custom auth?**
   - Battle-tested by Microsoft and the community
   - Handles password hashing, lockout, token generation, 2FA integration
   - Extensible: custom user properties, custom stores, custom validators
   - The alternative (building your own) introduces security risk for no benefit

3. **Why SQLite for local development?**
   - Zero configuration — no server to install
   - File-based — easy to reset by deleting the `.db` file
   - EF Core supports it fully
   - Production will use Azure SQL, but the EF Core abstraction makes switching trivial
   - Tradeoff: SQLite doesn't support all SQL features (e.g., no `ALTER COLUMN`), but EF migrations handle this

4. **Why Kestrel and not IIS?**
   - Kestrel is ASP.NET Core's built-in, cross-platform web server
   - Azure App Service for Linux uses Kestrel
   - IIS is Windows-only and adds unnecessary coupling
   - For development, Kestrel is all you need

### Step-by-Step Scaffolding

Claude should guide these steps individually, explaining each.

#### 1.1 Create the Solution and Project

```bash
cd src/backend
dotnet new sln -n AzureAuth.Api
dotnet new webapi -n AzureAuth.Api --no-openapi
dotnet sln add AzureAuth.Api/AzureAuth.Api.csproj
```

Claude should explain:
- What a `.sln` file is and why it exists
- What `--no-openapi` does (skips Swagger scaffolding — you'll add it manually later if needed)
- The default project structure `dotnet new webapi` generates

#### 1.2 Add NuGet Packages

```bash
cd AzureAuth.Api
dotnet add package Microsoft.AspNetCore.Identity.EntityFrameworkCore
dotnet add package Microsoft.EntityFrameworkCore.Sqlite
dotnet add package Microsoft.EntityFrameworkCore.Design
```

Claude should explain what each package does and why it's needed.

#### 1.3 Create the ApplicationUser Model

Claude should provide a **focused snippet** (not a full file) showing:

- A class `ApplicationUser` that extends `IdentityUser`
- Any additional properties (e.g., `CreatedAt`, `DisplayName`)
- Why extending `IdentityUser` is the standard pattern
- What properties `IdentityUser` already provides (Email, PasswordHash, PhoneNumber, TwoFactorEnabled, LockoutEnd, AccessFailedCount, etc.)

#### 1.4 Create the ApplicationDbContext

Claude should show:

- A class extending `IdentityDbContext<ApplicationUser>`
- Constructor accepting `DbContextOptions`
- Explain what `IdentityDbContext` provides (auto-creates Identity tables)

#### 1.5 Configure Identity in Program.cs

Claude should walk through the service registration:

```csharp
// Claude provides focused snippets for each section, not the entire Program.cs

// Identity registration
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    // Password policy
    options.Password.RequireDigit = true;
    options.Password.RequiredLength = 12;
    options.Password.RequireNonAlphanumeric = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireLowercase = true;

    // Lockout policy
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.AllowedForNewUsers = true;

    // Email confirmation
    options.SignIn.RequireConfirmedEmail = true;
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();
```

Claude must explain each setting:
- Why `RequiredLength = 12` (NIST SP 800-63B recommends minimum 8, but 12 is better practice)
- Why lockout exists and the 15-minute window
- What `AddDefaultTokenProviders` enables (email confirmation tokens, password reset tokens, 2FA tokens)

#### 1.6 Configure Cookie Authentication

```csharp
builder.Services.ConfigureApplicationCookie(options =>
{
    options.Cookie.HttpOnly = true;
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
    options.Cookie.SameSite = SameSiteMode.Strict;
    options.ExpireTimeSpan = TimeSpan.FromHours(1);
    options.SlidingExpiration = true;

    // For API: return 401 instead of redirecting to a login page
    options.Events.OnRedirectToLogin = context =>
    {
        context.Response.StatusCode = 401;
        return Task.CompletedTask;
    };
});
```

Claude must explain:
- Why `HttpOnly = true` (XSS protection)
- Why `SecurePolicy = Always` (HTTPS only)
- Why `SameSite = Strict` (CSRF protection; note: may need `Lax` for OAuth in Phase 2)
- What `SlidingExpiration` does
- Why the redirect override matters for SPAs

#### 1.7 Create the AuthController

Claude should scaffold the controller with these endpoints:

| Endpoint | Method | Purpose |
|---|---|---|
| `/auth/register` | POST | Create new user account |
| `/auth/login` | POST | Authenticate and issue cookie |
| `/auth/logout` | POST | Clear session |
| `/auth/confirm-email` | GET | Confirm email via token |
| `/auth/status` | GET | Check if current user is authenticated |
| `/auth/resend-confirmation` | POST | Resend email confirmation |

For each endpoint, Claude provides:
- The method signature and key logic (15–30 lines)
- What `UserManager` or `SignInManager` methods are called
- What errors can occur and how to handle them
- Security considerations

#### 1.8 Create the Mock Email Sender

Claude should provide:
- An `IEmailSender` interface
- A `MockEmailSender` that logs to console and writes to a local file
- Explain that in production, this would be SendGrid, Mailgun, or Azure Communication Services
- Explain why email confirmation matters (prevents account enumeration, validates ownership)

#### 1.9 Run Migrations and Test

```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
dotnet run
```

Claude should explain:
- What migrations do and why they're version-controlled
- Where the SQLite file ends up
- How to reset the database during development (`rm *.db` and re-run migrations)

#### 1.10 Manual Testing

Claude should provide curl/REST Client examples for testing each endpoint:

```bash
# Register
curl -X POST https://localhost:5001/auth/register \
  -H "Content-Type: application/json" \
  -d '{"email":"test@example.com","password":"SecurePass123!"}'

# Login
curl -X POST https://localhost:5001/auth/login \
  -H "Content-Type: application/json" \
  -d '{"email":"test@example.com","password":"SecurePass123!"}' \
  -c cookies.txt

# Check status (with cookie)
curl https://localhost:5001/auth/status -b cookies.txt
```

### Tradeoffs Claude Must Discuss

| Decision | Chosen | Alternative | Reasoning |
|---|---|---|---|
| Auth library | ASP.NET Core Identity | Custom auth | Identity is battle-tested; custom auth introduces security risk |
| Local DB | SQLite | PostgreSQL, SQL Server LocalDB | SQLite is zero-config; EF Core abstracts the difference |
| Web server | Kestrel | IIS, Nginx | Kestrel is built-in, cross-platform, and production-ready |
| Password hashing | PBKDF2 (Identity default) | Argon2, bcrypt | PBKDF2 is good; Argon2 is better but requires custom implementation |
| Email confirmation | Required | Optional | Prevents enumeration attacks, validates ownership |

### Deliverables for Phase 1

- [ ] ASP.NET Core project created with Identity configured
- [ ] ApplicationUser model extending IdentityUser
- [ ] ApplicationDbContext with Identity tables
- [ ] Password policy: 12+ chars, mixed case, digit, special char
- [ ] Account lockout: 5 attempts, 15-minute window
- [ ] Email confirmation with mock SMTP
- [ ] AuthController with register, login, logout, confirm, status endpoints
- [ ] Cookie auth configured (HttpOnly, Secure, SameSite)
- [ ] SQLite database with initial migration
- [ ] All endpoints manually tested
- [ ] Phase notes saved to `docs/phase-notes/phase-1-notes.md`
- [ ] `docs/architecture-decision-records/ADR-001-bff-pattern.md` drafted

### Claude Checkpoint

Claude should ask: **"Phase 1 is complete. Ready to proceed to Phase 2 — Advanced Authentication Features?"**

---

## Phase 2 — Advanced Authentication Features

### Goal

Add TOTP-based two-factor authentication, backup codes, CAPTCHA on registration, Google OAuth, and Apple Sign-In (mocked or real). This phase builds on the auth system from Phase 1 to handle the full range of enterprise authentication scenarios.

### Context Claude Must Explain

1. **TOTP (Time-based One-Time Password) — RFC 6238**
   - Generates a 6-digit code every 30 seconds based on a shared secret
   - The server generates a secret key, displays it as a QR code
   - User scans with Google Authenticator, Authy, etc.
   - On login, user provides the current 6-digit code
   - Server validates within a configurable time window (usually ±1 step)

2. **Why TOTP and not SMS?**
   - SMS is vulnerable to SIM swapping, SS7 attacks, and social engineering
   - NIST SP 800-63B deprecated SMS as a standalone second factor
   - TOTP works offline, is free, and is more secure

3. **Backup codes**
   - Generated when 2FA is enabled (typically 8–10 codes)
   - Single-use
   - Stored hashed (just like passwords)
   - User must save them securely
   - Used when authenticator app is unavailable

4. **OAuth 2.0 / OpenID Connect flow (Google)**
   - User clicks "Sign in with Google"
   - Browser redirects to Google's authorization server
   - User authenticates with Google
   - Google redirects back with an authorization code
   - Your backend exchanges the code for tokens (server-side, never exposed to frontend)
   - Backend creates or links a local Identity user
   - Backend issues its own session cookie

5. **Apple Sign-In**
   - Similar to Google OAuth but with Apple-specific quirks
   - Requires Apple Developer account ($99/year)
   - Returns a JSON Web Token directly
   - If you don't have an Apple Dev account, implement the interface/controller but mock the callback
   - Document what is mocked and what production setup would require

### Step-by-Step Scaffolding

#### 2.1 Enable 2FA in Identity

Claude should explain and scaffold:
- Endpoint: `POST /auth/2fa/enable` — generates TOTP secret, returns QR code data
- Endpoint: `POST /auth/2fa/verify-setup` — user submits code to confirm setup
- Endpoint: `POST /auth/2fa/verify` — used during login when 2FA is required
- Endpoint: `POST /auth/2fa/disable` — disables 2FA (requires password confirmation)

Key `UserManager` methods:
- `GetAuthenticatorKeyAsync`
- `ResetAuthenticatorKeyAsync`
- `VerifyTwoFactorTokenAsync`
- `SetTwoFactorEnabledAsync`
- `CountRecoveryCodesAsync`
- `GenerateNewTwoFactorRecoveryCodesAsync`

#### 2.2 Backup Code Implementation

Claude should scaffold:
- `BackupCodeService` that generates, hashes, stores, and validates backup codes
- Endpoint: `POST /auth/2fa/backup-codes` — generates new backup codes (invalidates old ones)
- Endpoint: `POST /auth/2fa/verify-backup` — validates a backup code during login
- Explain why codes are hashed before storage
- Explain single-use semantics

#### 2.3 CAPTCHA Integration

Claude should scaffold:
- `ICaptchaService` interface
- `CaptchaService` implementation that validates against hCaptcha or reCAPTCHA v3 API
- Integration on the `/auth/register` endpoint
- Explain how server-side validation works (frontend sends token, backend verifies with CAPTCHA provider)
- For local development: provide a bypass flag controlled by environment variable
- Security note: CAPTCHA prevents automated registration but is not a substitute for rate limiting

#### 2.4 Google OAuth Setup

Claude must provide **step-by-step platform instructions**:

1. Go to https://console.cloud.google.com
2. Create a project (or select existing)
3. Navigate to APIs & Services → Credentials
4. Create OAuth 2.0 Client ID
5. Set authorized redirect URI to `https://localhost:5001/signin-google`
6. Copy Client ID and Client Secret

Then scaffold:
- Registration in `Program.cs`:
  ```csharp
  builder.Services.AddAuthentication()
      .AddGoogle(options =>
      {
          options.ClientId = builder.Configuration["Auth:Google:ClientId"];
          options.ClientSecret = builder.Configuration["Auth:Google:ClientSecret"];
      });
  ```
- `ExternalAuthController` with:
  - `GET /auth/external/google` — initiates challenge
  - `GET /auth/external/callback` — handles OAuth callback
- Explain the challenge/callback flow
- Explain how external logins link to Identity users
- Explain `appsettings.Development.json` for local secrets (not committed) and `dotnet user-secrets` as an alternative

#### 2.5 Apple Sign-In (Mock or Real)

Claude should:
- Explain Apple Sign-In requirements (Apple Dev account, Service ID, key file)
- If user has an Apple Dev account: provide full setup instructions
- If not: scaffold the controller and interface with mock callback data
- Document what would need to change for production
- Create `ADR-003` or add note to existing ADR about mocking

#### 2.6 Update Login Flow for 2FA

The login endpoint from Phase 1 must now handle:
1. User submits email/password → backend validates
2. If 2FA is enabled → return `{ requiresTwoFactor: true }` (don't issue cookie yet)
3. Frontend shows 2FA input
4. User submits TOTP code or backup code → backend verifies → issue cookie
5. If 2FA is not enabled → issue cookie immediately (existing behavior)

Claude should modify the `AuthController.Login` method to handle this flow.

#### 2.7 Update Cookie Configuration for OAuth

SameSite=Strict may block OAuth redirect cookies. Claude should explain:
- Why SameSite=Lax is needed for OAuth callbacks
- The security implications of relaxing SameSite
- How to scope this to the OAuth flow only

### Tradeoffs Claude Must Discuss

| Decision | Chosen | Alternative | Reasoning |
|---|---|---|---|
| 2FA method | TOTP | SMS, WebAuthn/FIDO2 | TOTP is free, secure, widely supported. WebAuthn is stronger but more complex. |
| CAPTCHA | hCaptcha or reCAPTCHA v3 | Custom challenge | Proven services, free tier available. Custom challenges are less effective. |
| OAuth provider | Google | Microsoft, GitHub | Google has broadest user base. Easy to add more providers later. |
| Apple Sign-In | Mocked (if no Dev account) | Skip entirely | Demonstrates the implementation even if credentials aren't available. |
| Backup code storage | Hashed in DB | Encrypted, plaintext | Hashing prevents exposure if DB is compromised. Same logic as passwords. |

### Deliverables for Phase 2

- [ ] TOTP 2FA enable/verify/disable endpoints working
- [ ] QR code generation for authenticator app setup
- [ ] Backup code generation, hashing, and single-use validation
- [ ] CAPTCHA integration on registration
- [ ] Google OAuth flow working end-to-end
- [ ] Apple Sign-In mocked or implemented
- [ ] Login flow updated to handle 2FA challenge
- [ ] Cookie SameSite adjusted for OAuth
- [ ] All endpoints manually tested
- [ ] Phase notes saved to `docs/phase-notes/phase-2-notes.md`
- [ ] `ADR-002-no-jwt-localstorage.md` created

### Claude Checkpoint

Claude should ask: **"Phase 2 is complete. Ready to proceed to Phase 3 — React Frontend SPA?"**

---

## Phase 3 — React Frontend SPA

### Goal

Build a React single-page application that provides the user interface for all authentication flows. The SPA communicates with the backend exclusively through the BFF pattern — no tokens in the browser.

### Context Claude Must Explain

1. **Why React with Vite (not Create React App)?**
   - CRA is effectively deprecated (no longer maintained)
   - Vite is faster in development (native ES modules, HMR)
   - Smaller bundle, simpler configuration
   - TypeScript support out of the box

2. **Auth state management in a BFF SPA:**
   - The React app does NOT store any tokens
   - On page load, call `GET /auth/status` to check if the user has a valid session
   - If authenticated, render the dashboard. If not, render the login page.
   - Login = POST credentials to backend → backend sets cookie → re-check status
   - Logout = POST to backend → backend clears cookie → redirect to login

3. **CSRF protection in SPAs:**
   - Even with SameSite cookies, CSRF protection is a defense-in-depth requirement
   - The backend generates an anti-forgery token
   - The frontend reads it from a non-HttpOnly cookie or a dedicated endpoint
   - The frontend sends it as a header (`X-XSRF-TOKEN`) on all POST/PUT/DELETE requests

### Step-by-Step Scaffolding

#### 3.1 Create React App

```bash
cd src/frontend
npm create vite@latest . -- --template react-ts
npm install
npm install react-router-dom
```

Claude should explain the generated file structure.

#### 3.2 Configure Vite Proxy

In `vite.config.ts`, proxy API calls to the backend during development:

```typescript
export default defineConfig({
  server: {
    proxy: {
      '/auth': 'https://localhost:5001',
      '/api': 'https://localhost:5001',
    }
  }
});
```

Claude should explain:
- Why proxying avoids CORS issues in development
- How this simulates the production same-origin setup
- What changes in production (React build is served by ASP.NET as static files)

#### 3.3 Create Auth Hook

Claude should scaffold a `useAuth` custom hook that:
- Calls `/auth/status` on mount
- Exposes `{ user, isAuthenticated, isLoading, login, logout, register }`
- Handles the 2FA challenge flow (login returns `requiresTwoFactor`)
- Provides CSRF token management

#### 3.4 Create Page Components

Claude should scaffold these pages with **minimal, functional UI** (no CSS framework required; plain HTML is fine):

| Page | Route | Description |
|---|---|---|
| `LoginPage` | `/login` | Email/password form, Google OAuth button, Apple button |
| `RegisterPage` | `/register` | Email/password/confirm form with CAPTCHA |
| `TwoFactorPage` | `/2fa` | 6-digit code input, backup code option |
| `DashboardPage` | `/` | Protected, shows user info, 2FA setup, logout |
| `SettingsPage` | `/settings` | Enable/disable 2FA, generate backup codes |

#### 3.5 Create Protected Route

Claude should scaffold a `ProtectedRoute` component that:
- Checks `isAuthenticated` from `useAuth`
- Shows a loading spinner while checking
- Redirects to `/login` if not authenticated
- Renders the child route if authenticated

#### 3.6 Integrate with Backend

Claude should show:
- How `fetch` (or a thin wrapper) sends credentials and includes CSRF headers
- How the 2FA challenge flow works in the UI:
  1. User submits login → API returns `{ requiresTwoFactor: true }`
  2. React Router navigates to `/2fa`
  3. User submits code → API validates → cookie issued → navigate to `/`
- How OAuth buttons trigger backend redirects:
  - Button links to `/auth/external/google`
  - Backend handles the entire OAuth flow
  - User lands back on the frontend after the cookie is set

#### 3.7 Production Build Integration

Claude should explain how the React build output (`dist/`) integrates with ASP.NET:

- Option A: ASP.NET serves the React build as static files (`UseStaticFiles` + SPA fallback)
- Option B: Separate Docker containers with Nginx reverse proxy
- This project uses **Option A** for simplicity. Claude should scaffold the `Program.cs` addition.

### Tradeoffs Claude Must Discuss

| Decision | Chosen | Alternative | Reasoning |
|---|---|---|---|
| Build tool | Vite | CRA, Next.js, Webpack | Vite is fast, modern, and lightweight. CRA is deprecated. Next.js adds SSR complexity not needed here. |
| Styling | Minimal/plain HTML | Tailwind, MUI, Bootstrap | Focus is on auth logic, not UI polish. Can add styling later. |
| State management | Custom hook + context | Redux, Zustand, TanStack Query | Auth state is simple enough for context. Adding a library is unnecessary overhead. |
| API client | fetch | Axios | fetch is built-in and sufficient. Axios adds a dependency for no clear benefit in this project. |
| CSRF handling | Anti-forgery token header | Double-submit cookie | ASP.NET's built-in anti-forgery is well-tested. |

### Deliverables for Phase 3

- [ ] React app scaffolded with Vite and TypeScript
- [ ] Vite proxy configured for backend API
- [ ] `useAuth` hook with login, logout, register, status check, 2FA flow
- [ ] Login, Register, 2FA, Dashboard, and Settings pages
- [ ] Protected route component
- [ ] Google OAuth button triggering backend redirect
- [ ] CSRF token sent on all state-changing requests
- [ ] React build output served by ASP.NET in production mode
- [ ] End-to-end flow tested manually (register → confirm → login → 2FA → dashboard → logout)
- [ ] Phase notes saved to `docs/phase-notes/phase-3-notes.md`

### Claude Checkpoint

Claude should ask: **"Phase 3 is complete. Ready to proceed to Phase 4 — Automated SDET Testing Stack?"**

---

## Phase 4 — Automated SDET Testing Stack

### Goal

Build a comprehensive test automation stack covering unit tests, BDD scenarios, UI automation with Playwright (primary) and Selenium (comparison), and code coverage collection. All tests must be runnable locally and in CI.

### Context Claude Must Explain

1. **The test pyramid and where each test type fits:**
   - **Unit tests (base):** Fast, isolated, test individual methods and logic. Hundreds of these.
   - **BDD/Integration tests (middle):** Test behavior across components using Gherkin scenarios. Dozens of these.
   - **UI/E2E tests (top):** Test the full stack through the browser. Slow, brittle, but essential. A focused set of critical paths.

2. **Why Playwright is the primary UI tool:**
   - Auto-waits for elements (less flaky than Selenium)
   - Multi-browser support (Chromium, Firefox, WebKit) built-in
   - Excellent trace viewer for debugging
   - First-class TypeScript support
   - Better isolation with browser contexts
   - Actively maintained by Microsoft

3. **Why Selenium is included as a comparison:**
   - Industry legacy — many organizations still use it
   - Demonstrates awareness of both tools
   - The comparison shows you understand the tradeoffs
   - Keep the Selenium suite small (2–3 tests, same scenarios as Playwright)

### 4.1 Unit Testing with xUnit

#### Setup

```bash
cd tests/unit
dotnet new xunit -n AzureAuth.Tests
dotnet new sln -n AzureAuth.Tests
dotnet sln add AzureAuth.Tests/AzureAuth.Tests.csproj
cd AzureAuth.Tests
dotnet add reference ../../src/backend/AzureAuth.Api/AzureAuth.Api.csproj
dotnet add package Moq
dotnet add package FluentAssertions
```

#### Tests to Write

Claude should scaffold test classes and explain what each test validates:

| Test Class | Tests | What It Validates |
|---|---|---|
| `PasswordValidationTests` | 6–8 tests | Password policy enforcement: length, complexity, common passwords |
| `AuthServiceTests` | 5–7 tests | Registration logic, duplicate email handling, email confirmation flow |
| `LockoutTests` | 3–4 tests | Lockout after N failures, lockout duration, reset after success |
| `BackupCodeTests` | 4–5 tests | Generation, hashing, single-use validation, exhaustion |
| `TwoFactorTests` | 3–4 tests | TOTP validation, invalid code rejection, time window |

Claude should explain:
- How to mock `UserManager` and `SignInManager` using Moq
- Why `FluentAssertions` improves test readability
- The Arrange-Act-Assert pattern
- How to run tests: `dotnet test` and `dotnet test --verbosity normal`

#### Code Coverage

```bash
dotnet add package coverlet.msbuild
dotnet test /p:CollectCoverage=true /p:CoverletOutputFormat=cobertura /p:CoverletOutput=./coverage/
```

Claude should explain:
- What Coverlet is and how it instruments assemblies
- Cobertura format and why it's used (compatible with Azure DevOps and Power BI)
- How to view coverage locally (e.g., ReportGenerator)

### 4.2 BDD Testing with Reqnroll

#### Setup

```bash
cd tests/bdd
dotnet new reqnroll-project -n AzureAuth.Bdd
dotnet new sln -n AzureAuth.Bdd
dotnet sln add AzureAuth.Bdd/AzureAuth.Bdd.csproj
```

#### Gherkin Feature Files

Claude should scaffold these `.feature` files with full scenarios:

**Login.feature**
```gherkin
Feature: User Login

  Scenario: Successful login with valid credentials
    Given a registered user with email "test@example.com" and confirmed email
    When the user submits login with email "test@example.com" and correct password
    Then the response status should be 200
    And the user should receive an authentication cookie

  Scenario: Login fails with incorrect password
    Given a registered user with email "test@example.com"
    When the user submits login with email "test@example.com" and incorrect password
    Then the response status should be 401

  Scenario: Login requires 2FA when enabled
    Given a registered user with 2FA enabled
    When the user submits login with correct credentials
    Then the response should indicate 2FA is required
    And no authentication cookie should be issued yet
```

**AccountLockout.feature**
```gherkin
Feature: Account Lockout

  Scenario: Account locks after 5 failed attempts
    Given a registered user with email "test@example.com"
    When the user fails login 5 times
    Then the account should be locked
    And the next login attempt should return lockout response
    And the lockout should expire after 15 minutes
```

Claude should provide:
- Step definition stubs for each scenario
- Explanation of how Reqnroll binds Gherkin to C# methods
- How to use `WebApplicationFactory<Program>` for integration testing without starting a real server
- How BDD tests differ from unit tests (they test behavior, not implementation)

### 4.3 UI Automation with Playwright

#### Setup

```bash
cd tests/ui/playwright
npm init -y
npm install @playwright/test
npx playwright install
```

#### Page Object Model

Claude should scaffold POM classes:

```
pages/
  LoginPage.ts      # Selectors and actions for the login page
  RegisterPage.ts   # Selectors and actions for the register page
  DashboardPage.ts  # Selectors and actions for the dashboard
```

Each POM class should:
- Encapsulate all selectors (prefer `data-testid` attributes)
- Provide action methods (`login(email, password)`, `submitRegistration(...)`)
- Provide assertion methods (`expectLoggedIn()`, `expectError(message)`)

#### Test Specs

Claude should scaffold:

| Spec File | Tests | What It Validates |
|---|---|---|
| `login.spec.ts` | 4–5 tests | Happy path, wrong password, lockout, remember state |
| `register.spec.ts` | 3–4 tests | Successful registration, duplicate email, weak password |
| `two-factor.spec.ts` | 3–4 tests | 2FA setup, login with code, backup code usage |

#### Playwright Configuration

Claude should scaffold `playwright.config.ts` with:
- Base URL pointing to dev server
- Multiple browser projects (Chromium, Firefox, WebKit)
- Screenshot on failure
- Trace recording for debugging
- Parallel execution settings

#### Running Playwright

```bash
npx playwright test                    # Run all
npx playwright test --headed           # Run with browser visible
npx playwright test --ui               # Interactive UI mode
npx playwright show-report             # View HTML report
npx playwright test --trace on         # Record trace
```

### 4.4 Selenium Comparison (Minimal)

#### Setup

```bash
cd tests/ui/selenium
dotnet new nunit -n SeleniumTests
dotnet new sln
dotnet sln add SeleniumTests/SeleniumTests.csproj
cd SeleniumTests
dotnet add package Selenium.WebDriver
dotnet add package Selenium.WebDriver.ChromeDriver
```

#### Minimal Tests

Write 2–3 tests that mirror Playwright tests:
- Login happy path
- Registration happy path
- Login with wrong password

Claude should explain:
- The setup/teardown ceremony compared to Playwright
- Why explicit waits are needed (vs. Playwright's auto-wait)
- Driver management overhead
- Create `ADR-003-playwright-over-selenium.md` documenting the comparison

### Tradeoffs Claude Must Discuss

| Decision | Chosen | Alternative | Reasoning |
|---|---|---|---|
| Unit framework | xUnit | NUnit, MSTest | xUnit is modern, used by .NET team internally, good async support |
| BDD framework | Reqnroll | SpecFlow, plain xUnit | Reqnroll is SpecFlow's open-source successor. SpecFlow is legacy. |
| UI primary | Playwright | Selenium, Cypress | Auto-wait, multi-browser, better DX. See ADR-003. |
| UI secondary | Selenium | None | Industry comparison demonstrates breadth |
| Coverage | Coverlet | dotCover (JetBrains) | Coverlet is free, open-source, CLI-friendly |
| Mocking | Moq | NSubstitute, FakeItEasy | Moq is most widely used in .NET ecosystem |

### Deliverables for Phase 4

- [ ] xUnit test project with 20+ unit tests across 5 test classes
- [ ] Reqnroll BDD project with 4+ feature files and step definitions
- [ ] Playwright test suite with POM and 10+ tests across 3 specs
- [ ] Selenium comparison suite with 2–3 tests
- [ ] Coverlet code coverage generating Cobertura XML
- [ ] All tests passing locally (`dotnet test`, `npx playwright test`)
- [ ] ADR-003 comparing Playwright vs Selenium
- [ ] Phase notes saved to `docs/phase-notes/phase-4-notes.md`

### Claude Checkpoint

Claude should ask: **"Phase 4 is complete. Ready to proceed to Phase 5 — Security and Performance Testing?"**

---

## Phase 5 — Security and Performance Testing

### Goal

Run automated security scanning with OWASP ZAP and load testing with Apache JMeter against the authentication endpoints. Fix at least one vulnerability found by ZAP. Export results in formats consumable by Power BI.

### Context Claude Must Explain

1. **OWASP ZAP (Zed Attack Proxy):**
   - Open-source DAST (Dynamic Application Security Testing) tool
   - Scans a running application for common vulnerabilities (OWASP Top 10)
   - Can run in baseline mode (passive scan, fast) or full mode (active scan, slower)
   - Outputs JSON, HTML, and XML reports
   - Run via Docker for consistency

2. **What ZAP can and cannot find:**
   - **Can find:** Missing security headers, cookie misconfigurations, reflected XSS, CSRF issues, information disclosure, SQL injection (basic), open redirects
   - **Cannot find:** Business logic flaws, stored XSS in complex SPAs, authentication bypass (usually), deep authorization issues
   - ZAP is one layer of defense, not a complete security assessment

3. **Apache JMeter:**
   - Open-source load testing tool
   - Simulates concurrent users hitting endpoints
   - Measures response time, throughput, error rates
   - Auth endpoints are especially important to load test because they often hit the database heavily (password hashing is deliberately slow)

4. **Why performance testing auth endpoints matters:**
   - PBKDF2 hashing is CPU-intensive by design (100k iterations)
   - Under load, login endpoints can become a bottleneck
   - Account lockout queries add database reads
   - This is realistic — auth is often the first thing to fail under load

### 5.1 OWASP ZAP Security Scan

#### Setup and Run

```bash
# Pull ZAP Docker image
docker pull ghcr.io/zaproxy/zaproxy:stable

# Start your app (in another terminal)
cd src/backend/AzureAuth.Api
dotnet run

# Run ZAP baseline scan
docker run --rm -v $(pwd)/tests/security/zap/reports:/zap/wrk:rw \
  --network host \
  ghcr.io/zaproxy/zaproxy:stable \
  zap-baseline.py \
  -t http://localhost:5000 \
  -J zap-report.json \
  -r zap-report.html
```

Claude should explain:
- `--network host` allows Docker container to reach localhost
- `-J` outputs JSON (for Power BI)
- `-r` outputs HTML (for human reading)
- Baseline scan vs full scan (baseline is passive only, safe for CI)

#### Analyze and Fix

Claude should:
- Walk through the ZAP JSON report structure
- Identify at least one finding (e.g., missing `X-Content-Type-Options` header)
- Guide fixing it (add `SecurityHeadersMiddleware`)
- Re-run scan to verify the fix
- Explain the severity classification (High / Medium / Low / Informational)

#### Create Run Script

Claude should scaffold `tests/security/zap/run-zap.sh`:
```bash
#!/bin/bash
# Run OWASP ZAP baseline scan
# Outputs: tests/security/zap/reports/zap-report.json
```

### 5.2 Apache JMeter Load Test

#### Create Test Plan

Claude should guide creating a JMeter test plan (`login-load-test.jmx`) that:

1. **Thread Group:** 50 concurrent users, 60-second ramp-up, 3-minute duration
2. **HTTP Request — Register:** Create test accounts (run once per thread)
3. **HTTP Request — Login:** Repeated login attempts with valid credentials
4. **HTTP Request — Login (invalid):** 10% of requests use wrong passwords (simulates real traffic)
5. **Assertions:** Response code checks
6. **Listeners:** Summary Report, Aggregate Report

#### Running JMeter

```bash
# GUI mode (for building test plans)
jmeter

# CLI mode (for actual test runs — always use CLI for real tests)
jmeter -n \
  -t tests/performance/jmeter/login-load-test.jmx \
  -l tests/performance/jmeter/results/results.jtl \
  -e -o tests/performance/jmeter/results/html-report
```

Claude should explain:
- Why CLI mode is used for actual runs (GUI skews results due to rendering overhead)
- What `.jtl` files contain (each request's timing data)
- How to export to CSV for Power BI
- Key metrics: response time percentiles (p50, p90, p99), throughput, error rate

#### Create Run Script

Claude should scaffold `tests/performance/jmeter/run-jmeter.sh`:
```bash
#!/bin/bash
# Run JMeter load test against auth endpoints
# Outputs: tests/performance/jmeter/results/results.jtl
```

#### Analyze Results

Claude should explain:
- What good response times look like for login endpoints (expect slower due to hashing)
- How to identify bottlenecks
- What to look for: p99 spikes, error rate increases under load, throughput plateaus

### Tradeoffs Claude Must Discuss

| Decision | Chosen | Alternative | Reasoning |
|---|---|---|---|
| DAST tool | OWASP ZAP | Burp Suite, Nikto | ZAP is free, widely used, good CI integration. Burp is paid. |
| Scan mode | Baseline (passive) | Full (active) | Baseline is safe for CI and catches common issues. Full scan is slower and may modify data. |
| Load tool | Apache JMeter | k6, Gatling, Locust | JMeter is widely known, has GUI for plan creation, exports CSV. k6 is excellent but JMeter has broader enterprise recognition. |
| Load profile | 50 users / 3 min | Higher | Sufficient to identify issues on a free-tier App Service. Higher loads would require a paid plan. |

### Deliverables for Phase 5

- [ ] OWASP ZAP baseline scan completed
- [ ] ZAP report saved as JSON and HTML
- [ ] At least one vulnerability identified and fixed
- [ ] Re-scan confirming fix
- [ ] JMeter test plan created for login endpoints
- [ ] JMeter run completed with results exported as JTL/CSV
- [ ] JMeter HTML report generated
- [ ] Run scripts created for both tools
- [ ] ADR-004 comparing JMeter vs LoadRunner
- [ ] Phase notes saved to `docs/phase-notes/phase-5-notes.md`

### Claude Checkpoint

Claude should ask: **"Phase 5 is complete. Ready to proceed to Phase 6 — Power BI Test Analytics Dashboard?"**

---

## Phase 6 — Power BI Test Analytics Dashboard

### Goal

Build a Power BI dashboard that ingests test execution data, performance metrics, security findings, and code coverage from all previous phases. Publish to Power BI Service with scheduled refresh.

### Context Claude Must Explain

1. **Why test analytics dashboards matter for SDET roles:**
   - Quantifies testing ROI
   - Identifies trends (are we finding more bugs? Is coverage improving?)
   - Detects flaky tests before they erode trust in CI
   - Gives stakeholders visibility without reading test logs
   - Demonstrates data-driven quality engineering — a differentiator for senior SDET roles

2. **Power BI Service vs Desktop:**
   - **Desktop:** Windows-only app for authoring `.pbix` files, building data models, DAX measures
   - **Service (app.powerbi.com):** Web-based platform for publishing, sharing, scheduling refresh, and light editing
   - You author on Desktop (or Windows VM), publish to Service, then interact via browser on any OS

3. **Data pipeline overview:**
   - Pipeline exports test results → Azure Blob Storage or Azure SQL
   - Power BI connects to that storage via Dataflow or DirectQuery
   - Scheduled daily refresh pulls latest data
   - Alternative: REST API data import for Azure DevOps metrics

### 6.1 Data Sources and Preparation

#### Azure DevOps REST API

Claude should explain how to extract data via the Azure DevOps REST API:

**Test Runs:**
```
GET https://dev.azure.com/{org}/{project}/_apis/test/runs?api-version=7.1
```

**Test Results (per run):**
```
GET https://dev.azure.com/{org}/{project}/_apis/test/runs/{runId}/results?api-version=7.1
```

**Work Items (bugs):**
```
GET https://dev.azure.com/{org}/{project}/_apis/wit/wiql?api-version=7.1
POST body: { "query": "SELECT [System.Id] FROM WorkItems WHERE [System.WorkItemType] = 'Bug'" }
```

**Build Stats:**
```
GET https://dev.azure.com/{org}/{project}/_apis/build/builds?api-version=7.1
```

Claude should scaffold Power Query M code for each API call, including:
- Authentication via PAT (Personal Access Token)
- Pagination handling
- JSON parsing
- Save these in `analytics/powerbi/queries/`

#### JMeter Results

JMeter `.jtl` files are CSV. Claude should explain:
- The column structure: timestamp, elapsed, label, responseCode, success, bytes, etc.
- Power BI can import CSV directly
- Transform: parse timestamps, calculate percentiles, group by label

#### ZAP Results

ZAP JSON reports contain:
- `site[].alerts[]` — each alert with risk level, description, URLs, solution
- Power BI can import JSON directly
- Transform: flatten nested structure, extract risk levels, count by type

#### Coverage Data

Coverlet Cobertura XML contains:
- Package/class level coverage percentages
- Line and branch coverage
- Power BI can import XML
- Transform: extract class names, line-rate, branch-rate

### 6.2 Dashboard Pages

#### Page 1: Test Execution Overview

**Visuals:**
- **Card**: Total tests, pass rate %, fail count
- **Stacked bar chart**: Pass / Fail / Skip by test type (Unit, BDD, UI, Security)
- **Line chart**: Test result trend over builds (x-axis = build number, y-axis = counts)
- **Table**: Flaky tests (tests that alternate pass/fail across recent builds)
- **Bar chart**: Average test duration by suite

**DAX Measures Claude Must Explain:**

```dax
Pass Rate = DIVIDE(
    COUNTROWS(FILTER(TestResults, TestResults[Outcome] = "Passed")),
    COUNTROWS(TestResults),
    0
)

Flaky Test Count = COUNTROWS(
    FILTER(
        SUMMARIZE(TestResults, TestResults[TestName], "PassCount",
            COUNTROWS(FILTER(TestResults, TestResults[Outcome] = "Passed")),
            "FailCount",
            COUNTROWS(FILTER(TestResults, TestResults[Outcome] = "Failed"))
        ),
        [PassCount] > 0 && [FailCount] > 0
    )
)
```

#### Page 2: Defect and Bug Analytics

**Visuals:**
- **Stacked bar chart**: Bug count by severity (Critical, High, Medium, Low)
- **Line chart**: Mean time to resolution (MTTR) trend
- **KPI card**: Defect density (bugs per KLOC)
- **Line chart**: Reopen rate trend

**DAX Measures:**

```dax
MTTR = AVERAGEX(
    FILTER(Bugs, NOT(ISBLANK(Bugs[ResolvedDate]))),
    DATEDIFF(Bugs[CreatedDate], Bugs[ResolvedDate], DAY)
)

Defect Density = DIVIDE(COUNTROWS(Bugs), [TotalKLOC], 0)
```

#### Page 3: Pipeline and Build Health

**Visuals:**
- **Donut chart**: Build success vs failure rate
- **Line chart**: Average build duration trend
- **Stacked bar**: Stage-level failure breakdown (Build, Test, Scan, Deploy)
- **Card**: Deployment frequency (deploys per week)

#### Page 4: Performance Test Results

**Visuals:**
- **Line chart**: Response time percentiles (p50, p90, p99) per endpoint over test runs
- **Bar chart**: Throughput (requests/sec) trend
- **Table**: Error rate by endpoint
- **Line chart**: Regression detection — current p90 vs baseline p90

**DAX Measures:**

```dax
P90 Response Time = PERCENTILE.INC(JMeterResults[Elapsed], 0.90)
P99 Response Time = PERCENTILE.INC(JMeterResults[Elapsed], 0.99)
```

#### Page 5: Security Posture

**Visuals:**
- **Stacked bar**: ZAP findings by risk level (High / Medium / Low / Informational)
- **Line chart**: Remediation rate over time
- **Table**: Top 5 recurring vulnerability types
- **Card**: New vs recurring vulnerabilities per scan

#### Page 6: Code Coverage and Test Automation ROI

**Visuals:**
- **Bar chart**: Coverage % by project/module (from Coverlet)
- **Line chart**: Coverage trend over builds
- **Pie chart**: Automated vs manual test ratio
- **Card**: Estimated time saved by automation (based on avg manual test time × automated count)

### 6.3 Data Pipeline Implementation

Claude should explain two approaches and recommend one:

**Approach A (Recommended for this project): File-based**
1. Pipeline exports test results as JSON/CSV to Azure Blob Storage
2. Power BI Dataflows connect to Blob Storage
3. Scheduled refresh pulls new files daily

**Approach B: Database-based**
1. Pipeline writes results to Azure SQL
2. Power BI uses DirectQuery or Import from Azure SQL
3. More complex but better for large datasets

For this project, Approach A is simpler and sufficient.

### 6.4 Power BI Service Configuration

Claude should provide step-by-step instructions for:

1. **Publishing from Desktop to Service:**
   - File → Publish → Select workspace
   - Verify report appears in the workspace

2. **Configuring data source credentials in Service:**
   - Workspace → Settings → Dataset settings → Data source credentials
   - Configure Azure Blob Storage or Azure SQL credentials

3. **Scheduling refresh:**
   - Dataset settings → Scheduled refresh → Enable → Set daily time

4. **Sharing:**
   - Create a workspace for the project
   - Add viewers if collaborating

### Tradeoffs Claude Must Discuss

| Decision | Chosen | Alternative | Reasoning |
|---|---|---|---|
| Dashboard tool | Power BI | Grafana, Metabase, custom React | Power BI is enterprise-standard, free tier available, strong DAX. Grafana is better for real-time but overkill for batch QA data. |
| Data pipeline | Blob Storage + Dataflows | Azure SQL + DirectQuery | Simpler, lower cost, sufficient for this data volume |
| Refresh frequency | Daily | Real-time, hourly | QA dashboards don't need real-time. Daily aligns with build frequency. |
| Auth for API | PAT | Service Principal, Managed Identity | PAT is simplest for portfolio projects. Service Principal for production. |

### Deliverables for Phase 6

- [ ] Power Query M scripts for all data sources saved in `analytics/powerbi/queries/`
- [ ] DAX measures documented in `analytics/powerbi/dax/measures.md`
- [ ] Power BI dashboard with 3+ pages (minimum: Test Execution, Performance, Security)
- [ ] Dashboard published to Power BI Service
- [ ] Scheduled refresh configured
- [ ] README in `analytics/powerbi/` explaining data sources and refresh
- [ ] Phase notes saved to `docs/phase-notes/phase-6-notes.md`

### Claude Checkpoint

Claude should ask: **"Phase 6 is complete. Ready to proceed to Phase 7 — Azure DevOps CI/CD Pipeline?"**

---

## Phase 7 — Azure DevOps CI/CD Pipeline

### Goal

Build a multi-stage Azure DevOps YAML pipeline that builds, tests, scans, exports data, and deploys the application. This pipeline ties together every previous phase into a single automated workflow.

### Context Claude Must Explain

1. **Why YAML pipelines (not classic/GUI):**
   - Version-controlled alongside code
   - Reviewable in pull requests
   - Reproducible — anyone can read the pipeline definition
   - Industry standard for modern DevOps

2. **Pipeline architecture:**
   - **Trigger:** Push to `main` branch
   - **Pool:** Ubuntu (Linux) agent — matches production
   - **Stages:** Sequential with dependencies and approval gates

3. **Secret management:**
   - Secrets stored in Azure DevOps Variable Groups (linked to Key Vault)
   - Never hardcoded in YAML
   - Service connections for Azure deployment

### Pipeline Stages

```
┌──────────┐   ┌────────────┐   ┌────────────┐   ┌──────────┐
│  Build   │──►│ Unit Tests │──►│ BDD Tests  │──►│ UI Tests │
└──────────┘   └────────────┘   └────────────┘   └──────────┘
                                                       │
┌──────────┐   ┌────────────┐   ┌────────────┐        │
│  Deploy  │◄──│  Approval  │◄──│  Terraform │◄───────┤
└──────────┘   └────────────┘   └────────────┘        │
                                                       │
┌──────────────┐   ┌─────────────┐   ┌────────────┐   │
│ Export Data  │◄──│  Coverage   │◄──│ JMeter     │◄──┤
└──────────────┘   └─────────────┘   └────────────┘   │
                                                       │
                                      ┌────────────┐   │
                                      │  ZAP Scan  │◄──┘
                                      └────────────┘
```

### 7.1 Pipeline YAML Structure

Claude should scaffold `pipelines/azure-pipelines.yml` stage by stage:

#### Stage: Build

```yaml
stages:
- stage: Build
  displayName: 'Build Application'
  jobs:
  - job: BuildBackend
    pool:
      vmImage: 'ubuntu-latest'
    steps:
    - task: UseDotNet@2
      inputs:
        packageType: 'sdk'
        version: '8.x'
    - script: dotnet restore src/backend/AzureAuth.Api.sln
    - script: dotnet build src/backend/AzureAuth.Api.sln --configuration Release
    - script: dotnet publish src/backend/AzureAuth.Api/AzureAuth.Api.csproj --configuration Release --output $(Build.ArtifactStagingDirectory)/backend
    - task: PublishBuildArtifacts@1
      inputs:
        pathToPublish: $(Build.ArtifactStagingDirectory)/backend
        artifactName: 'backend'

  - job: BuildFrontend
    pool:
      vmImage: 'ubuntu-latest'
    steps:
    - task: NodeTool@0
      inputs:
        versionSpec: '20.x'
    - script: |
        cd src/frontend
        npm ci
        npm run build
    - task: PublishBuildArtifacts@1
      inputs:
        pathToPublish: src/frontend/dist
        artifactName: 'frontend'
```

Claude should continue scaffolding each stage with the same level of detail:

- **Unit Tests** — `dotnet test` with coverage, publish test results
- **BDD Tests** — `dotnet test` for Reqnroll project, publish results
- **UI Tests** — Install Playwright browsers, start app, run tests, publish results
- **ZAP Scan** — Docker-based baseline scan, publish report
- **JMeter** — CLI mode execution, publish results
- **Coverage** — Coverlet report generation, publish
- **Export Data** — Copy results to Azure Blob Storage
- **Terraform Plan** — `terraform plan` with variable injection
- **Approval Gate** — Manual approval before production changes
- **Terraform Apply** — `terraform apply -auto-approve`
- **Deploy** — Deploy to Azure App Service

### 7.2 Azure DevOps Configuration Steps

Claude must provide **step-by-step platform instructions**:

1. **Create Service Connection (Azure Resource Manager):**
   - Project Settings → Service connections → New → Azure Resource Manager
   - Use service principal (auto) or manual
   - Name it `azure-production`

2. **Create Variable Group:**
   - Pipelines → Library → Variable Groups → New
   - Add variables: `AZURE_SUBSCRIPTION_ID`, `AZURE_TENANT_ID`, etc.
   - Mark secrets as "secret" (locked)
   - Optionally link to Key Vault

3. **Configure Pipeline:**
   - Pipelines → New Pipeline → Azure Repos Git → Select repo
   - Select "Existing Azure Pipelines YAML file" → `/pipelines/azure-pipelines.yml`

4. **Configure Environments (for approval gates):**
   - Pipelines → Environments → New → "production"
   - Add approval check: yourself as approver

5. **Test Result Publishing:**
   - Use `PublishTestResults@2` task with format `VSTest` for .NET tests
   - Use `PublishTestResults@2` with format `JUnit` for Playwright

### 7.3 Export Test Data for Power BI

Claude should scaffold the pipeline step that:

1. Collects all test result files (xUnit XML, Reqnroll XML, Playwright JUnit, ZAP JSON, JMeter JTL, Coverlet Cobertura)
2. Uploads them to Azure Blob Storage using `AzureCLI@2`:

```yaml
- task: AzureCLI@2
  displayName: 'Export test data to Blob Storage'
  inputs:
    azureSubscription: 'azure-production'
    scriptType: 'bash'
    scriptLocation: 'inlineScript'
    inlineScript: |
      BUILD_ID=$(Build.BuildId)
      az storage blob upload-batch \
        --source tests/ \
        --destination test-results \
        --destination-path "build-$BUILD_ID" \
        --account-name $(STORAGE_ACCOUNT_NAME) \
        --pattern "**/*.xml;**/*.json;**/*.jtl;**/*.csv"
```

### Tradeoffs Claude Must Discuss

| Decision | Chosen | Alternative | Reasoning |
|---|---|---|---|
| Pipeline type | YAML | Classic (GUI) | Version-controlled, reviewable, reproducible |
| Agent pool | Ubuntu-latest | Windows, macOS, self-hosted | Matches production (Linux), cheaper, faster |
| Approval gates | Manual | Automated quality gates | Manual for portfolio; automated in enterprise |
| Artifact storage | Azure Artifacts + Blob | Container registry, S3 | Azure-native, integrated with DevOps |
| Test result format | VSTest + JUnit | TRX, custom | Standard formats supported by Azure DevOps |

### Deliverables for Phase 7

- [ ] `azure-pipelines.yml` with all stages defined
- [ ] Pipeline running successfully in Azure DevOps
- [ ] All test results published and visible in pipeline UI
- [ ] Test data exported to Azure Blob Storage
- [ ] Approval gate configured for production environment
- [ ] Variable group with secrets configured
- [ ] Service connection to Azure subscription
- [ ] Phase notes saved to `docs/phase-notes/phase-7-notes.md`

### Claude Checkpoint

Claude should ask: **"Phase 7 is complete. Ready to proceed to Phase 8 — Terraform Infrastructure as Code?"**

---

## Phase 8 — Terraform Infrastructure as Code

### Goal

Provision all Azure resources using Terraform. This includes the App Service, Storage Account, Key Vault, and remote state backend. The infrastructure supports the deployed application and the test data pipeline.

### Context Claude Must Explain

1. **Why Terraform (not ARM templates, Bicep, or Pulumi)?**
   - Cloud-agnostic (skills transfer to AWS, GCP)
   - Declarative — describe desired state, Terraform figures out the changes
   - Plan before apply — review changes before executing
   - State management with locking — prevents concurrent modifications
   - Widely used in industry, strong community

2. **Azure Free Tier boundaries:**
   - App Service Plan: F1 (free) — 1 GB RAM, 1 GB storage, 60 CPU-minutes/day
   - Azure SQL: First 12 months free (Basic tier) or use SQLite in the container
   - Storage Account: First 5 GB free
   - Key Vault: First 10,000 operations/month free
   - **Important:** Set budgets and alerts to avoid surprise charges

3. **Remote state:**
   - Terraform state tracks what resources exist and their current configuration
   - Local state files are dangerous (can be lost, can't be shared, no locking)
   - Remote state in Azure Blob Storage with locking prevents corruption

### 8.1 Bootstrap Remote State

This must be done manually (chicken-and-egg: Terraform needs storage for state, but Terraform creates storage).

```bash
# Create resource group for Terraform state (do this once, manually)
az group create --name rg-terraform-state --location eastus

# Create storage account
az storage account create \
  --name stterraformstate$(date +%s) \
  --resource-group rg-terraform-state \
  --sku Standard_LRS \
  --encryption-services blob

# Create container
az storage container create \
  --name tfstate \
  --account-name <storage_account_name>
```

Claude should explain:
- Why this is manual (bootstrapping problem)
- How to get the storage account key for backend config
- Why `Standard_LRS` is sufficient (locally redundant, cheapest)

### 8.2 Terraform Files

Claude should scaffold each file individually:

#### `providers.tf`
```hcl
terraform {
  required_version = ">= 1.5"
  required_providers {
    azurerm = {
      source  = "hashicorp/azurerm"
      version = "~> 3.0"
    }
  }
}

provider "azurerm" {
  features {}
}
```

#### `backend.tf`
```hcl
terraform {
  backend "azurerm" {
    resource_group_name  = "rg-terraform-state"
    storage_account_name = "<from bootstrap>"
    container_name       = "tfstate"
    key                  = "azure-enterprise-auth.tfstate"
  }
}
```

#### `variables.tf`
Claude should define variables for:
- `location` (default: `eastus`)
- `project_name` (default: `azure-enterprise-auth`)
- `environment` (default: `dev`)
- `app_service_sku` (default: `F1`)

#### `main.tf`
Resource group creation.

#### `app-service.tf`
- App Service Plan (Linux, Free tier)
- App Service (runtime: `DOTNETCORE|8.0`)
- Configure app settings from Key Vault references

#### `storage.tf`
- Storage Account for test result data
- Blob container for test results

#### `keyvault.tf`
- Key Vault for secrets
- Access policy for the App Service managed identity
- Secrets: database connection string, OAuth client secrets

#### `outputs.tf`
- App Service URL
- Storage Account name
- Key Vault URI

### 8.3 Terraform Workflow

```bash
cd infra/terraform

# Initialize (connects to remote state)
terraform init

# Plan (shows what will change)
terraform plan -out=tfplan

# Review the plan output carefully

# Apply
terraform apply tfplan

# To destroy everything (be careful!)
terraform destroy
```

Claude should explain:
- What each command does
- Why `-out=tfplan` is important (ensures apply matches what you reviewed)
- What `terraform destroy` does and when to use it
- How to read plan output
- How state locking prevents team conflicts

### 8.4 Cost Controls

Claude should help set up:

1. **Azure Budget Alert:**
```bash
az consumption budget create \
  --budget-name MonthlyLimit \
  --amount 5 \
  --time-grain Monthly \
  --start-date $(date +%Y-%m-01) \
  --end-date 2027-01-01 \
  --resource-group rg-azure-enterprise-auth
```

2. **Tags on all resources** for cost tracking:
```hcl
locals {
  common_tags = {
    Project     = "azure-enterprise-auth"
    Environment = var.environment
    ManagedBy   = "terraform"
  }
}
```

3. **Regular cost review:** `az cost management` or Azure Portal → Cost Management

### Tradeoffs Claude Must Discuss

| Decision | Chosen | Alternative | Reasoning |
|---|---|---|---|
| IaC tool | Terraform | Bicep, ARM, Pulumi | Cloud-agnostic, widely used, plan-before-apply |
| State backend | Azure Blob Storage | Terraform Cloud, S3 | Azure-native for this project, free |
| App Service tier | F1 (Free) | B1, S1 | Sufficient for portfolio demo, zero cost |
| Database | SQLite in container | Azure SQL | Free, simple, sufficient for demo. Azure SQL adds cost and complexity. |
| Secret management | Azure Key Vault | Env vars in App Service | Key Vault is enterprise-standard, auditable, rotatable |

### Deliverables for Phase 8

- [ ] Remote state backend bootstrapped
- [ ] All Terraform files written and validated (`terraform validate`)
- [ ] `terraform plan` shows expected resources
- [ ] `terraform apply` provisions resources successfully
- [ ] App Service accessible via URL
- [ ] Key Vault created with secrets
- [ ] Storage Account created for test data
- [ ] Budget alert configured
- [ ] Application deployed and running on Azure
- [ ] `terraform destroy` tested (and re-applied if needed)
- [ ] Phase notes saved to `docs/phase-notes/phase-8-notes.md`

### Claude Checkpoint

Claude should report: **"All 9 phases are complete. The project is fully functional."**

---

## Tradeoff Discussion Requirements

Throughout every phase, Claude must explain tradeoffs. This section summarizes the standard format.

For every significant technical decision, Claude should provide:

1. **What was chosen** and why
2. **What the alternative was** and why it was not chosen
3. **Enterprise vs portfolio simplifications** — what would change in a real enterprise?
4. **Paid vs free substitutions** — if a free tool replaces a paid one, what is lost?
5. **Security implications** — does this choice affect the security posture?
6. **Scaling considerations** — what would break at 10x, 100x scale?

### Architecture Decision Records (ADRs)

Claude should guide creation of ADRs for major decisions:

| ADR | Title |
|---|---|
| ADR-001 | BFF Pattern for SPA Authentication |
| ADR-002 | No JWT in localStorage |
| ADR-003 | Playwright Over Selenium as Primary UI Framework |
| ADR-004 | Apache JMeter Over LoadRunner |
| ADR-005 | SQLite for Local Development |

Each ADR follows this format:
```markdown
# ADR-NNN: Title

## Status: Accepted

## Context
What is the problem or decision?

## Decision
What was chosen?

## Consequences
What are the positive and negative effects?

## Alternatives Considered
What else was evaluated and why was it rejected?
```

---

## Resume and Interruption Protocol

### How Claude Determines Current State

When Claude Code opens this repository, it must:

1. Check which directories exist and have content
2. Check which phase-notes files exist in `docs/phase-notes/`
3. Check if the backend project compiles (`dotnet build`)
4. Check if the frontend project builds (`npm run build`)
5. Check if tests exist and pass
6. Check if `azure-pipelines.yml` exists
7. Check if Terraform files exist and are valid

### State Detection Rules

| Observation | Conclusion |
|---|---|
| Only `.gitignore`, `README.md`, `claude.md`, directory scaffolding | Phase 0 complete |
| Backend project exists, Identity configured, AuthController present | Phase 1 complete |
| 2FA endpoints, OAuth config, CAPTCHA service present | Phase 2 complete |
| React app exists with auth hook and pages | Phase 3 complete |
| Test projects exist with passing tests | Phase 4 complete |
| ZAP and JMeter reports in `/tests` | Phase 5 complete |
| Power BI files in `/analytics` | Phase 6 complete |
| `azure-pipelines.yml` with all stages | Phase 7 complete |
| Terraform files with remote state config | Phase 8 complete |

### Resume Behavior

Claude must:
1. Inspect the repo
2. Report: "It looks like Phase N was the last completed phase."
3. Ask: "Ready to proceed to Phase N+1?"
4. Never repeat completed work
5. Never skip ahead

---

## Appendix A — Glossary

| Term | Definition |
|---|---|
| BFF | Backend-for-Frontend: a pattern where the backend acts as an auth proxy for the SPA |
| CSRF | Cross-Site Request Forgery: an attack where a malicious site sends requests using the victim's cookies |
| DAST | Dynamic Application Security Testing: testing a running application for vulnerabilities |
| DAX | Data Analysis Expressions: the formula language used in Power BI |
| EF Core | Entity Framework Core: .NET's ORM for database access |
| FIDO2 | An authentication standard using hardware security keys |
| Gherkin | A business-readable language for writing BDD scenarios |
| HttpOnly | A cookie flag that prevents JavaScript access |
| Identity | ASP.NET Core Identity: Microsoft's built-in user management system |
| JTL | JMeter Test Log: JMeter's result file format |
| KLOC | Thousands of Lines of Code: used for defect density metrics |
| MTTR | Mean Time to Resolution: average time to fix a bug |
| OAuth 2.0 | An authorization framework for delegated access |
| OIDC | OpenID Connect: an authentication layer on top of OAuth 2.0 |
| OWASP | Open Worldwide Application Security Project |
| PAT | Personal Access Token: used for API authentication |
| PBKDF2 | Password-Based Key Derivation Function 2: a password hashing algorithm |
| PKCE | Proof Key for Code Exchange: protects OAuth authorization code flow |
| POM | Page Object Model: a design pattern for UI test automation |
| SameSite | A cookie attribute that controls cross-site sending behavior |
| SPA | Single Page Application |
| TOTP | Time-based One-Time Password: RFC 6238 |
| XSS | Cross-Site Scripting: an attack where malicious JavaScript is injected into a page |

---

## Appendix B — Cost Breakdown

### Azure Free Tier Resources Used

| Resource | Free Tier Limit | This Project's Usage | Risk of Overage |
|---|---|---|---|
| App Service (F1) | 60 CPU-min/day, 1 GB RAM | Low traffic demo | Low |
| Storage Account | 5 GB | Test result files (~MBs) | Very low |
| Key Vault | 10,000 ops/month | Minimal secret reads | Very low |
| Azure DevOps | 1,800 CI/CD mins/month (free tier) | Pipeline runs | Medium if running frequently |
| Power BI Service | Free tier (1 GB storage) | Dashboard + datasets | Low |

### Paid Items to Be Aware Of

| Item | Cost | When Needed | Can Be Avoided? |
|---|---|---|---|
| Azure SQL (Basic) | ~$5/month after free period | Only if using Azure SQL instead of SQLite | Yes — use SQLite in container |
| Apple Developer Account | $99/year | For real Apple Sign-In | Yes — mock the flow |
| Parallels / VMware | $50–100 | For Power BI Desktop on macOS | Yes — use UTM (free) or borrow a Windows machine |
| JetBrains Rider | $149/year | Alternative .NET IDE | Yes — use VS Code |
| Azure DevOps parallel jobs | $40/month per additional | If you need more than 1 parallel job | Use free tier limits |

### Budget Recommendation

Set a monthly Azure budget of **$5** with email alerts. This covers any accidental paid resource creation while keeping the project essentially free.

---

## Appendix C — Credential and Secret Inventory

This table tracks every credential or secret the project uses. **None of these should be committed to source control.**

| Secret | Where Used | Storage Location (Dev) | Storage Location (Prod) |
|---|---|---|---|
| Google OAuth Client ID | Backend auth config | `appsettings.Development.json` or `dotnet user-secrets` | Azure Key Vault |
| Google OAuth Client Secret | Backend auth config | `appsettings.Development.json` or `dotnet user-secrets` | Azure Key Vault |
| Apple Sign-In Key | Backend auth config | Local file (mocked) | Azure Key Vault |
| hCaptcha/reCAPTCHA Secret | Backend CAPTCHA validation | `appsettings.Development.json` | Azure Key Vault |
| Azure DevOps PAT | Power BI data source, API calls | Local environment variable | Azure DevOps variable group |
| Azure Storage Account Key | Test data export | Terraform output | Azure DevOps variable group |
| Azure SQL Connection String | Database (if used) | `appsettings.Development.json` | Azure Key Vault |
| Terraform Backend Storage Key | Remote state access | Environment variable | CI/CD service connection |

---

**End of Document**

*Copy one phase at a time into Claude Code. Save generated notes after each phase. Commit frequently. Return anytime — Claude will pick up where you left off.*
