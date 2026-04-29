using Kolokwium.DTOs;

namespace Kolokwium.Services;

public interface IDbService
{
    //ZMIENIĆ: sygnatury metod według zadania
    // Schemat dla GET:  Task<NazwaGlownegoDto> GetXxxAsync(int id);
    // Schemat dla POST: Task CreateXxxAsync(int id, NazwaDtoPostDto dto);
    
    Task<GetCustomerRentalsDto> GetCustomerRentalsAsync(int customerId);
    // ZMIENIĆ: GetCustomerRentalsDto → główny DTO który zwracamy w GET
    // ZMIENIĆ: nazwę metody i parametry według zadania
    
    Task CreateRentalWithMoviesAsync(int customerId, CreateRentalWithMoviesDto dto);
    // ZMIENIĆ: nazwę metody i typ dto według zadania
    // Task bez <> — POST nic nie zwraca
}