# Architecture guidance: Hexagonal + Onion in CodingChallenge

Goal: apply Ports & Adapters (Hexagonal) with Onion layering to keep the domain pure, controllers thin, and infrastructure swappable. Keep existing routes/contracts intact.

Guiding principles
- Domain-centric: all business rules live in Domain layer, independent of ASP.NET or storage.
- Ports & Adapters: define interfaces (ports) inward; implement adapters outward for Web and Persistence.
- Onion layers: Domain (core) -> Application (use cases) -> Infrastructure (adapters) -> Web (controllers). Dependencies point inward only.
- Clean code: small, single-purpose types, DI everywhere, immutable DTOs, case-insensitive comparisons via StringComparer.OrdinalIgnoreCase.

Current implementation snapshot (keep routes/contracts unchanged)
- Web (controllers)
  - Controllers/HomeController.cs (GET /)
  - Controllers/CouponsController.cs (GET by code/id; PUT upsert; Populate)
- Application
  - Ports: Application/Ports/ICouponRepository.cs
  - UseCases: Application/UseCases/{GetCouponByCode, GetCouponById, UpsertCoupon}.cs
- Infrastructure
  - Persistence/InMemoryCouponRepository.cs (case-insensitive indices; atomic upserts)
- Models
  - Models/Coupon.cs (API contract; do not change)
  - Models/AppInformationResponse.cs
- Program.cs (DI wiring for repository and use cases)

Recommended target layering (future-friendly)
- Domain/ (future)
  - Entities/CouponEntity (behavior and rules)
  - ValueObjects/{ProductCode, CouponCode} (case-insensitive semantics)
  - Rules/UsagePolicy (MaxUsages/Usages invariants)
  - Services/IClock (optional)
- Application/
  - UseCases/{GetCouponByCode, GetCouponById, UpsertCoupon}
  - Mappers/CouponDtoMapper (optional)
- Infrastructure/
  - Persistence/InMemoryCouponRepository (current)
  - Persistence/JsonFileCouponRepository (optional)
  - Time/SystemClock (optional)
- Web/
  - Controllers/HomeController, CouponsController (thin; delegate to use cases)
  - Filters/ApiKeyFilter (optional, header X-API-KEY)
  - Program.cs (DI wiring)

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
- ICouponRepository (current code)
  - Task<Coupon?> GetByIdAsync(Guid id, CancellationToken ct)
  - Task<Coupon?> GetByCodeAsync(string couponCode, CancellationToken ct)
  - Task UpsertAsync(Coupon coupon, CancellationToken ct)
  - Note: Additional methods like ExistsByCode/TryUpdateUsages can be added later if needed; current invariants are enforced in the Upsert use case and repository.

Web/API mapping
- Keep `Models/Coupon` record for I/O. Internally use Domain entity with richer behavior and map at the boundary.
- Validate route id == body.Id in controller before invoking use case; return 400 on mismatch.

DI wiring (Program.cs)
- services.AddControllers()
- services.AddSingleton<ICouponRepository, InMemoryCouponRepository>() // in-memory store
- services.AddScoped<GetCouponByCode>(); services.AddScoped<GetCouponById>(); services.AddScoped<UpsertCoupon>();
- Swagger is enabled in Development; optional API key header configured in OpenAPI

Testing strategy
- Unit: Domain rules (UsagePolicy, code comparisons), Application use cases with fake repository.
- Integration: Controllers via WebApplicationFactory, repository in-memory adapter.
- PerformanceChallenge: move algorithm into Application service; refactor to O(n) by counting product-code frequencies using OrdinalIgnoreCase.

Incremental migration plan (status)
- Step 1: Add Application layer and ICouponRepository; in-memory adapter. [Done]
- Step 2: Implement use cases and wire DI; controllers call use cases. [Done]
- Step 3: Enforce invariants in Upsert use case and repository; add unit/integration tests. [Done]
- Step 4: Refactor PerformanceChallenge to O(n) and add tests. [Done]
- Step 5: Optionally add ApiKey filter/middleware honoring X-API-KEY. [Deferred]

Notes
- Keep `Controllers/CouponsController.cs` signatures and `Models/Coupon.cs` unchanged to satisfy external tests.
- Prefer `StringComparer.OrdinalIgnoreCase` everywhere keys/sets are involved.
- Case-insensitive uniqueness for `CouponCode`; immutable after creation.
- `MaxUsages == 0` means unlimited; otherwise `Usages` changes validated as ±1 per operation; non-negative; bounds respected.
