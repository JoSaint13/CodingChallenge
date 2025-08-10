# Planner for Task 001

This plan breaks the implementation into small, trackable subtasks with dependencies. Keep routes and DTOs unchanged throughout.

Legend: [ ] todo, [~] in-progress, [x] done

## 0. Foundation
- [ ] Confirm .NET SDK 9 is installed and solution builds (`dotnet --info`, `dotnet build`).
- [ ] Add test libs: xUnit, NSubstitute, Shouldly to test project.
- [ ] Enable nullable, latest C# LangVersion in csproj if needed.

## 1. Domain layer
- [ ] Create Domain project folders under `src/CodingChallenge.WebApi/Domain`.
- [ ] Add ValueObjects: `CouponCode`, `ProductCode` (case-insensitive equality, validation).
- [ ] Add Policy: `UsagePolicy` (unlimited vs bounded; validate delta ∈ {−1,+1}).
- [ ] Add Entity: `CouponEntity` (Id, Name, Description, CouponCode, Price, MaxUsages, Usages, ProductCodes) with behavior for usage validation.
- [ ] Add Domain errors (e.g., `DomainError`, specific errors for code immutable/unique, usage violations).

## 2. Application layer
- [ ] Create Application folders under `src/CodingChallenge.WebApi/Application`.
- [ ] Define Ports: `ICouponRepository`, `IClock` with async methods + CancellationToken.
- [ ] Add mapping: `CouponDtoMapper` (API DTO <-> Domain entity/value objects).
- [ ] Implement UseCases:
  - [ ] `GetCouponByCode`
  - [ ] `GetCouponById`
  - [ ] `UpsertCoupon` (enforce id==body.Id, code immutability/uniqueness, usages delta rule).

## 3. Infrastructure layer
- [ ] Create Infrastructure folders under `src/CodingChallenge.WebApi/Infrastructure`.
- [ ] Implement `SystemClock : IClock`.
- [ ] Implement `InMemoryCouponRepository` with atomic operations (dual indexes by Id and CouponCode, OrdinalIgnoreCase; use `ConcurrentDictionary` + per-key `SemaphoreSlim`).

## 4. Web layer integration
- [ ] Wire DI in `Program.cs` (register repository singleton, clock singleton, use cases scoped).
- [ ] Update `CouponsController` to call use cases (keep routes/signatures unchanged).
- [ ] Return proper status codes: 200/201, 400 (id mismatch), 404 (not found), 409 (code uniqueness/immutability conflicts). Consider ProblemDetails bodies.
- [ ] Keep `HomeController` unchanged.

## 5. Performance challenge
- [ ] Refactor `PerformanceChallenge.CountCouponsWithUniqueProductCodes()` to linear time using a case-insensitive frequency map.
- [ ] Add unit tests in `PerformanceChallengeTests` covering: single coupon, all shared, mixed casing, disjoint sets, duplicates across many coupons.

## 6. Testing
- Domain tests
  - [ ] Value objects equality/casing/validation.
  - [ ] `UsagePolicy` bounds and unlimited behavior.
- Application tests
  - [ ] Use cases with NSubstitute repo: happy paths, 404, conflicts, usages rule violations.
- Infrastructure tests
  - [ ] Repository: case-insensitive indexing; atomic increment/decrement under light concurrency.
- Web tests
  - [ ] Controllers with WebApplicationFactory: 200, 201 (upsert), 400, 404, 409.
- Performance tests
  - [ ] Edge cases and correctness as above.

## 7. Tooling and quality gates
- [ ] Add analyzers (nullable enabled, treat warnings as errors optionally).
- [ ] CI-friendly commands: `dotnet build`, `dotnet test`.
- [ ] Document quickstart in README or `.github/copilot-instructions.md` if needed.

## Dependencies
- Domain before Application; Application before Infrastructure and Web wiring.
- Tests can be written alongside each layer; prefer TDD for critical rules.

## Milestones
- M1: Domain + Application skeleton in place, tests stubs present.
- M2: In-memory repository wired; controllers using use cases; basic happy paths green.
- M3: Conflicts and edge cases handled; performance challenge refactor + tests green.
- M4: Docs updated; full test suite green.
