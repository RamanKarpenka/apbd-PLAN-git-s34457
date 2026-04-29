// KOPIOWAĆ STRUKTURĘ — zmieniać nazwy pól i typy danych według JSON z zadania

namespace Kolokwium.DTOs;

public class GetRentalDetailsDto //ZMIENIĆ
{
    public int Id { get; set; }
    public DateTime RentalDate { get; set; }
    
    public DateTime? ReturnDate { get; set; }
    // ? — nullable, bo pole może być null gdy film nie został jeszcze zwrócony
    
    public string Status { get; set; } = string.Empty;
    
    public List<GetMovieDetailsDto> Movies { get; set; } = [];
    //ZMIENIĆ: typ listy → DTO niższego poziomu (tu: GetMovieDetailsDto)
}