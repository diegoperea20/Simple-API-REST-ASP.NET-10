# Simple API REST ASP.NET 10

A simple API REST using ASP.NET 10, Entity Framework Core , SQLite and Testing with xUnit.

##  API Endpoints (Bruno Collections)

The API endpoints are available in the `collections` folder using Bruno for testing and documentation.

### 🎮 Games Endpoints

Base URL: `http://localhost:5187/games`

- **GET /games** - Get all games
- **GET /games/{id}** - Get game by ID
- **POST /games** - Create new game
  ```json
  {
    "name": "Game Name",
    "genreId": 1,
    "price": 59.99,
    "releaseDate": "2023-10-20"
  }
  ```
- **PUT /games/{id}** - Update existing game
- **DELETE /games/{id}** - Delete game by ID

### 🎭 Genres Endpoints

Base URL: `http://localhost:5187/genres`

- **GET /genres** - Get all genres
- **GET /genres/{id}** - Get genre by ID
- **POST /genres** - Create new genre
  ```json
  {
    "name": "Genre Name"
  }
  ```
- **PUT /genres/{id}** - Update existing genre
- **DELETE /genres/{id}** - Delete genre by ID

### 📁 Bruno Collection Structure

```
collections/
├── Games/
│   ├── get all games.bru
│   ├── get id games.bru
│   ├── create game.bru
│   ├── update game id.bru
│   └── delete game id.bru
├── Genres/
│   ├── get all genres.bru
│   ├── get id genres.bru
│   ├── create genre.bru
│   ├── update genre id.bru
│   └── delete genre id.bru
└── bruno.json
```

## Creation of project

```bash
dotnet new web -n <nameproject>
```

```bash
 dotnet run
```

```bash
 dotnet build
```

search packages or libraries in [nuget](https://www.nuget.org/)

create migration

```bash
 dotnet ef migrations add InitialCreate --output-dir Data\Migrations
```

update database

```bash
 dotnet ef database update
```

in terminal put enviroment variable powershell

```bash
 $env:ConnectionStrings__GameStore="Data Source=Production.db"
```

o use User Secrets secrets.json

```bash
 dotnet user-secrets init
 dotnet user-secrets set "ConnectionStrings:GameStore" "Data Source=Production.db"
```

Inspiration in [youtube tutorial](https://www.youtube.com/watch?v=YbRe4iIVYJk)

Creation of project unit tests

```bash
dotnet new xunit -n GameStore.UnitTests
```

For add reference to GameStore project

```bash
dotnet add GameStore.UnitTests reference GameStore
```

execute all tests

```bash
dotnet test
```

Creation of solution of .slnx

```bash
dotnet new sln -n GameStore
```

ADD projects to solution

```bash
dotnet sln add GameStore
#for add unit tests project
dotnet sln add GameStore.UnitTests
```

### 📄 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

---

## 👨‍💻 Author / Autor

**Diego Ivan Perea Montealegre**

- GitHub: [@diegoperea20](https://github.com/diegoperea20)

---

Created by [Diego Ivan Perea Montealegre](https://github.com/diegoperea20)
