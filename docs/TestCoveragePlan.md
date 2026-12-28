# Test Coverage Plan

Each piece below is one review and one commit. All four test projects must build and pass at the end of every piece.

## Starting point

There are 50 tests. Line coverage when this plan was written:

| Project | Lines covered | Not covered at all |
|---|---|---|
| Garden.DataAccess | 266 of 346 | Create, update, delete and count functions in `GardenPlotDao` and `SubsectionDao` |
| Garden.Repositories | 22 of 70 | `SubsectionRepository`, `SubsectionTypeRepository` |
| Garden.Services | 40 of 152 | `SubsectionService`, `SubsectionTypeService`, the read functions in `GardenPlotService` |
| Garden.Web | 51 of 314 | The three new controllers and their three converters |

Coverage only shows that a line ran. The pieces marked "Fix" are for tests that run the code but would not notice if it was wrong.

## Pieces

### 1. Fix: stop the DAO tests from crashing (done)

All eight DAO test classes used a strict `Mock<DbConnection>`. `DbConnection` has a finalizer, so garbage collection could call the strict mock and crash the test run. The remaining tests were skipped while the summary still said "Passed!". They now use `Mock<IDbConnection>`, which has no finalizer.

### 2. Fix and add: `GardenPlotDaoTests`

- Check the parameters sent to Dapper. The tests currently accept any object that is not null, so swapping latitude and longitude would still pass. `SubsectionTypeDaoTests` already has a matcher for this. Move it to a shared helper.
- Remove `GetByLatLonApproximatelyAsync_ReturnsNullWhenCoordinatesAreNull_SuccessTest`. It says it returns null but asserts that a garden plot is returned. The filtering happens in SQL, which a mock cannot test.
- Add `Verifiable(Times.Once)` where it is missing and check every property of the returned garden plots.
- Add tests: create, update (found and not found), delete (found and not found).

### 3. Fix and add: `SubsectionDaoTests`

- The same parameter, `Verifiable` and property fixes as piece 2. `GetAllAsync` currently only checks the number of results.
- Add tests: count, create, update (found and not found), delete (found and not found).

### 4. Fix: SQL that does not match the schema (changes production code)

The DAO tests compare the exact SQL text, so they currently pass on SQL that should fail against the real tables. Correct the tests first, watch them fail, then correct the DAOs:

- `created_at` and `updated_at` should be `created` and `updated`.
- `lat` and `lng` should be `latitude` and `longitude`.
- `RETURNING *` will not fill properties such as `TotalAreaSqFt`, because the column names do not match. Return named columns instead.
- `V2__CreateGardenPlotTables.sql` has a trailing comma that is a syntax error.

**Decision needed:** new subsection types are always given ID 0. Either the database generates the ID or the request supplies it.

### 5. Add: `SubsectionRepositoryTests` and `SubsectionTypeRepositoryTests`

- Every function, including the not found results.
- `GetByIdGardenPlotTypeAsync` for both the found (list of one) and not found (empty list) cases. This is the only repository function with its own logic.
- Fix `GardenPlotRepositoryTests.CreateAsync_CreatesGardenPlot_SuccessTest`, which asserts against the same object it passed in (README test rule 6).

### 6. Add: remaining `GardenPlotServiceTests`

- `GetAllAsync`, `GetByIdAsync` and `GetByLatLonApproximatelyAsync`, including not found.
- `DeleteAsync` when the garden plot does not exist.

### 7. Add: `SubsectionServiceTests`

- Every function, including not found.
- Create, update and delete commit the transaction. An update that finds nothing does not.

### 8. Add: `SubsectionTypeServiceTests`

- The same cases as piece 7 for subsection types.

### 9. Add: converter tests

- `GardenPlotDtoConverter`, `SubsectionDtoConverter` and `SubsectionTypeDtoConverter`: to model, to DTO, to DTO list, and with only the required properties set.

### 10. Add: `GardenPlotControllerTests`

- 200, 201 and 204 results, and 404 for get, update and delete.
- The created response points at the correct action and ID.
- Add the missing class XML comment to `PlantTypeV1ControllerTests`.

### 11. Add: `SubsectionControllerTests`

- The same cases as piece 10.
- 400 when the garden plot ID is not a GUID (create and update) and when the route and body IDs do not match (update).
- Create uses the supplied ID, or generates one when it is missing.

### 12. Add: `SubsectionTypeControllerTests`

- The same cases as piece 10. Do this after the ID decision in piece 4.

### 13. Add: dependency injection tests

- `AddDataAccessObjects` and `AddServices` register every service, repository and DAO that is needed. A missing `IPlantTypeService` registration has already slipped through once.

### 14. Add: small gaps

- Empty list tests for the five older DAOs and `PlantTypeService`.
- A `Garden.Models.Tests` project covering the `GardenPlot` alias properties (`TotalAreaSqft` and `NorthDegrees`), unless the aliases are removed instead.

## Not planned

- **`DapperWrapper` and `DapperDbContext`:** they only pass calls through to Dapper and Npgsql, so useful tests need a real database. Integration tests would also have caught the problems in piece 4 and are worth considering separately.
- **DTO serialization:** the DTOs hold data and have no logic of their own.
- **`Garden.BusinessLogic` and `Garden.ExternalDataTransferObjects`:** there is no code to test yet.
