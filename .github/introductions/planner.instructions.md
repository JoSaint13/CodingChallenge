# Planner for Task 001

This plan breaks the implementation into small, trackable subtasks with dependencies. Keep routes and DTOs unchanged throughout.

Legend: [ ] todo, [~] in-progress, [x] done

## 0. Foundation
- [x] Confirm .NET SDK 9 is installed and solution builds.
- [x] Add test libs: xUnit, NSubstitute, Shouldly to test project.
- [ ] Enable nullable, latest C# LangVersion in csproj if needed.

## 1. Domain layer
- [ ] Create Domain project folders under `src/CodingChallenge.WebApi/Domain`.
- [ ] Add ValueObjects: `CouponCode`, `ProductCode` (case-insensitive equality, validation).
- [ ] Add Policy: `UsagePolicy` (unlimited vs bounded; validate delta ∈ {−1,+1}).
- [ ] Add Entity: `CouponEntity` (Id, Name, Description, CouponCode, Price, MaxUsages, Usages, ProductCodes) with behavior for usage validation.
- [ ] Add Domain errors (e.g., `DomainError`, specific errors for code immutable/unique, usage violations).

## 2. Application layer
- [x] Create Application folders under `src/CodingChallenge.WebApi/Application`.
- [x] Define Ports: `ICouponRepository` (async + CancellationToken). [IClock deferred]
- [ ] Add mapping: `CouponDtoMapper` (API DTO <-> Domain entity/value objects).
- [x] Implement UseCases:
  - [x] `GetCouponByCode`
  - [x] `GetCouponById`
  - [x] `UpsertCoupon` (id match, code immutability/uniqueness, usages delta ±1, bounds).

## 3. Infrastructure layer
- [x] Create Infrastructure folders under `src/CodingChallenge.WebApi/Infrastructure`.
- [ ] Implement `SystemClock : IClock`. (Deferred)
- [x] Implement `InMemoryCouponRepository` with atomic operations (dual indexes by Id and CouponCode, OrdinalIgnoreCase; `ConcurrentDictionary` + per-key `SemaphoreSlim`).

## 4. Web layer integration
- [x] Wire DI in `Program.cs` (register repository singleton, use cases scoped).
- [x] Update `CouponsController` to call use cases (keep routes/signatures unchanged).
- [x] Return proper status codes: 200, 400 (id mismatch), 404 (not found), 409 (conflicts). (201 mapping TBD)
- [x] Keep `HomeController` unchanged.

## 5. Performance challenge
- [x] Refactor `PerformanceChallenge.CountCouponsWithUniqueProductCodes()` to linear time using a case-insensitive frequency map.
- [x] Add unit tests in `PerformanceChallengeTests` covering: empty, case-insensitivity, all shared. (Add disjoint/many duplicates later.)

## 6. Testing
- Domain tests
  - [ ] Value objects equality/casing/validation.
  - [ ] `UsagePolicy` bounds and unlimited behavior.
- Application tests
  - [x] Upsert invariants: code immutability, delta > 1 rejected, create over max rejected.
  - [ ] Additional use case tests: happy paths, 404, increment/decrement within bounds.
- Infrastructure tests
  - [~] Repository: case-insensitive indexing; atomic increment/decrement under light concurrency. (Indexing tests done)
- Web tests
  - [x] Controllers with WebApplicationFactory: 200, 400, 404, 409 core paths. (201 TBD)
- Performance tests
  - [x] Initial edge cases (empty, mixed case, all shared). Add more scenarios later.

## 7. Tooling and quality gates
- [ ] Add analyzers (nullable enabled, treat warnings as errors optionally).
- [x] CI-friendly commands: `dotnet build`, `dotnet test`. (documented in copilot-instructions)
- [x] Document quickstart in `.github/copilot-instructions.md`.

## Dependencies
- Domain before Application; Application before Infrastructure and Web wiring.
- Tests can be written alongside each layer; prefer TDD for critical rules.

## Milestones
- M1: Domain + Application skeleton in place, tests stubs present. [In progress; Application slice done]
- M2: In-memory repository wired; controllers using use cases; basic happy paths green. [Done]
- M3: Conflicts and edge cases handled; performance challenge refactor + tests green. [Done]
- M4: Docs updated; full test suite green. [Done for docs; tests ongoing]
