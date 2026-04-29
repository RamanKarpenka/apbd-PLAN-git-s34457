// KOPIOWAĆ — using dla Services zawsze potrzebny
using Kolokwium.Services; // ZMIENIĆ: Kolokwium → nazwa twojego projektu

var builder = WebApplication.CreateBuilder(args); // KOPIOWAĆ DOSŁOWNIE

// KOPIOWAĆ DOSŁOWNIE — rejestracja kontrolerów
builder.Services.AddControllers();

// KOPIOWAĆ STRUKTURĘ — rejestracja serwisu w kontenerze DI
// ZMIENIĆ: IDbService, DbService → nazwy twojego interfejsu i klasy
builder.Services.AddScoped<IDbService, DbService>();

// KOPIOWAĆ DOSŁOWNIE — rejestracja Swagger
builder.Services.AddOpenApi();

var app = builder.Build(); // KOPIOWAĆ DOSŁOWNIE

// KOPIOWAĆ DOSŁOWNIE — konfiguracja Swagger UI
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(opt =>
    {
        opt.SwaggerEndpoint("/openapi/v1.json", "v1");
    });
}

app.UseAuthorization(); // KOPIOWAĆ DOSŁOWNIE
app.MapControllers();   // KOPIOWAĆ DOSŁOWNIE
app.Run();              // KOPIOWAĆ DOSŁOWNIE