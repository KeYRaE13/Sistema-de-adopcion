using Adopcion.Data;
using Adopcion.Models;
using Adopcion.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Configurar servicios
builder.Services.AddDbContext<AdopcionDbContext>();
builder.Services.AddScoped<MascotaService>();

// Configurar CORS para permitir todas las solicitudes
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// Usar CORS
app.UseCors("AllowAll");

// Configurar la base de datos
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AdopcionDbContext>();
    context.Database.EnsureCreated();
}

// Servir archivos estáticos
app.UseStaticFiles();

// Ruta principal - redirigir a index.html
app.MapGet("/", () => Results.Redirect("/index.html"));

// API para obtener todas las mascotas
app.MapGet("/api/mascotas", async (MascotaService mascotaService) =>
{
    try
    {
        var mascotas = await mascotaService.ObtenerTodasLasMascotasAsync();
        return Results.Ok(mascotas);
    }
    catch (Exception ex)
    {
        return Results.Problem($"Error al obtener mascotas: {ex.Message}");
    }
});

// API para obtener mascotas disponibles
app.MapGet("/api/mascotas/disponibles", async (MascotaService mascotaService) =>
{
    try
    {
        var mascotas = await mascotaService.ObtenerMascotasDisponiblesAsync();
        return Results.Ok(mascotas);
    }
    catch (Exception ex)
    {
        return Results.Problem($"Error al obtener mascotas disponibles: {ex.Message}");
    }
});

// API para obtener mascota por ID
app.MapGet("/api/mascotas/{id}", async (int id, MascotaService mascotaService) =>
{
    try
    {
        var mascota = await mascotaService.ObtenerMascotaPorIdAsync(id);
        if (mascota == null)
            return Results.NotFound($"Mascota con ID {id} no encontrada");
        
        return Results.Ok(mascota);
    }
    catch (Exception ex)
    {
        return Results.Problem($"Error al obtener mascota: {ex.Message}");
    }
});

// API para crear nueva mascota
app.MapPost("/api/mascotas", async (HttpContext context, MascotaService mascotaService) =>
{
    try
    {
        // Leer el JSON del cuerpo de la petición
        using var reader = new StreamReader(context.Request.Body);
        var json = await reader.ReadToEndAsync();
        
        // Deserializar manualmente
        var mascota = System.Text.Json.JsonSerializer.Deserialize<Mascota>(json, new System.Text.Json.JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        if (mascota == null)
            return Results.BadRequest("Datos de mascota inválidos");

        // Validar datos requeridos
        if (string.IsNullOrWhiteSpace(mascota.Nombre))
            return Results.BadRequest("El nombre es requerido");
        
        if (string.IsNullOrWhiteSpace(mascota.Especie))
            return Results.BadRequest("La especie es requerida");
        
        if (string.IsNullOrWhiteSpace(mascota.Raza))
            return Results.BadRequest("La raza es requerida");
        
        if (string.IsNullOrWhiteSpace(mascota.Tamaño))
            return Results.BadRequest("El tamaño es requerido");
        
        if (string.IsNullOrWhiteSpace(mascota.Color))
            return Results.BadRequest("El color es requerido");
        
        if (mascota.Edad < 0)
            return Results.BadRequest("La edad debe ser mayor o igual a 0");

        var nuevaMascota = await mascotaService.CrearMascotaAsync(mascota);
        return Results.Ok(new { success = true, mascota = nuevaMascota });
    }
    catch (Exception ex)
    {
        return Results.Problem($"Error al crear mascota: {ex.Message}");
    }
});

// API para actualizar mascota
app.MapPut("/api/mascotas/{id}", async (int id, HttpContext context, MascotaService mascotaService) =>
{
    try
    {
        // Validar que la mascota existe
        var mascotaExistente = await mascotaService.ObtenerMascotaPorIdAsync(id);
        if (mascotaExistente == null)
            return Results.NotFound($"Mascota con ID {id} no encontrada");

        // Leer el JSON del cuerpo de la petición
        using var reader = new StreamReader(context.Request.Body);
        var json = await reader.ReadToEndAsync();
        
        // Deserializar manualmente
        var mascota = System.Text.Json.JsonSerializer.Deserialize<Mascota>(json, new System.Text.Json.JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        if (mascota == null)
            return Results.BadRequest("Datos de mascota inválidos");

        // Validar datos requeridos
        if (string.IsNullOrWhiteSpace(mascota.Nombre))
            return Results.BadRequest("El nombre es requerido");
        
        if (string.IsNullOrWhiteSpace(mascota.Especie))
            return Results.BadRequest("La especie es requerida");
        
        if (string.IsNullOrWhiteSpace(mascota.Raza))
            return Results.BadRequest("La raza es requerida");
        
        if (string.IsNullOrWhiteSpace(mascota.Tamaño))
            return Results.BadRequest("El tamaño es requerido");
        
        if (string.IsNullOrWhiteSpace(mascota.Color))
            return Results.BadRequest("El color es requerido");
        
        if (mascota.Edad < 0)
            return Results.BadRequest("La edad debe ser mayor o igual a 0");

        mascota.Id = id;
        var resultado = await mascotaService.ActualizarMascotaAsync(mascota);
        
        if (resultado)
            return Results.Ok(new { success = true, message = "Mascota actualizada exitosamente" });
        else
            return Results.Problem("Error al actualizar la mascota");
    }
    catch (Exception ex)
    {
        return Results.Problem($"Error al actualizar mascota: {ex.Message}");
    }
});

// API para eliminar mascota
app.MapDelete("/api/mascotas/{id}", async (int id, MascotaService mascotaService) =>
{
    try
    {
        // Validar que la mascota existe
        var mascota = await mascotaService.ObtenerMascotaPorIdAsync(id);
        if (mascota == null)
            return Results.NotFound($"Mascota con ID {id} no encontrada");

        var resultado = await mascotaService.EliminarMascotaAsync(id);
        
        if (resultado)
            return Results.Ok(new { success = true, message = "Mascota eliminada exitosamente" });
        else
            return Results.Problem("Error al eliminar la mascota");
    }
    catch (Exception ex)
    {
        return Results.Problem($"Error al eliminar mascota: {ex.Message}");
    }
});

// API para buscar mascotas
app.MapGet("/api/mascotas/buscar", async (string? especie, string? raza, string? tamaño, MascotaService mascotaService) =>
{
    try
    {
        var mascotas = await mascotaService.BuscarMascotasAsync(especie, raza, tamaño);
        return Results.Ok(mascotas);
    }
    catch (Exception ex)
    {
        return Results.Problem($"Error al buscar mascotas: {ex.Message}");
    }
});

// API para obtener estadísticas
app.MapGet("/api/estadisticas", async (MascotaService mascotaService) =>
{
    try
    {
        var (total, disponibles, adoptadas) = await mascotaService.ObtenerEstadisticasAsync();
        return Results.Ok(new { total, disponibles, adoptadas });
    }
    catch (Exception ex)
    {
        return Results.Problem($"Error al obtener estadísticas: {ex.Message}");
    }
});

app.Run();