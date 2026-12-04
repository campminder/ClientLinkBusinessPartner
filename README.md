# ClientLink Business Partner Endpoint

A sample business partner endpoint for **Campminder ClientLink**. It shows the partner
side of the integration: how a partner's site receives signed requests from Campminder
(link, disconnect, server time) and how it sends signed requests to Campminder (staff hire,
disconnect).

> **This is sample code.** The partner authentication in `www/Handler.ashx` is a stub
> (`authenticationSuccess = true`, `partnerClientId = "abcde"`), and `www/Default.aspx`
> sends hard-coded test data. Replace both before you use this against a real system.

## Projects

| Project | Path | What it does |
|---|---|---|
| `BusinessPartnerCore` | `BusinessPartnerCore/` | Shared library (`CMinder.BusinessPartnerCore.dll`). The data contracts (staff data, connection requests, responses), their XML serialization, and `SignedRequestFactory`, which signs and checks payloads with an HMAC and the shared key. |
| `CampMinderClientLink` | `campMinderClientLink/` | Library that talks to Campminder. `Handler` sends signed POSTs (`StaffHire`, `Disconnect`), `LinkRequestHandler` reads an incoming link request, and `Environment` reads the `cm.*` settings. Depends on `BusinessPartnerCore`. |
| `www` | `www/` | ASP.NET Web Site (no `.csproj`). `Handler.ashx` is the endpoint that Campminder calls. `Default.aspx` is a test page with buttons for Staff Hire and Disconnect. |

`BusinessPartnerEndPoint.sln` contains all three.

## Endpoint functions

Campminder POSTs to `www/Handler.ashx`. The function name comes from the `fn` form field;
see `Handler.GetBusinessPartnerFunction()`.

| Function | Direction | Handled in |
|---|---|---|
| `ClientLinkRequest` | Campminder → partner | `Handler.ashx` → `ClientLinkRequest()`. Authenticates the user, then sends `EstablishConnection` back to Campminder and redirects to `cm.authRedirectUrl` with `success`, `bpid` and `reason` in the query string. |
| `Disconnect` | Both | Incoming: `Handler.ashx`. Outgoing: `CMinder.CMClientLink.Handler.Disconnect()`. |
| `ServerTimeGet` | Campminder → partner | `Handler.ashx` → `Utility.ServerTimeGet()` |
| `StaffHire` | Partner → Campminder | `CMinder.CMClientLink.Handler.StaffHire()` |

The full protocol is in `ClientLink API Documentation.pdf` (and `.docx`).
`SAMPLE - staffDataContainer.xml` is an example Staff Hire payload.

## Prerequisites

- Windows
- .NET Framework **4.8** Developer Pack (targeting pack)
- Visual Studio 2022, or Visual Studio 2022 Build Tools with the ASP.NET and web
  development workload
- IIS or IIS Express to run the site

## Setup

1. Clone the repo.
2. Create the local secrets file from the template:

   ```powershell
   Copy-Item www\AppSettings.secrets.config.example www\AppSettings.secrets.config
   ```

3. Open `www\AppSettings.secrets.config` and set `cm.sharedKey` to the shared key for
   your business partner. Git ignores this file. Do not commit it.
4. Check the other settings in `www\Web.Config` (see [Configuration](#configuration)).

## Build

```powershell
& "C:\Program Files (x86)\Microsoft Visual Studio\2022\BuildTools\MSBuild\Current\Bin\MSBuild.exe" BusinessPartnerEndPoint.sln -nologo -v:minimal
```

A good build prints these two lines and exits with code 0:

```
BusinessPartnerCore -> ...\BusinessPartnerCore\bin\Debug\CMinder.BusinessPartnerCore.dll
CampMinderClientLink -> ...\CampMinderClientLink\bin\Debug\CampMinderClientLink.dll
```

The website compiles to `PrecompiledWeb\www\`. A warning `CS0168` in `Handler.cs(161,36)`
is known and harmless.

## Configuration

All settings are in `<appSettings>`. `www\Web.Config` holds the non-secret values.
`www\AppSettings.secrets.config` holds the secrets and overrides `Web.Config`.

| Key | File | Required | Purpose |
|---|---|---|---|
| `cm.sharedKey` | `AppSettings.secrets.config` | Yes | Shared key for signing requests. Agreed with Campminder for each business partner. |
| `cm.businessPartnerId` | `Web.Config` | Yes | Your business partner ID at Campminder. |
| `cm.endPointUrl` | `Web.Config` | Yes | The Campminder URL that receives signed POSTs. |
| `cm.authRedirectUrl` | `Web.Config` | Yes | The Campminder URL to redirect to after a link request. |
| `cm.signedRequestExpirationMinutes` | Not set (add to `Web.Config` to change) | No (default `2`) | How long a signed request stays valid. |

If a required key is missing, `Environment` throws an `ApplicationException` that names
the key, for example `Shared Key (cm.sharedKey) was not specified in app config file.`

## Deploy

The server needs its own `AppSettings.secrets.config` in the site root, next to
`Web.Config`, with the production `cm.sharedKey`. The file is not in source control, so
the deploy must put it there. Without it, every signed request fails with the error above.

## History

This code came from an SVN repository and targeted .NET Framework 4.0. The move to Git:

- removed SVN metadata, build output, and Visual Studio user files;
- changed `CampMinderClientLink` to reference `BusinessPartnerCore` as a project in this
  repo, not as a DLL from a separate `CM2` checkout;
- removed the `BVPConsole` project, which was not in the repo;
- retargeted all projects to .NET Framework 4.8;
- moved `cm.sharedKey` out of `Web.Config` into `AppSettings.secrets.config`.

`copyDlls.cmd` copies DLLs from the old `CM2` path. The project reference replaces it.
