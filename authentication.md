# Authentication

How signing in works in AuthDemo, from the basic ideas to what actually happens on each request.

Some of this is already built and some is planned. Each section says which.

## The vocabulary

| Term | What it means here |
|---|---|
| **Authentication** | Proving who you are |
| **Authorization** | Deciding what you're allowed to do |
| **OAuth 2.0** | A protocol that lets an app get an access token to act on a user's behalf |
| **OpenID Connect (OIDC)** | A layer on top of OAuth 2.0 that adds identity: an ID token saying who the user is |
| **Identity provider** | The service that signs the user in. Here it's Google |
| **Client** | The app asking for sign-in. Here it's AuthDemo |
| **Claim** | A fact about the user inside a token or cookie: id, email, name, role |

"Sign in with Google" is OpenID Connect. AuthDemo is the client and Google is the identity provider.

## Local login (email and password)

*Status: planned for Step 3. The database side is already in place.*

1. The user submits the login form.
2. `SignInManager` finds the user in `AspNetUsers` and checks the password against the stored hash. Passwords are never stored in plain text.
3. After too many failed attempts the account is locked for a few minutes (5 attempts, 5 minutes, configured in `DependencyInjection.cs`).
4. On success, Identity builds the user's claims and issues the auth cookie.

## Sign in with Google

*Status: planned for Step 5.*

This uses the **Authorization Code flow with PKCE**. The browser never sees a token. The app's server exchanges a one-time code for tokens directly with Google.

```mermaid
sequenceDiagram
    actor U as User
    participant B as Browser
    participant A as AuthDemo
    participant G as Google

    U->>B: Click "Sign in with Google"
    B->>A: Request external login
    A-->>B: Redirect to Google (client_id, scope, state, code_challenge)
    B->>G: Authorization request
    U->>G: Pick an account and approve
    G-->>B: Redirect back to /signin-google?code=...&state=...
    B->>A: Callback with code
    A->>G: Exchange code (with code_verifier and client secret)
    G-->>A: ID token and access token
    A->>A: Find or create local user, link the Google login
    A-->>B: Set auth cookie, redirect to dashboard
```

The pieces worth understanding:

- **`state`** is a random value the app creates and checks on the way back. It protects against forged callbacks.
- **PKCE** (`code_challenge` and `code_verifier`) ties the code to the request that started it, so a stolen code is useless on its own.
- **Scopes** are `openid`, `email` and `profile`. The app only asks for what it needs.
- **`/signin-google`** is the callback path the Google handler listens on by default. It must be registered as an authorized redirect URI in Google Cloud Console.
- **Account linking:** the first time someone signs in with Google, a row is added to `AspNetUserLogins` (provider name plus Google's user id). If a local account with the same email already exists, the plan is to link them instead of creating a duplicate.

## The session

*Status: configured in Step 2.*

After any successful sign-in, the app sets a cookie named `AuthDemo.Auth`. There is no session table in the database.

1. Identity builds a `ClaimsPrincipal` for the user.
2. It is serialized and encrypted with ASP.NET Core Data Protection.
3. The result is sent to the browser as the cookie.
4. On each request, the authentication middleware decrypts the cookie and fills `HttpContext.User`. No database call is needed for this.
5. About every 30 minutes, Identity checks the user's **security stamp** in the database. If the stamp has changed (password change, for example), the old cookie stops working.

Cookie settings:

| Setting | Value | Why |
|---|---|---|
| `HttpOnly` | on | JavaScript can't read the cookie |
| `Secure` | always | Only sent over HTTPS |
| `SameSite` | Lax | Blocks most cross-site request forgery |
| Expiry | 30 minutes, sliding | Stays alive while the user is active |

Middleware order matters: `UseAuthentication()` must come before `UseAuthorization()`.

## Logout

*Status: planned for Step 3.*

Logging out calls `SignOutAsync`, which deletes the auth cookie. The logout action will be a POST with an anti-forgery token, so another site can't log a user out by linking to it.

Signing out of AuthDemo does not sign the user out of Google. That is normal. The two sessions are separate.

## Authorization

*Status: planned for Step 4.*

- `[Authorize]` on a controller or action requires a signed-in user. Anonymous visitors are redirected to `/Account/Login`.
- `[Authorize(Roles = "Admin")]` also requires the role. A signed-in user without it is sent to `/Account/AccessDenied`.
- Roles are defined in `Domain/Constants/Roles.cs` and stored in `AspNetRoles` and `AspNetUserRoles`.

## What's stored where

| Data | Location |
|---|---|
| Users, password hashes, lockout state | `AspNetUsers` |
| Roles and role membership | `AspNetRoles`, `AspNetUserRoles` |
| Link between a user and their Google account | `AspNetUserLogins` |
| The signed-in session | Encrypted cookie in the browser |
| Google client id and secret | `dotnet user-secrets` (never in Git) |

## Further reading

- [ASP.NET Core authentication overview](https://learn.microsoft.com/aspnet/core/security/authentication/)
- [Google external login setup in ASP.NET Core](https://learn.microsoft.com/aspnet/core/security/authentication/social/google-logins)
- [OAuth 2.0 and OpenID Connect overview (oauth.net)](https://oauth.net/2/)