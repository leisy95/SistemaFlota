
using Microsoft.EntityFrameworkCore;
using SistemaFlota.DTOs.Produccion.PlanosMecanicos.Perforadores;
using SistemaFlota.Models.Produccion.PlanosMecanicos.Perforadores;

namespace SistemaFlota.Services.Produccion.PlanosMecanicos.Perforadores
{
    public class PerforadorService : IPerforadorService
    {
        private readonly AppDbContext _context;

        public PerforadorService(AppDbContext context)
        {
            _context = context;
        }

        // LISTAR PERFORADORES ACTIVOS
        public async Task<List<PerforadorDto>> ObtenerAsync()
        {
            return await _context.Perforadores
                .AsNoTracking()
                .Where(x => x.Activo)
                .OrderBy(x => x.Nombre)
                .Select(x => MapearDto(x))
                .ToListAsync();
        }

        // CONSULTAR POR ID
        public async Task<PerforadorDto?> ObtenerPorIdAsync(int id)
        {
            var perforador = await _context.Perforadores
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id && x.Activo);

            return perforador == null ? null : MapearDto(perforador);
        }

        // CREAR
        public async Task<PerforadorDto> CrearAsync(CrearPerforadorDto dto)
        {
            Validar(
                dto.Nombre,
                dto.Tipo,
                dto.Ancho,
                dto.Alto,
                dto.SeparacionMicro,
                dto.Orientacion
            );

            var perforador = new Perforador
            {
                Nombre = dto.Nombre.Trim(),
                Tipo = dto.Tipo.Trim(),
                Ancho = dto.Ancho,
                Alto = dto.Alto,
                SeparacionMicro = dto.SeparacionMicro,
                Orientacion = dto.Orientacion.Trim(),
                Activo = true,
                FechaCreacion = DateTime.UtcNow
            };

            _context.Perforadores.Add(perforador);

            await _context.SaveChangesAsync();

            return MapearDto(perforador);
        }

        // ACTUALIZAR
        public async Task<bool> ActualizarAsync(
            int id,
            ActualizarPerforadorDto dto)
        {
            var perforador = await _context.Perforadores
                .FirstOrDefaultAsync(x => x.Id == id && x.Activo);

            if (perforador == null)
                throw new KeyNotFoundException("El perforador no existe.");

            Validar(
                dto.Nombre,
                dto.Tipo,
                dto.Ancho,
                dto.Alto,
                dto.SeparacionMicro,
                dto.Orientacion
            );

            perforador.Nombre = dto.Nombre.Trim();
            perforador.Tipo = dto.Tipo.Trim();
            perforador.Ancho = dto.Ancho;
            perforador.Alto = dto.Alto;
            perforador.SeparacionMicro = dto.SeparacionMicro;
            perforador.Orientacion = dto.Orientacion.Trim();

            await _context.SaveChangesAsync();

            return true;
        }

        // DESACTIVAR LÓGICAMENTE
        public async Task<bool> EliminarAsync(int id)
        {
            var perforador = await _context.Perforadores
                .FirstOrDefaultAsync(x => x.Id == id && x.Activo);

            if (perforador == null)
                throw new KeyNotFoundException("El perforador no existe.");

            perforador.Activo = false;

            await _context.SaveChangesAsync();

            return true;
        }

        // VALIDACIONES
        private static void Validar(
            string nombre,
            string tipo,
            decimal ancho,
            decimal alto,
            decimal separacionMicro,
            string orientacion)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                throw new ArgumentException(
                    "El nombre del perforador es obligatorio.");

            var tiposPermitidos = new[]
            {
                "Circular",
                "Media luna",
                "Microperforado"
            };

            if (!tiposPermitidos.Contains(
                tipo?.Trim(),
                StringComparer.OrdinalIgnoreCase))
            {
                throw new ArgumentException(
                    "El tipo de perforador no es válido.");
            }

            if (ancho <= 0 || alto <= 0)
                throw new ArgumentException(
                    "El ancho y el alto deben ser mayores que cero.");

            if (separacionMicro < 0)
                throw new ArgumentException(
                    "La separación no puede ser negativa.");

            if (string.IsNullOrWhiteSpace(orientacion))
                throw new ArgumentException(
                    "La orientación es obligatoria.");
        }

        // MAPEAR DTO
        private static PerforadorDto MapearDto(Perforador x)
        {
            return new PerforadorDto
            {
                Id = x.Id,
                Nombre = x.Nombre,
                Tipo = x.Tipo,
                Ancho = x.Ancho,
                Alto = x.Alto,
                SeparacionMicro = x.SeparacionMicro,
                Orientacion = x.Orientacion,
                Activo = x.Activo
            };
        }
    }
}
