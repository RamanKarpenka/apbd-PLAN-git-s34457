// KOPIOWAĆ DOSŁOWNIE

namespace Kolokwium.Exceptions;

public class NotFoundException : Exception
{
    //Trzy konstruktory — kopiować wszystkie trzy dosłownie
    
    public NotFoundException()
    {
    }
    
    public NotFoundException(string? message) : base(message)
    {
    }
    
    public NotFoundException(string? message, Exception? innerException) : base(message, innerException)
    {
    }
}