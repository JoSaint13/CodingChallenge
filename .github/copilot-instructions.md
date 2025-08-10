## Copilot instructions for this repo

Purpose: help AI coding agents be productive in this ASP.NET Core Web API challenge without breaking the expected contracts.

Big picture
- Solution: `CodingChallenge.sln` with a single API project `src/CodingChallenge.WebApi` and unit tests in `tests/CodingChallenge.WebApi.Tests.Unit`.
- Framework: .NET 9, ASP.NET Core MVC controllers, Swagger enabled in Development.
- Domain: Coupons that set a fixed price for specific product codes, with usage limits and case-insensitive codes.
- Contracts and routes must not change; external automated tests rely on them (see README).

Key files and structure
- `Program.cs`: standard ASP.NET Core setup; controllers + Swagger. Add services (repositories, validators) here via DI.
- Controllers
  - `Controllers/HomeController.cs` GET `/` returns `AppInformationResponse`.
  - `Controllers/CouponsController.cs`
    - GET `/Coupons?couponCode=CODE` -> `Coupon` by code (case-insensitive). Currently stubbed.
    - GET `/Coupons/{id}` -> `Coupon` by id. Stubbed.
    - PUT `/Coupons/{id}` -> create or update a coupon (id path param), body is `Coupon`. Stubbed.
    - GET `/Coupons/Test/Populate` seeds from `data.json` by calling the PUT endpoint for each entry. Works only after PUT is implemented.
- Models
  - `Models/Coupon.cs`: record with properties `(Id, Name, Description, CouponCode, Price, MaxUsages, Usages, string[] ProductCodes)`.
  - `Models/AppInformationResponse.cs`: simple info payload.
- Additional challenge: `Additional Challenges/PerformanceChallenge.cs` and `IPerformanceChallengeRepository.cs`.
- Test project: `tests/CodingChallenge.WebApi.Tests.Unit` (contains `PerformanceChallengeTests.cs` placeholder).

Invariants and domain rules (enforce in your logic)
- CouponCode and ProductCodes are case-insensitive.
- CouponCode is unique and immutable after creation.
- MaxUsages = 0 means unlimited; otherwise `Usages` can only change by ±1 per operation.
- Service must be safe under scale-out (multiple nodes). Avoid per-process mutable state that breaks usage limits.

Implementation guidance (keep contracts intact)
- Do NOT change controller routes, action names, or the `Coupon` shape.
- Introduce a repository/service layer via DI (`Program.cs`) and keep controllers thin.
- For persistence, any approach is acceptable for the challenge (in-memory, file, database), but:
  - If in-memory, use a singleton concurrent store keyed by `CouponCode` and `Id`, and document scale-out limitations.
  - Prefer case-insensitive keys (e.g., `StringComparer.OrdinalIgnoreCase`).
  - Enforce CouponCode immutability on updates; reject body changes that conflict with stored code.
- Implement GET-by-code using the `couponCode` query string parameter.
- Implement PUT upsert semantics at `/Coupons/{id}`; the path `id` must match the body `Id`.

Concurrency and usage updates
- Expose operations that change `Usages` as atomic increments/decrements of 1. If combined with general update, validate the delta is ±1.
- For scale-out realism, design repository methods to be atomic (e.g., single critical section) and ready for future distributed locking.

Security and API key
- Swagger defines an `X-API-KEY` header (see `Program.cs`), value in `appsettings.json` under "X-API-KEY".
- Middleware is not implemented; if you add it, keep the header name and location exactly as configured.

Build, run, test (macOS, zsh)
- Build: run from repo root: `dotnet build`
- Run API: `dotnet run -p src/CodingChallenge.WebApi`
  - Swagger UI available in Development; call `GET /Coupons/Test/Populate` to seed via `data.json`.
- Tests: `dotnet test` (add unit tests in `tests/CodingChallenge.WebApi.Tests.Unit`).

Performance challenge
- File: `Additional Challenges/PerformanceChallenge.cs` counts coupons with at least one unique product code.
- Improve algorithmic complexity (avoid nested scans) and add comprehensive tests in `PerformanceChallengeTests.cs` covering case-insensitivity and edge cases.

Examples and patterns to follow
- Use records for DTOs to match existing models.
- Prefer `StringComparer.OrdinalIgnoreCase` for all code comparisons and dictionary keys.
- Validate route/body consistency (e.g., PUT id vs body.Id); return 400 on mismatch, 404 on not found.

Do not
- Break or rename routes, parameters, or DTOs.
- Remove TODO markers; add your solution/comment beneath them.

Pointers
- Seed data: `src/CodingChallenge.WebApi/data.json`
- Contracts: `Models/Coupon.cs` (do not change) and controller signatures.
