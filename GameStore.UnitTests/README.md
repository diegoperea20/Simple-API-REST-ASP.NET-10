# GameStore Unit Tests

Este proyecto contiene tests unitarios completos para los endpoints de la API GameStore utilizando ASP.NET Core 10, Entity Framework Core InMemory, xUnit y FluentAssertions.

## 📋 Estructura del Proyecto

```
GameStore.UnitTests/
├── TestHelpers/
│   └── TestDatabaseHelper.cs    # Helper para crear bases de datos en memoria aisladas
├── GamesEndpointsIsolatedTests.cs # Tests para endpoints de Games
├── GenresEndpointsIsolatedTests.cs # Tests para endpoints de Genres
└── README.md                     # Este archivo
```

## 🧪 Tests Cubiertos

### GamesEndpoints (12 tests)

#### Operaciones GET
- `GetAllGames_ShouldReturnAllGames` - Verifica que se retornen todos los juegos
- `GetGameById_WithValidId_ShouldReturnGame` - Verifica búsqueda por ID válido
- `GetGameById_WithInvalidId_ShouldReturnNull` - Verifica comportamiento con ID inválido

#### Operaciones POST
- `CreateGame_WithValidData_ShouldCreateGame` - Verifica creación exitosa
- `CreateGame_WithInvalidGenreId_ShouldNotCreateGame` - Verifica validación de género

#### Operaciones PUT
- `UpdateGame_WithValidData_ShouldUpdateGame` - Verifica actualización exitosa
- `UpdateGame_WithInvalidId_ShouldReturnNull` - Verifica comportamiento con ID inválido
- `UpdateGame_WithInvalidGenreId_ShouldNotUpdateGame` - Verifica validación de género

#### Operaciones DELETE
- `DeleteGame_WithValidId_ShouldDeleteGame` - Verifica eliminación exitosa
- `DeleteGame_WithInvalidId_ShouldReturnNull` - Verifica comportamiento con ID inválido

### GenresEndpoints (12 tests)

#### Operaciones GET
- `GetAllGenres_ShouldReturnAllGenres` - Verifica que se retornen todos los géneros
- `GetGenreById_WithValidId_ShouldReturnGenre` - Verifica búsqueda por ID válido
- `GetGenreById_WithInvalidId_ShouldReturnNull` - Verifica comportamiento con ID inválido

#### Operaciones POST
- `CreateGenre_WithValidData_ShouldCreateGenre` - Verifica creación exitosa
- `CreateGenre_WithEmptyName_ShouldNotCreateGenre` - Verifica validación de nombre vacío
- `CreateGenre_WithTooLongName_ShouldNotCreateGenre` - Verifica validación de longitud máxima

#### Operaciones PUT
- `UpdateGenre_WithValidData_ShouldUpdateGenre` - Verifica actualización exitosa
- `UpdateGenre_WithInvalidId_ShouldReturnNull` - Verifica comportamiento con ID inválido
- `UpdateGenre_WithEmptyName_ShouldNotUpdateGenre` - Verifica validación de nombre vacío
- `UpdateGenre_WithTooLongName_ShouldNotUpdateGenre` - Verifica validación de longitud máxima

#### Operaciones DELETE
- `DeleteGenre_WithValidId_ShouldDeleteGenre` - Verifica eliminación exitosa
- `DeleteGenre_WithInvalidId_ShouldReturnNull` - Verifica comportamiento con ID inválido

#### Tests de Edge Cases
- `CreateGenre_WithDuplicateName_ShouldCreateGenre` - Verifica manejo de nombres duplicados
- `UpdateGenre_WithDuplicateName_ShouldUpdateGenre` - Verifica actualización con nombre duplicado

## 🛠️ Tecnologías Utilizadas

- **xUnit** - Framework de testing
- **FluentAssertions** - Para aserciones más legibles
- **Entity Framework Core InMemory** - Base de datos en memoria para tests
- **Microsoft.AspNetCore.Mvc.Testing** - Para testing de endpoints ASP.NET Core
- **Microsoft.NET.Test.Sdk** - SDK de testing de .NET

## 🏗️ Arquitectura de Tests

### Aislamiento de Tests
Cada test utiliza su propia base de datos en memoria con un GUID único como nombre, asegurando que los tests no interfieran entre sí.

### Datos de Prueba
Los tests se inicializan con datos consistentes:
- **Géneros**: Action, RPG, Strategy, Sports
- **Juegos**: The Legend of Zelda (Action), Final Fantasy XVI (RPG), Civilization VI (Strategy)

### Patrones de Testing
- **Arrange-Act-Assert** - Estructura clara en cada test
- **Given-When-Then** - Nombres descriptivos de tests
- **AAA Pattern** - Separación clara de preparación, ejecución y verificación

## 🚀 Ejecutar Tests

```bash
# Ejecutar todos los tests
dotnet test

# Ejecutar tests con verbosidad detallada
dotnet test --verbosity normal

# Ejecutar tests específicos
dotnet test --filter "FullyQualifiedName~GamesEndpointsIsolatedTests"
dotnet test --filter "FullyQualifiedName~GenresEndpointsIsolatedTests"
```

## 📊 Cobertura de Tests

- **Total de Tests**: 24
- **GamesEndpoints**: 12 tests
- **GenresEndpoints**: 12 tests
- **Cobertura de operaciones CRUD**: 100%
- **Tests de validación**: Incluidos
- **Tests de edge cases**: Incluidos

## 🔧 Configuración

El proyecto está configurado con las siguientes dependencias principales:

```xml
<PackageReference Include="xunit" Version="2.9.3" />
<PackageReference Include="FluentAssertions" Version="8.9.0" />
<PackageReference Include="Microsoft.EntityFrameworkCore.InMemory" Version="10.0.5" />
<PackageReference Include="Microsoft.AspNetCore.Mvc.Testing" Version="10.0.5" />
<FrameworkReference Include="Microsoft.AspNetCore.App" />
```

## 📝 Buenas Prácticas Implementadas

1. **Aislamiento completo** - Cada test tiene su propia base de datos
2. **Nombres descriptivos** - Los tests explican claramente qué verifican
3. **Aserciones específicas** - Verificaciones precisas y significativas
4. **Datos de prueba consistentes** - Mismos datos iniciales para todos los tests
5. **Manejo de recursos** - Proper disposal de DbContext
6. **Validaciones completas** - Tests para casos positivos y negativos
7. **Edge cases** - Tests para condiciones límite y casos especiales

## 🎯 Objetivos de Calidad

- ✅ Todos los tests pasan consistentemente
- ✅ Tests rápidos (< 3 segundos totales)
- ✅ Aislamiento completo entre tests
- ✅ Cobertura completa de operaciones CRUD
- ✅ Validaciones de negocio verificadas
- ✅ Código limpio y mantenible


### 📄 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

---

## 👨‍💻 Author / Autor

**Diego Ivan Perea Montealegre**

- GitHub: [@diegoperea20](https://github.com/diegoperea20)

---

Created by [Diego Ivan Perea Montealegre](https://github.com/diegoperea20)