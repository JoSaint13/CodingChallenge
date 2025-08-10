# Task 001: Implementation plan for CodingChallenge (Hexagonal + Onion, Clean Code)

Goal: implement the coupon service per README without changing existing routes or DTO contracts, using a hexagonal/onion architecture, latest C# features available on .NET 9, and comprehensive tests (xUnit + NSubstitute + Shouldly).

Constraints & invariants
- Routes and `Models/Coupon` shape must remain unchanged.
- Case-insensitive: `CouponCode`, `ProductCodes`.
- `CouponCode` unique and immutable after creation.
- `MaxUsages == 0` means unlimited; otherwise `Usages` may change only by ±1 per operation.
- Concurrency-safe updates; assume scale-out in future.

Architecture (ports & adapters with onion layering)
- Domain (pure): entities, value objects, policies, and domain errors.
- Application (use cases): orchestrate domain logic, enforce invariants, expose ports.
- Infrastructure (adapters): persistence, time, and other externals.
- Web (adapters): existing MVC controllers (thin), DTO mapping at boundary.

Planned structure (non-breaking)
- Domain/
  - Entities: `CouponEntity` (behavioral model)
  - ValueObjects: `CouponCode`, `ProductCode`
  - Policies: `UsagePolicy`
  - Errors: `DomainError`
- Application/
  - Ports: `ICouponRepository`, `IClock`
  - UseCases: `GetCouponByCode`, `GetCouponById`, `UpsertCoupon`
  - Mapping: `CouponDtoMapper` (Domain <-> API DTO)
- Infrastructure/
  - Persistence: `InMemoryCouponRepository` (ConcurrentDictionary, OrdinalIgnoreCase)
  - Time: `SystemClock`
- Web/
  - Controllers unchanged; call use cases; validate route/body id match; map to/from DTO
- Wiring: `Program.cs` — DI registrations for ports/use cases/adapters

Implementation steps
1) Domain model
   - Introduce value objects with `StringComparer.OrdinalIgnoreCase` semantics; validate inputs.
   - Implement `UsagePolicy` to compute next usages (unlimited vs bounded; delta ∈ {−1,+1}).
2) Ports & repository
   - `ICouponRepository`: GetById, GetByCode, ExistsByCode, Upsert, TryUpdateUsages.
   - `InMemoryCouponRepository`: atomic operations (single critical section per key), dual indexes by Id and CouponCode (case-insensitive). [Done]
3) Application use cases
   - `GetCouponByCode` and `GetCouponById`: return null for 404, map to DTO. [Done]
   - `UpsertCoupon`: enforce id==body.Id, immutability of `CouponCode`, uniqueness, and usages delta rule. [Done]
4) Controllers
   - `GET /Coupons?couponCode=`: delegate to use case; 200/404. [Done]
   - `GET /Coupons/{id}`: 200/404. [Done]
   - `PUT /Coupons/{id}`: 400 on id mismatch; 409 on code immutability/uniqueness conflict; 200 (current). 201 differentiation deferred. [Done]
5) Program wiring
   - Register repository as singleton; use cases as scoped. `IClock` deferred. [Done]
6) Performance challenge (O(n))
   - Build case-insensitive frequency map of all product codes; count coupons having ≥1 code with freq==1. [Done]
7) Tests (xUnit + NSubstitute + Shouldly)
   - Domain: value object equality/casing; `UsagePolicy` boundaries; unlimited mode. [Deferred]
   - Application: use cases with mocked repo (NSubstitute), including conflicts and not-found paths. [Partially done: Upsert invariant tests]
   - Infrastructure: repository atomicity and case-insensitive indexing (concurrent increment/decrement smoke test). [Partially done: indexing tests]
   - Web: controller integration with `WebApplicationFactory` (200/400/404/409 paths). [Done for core paths]
   - Performance: correctness across edge cases (dup codes across coupons, mixed casing, single coupon, all shared). [Initial set done]

Coding guidelines (latest C# on .NET 9)
- Use C# latest features supported by .NET 9 (e.g., primary constructors, collection expressions, required members, improved pattern matching, file-scoped namespaces, `readonly` members).
- Prefer `record`/`record struct` for immutability at API boundary; domain entities may be classes with behavior.
- Use `async` all the way, `CancellationToken` in ports/use cases.
- Use `DateTimeOffset` for time; inject `IClock`.
- Prefer `ProblemDetails` for errors where applicable; include RFC 9457 fields.
- Logging: structured with categories; avoid leaking internals.

Acceptance criteria
- All controller endpoints implemented; routes/signatures unchanged.
- Invariants enforced with appropriate status codes (400/404/409).
- Repository provides atomic updates and case-insensitive lookups.
- Performance challenge refactored to linear time with tests.
- Tests green: unit + integration; coverage for happy paths and edge cases.

Best-practice references
- ASP.NET Core Web API (MS Learn)
- ProblemDetails (RFC 9457) usage in ASP.NET Core
- Concurrency with `ConcurrentDictionary` and `SemaphoreSlim`
- xUnit, NSubstitute, Shouldly usage patterns

Next steps
- Add Domain value objects/policy and mapping layer (low-risk, optional for challenge completeness).
- Consider 201 Created when a new coupon is inserted (keep route shape; tests may need update).
- Optional: API key filter/middleware honoring X-API-KEY from appsettings.
- Expand tests for domain value objects and concurrency edge cases.
