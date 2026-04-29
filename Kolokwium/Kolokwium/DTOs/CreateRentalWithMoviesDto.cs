namespace Kolokwium.DTOs;

public class CreateRentalWithMoviesDto
{
    public DateTime RentalDate { get; set; }

    public List<CreateMovieDetailsDto> Movies { get; set; } = [];
    // 🟡 ZMIENIĆ: typ listy → DTO dla elementu listy (tu: CreateMovieDetailsDto)
    // = [] — skrócony zapis zamiast new List<>(), unikamy NullReferenceException
}