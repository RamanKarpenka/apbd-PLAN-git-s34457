# Kolokwium — Plan działania

## Krok 1 — Nowy projekt w Rider
- ASP.NET Core Web API, .NET 8, Use Controllers, bez OpenAPI
- Usunąć: `WeatherForecast.cs` i `Controllers/WeatherForecastController.cs`
- NuGet: `Microsoft.Data.SqlClient` + `Swashbuckle.AspNetCore`
- Utworzyć foldery: `DTOs`, `Services`, `Exceptions`

---

## Krok 2 — `appsettings.json`
Zmienić tylko sekcję ConnectionStrings:
```json
"ConnectionStrings": {
  "Default": "Data Source=db-mssql;Initial Catalog=2019SBD;Integrated Security=True;Trust Server Certificate=True"
}
```

---

## Krok 3 — `Exceptions/NotFoundException.cs`
KOPIOWAĆ Z REPOZYTORIUM — nic nie zmieniać oprócz namespace

---

## Krok 4 — DTOs
Patrzeć na JSON z zadania i tworzyć od dołu do góry:

#### GET (od najniższego poziomu):
1. `GetMovieDetailsDto.cs` — pola z najgłębszego poziomu JSON
2. `GetRentalDetailsDto.cs` — pola ze środkowego poziomu + `List<GetMovieDetailsDto> = []`
3. `GetCustomerRentalsDto.cs` — pola z głównego poziomu + `List<GetRentalDetailsDto> = []`

#### POST:
4. `CreateMovieDetailsDto.cs` — pola z elementu listy w body POST
5. `CreateRentalWithMoviesDto.cs` — pola główne body POST + `List<CreateMovieDetailsDto> = []`

#### Zasady przy pisaniu DTO:
- `string` → zawsze `= string.Empty`
- `List<>` → zawsze `= []`
- pole może być null w JSON → dodać `?` np. `DateTime?`
- ceny → zawsze `decimal`
- stringi → dodać `[StringLength(200)]` (liczba z CREATE TABLE)

---

## Krok 5 — `Services/IDbService.cs`
KOPIOWAĆ Z REPOZYTORIUM — zmienić tylko:
- nazwy metod
- typy zwracane (DTO)
- parametry

Schemat:
```csharp
Task<GetXxxDto> GetXxxAsync(int id);
Task CreateXxxAsync(int id, CreateXxxDto dto);
```

---

## Krok 6 — `Services/DbService.cs`

### Konstruktor — KOPIOWAĆ, zmienić tylko klucz jeśli inny niż "Default":
```csharp
_connectionString = config.GetConnectionString("Default") ?? string.Empty;
```

### GET method — KOPIOWAĆ STRUKTURĘ, napisać SQL samemu:
SQL patrzeć na diagram z zadania:
```sql
SELECT [kolumny AS Aliasy]
FROM [tabela główna] c
JOIN [tabela] r ON r.fk = c.pk
JOIN [tabela] s ON s.pk = r.fk
...
WHERE c.id = @parametr
```
⚠️ Aliasy w SQL muszą zgadzać się z nazwami w `GetOrdinal("Alias")`

### POST method — KOPIOWAĆ STRUKTURĘ, napisać SQL samemu:
Potrzebne zapytania:
```sql
-- 1. Sprawdzenie czy główny rekord istnieje
SELECT 1 FROM [tabela] WHERE id = @Id

-- 2. INSERT głównego rekordu + pobranie ID
INSERT INTO [tabela] VALUES(@p1, @p2, ...)
SELECT @@IDENTITY

-- 3. Sprawdzenie czy element listy istnieje
SELECT id FROM [tabela] WHERE name = @Name

-- 4. INSERT rekordu powiązanego
INSERT INTO [tabela_powiązana] VALUES(@Id, @ElementId, @Price)
```
⚠️ Kolejność VALUES musi zgadzać się z kolejnością kolumn w CREATE TABLE
⚠️ Zawsze `command.Parameters.Clear()` + `command.CommandText = ...` przed każdym zapytaniem
⚠️ `rental.Movies.Add(...)` musi być POZA `if(rental is null)`

---

## Krok 7 — `Program.cs`
KOPIOWAĆ Z REPOZYTORIUM — zmienić tylko jedną linię:
```csharp
builder.Services.AddScoped<IDbService, DbService>();
```

---

## Krok 8 — `Controllers/CustomersController.cs`
KOPIOWAĆ Z REPOZYTORIUM — zmienić:
```csharp
[Route("api/[controller]")]  // [controller] = nazwa klasy bez "Controller"
                              // jeśli ścieżka inna niż nazwa klasy → wpisać ręcznie

[Route("{id}/rentals")]      // ścieżka z zadania

await _dbService.GetXxxAsync(id);        // nazwa metody z IDbService
await _dbService.CreateXxxAsync(id, dto); // nazwa metody z IDbService

return Created($"api/xxx/{id}/yyy", dto); // ścieżka z zadania
```

---

## Testowanie
GET w przeglądarce:
http://localhost:PORT/api/Customers/1/rentals

POST w Swagger — wkleić body:
```json
{
  "rentalDate": "2025-05-05",
  "movies": [
    { "title": "Inception", "rentalPrice": 2.2 },
    { "title": "Interstellar", "rentalPrice": 3.2 }
  ]
}
```