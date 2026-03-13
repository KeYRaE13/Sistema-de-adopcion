using Microsoft.EntityFrameworkCore;
using Adopcion.Data;
using Adopcion.Models;

namespace Adopcion.Services
{
    public class MascotaService
    {
        private readonly AdopcionDbContext _context;

        public MascotaService(AdopcionDbContext context)
        {
            _context = context;
        }

        // CREATE - Crear nueva mascota
        public async Task<Mascota> CrearMascotaAsync(Mascota mascota)
        {
            _context.Mascotas.Add(mascota);
            await _context.SaveChangesAsync();
            return mascota;
        }

        // READ - Obtener todas las mascotas
        public async Task<List<Mascota>> ObtenerTodasLasMascotasAsync()
        {
            return await _context.Mascotas.ToListAsync();
        }

        // READ - Obtener mascota por ID
        public async Task<Mascota?> ObtenerMascotaPorIdAsync(int id)
        {
            return await _context.Mascotas.FindAsync(id);
        }

        // READ - Obtener mascotas disponibles
        public async Task<List<Mascota>> ObtenerMascotasDisponiblesAsync()
        {
            return await _context.Mascotas
                .Where(m => m.Disponible == true)
                .ToListAsync();
        }

        // READ - Buscar mascotas por criterios
        public async Task<List<Mascota>> BuscarMascotasAsync(string? especie = null, string? raza = null, string? tamaño = null)
        {
            var query = _context.Mascotas.AsQueryable();

            if (!string.IsNullOrEmpty(especie))
                query = query.Where(m => m.Especie.Contains(especie));

            if (!string.IsNullOrEmpty(raza))
                query = query.Where(m => m.Raza.Contains(raza));

            if (!string.IsNullOrEmpty(tamaño))
                query = query.Where(m => m.Tamaño.Contains(tamaño));

            return await query.ToListAsync();
        }

        // UPDATE - Actualizar mascota
        public async Task<bool> ActualizarMascotaAsync(Mascota mascota)
        {
            var mascotaExistente = await _context.Mascotas.FindAsync(mascota.Id);
            if (mascotaExistente == null)
                return false;

            mascotaExistente.Nombre = mascota.Nombre;
            mascotaExistente.Raza = mascota.Raza;
            mascotaExistente.Especie = mascota.Especie;
            mascotaExistente.Tamaño = mascota.Tamaño;
            mascotaExistente.Color = mascota.Color;
            mascotaExistente.Vacunas = mascota.Vacunas;
            mascotaExistente.Edad = mascota.Edad;
            mascotaExistente.Descripcion = mascota.Descripcion;
            mascotaExistente.Disponible = mascota.Disponible;

            await _context.SaveChangesAsync();
            return true;
        }

        // DELETE - Eliminar mascota
        public async Task<bool> EliminarMascotaAsync(int id)
        {
            var mascota = await _context.Mascotas.FindAsync(id);
            if (mascota == null)
                return false;

            _context.Mascotas.Remove(mascota);
            await _context.SaveChangesAsync();
            return true;
        }

        // Método para marcar mascota como adoptada
        public async Task<bool> MarcarComoAdoptadaAsync(int id)
        {
            var mascota = await _context.Mascotas.FindAsync(id);
            if (mascota == null)
                return false;

            mascota.Disponible = false;
            await _context.SaveChangesAsync();
            return true;
        }

        // Método para obtener estadísticas
        public async Task<(int total, int disponibles, int adoptadas)> ObtenerEstadisticasAsync()
        {
            var total = await _context.Mascotas.CountAsync();
            var disponibles = await _context.Mascotas.CountAsync(m => m.Disponible);
            var adoptadas = total - disponibles;

            return (total, disponibles, adoptadas);
        }
    }
}
