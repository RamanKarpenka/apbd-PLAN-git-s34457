// To jest DTO dla jednego elementu listy w POST requeście

using System.ComponentModel.DataAnnotations;
//KOPIOWAĆ — ten using zawsze potrzebny gdy używamy atrybutów walidacji

namespace Kolokwium.DTOs;

public class CreateMovieDetailsDto
{
    [StringLength(200)]
    //KOPIOWAĆ
    public string Title { get; set; } = string.Empty;
    
    public decimal RentalPrice { get; set; }
}