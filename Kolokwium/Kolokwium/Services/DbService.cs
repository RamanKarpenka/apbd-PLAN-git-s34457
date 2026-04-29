//KOPIOWAĆ: using-i — zawsze te same trzy
using Kolokwium.DTOs;
using Kolokwium.Exceptions;
using Microsoft.Data.SqlClient;

namespace Kolokwium.Services;

public class DbService : IDbService
{
    private readonly string _connectionString; //KOPIOWAĆ DOSŁOWNIE

    // KOPIOWAĆ DOSŁOWNIE — konstruktor zawsze taki sam
    public DbService(IConfiguration config)
    {
        // ZMIENIĆ: "DefaultConnection" → klucz z twojego appsettings.json (u ciebie "Default")
        _connectionString = config.GetConnectionString("Default") ?? string.Empty;    }


    // GET METHOD

    public async Task<GetCustomerRentalsDto> GetCustomerRentalsAsync(int customerId)
    // ZMIENIĆ: typ zwracany i nazwę metody według IDbService
    {
        // PISAĆ SAMEMU — SQL według tabel z zadania
        // Schemat zawsze taki sam:
        // SELECT [kolumny z aliasami] FROM [tabela główna]
        // JOIN [kolejne tabele] ON [klucze obce]
        // WHERE [tabela główna].id = @parametr
        var query = """
                    SELECT c.first_name AS FirstName, 
                        c.last_name AS LastName,
                        r.rental_id AS RentalId,
                        r.rental_date AS RentalDate,
                        r.return_date AS ReturnDate,
                        s.name AS StatusName,
                        m.title AS MovieTitle,
                        ri.price_at_rental AS PriceAtRental
                    FROM Customer c
                    JOIN Rental r ON r.customer_id = c.customer_id
                    JOIN Status s ON s.status_id = r.status_id
                    JOIN Rental_Item ri ON ri.rental_id = r.rental_id
                    JOIN Movie m ON m.movie_id = ri.movie_id
                    WHERE c.customer_id = @customerId;
                    """;

        // KOPIOWAĆ DOSŁOWNIE — otwieranie połączenia zawsze tak samo
        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();
        
        // KOPIOWAĆ DOSŁOWNIE — tworzenie komendy zawsze tak samo
        await using var command = new SqlCommand();
        command.Connection = connection;
        command.CommandText = query;
        command.Parameters.AddWithValue("@customerId", customerId);
        // ZMIENIĆ: nazwę parametru musi zgadzać się z @parametrem w SQL
        
        // KOPIOWAĆ DOSŁOWNIE
        await using var reader = await command.ExecuteReaderAsync();

        // ZMIENIĆ: typ → główny DTO zwracany przez metodę
        GetCustomerRentalsDto? result = null;
        
        // KOPIOWAĆ STRUKTURĘ — GetOrdinal dla każdej kolumny z SQL
        // ZMIENIĆ: nazwy zmiennych i stringi muszą zgadzać się z aliasami w SQL
        var ordFirstName = reader.GetOrdinal("FirstName");
        var ordLastName = reader.GetOrdinal("LastName");
        var ordRentalId = reader.GetOrdinal("RentalId");
        var ordRentalDate = reader.GetOrdinal("RentalDate");
        var ordReturnDate = reader.GetOrdinal("ReturnDate");
        var ordStatus = reader.GetOrdinal("StatusName");
        var ordMovieTitle = reader.GetOrdinal("MovieTitle");
        var ordPrice = reader.GetOrdinal("PriceAtRental");

        while (await reader.ReadAsync()) // KOPIOWAĆ DOSŁOWNIE
        {
            // KOPIOWAĆ STRUKTURĘ — tworzenie głównego obiektu przy pierwszej iteracji
            // ZMIENIĆ: typ i pola według głównego DTO
            if (result is null)
            {
                result = new GetCustomerRentalsDto()
                {
                    FirstName = reader.GetString(ordFirstName),
                    LastName = reader.GetString(ordLastName),
                    Rentals = new List<GetRentalDetailsDto>()
                    // ZMIENIĆ: typ listy → DTO środkowego poziomu
                };
            }

            // KOPIOWAĆ STRUKTURĘ — pobieranie ID środkowego poziomu
            // ZMIENIĆ: nazwę zmiennej i ordinal
            var rentalId = reader.GetInt32(ordRentalId);

            // KOPIOWAĆ DOSŁOWNIE — szukamy czy już dodaliśmy ten element
            // ZMIENIĆ: typ, nazwę listy (Rentals) i pole do porównania (Id)
            var rental = result.Rentals.FirstOrDefault(e => e.Id.Equals(rentalId));

            // KOPIOWAĆ STRUKTURĘ — tworzenie obiektu środkowego poziomu
            // ZMIENIĆ: typ, pola według DTO środkowego poziomu
            if (rental is null)
            {
                rental = new GetRentalDetailsDto
                {
                    Id = rentalId,
                    RentalDate = reader.GetDateTime(ordRentalDate),
                    ReturnDate = reader.IsDBNull(ordReturnDate)
                        ? null
                        : reader.GetDateTime(ordReturnDate),
                    // ⚠️ UWAGA: IsDBNull zawsze dla pól nullable (DateTime?, string?)
                    Status = reader.GetString(ordStatus),
                    Movies = new List<GetMovieDetailsDto>()
                    // 🟡 ZMIENIĆ: typ listy → DTO najniższego poziomu
                };
                result.Rentals.Add(rental); // 🟡 ZMIENIĆ: nazwę listy (Rentals)
            }

            // KOPIOWAĆ STRUKTURĘ — dodawanie obiektu najniższego poziomu
            // ⚠UWAGA: MUSI być POZA if(rental is null) — każda iteracja = nowy film
            // ZMIENIĆ: typ, pola według DTO najniższego poziomu
            rental.Movies.Add(new GetMovieDetailsDto
            {
                Title = reader.GetString(ordMovieTitle),
                PriceAtRental = reader.GetDecimal(ordPrice)
            });
        }

        // KOPIOWAĆ STRUKTURĘ — jeśli result null → klient nie znaleziony
        // ZMIENIĆ: treść komunikatu
        return result ?? throw new NotFoundException("No rentals found for the specified customer.");
    }


    // POST METHOD

    public async Task CreateRentalWithMoviesAsync(int customerId, CreateRentalWithMoviesDto dto)
    // ZMIENIĆ: nazwę metody i typ dto według IDbService
    {
        // PISAĆ SAMEMU — SQL według tabel z zadania
        // Schemat INSERT zawsze: INSERT INTO [tabela] VALUES(@param1, @param2, ...)
        // UWAGA: kolejność VALUES musi zgadzać się z kolejnością kolumn w tabeli!
        var createRentalQuery = """
                                INSERT INTO Rental
                                VALUES(@RentalDate, @ReturnDate, @CustomerId, @StatusId)
                                SELECT @@IDENTITY;
                                """;
        // @@IDENTITY — zwraca ID nowo wstawionego rekordu, zawsze po INSERT

        var createRentalItemQuery = """
                                    INSERT INTO Rental_Item
                                    VALUES(@RentalId, @MovieId, @Price);
                                    """;

        // PISAĆ SAMEMU — SELECT do sprawdzenia istnienia według zadania
        var getMovieIdQuery = """
                              SELECT movie_id
                              FROM Movie
                              WHERE title = @MovieTitle;
                              """;

        // SELECT 1 — nie czytamy danych, tylko sprawdzamy czy rekord istnieje
        var checkCustomerQuery = """
                                 SELECT 1 
                                 FROM Customer 
                                 WHERE customer_id = @IdCustomer;
                                 """;

        // KOPIOWAĆ DOSŁOWNIE — otwieranie połączenia i transakcji
        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();
        await using var transaction = await connection.BeginTransactionAsync();
        
        // KOPIOWAĆ DOSŁOWNIE — tworzenie komendy z transakcją
        await using var command = new SqlCommand();
        command.Connection = connection;
        command.Transaction = transaction as SqlTransaction;
        // UWAGA: bez Transaction = ... transakcja nie działa!

        try  // KOPIOWAĆ DOSŁOWNIE — try/catch zawsze taki sam
        {
            // KROK 1: sprawdzenie czy klient istnieje
            // KOPIOWAĆ STRUKTURĘ
            // ZMIENIĆ: nazwę parametru musi zgadzać się z @parametrem w SQL
            command.Parameters.Clear();
            command.CommandText = checkCustomerQuery;
            command.Parameters.AddWithValue("@IdCustomer", customerId);
                
            var customerIdRes = await command.ExecuteScalarAsync();
            // ExecuteScalarAsync — zwraca pierwszy wiersz pierwszej kolumny lub null
            if (customerIdRes == null)
            {
                throw new NotFoundException($"Customer with ID - {customerId} - not found.");
                // ZMIENIĆ: treść komunikatu
            }
            
            // KROK 2: INSERT głównego rekordu
            // KOPIOWAĆ STRUKTURĘ
            // ZMIENIĆ: parametry według kolumn tabeli z zadania
            command.Parameters.Clear();
            command.CommandText = createRentalQuery;
            command.Parameters.AddWithValue("@RentalDate", dto.RentalDate);
            command.Parameters.AddWithValue("@ReturnDate", DBNull.Value);
            // DBNull.Value — tak wstawiamy NULL do bazy z C#
            command.Parameters.AddWithValue("@CustomerId", customerId);
            command.Parameters.AddWithValue("@StatusId", 1);
            // ZMIENIĆ: wartości stałe (np. StatusId=1) według danych w zadaniu

            // KOPIOWAĆ DOSŁOWNIE — pobieranie ID nowo wstawionego rekordu
            var rentalObject = await command.ExecuteScalarAsync();
            var rentalId = Convert.ToInt32(rentalObject);

            // KROK 3: pętla po elementach listy z DTO
            // KOPIOWAĆ STRUKTURĘ
            // ZMIENIĆ: dto.Movies → nazwa listy z DTO
            foreach (var movie in dto.Movies)
            {
                // KROK 3a: sprawdzenie czy element istnieje w bazie
                // KOPIOWAĆ STRUKTURĘ
                // ZMIENIĆ: parametr i pole według zadania
                command.Parameters.Clear();
                command.CommandText = getMovieIdQuery;
                command.Parameters.AddWithValue("@MovieTitle", movie.Title);
                
                var movieObject = await command.ExecuteScalarAsync();
                if (movieObject == null)
                {
                    throw new NotFoundException($"Movie - {movie.Title} - not found.");
                    // ZMIENIĆ: treść komunikatu
                }
                
                var movieId = Convert.ToInt32(movieObject);
                
                // KROK 3b: INSERT rekordu powiązanego
                // KOPIOWAĆ STRUKTURĘ
                // ZMIENIĆ: parametry według kolumn tabeli z zadania
                command.Parameters.Clear();
                command.CommandText = createRentalItemQuery;
                command.Parameters.AddWithValue("@RentalId", rentalId);
                command.Parameters.AddWithValue("@MovieId", movieId);
                command.Parameters.AddWithValue("@Price", movie.RentalPrice);

                // ExecuteNonQueryAsync — dla INSERT gdzie nie potrzebujemy wyniku
                await command.ExecuteNonQueryAsync();
            }
            
            // KOPIOWAĆ DOSŁOWNIE — zatwierdzenie transakcji
            await transaction.CommitAsync();
        }
        catch (Exception e)
        {
            // KOPIOWAĆ DOSŁOWNIE — cofnięcie transakcji przy błędzie
            await transaction.RollbackAsync();
            throw; // przekazujemy wyjątek dalej do kontrolera
        }
    }
}