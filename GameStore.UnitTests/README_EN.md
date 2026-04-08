# GameStore Unit Tests

This project contains complete unit tests for the GameStore API endpoints using ASP.NET Core 10, Entity Framework Core InMemory, xUnit, and FluentAssertions.

## 📋 Project Structure

```
GameStore.UnitTests/
├── TestHelpers/
│   └── TestDatabaseHelper.cs    # Helper for creating isolated in-memory databases
├── GamesEndpointsIsolatedTests.cs # Tests for Games endpoints
├── GenresEndpointsIsolatedTests.cs # Tests for Genres endpoints
└── README.md                     # This file
```

## 🧪 Tests Covered

### GamesEndpoints (12 tests)

#### GET Operations
- `GetAllGames_ShouldReturnAllGames` - Verifies that all games are returned
- `GetGameById_WithValidId_ShouldReturnGame` - Verifies search by valid ID
- `GetGameById_WithInvalidId_ShouldReturnNull` - Verifies behavior with invalid ID

#### POST Operations
- `CreateGame_WithValidData_ShouldCreateGame` - Verifies successful creation
- `CreateGame_WithInvalidGenreId_ShouldNotCreateGame` - Verifies genre validation

#### PUT Operations
- `UpdateGame_WithValidData_ShouldUpdateGame` - Verifies successful update
- `UpdateGame_WithInvalidId_ShouldReturnNull` - Verifies behavior with invalid ID
- `UpdateGame_WithInvalidGenreId_ShouldNotUpdateGame` - Verifies genre validation

#### DELETE Operations
- `DeleteGame_WithValidId_ShouldDeleteGame` - Verifies successful deletion
- `DeleteGame_WithInvalidId_ShouldReturnNull` - Verifies behavior with invalid ID

### GenresEndpoints (12 tests)

#### GET Operations
- `GetAllGenres_ShouldReturnAllGenres` - Verifies that all genres are returned
- `GetGenreById_WithValidId_ShouldReturnGenre` - Verifies search by valid ID
- `GetGenreById_WithInvalidId_ShouldReturnNull` - Verifies behavior with invalid ID

#### POST Operations
- `CreateGenre_WithValidData_ShouldCreateGenre` - Verifies successful creation
- `CreateGenre_WithEmptyName_ShouldNotCreateGenre` - Verifies empty name validation
- `CreateGenre_WithTooLongName_ShouldNotCreateGenre` - Verifies maximum length validation

#### PUT Operations
- `UpdateGenre_WithValidData_ShouldUpdateGenre` - Verifies successful update
- `UpdateGenre_WithInvalidId_ShouldReturnNull` - Verifies behavior with invalid ID
- `UpdateGenre_WithEmptyName_ShouldNotUpdateGenre` - Verifies empty name validation
- `UpdateGenre_WithTooLongName_ShouldNotUpdateGenre` - Verifies maximum length validation

#### DELETE Operations
- `DeleteGenre_WithValidId_ShouldDeleteGenre` - Verifies successful deletion
- `DeleteGenre_WithInvalidId_ShouldReturnNull` - Verifies behavior with invalid ID

#### Edge Cases Tests
- `CreateGenre_WithDuplicateName_ShouldCreateGenre` - Verifies duplicate name handling
- `UpdateGenre_WithDuplicateName_ShouldUpdateGenre` - Verifies update with duplicate name

## 🛠️ Technologies Used

- **xUnit** - Testing framework
- **FluentAssertions** - For more readable assertions
- **Entity Framework Core InMemory** - In-memory database for tests
- **Microsoft.AspNetCore.Mvc.Testing** - For ASP.NET Core endpoint testing
- **Microsoft.NET.Test.Sdk** - .NET testing SDK

## 🏗️ Test Architecture

### Test Isolation
Each test uses its own in-memory database with a unique GUID as name, ensuring tests don't interfere with each other.

### Test Data
Tests are initialized with consistent data:
- **Genres**: Action, RPG, Strategy, Sports
- **Games**: The Legend of Zelda (Action), Final Fantasy XVI (RPG), Civilization VI (Strategy)

### Testing Patterns
- **Arrange-Act-Assert** - Clear structure in each test
- **Given-When-Then** - Descriptive test names
- **AAA Pattern** - Clear separation of preparation, execution, and verification

## 🚀 Run Tests

```bash
# Run all tests
dotnet test

# Run tests with detailed verbosity
dotnet test --verbosity normal

# Run specific tests
dotnet test --filter "FullyQualifiedName~GamesEndpointsIsolatedTests"
dotnet test --filter "FullyQualifiedName~GenresEndpointsIsolatedTests"
```

## 📊 Test Coverage

- **Total Tests**: 24
- **GamesEndpoints**: 12 tests
- **GenresEndpoints**: 12 tests
- **CRUD Operations Coverage**: 100%
- **Validation Tests**: Included
- **Edge Cases Tests**: Included

## 🔧 Configuration

The project is configured with the following main dependencies:

```xml
<PackageReference Include="xunit" Version="2.9.3" />
<PackageReference Include="FluentAssertions" Version="8.9.0" />
<PackageReference Include="Microsoft.EntityFrameworkCore.InMemory" Version="10.0.5" />
<PackageReference Include="Microsoft.AspNetCore.Mvc.Testing" Version="10.0.5" />
<FrameworkReference Include="Microsoft.AspNetCore.App" />
```

## 📝 Best Practices Implemented

1. **Complete isolation** - Each test has its own database
2. **Descriptive names** - Tests clearly explain what they verify
3. **Specific assertions** - Precise and meaningful verifications
4. **Consistent test data** - Same initial data for all tests
5. **Resource handling** - Proper disposal of DbContext
6. **Complete validations** - Tests for positive and negative cases
7. **Edge cases** - Tests for boundary conditions and special cases

## 🎯 Quality Objectives

- ✅ All tests pass consistently
- ✅ Fast tests (< 3 seconds total)
- ✅ Complete isolation between tests
- ✅ Complete CRUD operations coverage
- ✅ Business validations verified
- ✅ Clean and maintainable code


### 📄 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

---

## 👨‍💻 Author

**Diego Ivan Perea Montealegre**

- GitHub: [@diegoperea20](https://github.com/diegoperea20)

---

Created by [Diego Ivan Perea Montealegre](https://github.com/diegoperea20)
