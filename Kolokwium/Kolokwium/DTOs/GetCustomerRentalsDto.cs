//KOPIOWAĆ STRUKTURĘ
// To jest najwyższy poziom zagnieżdżenia

namespace Kolokwium.DTOs;

public class GetCustomerRentalsDto
{

    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;

    public List<GetRentalDetailsDto> Rentals { get; set; } = [];
    // 🟡 ZMIENIĆ: typ listy → DTO środkowego poziomu (tu: GetRentalDetailsDto)
    // = [] — skrócony zapis zamiast new List<>(), unikamy NullReferenceException
}