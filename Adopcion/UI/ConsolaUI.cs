using Adopcion.Data;
using Adopcion.Models;
using Adopcion.Services;
using Microsoft.EntityFrameworkCore;

namespace Adopcion.UI
{
    public class ConsolaUI
    {
        private readonly MascotaService _mascotaService;

        public ConsolaUI(MascotaService mascotaService)
        {
            _mascotaService = mascotaService;
        }

        public async Task EjecutarAsync()
        {
            Console.WriteLine("Sistema de Adopcion de Mascotas");
            Console.WriteLine("================================");

            while (true)
            {
                MostrarMenu();
                var opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":
                        await AgregarMascota();
                        break;
                    case "2":
                        await MostrarTodasLasMascotas();
                        break;
                    case "3":
                        await MostrarMascotasDisponibles();
                        break;
                    case "4":
                        await BuscarMascotas();
                        break;
                    case "5":
                        await ActualizarMascota();
                        break;
                    case "6":
                        await EliminarMascota();
                        break;
                    case "7":
                        Console.WriteLine("¡Hasta luego!");
                        return;
                    default:
                        Console.WriteLine("Opcion no valida. Intenta de nuevo.");
                        break;
                }

                Console.WriteLine("\nPresiona cualquier tecla para continuar...");
                Console.ReadKey();
                Console.Clear();
            }
        }

        private void MostrarMenu()
        {
            Console.WriteLine("\nMENU PRINCIPAL");
            Console.WriteLine("1. Agregar nueva mascota");
            Console.WriteLine("2. Ver todas las mascotas");
            Console.WriteLine("3. Ver mascotas disponibles");
            Console.WriteLine("4. Buscar mascotas");
            Console.WriteLine("5. Actualizar mascota");
            Console.WriteLine("6. Eliminar mascota");
            Console.WriteLine("7. Salir");
            Console.Write("\nSelecciona una opcion: ");
        }

        private async Task AgregarMascota()
        {
            Console.WriteLine("\nAGREGAR NUEVA MASCOTA");
            Console.WriteLine("====================");

            try
            {
                var mascota = new Mascota();

                Console.Write("Nombre: ");
                mascota.Nombre = Console.ReadLine() ?? "";

                Console.Write("Especie (Perro, Gato, etc.): ");
                mascota.Especie = Console.ReadLine() ?? "";

                Console.Write("Raza: ");
                mascota.Raza = Console.ReadLine() ?? "";

                Console.Write("Tamaño (Pequeño, Mediano, Grande): ");
                mascota.Tamaño = Console.ReadLine() ?? "";

                Console.Write("Color: ");
                mascota.Color = Console.ReadLine() ?? "";

                Console.Write("Edad: ");
                if (int.TryParse(Console.ReadLine(), out int edad))
                    mascota.Edad = edad;

                Console.Write("¿Tiene vacunas? (s/n): ");
                mascota.Vacunas = Console.ReadLine()?.ToLower() == "s";

                Console.Write("Descripción (opcional): ");
                mascota.Descripcion = Console.ReadLine();

                await _mascotaService.CrearMascotaAsync(mascota);
                Console.WriteLine("Mascota agregada exitosamente!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al agregar mascota: {ex.Message}");
            }
        }

        private async Task MostrarTodasLasMascotas()
        {
            Console.WriteLine("\nTODAS LAS MASCOTAS");
            Console.WriteLine("==================");

            var mascotas = await _mascotaService.ObtenerTodasLasMascotasAsync();
            if (mascotas.Count == 0)
            {
                Console.WriteLine("No hay mascotas registradas.");
                return;
            }

            foreach (var mascota in mascotas)
            {
                MostrarMascota(mascota);
            }
        }

        private async Task MostrarMascotasDisponibles()
        {
            Console.WriteLine("\nMASCOTAS DISPONIBLES");
            Console.WriteLine("===================");

            var mascotas = await _mascotaService.ObtenerMascotasDisponiblesAsync();
            if (mascotas.Count == 0)
            {
                Console.WriteLine("No hay mascotas disponibles.");
                return;
            }

            foreach (var mascota in mascotas)
            {
                MostrarMascota(mascota);
            }
        }

        private async Task BuscarMascotas()
        {
            Console.WriteLine("\nBUSCAR MASCOTAS");
            Console.WriteLine("===============");

            Console.Write("Especie (opcional): ");
            string? especie = Console.ReadLine();

            Console.Write("Raza (opcional): ");
            string? raza = Console.ReadLine();

            Console.Write("Tamaño (opcional): ");
            string? tamaño = Console.ReadLine();

            var mascotas = await _mascotaService.BuscarMascotasAsync(especie, raza, tamaño);
            
            if (mascotas.Count == 0)
            {
                Console.WriteLine("No se encontraron mascotas con esos criterios.");
                return;
            }

            Console.WriteLine($"\nSe encontraron {mascotas.Count} mascota(s):");
            foreach (var mascota in mascotas)
            {
                MostrarMascota(mascota);
            }
        }

        private async Task ActualizarMascota()
        {
            Console.WriteLine("\nACTUALIZAR MASCOTA");
            Console.WriteLine("==================");

            Console.Write("ID de la mascota a actualizar: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("ID invalido.");
                return;
            }

            var mascota = await _mascotaService.ObtenerMascotaPorIdAsync(id);
            if (mascota == null)
            {
                Console.WriteLine("Mascota no encontrada.");
                return;
            }

            Console.WriteLine("\nMascota actual:");
            MostrarMascota(mascota);

            Console.WriteLine("\nIngresa los nuevos datos (presiona Enter para mantener el valor actual):");

            Console.Write($"Nombre ({mascota.Nombre}): ");
            var nuevoNombre = Console.ReadLine();
            if (!string.IsNullOrEmpty(nuevoNombre))
                mascota.Nombre = nuevoNombre;

            Console.Write($"Especie ({mascota.Especie}): ");
            var nuevaEspecie = Console.ReadLine();
            if (!string.IsNullOrEmpty(nuevaEspecie))
                mascota.Especie = nuevaEspecie;

            Console.Write($"Raza ({mascota.Raza}): ");
            var nuevaRaza = Console.ReadLine();
            if (!string.IsNullOrEmpty(nuevaRaza))
                mascota.Raza = nuevaRaza;

            Console.Write($"Tamaño ({mascota.Tamaño}): ");
            var nuevoTamaño = Console.ReadLine();
            if (!string.IsNullOrEmpty(nuevoTamaño))
                mascota.Tamaño = nuevoTamaño;

            Console.Write($"Color ({mascota.Color}): ");
            var nuevoColor = Console.ReadLine();
            if (!string.IsNullOrEmpty(nuevoColor))
                mascota.Color = nuevoColor;

            Console.Write($"Edad ({mascota.Edad}): ");
            var nuevaEdadStr = Console.ReadLine();
            if (int.TryParse(nuevaEdadStr, out int nuevaEdad))
                mascota.Edad = nuevaEdad;

            Console.Write($"¿Tiene vacunas? (s/n) (actual: {(mascota.Vacunas ? "sí" : "no")}): ");
            var vacunasStr = Console.ReadLine();
            if (!string.IsNullOrEmpty(vacunasStr))
                mascota.Vacunas = vacunasStr.ToLower() == "s";

            Console.Write($"Descripción ({mascota.Descripcion ?? "ninguna"}): ");
            var nuevaDescripcion = Console.ReadLine();
            if (!string.IsNullOrEmpty(nuevaDescripcion))
                mascota.Descripcion = nuevaDescripcion;

            var resultado = await _mascotaService.ActualizarMascotaAsync(mascota);
            if (resultado)
                Console.WriteLine("Mascota actualizada exitosamente!");
            else
                Console.WriteLine("Error al actualizar la mascota.");
        }

        private async Task EliminarMascota()
        {
            Console.WriteLine("\nELIMINAR MASCOTA");
            Console.WriteLine("================");

            Console.Write("ID de la mascota a eliminar: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("ID invalido.");
                return;
            }

            var mascota = await _mascotaService.ObtenerMascotaPorIdAsync(id);
            if (mascota == null)
            {
                Console.WriteLine("Mascota no encontrada.");
                return;
            }

            Console.WriteLine("\nMascota a eliminar:");
            MostrarMascota(mascota);

            Console.Write("\n¿Estás seguro de que quieres eliminar esta mascota? (s/n): ");
            var confirmacion = Console.ReadLine();
            if (confirmacion?.ToLower() == "s")
            {
                var resultado = await _mascotaService.EliminarMascotaAsync(id);
                if (resultado)
                    Console.WriteLine("Mascota eliminada exitosamente!");
                else
                    Console.WriteLine("Error al eliminar la mascota.");
            }
            else
            {
                Console.WriteLine("Operacion cancelada.");
            }
        }


        private void MostrarMascota(Mascota mascota)
        {
            Console.WriteLine($"\nID: {mascota.Id}");
            Console.WriteLine($"   Nombre: {mascota.Nombre}");
            Console.WriteLine($"   Especie: {mascota.Especie}");
            Console.WriteLine($"   Raza: {mascota.Raza}");
            Console.WriteLine($"   Tamano: {mascota.Tamaño}");
            Console.WriteLine($"   Color: {mascota.Color}");
            Console.WriteLine($"   Edad: {mascota.Edad} anos");
            Console.WriteLine($"   Vacunas: {(mascota.Vacunas ? "Si" : "No")}");
            Console.WriteLine($"   Estado: {(mascota.Disponible ? "Disponible" : "Adoptada")}");
            Console.WriteLine($"   Fecha de registro: {mascota.FechaRegistro:dd/MM/yyyy}");
            if (!string.IsNullOrEmpty(mascota.Descripcion))
                Console.WriteLine($"   Descripcion: {mascota.Descripcion}");
            Console.WriteLine("   " + new string('-', 50));
        }
    }
}
