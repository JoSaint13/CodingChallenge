# Architecture guidance: Hexagonal + Onion in CodingChallenge

Goal: apply Ports & Adapters (Hexagonal) with Onion layering to keep the domain pure, controllers thin, and infrastructure swappable. Keep existing routes/contracts intact.

Guiding principles
- Domain-centric: all business rules live in Domain layer, independent of ASP.NET or storage.
- Ports & Adapters: define interfaces (ports) inward; implement adapters outward for Web and Persistence.
- Onion layers: Domain (core) -> Application (use cases) -> Infrastructure (adapters) -> Web (controllers). Dependencies point inward only.
- Clean code: small, single-purpose types, DI everywhere, immutable DTOs, case-insensitive comparisons via StringComparer.OrdinalIgnoreCase.

Target package structure (no route shape changes)
- src/CodingChallenge.WebApi
  - Domain/
    - Entities/Coupon.cs (domain-focused type; can wrap current record for internal logic)
    - ValueObjects/ProductCode.cs, CouponCode.cs (case-insensitive semantics)
    - Rules/UsagePolicy.cs (MaxUsages/Usages invariants)
    - Services/ICouponRepository.cs (port), IClock.cs
  - Application/
    - UseCases/GetCouponByCode.cs
    - UseCases/GetCouponById.cs
    - UseCases/UpsertCoupon.cs (validates id match, immutability of CouponCode, usages delta ±1)
    - Mappers/CouponDtoMapper.cs (between Domain and API model)
  - Infrastructure/
    - Persistence/InMemoryCouponRepository.cs (singleton ConcurrentDictionary keyed by Id and CouponCode, OrdinalIgnoreCase)
    - Persistence/JsonFileCouponRepository.cs (optional)
    - Time/SystemClock.cs
  - Web/
    - Controllers/HomeController.cs (thin; already OK)
    - Controllers/CouponsController.cs (delegate to use cases)
    - Filters/ApiKeyFilter.cs (optional header check for X-API-KEY)
  - Models/ (keep API contract record Coupon; do not change shape)
  - Program.cs (DI wiring for ports to adapters)

Data flow examples
- GET /Coupons?couponCode=CODE
  - Controller -> GetCouponByCode use case -> ICouponRepository.FindByCode -> map Domain Entity -> API Coupon DTO -> return 200/404.
- PUT /Coupons/{id}
  - Controller validates route/body presence -> UpsertCoupon use case -> repository.Upsert with invariants enforced -> return 200/201.

Domain rules to enforce in Application/Domain
- CouponCode unique and immutable once created.
- ProductCodes and CouponCode comparisons are case-insensitive.
- MaxUsages == 0 => unlimited; otherwise Usages delta per operation must be ±1.
- Concurrency: adapters must make updates atomic; expose increment/decrement methods if needed.

Minimal contracts (ports)
- ICouponRepository
  - Task<Coupon?> GetById(Guid id)
  - Task<Coupon?> GetByCode(string code)
  - Task<bool> ExistsByCode(string code)
  - Task Upsert(Coupon coupon, CancellationToken ct)
  - Task<bool> TryUpdateUsages(Guid id, int delta, CancellationToken ct) // validate delta ∈ {−1, +1}; enforce limits

Web/API mapping
- Keep `Models/Coupon` record for I/O. Internally use Domain entity with richer behavior and map at the boundary.
- Validate route id == body.Id in controller before invoking use case; return 400 on mismatch.

DI wiring (Program.cs)
- services.AddControllers()
- services.AddSingleton<ICouponRepository, InMemoryCouponRepository>() // simple default
- services.AddSingleton<IClock, SystemClock>()
- services.AddScoped<GetCouponByCode>() / GetCouponById / UpsertCoupon

Testing strategy
- Unit: Domain rules (UsagePolicy, code comparisons), Application use cases with fake repository.
- Integration: Controllers via WebApplicationFactory, repository in-memory adapter.
- PerformanceChallenge: move algorithm into Application service; refactor to O(n) by counting product-code frequencies using OrdinalIgnoreCase.

Incremental migration plan
- Step 1: Add Domain/Application layers alongside existing Models; introduce ICouponRepository and in-memory adapter.
- Step 2: Implement use cases and wire DI; update controllers to call use cases (routes unchanged).
- Step 3: Enforce invariants in use cases; add unit tests.
- Step 4: Refactor PerformanceChallenge using frequency dictionaries and add tests.
- Step 5: Optionally add ApiKey filter/middleware honoring X-API-KEY.

Notes
- Keep `Controllers/CouponsController.cs` signatures and `Models/Coupon.cs` unchanged to satisfy external tests.
- Prefer StringComparer.OrdinalIgnoreCase everywhere keys/sets are involved.
