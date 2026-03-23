# Phase 2 — Advanced Authentication Features

**Source of truth:** `azure-enterprise-auth-sdet-powerbi.md` and `CLAUDE.md` in the repo root.  
**Purpose:** Add 2FA, backup codes, CAPTCHA, Google OAuth, and Apple Sign-In scaffolding. This phase builds on the backend from Phase 1 only.

---

## What This Phase Must Produce

By the end of this phase, the backend should support:

- TOTP two-factor authentication
- 2FA setup verification
- 2FA challenge login flow
- backup codes for account recovery
- CAPTCHA validation on registration
- Google OAuth external login
- Apple Sign-In controller/interface scaffolding
- SameSite adjustment for OAuth compatibility
- ADR documenting the 2FA / external auth tradeoffs
- phase notes for the phase

This phase remains backend-only. No React app yet.

---

## Target Files for This Phase

Create or modify only these files for Phase 2:

```text
src/backend/AzureAuth.Api/
├── Program.cs                           # update auth/cookie config
├── Controllers/
│   ├── AuthController.cs                # extend login + 2FA endpoints
│   └── ExternalAuthController.cs        # Google / Apple auth
├── Models/
│   ├── TwoFactorSetupResponse.cs
│   ├── TwoFactorVerifyRequest.cs
│   ├── BackupCodeResponse.cs
│   ├── BackupCodeVerifyRequest.cs
│   ├── CaptchaRequest.cs
│   ├── ExternalLoginCallbackRequest.cs
│   └── AppleSignInRequest.cs
├── Services/
│   ├── ICaptchaService.cs
│   ├── CaptchaService.cs
│   ├── IBackupCodeService.cs
│   ├── BackupCodeService.cs
│   ├── IAppleSignInService.cs
│   └── AppleSignInService.cs (mock allowed)
├── Configuration/
│   ├── AuthenticationConfig.cs         # optional if you split config out
│   └── IdentityConfig.cs               # optional if you split config out
└── appsettings.Development.json        # local dev config only
```

Also create or update:

```text
docs/architecture-decision-records/ADR-002-no-jwt-localstorage.md
docs/architecture-decision-records/ADR-003-playwright-over-selenium.md
docs/phase-notes/phase-2-notes.md
```

If your current backend does not yet have a `Configuration/` folder, create it now only if you are using it to keep `Program.cs` clean. Otherwise keep the config in `Program.cs` and skip the folder.

---

## Phase 2 Setup Reminder

Do not rewrite Phase 1. Modify it only where the new requirements force a change.

Key facts from the spec:

- TOTP is required for 2FA.
- SMS is not the 2FA method.
- backup codes must be hashed and single-use.
- OAuth tokens are server-side only.
- CAPTCHA can be bypassed only in dev.
- OAuth callback compatibility may require `SameSite=Lax`.

---

## 1) `Program.cs` Changes

Phase 2 changes mainly happen in the auth configuration.

### a) Add Google authentication

If you keep it inline in `Program.cs`, the registration belongs there:

```csharp
builder.Services.AddAuthentication()
    .AddGoogle(options =>
    {
        options.ClientId = builder.Configuration["Auth:Google:ClientId"] ?? string.Empty;
        options.ClientSecret = builder.Configuration["Auth:Google:ClientSecret"] ?? string.Empty;
    });
```

### b) Adjust cookie SameSite for OAuth flows

```csharp
builder.Services.ConfigureApplicationCookie(options =>
{
    options.Cookie.HttpOnly = true;
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.ExpireTimeSpan = TimeSpan.FromHours(1);
    options.SlidingExpiration = true;

    options.Events.OnRedirectToLogin = context =>
    {
        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
        return Task.CompletedTask;
    };
});
```

**Important:** Phase 1 used `Strict` for maximum CSRF protection. Phase 2 relaxes this to `Lax` because OAuth redirects must be able to complete. Keep the rest of the cookie protections intact.

### c) Register services

```csharp
builder.Services.AddScoped<ICaptchaService, CaptchaService>();
builder.Services.AddScoped<IBackupCodeService, BackupCodeService>();
builder.Services.AddScoped<IAppleSignInService, AppleSignInService>();
```

If you use a `Configuration/` folder, move the Identity and authentication setup there and keep `Program.cs` focused on app composition only.

---

## 2) Extend `Controllers/AuthController.cs`

Phase 2 updates the existing auth controller and adds 2FA-related endpoints.

### Endpoints to add or extend

- `POST /auth/2fa/enable`
- `POST /auth/2fa/verify-setup`
- `POST /auth/2fa/verify`
- `POST /auth/2fa/disable`
- `POST /auth/2fa/backup-codes`
- `POST /auth/2fa/verify-backup`

You must also update `POST /auth/login` so it can return a 2FA challenge instead of issuing a cookie immediately.

---

### 2.1 `POST /auth/2fa/enable`

**Purpose:** create a TOTP secret for the current user.

Suggested file location:

```text
src/backend/AzureAuth.Api/Controllers/AuthController.cs
```

The flow:

1. get current user from `UserManager`
2. reset existing authenticator key
3. generate a new key
4. return QR-code provisioning data or an otpauth URI
5. do not enable 2FA yet

Snippet shape:

```csharp
[HttpPost("2fa/enable")]
public async Task<IActionResult> EnableTwoFactor()
{
    var user = await _userManager.GetUserAsync(User);
    if (user is null)
    {
        return Unauthorized();
    }

    await _userManager.ResetAuthenticatorKeyAsync(user);
    var key = await _userManager.GetAuthenticatorKeyAsync(user);

    return Ok(new TwoFactorSetupResponse
    {
        SecretKey = key
    });
}
```

---

### 2.2 `POST /auth/2fa/verify-setup`

**Purpose:** confirm the user has scanned the secret correctly.

File:

```text
src/backend/AzureAuth.Api/Controllers/AuthController.cs
```

The flow:

1. get current user
2. verify the submitted TOTP code using `VerifyTwoFactorTokenAsync`
3. only then enable 2FA
4. generate backup codes after successful confirmation

```csharp
[HttpPost("2fa/verify-setup")]
public async Task<IActionResult> VerifyTwoFactorSetup([FromBody] TwoFactorVerifyRequest request)
{
    var user = await _userManager.GetUserAsync(User);
    if (user is null)
    {
        return Unauthorized();
    }

    var valid = await _userManager.VerifyTwoFactorTokenAsync(
        user,
        _userManager.Options.Tokens.AuthenticatorTokenProvider,
        request.Code);

    if (!valid)
    {
        return BadRequest("Invalid verification code.");
    }

    await _userManager.SetTwoFactorEnabledAsync(user, true);
    return Ok();
}
```

---

### 2.3 `POST /auth/2fa/verify`

**Purpose:** complete a login that returned `requiresTwoFactor: true`.

This endpoint should check either the authenticator code or a recovery code, then issue the auth cookie if valid.

Use a request model in:

```text
src/backend/AzureAuth.Api/Models/TwoFactorVerifyRequest.cs
```

Example shape:

```csharp
namespace AzureAuth.Api.Models;

public class TwoFactorVerifyRequest
{
    public string Email { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
}
```

The controller action should:

1. load user by email
2. verify 2FA is enabled
3. validate TOTP
4. sign in with `SignInManager`
5. return success

---

### 2.4 `POST /auth/2fa/disable`

**Purpose:** turn off 2FA for the current user.

Security note: require password confirmation or another strong check before disabling.

---

## 3) Backup Codes

Backup codes must be hashed before storage and single-use at validation time.

### `Services/IBackupCodeService.cs`

```text
src/backend/AzureAuth.Api/Services/IBackupCodeService.cs
```

```csharp
namespace AzureAuth.Api.Services;

public interface IBackupCodeService
{
    IReadOnlyList<string> GenerateCodes(int count = 10);
    IReadOnlyList<string> HashCodes(IEnumerable<string> codes, string userStamp);
    bool VerifyHashedCode(IEnumerable<string> hashedCodes, string incomingCode, string userStamp);
}
```

### `Services/BackupCodeService.cs`

```text
src/backend/AzureAuth.Api/Services/BackupCodeService.cs
```

Use it to generate a set of random one-time codes and hash them before persistence. Do not store plaintext codes.

Representative generation snippet:

```csharp
public IReadOnlyList<string> GenerateCodes(int count = 10)
{
    return Enumerable.Range(0, count)
        .Select(_ => Convert.ToHexString(RandomNumberGenerator.GetBytes(4)))
        .ToList();
}
```

If you persist backup codes in a table, the table should live in the backend project under `Data/` or a new `Models/` file depending on your project style.

### `Models/BackupCodeResponse.cs`

```text
src/backend/AzureAuth.Api/Models/BackupCodeResponse.cs
```

```csharp
namespace AzureAuth.Api.Models;

public class BackupCodeResponse
{
    public IReadOnlyList<string> Codes { get; set; } = Array.Empty<string>();
}
```

### `Models/BackupCodeVerifyRequest.cs`

```text
src/backend/AzureAuth.Api/Models/BackupCodeVerifyRequest.cs
```

```csharp
namespace AzureAuth.Api.Models;

public class BackupCodeVerifyRequest
{
    public string Email { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
}
```

### Controller endpoints

- `POST /auth/2fa/backup-codes`
- `POST /auth/2fa/verify-backup`

The generation endpoint should invalidate old codes and return the new ones once. The verification endpoint should remove the code after use.

---

## 4) CAPTCHA

CAPTCHA belongs in the registration path, not as a replacement for rate limiting.

### `Services/ICaptchaService.cs`

```text
src/backend/AzureAuth.Api/Services/ICaptchaService.cs
```

```csharp
namespace AzureAuth.Api.Services;

public interface ICaptchaService
{
    Task<bool> ValidateAsync(string token, CancellationToken cancellationToken = default);
}
```

### `Services/CaptchaService.cs`

```text
src/backend/AzureAuth.Api/Services/CaptchaService.cs
```

Keep the implementation provider-agnostic if possible. The spec allows hCaptcha or reCAPTCHA v3. For local development, support a bypass switch through environment variables only.

### `Models/CaptchaRequest.cs`

```text
src/backend/AzureAuth.Api/Models/CaptchaRequest.cs
```

```csharp
namespace AzureAuth.Api.Models;

public class CaptchaRequest
{
    public string Token { get; set; } = string.Empty;
}
```

### Registration update in `AuthController.cs`

Before creating the user, validate the CAPTCHA token first:

```csharp
if (!await _captchaService.ValidateAsync(request.CaptchaToken))
{
    return BadRequest("Captcha validation failed.");
}
```

Add the CAPTCHA token field to your registration request model if you need it.

---

## 5) Google OAuth

Google OAuth setup has two parts: provider configuration and controller flow.

### External files to create

#### `Controllers/ExternalAuthController.cs`

```text
src/backend/AzureAuth.Api/Controllers/ExternalAuthController.cs
```

This controller handles:

- `GET /auth/external/google`
- `GET /auth/external/callback`

Suggested route setup:

```csharp
[ApiController]
[Route("auth/external")]
public class ExternalAuthController : ControllerBase
{
}
```

### Google login initiation

Use a challenge-based flow and keep the provider tokens server-side.

```csharp
[HttpGet("google")]
public IActionResult GoogleLogin()
{
    var properties = _signInManager.ConfigureExternalAuthenticationProperties(
        "Google",
        Url.Action("Callback", "ExternalAuth") ?? "/auth/external/callback");

    return Challenge(properties, "Google");
}
```

### Google callback

The callback should:

1. read the external login info
2. determine whether the user already exists
3. create a local `ApplicationUser` if needed
4. link the Google login to the user
5. sign the user in with the local cookie

Do not expose access tokens to the frontend.

### `Models/ExternalLoginCallbackRequest.cs`

```text
src/backend/AzureAuth.Api/Models/ExternalLoginCallbackRequest.cs
```

```csharp
namespace AzureAuth.Api.Models;

public class ExternalLoginCallbackRequest
{
    public string? ReturnUrl { get; set; }
}
```

### Google configuration instructions

The guide requires these setup steps:

1. create a Google Cloud project
2. create OAuth 2.0 credentials
3. set the redirect URI to `https://localhost:5001/signin-google`
4. store the client ID and secret in development config or user-secrets

---

## 6) Apple Sign-In

Apple Sign-In can be mocked if you do not have a developer account.

### `Services/IAppleSignInService.cs`

```text
src/backend/AzureAuth.Api/Services/IAppleSignInService.cs
```

```csharp
namespace AzureAuth.Api.Services;

public interface IAppleSignInService
{
    Task<string> GenerateMockCallbackTokenAsync(CancellationToken cancellationToken = default);
}
```

### `Services/AppleSignInService.cs`

```text
src/backend/AzureAuth.Api/Services/AppleSignInService.cs
```

This can remain a mock implementation unless you have the Apple Developer setup required for real production integration.

### `Models/AppleSignInRequest.cs`

```text
src/backend/AzureAuth.Api/Models/AppleSignInRequest.cs
```

```csharp
namespace AzureAuth.Api.Models;

public class AppleSignInRequest
{
    public string IdToken { get; set; } = string.Empty;
    public string? State { get; set; }
}
```

If you do not have a real Apple account, create the controller hooks and document the mock behavior in the ADR and phase notes.

---

## 7) `AuthController.cs` Login Change

Update `POST /auth/login` so it can return a 2FA challenge response instead of signing in immediately.

Required behavior:

1. validate username/password
2. if invalid, return unauthorized
3. if 2FA is enabled, return:
   - `requiresTwoFactor = true`
   - do not issue the cookie yet
4. if 2FA is not enabled, issue the cookie as in Phase 1

This change keeps the login flow compatible with the frontend that will be built later.

---

## 8) `Program.cs` and Dev Settings

### `appsettings.Development.json`

Use it only for local testing values such as:

- Google client ID
- Google client secret
- CAPTCHA provider secret
- dev bypass flag for CAPTCHA

Do not commit secrets.

### Optional `Configuration/` folder

If you split config out of `Program.cs`, create:

```text
src/backend/AzureAuth.Api/Configuration/AuthenticationConfig.cs
src/backend/AzureAuth.Api/Configuration/IdentityConfig.cs
```

Use those files only if they reduce complexity in `Program.cs`. Do not create abstractions you do not need.

---

## ADR Files for This Phase

Create or update these files:

### `docs/architecture-decision-records/ADR-002-no-jwt-localstorage.md`

Document:

- why the project never stores JWTs in localStorage
- why cookie-based BFF auth is safer for this SPA
- why server-side token handling is mandatory

### `docs/architecture-decision-records/ADR-003-playwright-over-selenium.md`

The spec ties future test strategy decisions to Playwright as primary UI automation. Even though that ADR is more directly Phase 4, keep the record list consistent now if you are preparing the repository structure.

---

## Phase Notes File

Create:

```text
docs/phase-notes/phase-2-notes.md
```

Include:

- the endpoints added
- which files were created
- how 2FA was modeled
- how backup codes are stored and invalidated
- how Google OAuth was configured
- what part of Apple Sign-In is mocked
- any verification issues

---

## Manual Verification

Run:

```bash
cd src/backend/AzureAuth.Api
dotnet build
dotnet test
```

Then manually test:

- 2FA setup and confirmation
- login with 2FA enabled
- backup code login
- registration with CAPTCHA token
- Google OAuth challenge/callback
- Apple Sign-In mock flow

Expected behaviors:

- backup codes are one-time use
- 2FA does not issue a cookie until verified
- OAuth tokens never reach the frontend
- CAPTCHA can be bypassed only in development
- SameSite is relaxed enough for OAuth but still secure

---

## Verification Checklist

- [ ] `dotnet build` succeeds
- [ ] 2FA enable flow works
- [ ] 2FA verify-setup works
- [ ] login returns `requiresTwoFactor` when enabled
- [ ] backup code generation works
- [ ] backup codes are hashed before storage
- [ ] backup codes are single-use
- [ ] CAPTCHA validation is wired into registration
- [ ] Google OAuth challenge works
- [ ] Google callback signs in locally
- [ ] Apple Sign-In controller/service exists
- [ ] `docs/phase-notes/phase-2-notes.md` exists
- [ ] `docs/architecture-decision-records/ADR-002-no-jwt-localstorage.md` exists

---

## Commit

```bash
git add src/backend/AzureAuth.Api docs/architecture-decision-records/ADR-002-no-jwt-localstorage.md docs/architecture-decision-records/ADR-003-playwright-over-selenium.md docs/phase-notes/phase-2-notes.md
git commit -m "Phase 2: 2FA, backup codes, CAPTCHA, Google OAuth, Apple Sign-In mock"
```

---

## Stop Here

Do not begin the frontend phase until this backend phase is verified complete.
