// KOPIOWAĆ STRUKTURĘ — zmieniać tylko nazwy pól i typy danych
// Liczba pól = liczba pól w przykładowym JSON z zadania (najniższy poziom zagnieżdżenia)

namespace Kolokwium.DTOs;

public class GetMovieDetailsDto //ZMIENIĆ
{
    // ZMIENIĆ: pola przepisać z przykładowego JSON z zadania
    public string Title { get; set; } = string.Empty;
    
    public decimal PriceAtRental { get; set; }
}