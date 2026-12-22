
using Microsoft.EntityFrameworkCore;
using SistemaFlota.DTOs.Produccion.PlanosMecanicos.Perforadores;

using DistribucionEntidad =
    SistemaFlota.Models.Produccion.PlanosMecanicos.Perforadores.DistribucionPerforadores;

using DetalleDistribucionEntidad =
    SistemaFlota.Models.Produccion.PlanosMecanicos.Perforadores.DistribucionPerforadorDetalle;

namespace SistemaFlota.Services.Produccion.PlanosMecanicos.Perforadores.DistribucionPerforadores
{
    public class DistribucionPerforadoresService : IDistribucionPerforadoresService
    {
        private readonly AppDbContext _context;

        public DistribucionPerforadoresService(AppDbContext context)
        {
            _context = context;
        }

        // OBTENER TODAS LAS DISTRIBUCIONES
        public async Task<List<DistribucionPerforadoresDto>> ObtenerAsync()
        {
            var distribuciones = await _context.DistribucionesPerforadores
                .AsNoTracking()
                .Where(x => x.Activa)
                .Include(x => x.Perforaciones)
                .OrderBy(x => x.Nombre)
                .ToListAsync();

            return distribuciones
                .Select(x => MapearDto(x))
                .ToList();
        }

        // OBTENER DISTRIBUCIÓN POR ID
        public async Task<DistribucionPerforadoresDto?> ObtenerPorIdAsync(int id)
        {
            var distribucion = await _context.DistribucionesPerforadores
                .AsNoTracking()
                .Include(x => x.Perforaciones)
                .FirstOrDefaultAsync(x => x.Id == id && x.Activa);

            if (distribucion == null)
                return null;

            return MapearDto(distribucion);
        }

        // CREAR DISTRIBUCIÓN
        public async Task<DistribucionPerforadoresDto> CrearAsync(
            CrearDistribucionPerforadoresDto dto)
        {
            ValidarDistribucion(dto);

            var distribucion = new DistribucionEntidad
            {
                Nombre = dto.Nombre.Trim(),
                Descripcion = dto.Descripcion?.Trim(),
                AnchoReferencia = dto.AnchoReferencia,
                LargoReferencia = dto.LargoReferencia,
                Activa = true,
                FechaCreacion = DateTime.UtcNow,

                Perforaciones = dto.Perforaciones
                    .Select(CrearDetalle)
                    .ToList()
            };

            _context.DistribucionesPerforadores.Add(distribucion);

            await _context.SaveChangesAsync();

            return MapearDto(distribucion);
        }

        // ACTUALIZAR DISTRIBUCIÓN
        public async Task<DistribucionPerforadoresDto?> ActualizarAsync(
            int id,
            CrearDistribucionPerforadoresDto dto)
        {
            ValidarDistribucion(dto);

            var distribucion = await _context.DistribucionesPerforadores
                .Include(x => x.Perforaciones)
                .FirstOrDefaultAsync(x => x.Id == id && x.Activa);

            if (distribucion == null)
                return null;

            distribucion.Nombre = dto.Nombre.Trim();
            distribucion.Descripcion = dto.Descripcion?.Trim();
            distribucion.AnchoReferencia = dto.AnchoReferencia;
            distribucion.LargoReferencia = dto.LargoReferencia;

            _context.DistribucionesPerforadoresDetalles.RemoveRange(
                distribucion.Perforaciones);

            distribucion.Perforaciones = dto.Perforaciones
                .Select(CrearDetalle)
                .ToList();

            await _context.SaveChangesAsync();

            return MapearDto(distribucion);
        }

        // ELIMINAR DISTRIBUCIÓN (DESACTIVACIÓN LÓGICA)
        public async Task<bool> EliminarAsync(int id)
        {
            var distribucion = await _context.DistribucionesPerforadores
                .FirstOrDefaultAsync(x => x.Id == id && x.Activa);

            if (distribucion == null)
                return false;

            distribucion.Activa = false;

            await _context.SaveChangesAsync();

            return true;
        }

        // CONSTRUIR DETALLE DE DISTRIBUCIÓN
        private static DetalleDistribucionEntidad CrearDetalle(
            DistribucionPerforadorDetalleDto dto)
        {
            return new DetalleDistribucionEntidad
            {
                PerforadorId = dto.PerforadorId,
                Nombre = dto.Nombre.Trim(),
                Tipo = dto.Tipo.Trim(),
                PosicionX = dto.PosicionX,
                PosicionY = dto.PosicionY,
                Ancho = dto.Ancho,
                Alto = dto.Alto,
                SeparacionMicro = dto.SeparacionMicro,
                MedirDesdeX = dto.MedirDesdeX,
                MedirDesdeY = dto.MedirDesdeY,
                DistanciaX = dto.DistanciaX,
                DistanciaY = dto.DistanciaY,
                Fija = dto.Fija,
                Orientacion = dto.Orientacion,
                FechaCreacion = DateTime.UtcNow
            };
        }

        // MAPEAR DISTRIBUCIÓN A DTO
        private static DistribucionPerforadoresDto MapearDto(
            DistribucionEntidad distribucion)
        {
            return new DistribucionPerforadoresDto
            {
                Id = distribucion.Id,
                Nombre = distribucion.Nombre,
                Descripcion = distribucion.Descripcion,
                AnchoReferencia = distribucion.AnchoReferencia,
                LargoReferencia = distribucion.LargoReferencia,
                Activa = distribucion.Activa,
                FechaCreacion = distribucion.FechaCreacion,

                Perforaciones = distribucion.Perforaciones
                    .Select(x => new DistribucionPerforadorDetalleDto
                    {
                        PerforadorId = x.PerforadorId,
                        Nombre = x.Nombre,
                        Tipo = x.Tipo,
                        PosicionX = x.PosicionX,
                        PosicionY = x.PosicionY,
                        Ancho = x.Ancho,
                        Alto = x.Alto,
                        SeparacionMicro = x.SeparacionMicro,
                        MedirDesdeX = x.MedirDesdeX,
                        MedirDesdeY = x.MedirDesdeY,
                        DistanciaX = x.DistanciaX,
                        DistanciaY = x.DistanciaY,
                        Fija = x.Fija,
                        Orientacion = x.Orientacion
                    })
                    .ToList()
            };
        }

        // VALIDAR DISTRIBUCIÓN
        private static void ValidarDistribucion(
            CrearDistribucionPerforadoresDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Nombre))
                throw new ArgumentException(
                    "El nombre de la distribución es obligatorio.");

            if (dto.AnchoReferencia <= 0 || dto.LargoReferencia <= 0)
                throw new ArgumentException(
                    "Las dimensiones de referencia deben ser mayores que cero.");

            if (dto.Perforaciones == null || !dto.Perforaciones.Any())
                throw new ArgumentException(
                    "La distribución debe contener al menos un perforador.");

            foreach (var perforacion in dto.Perforaciones)
            {
                if (string.IsNullOrWhiteSpace(perforacion.Nombre))
                    throw new ArgumentException(
                        "Cada perforación debe tener un nombre.");

                if (perforacion.PosicionX < 0 || perforacion.PosicionX > 1 ||
                    perforacion.PosicionY < 0 || perforacion.PosicionY > 1)
                    throw new ArgumentException(
                        "Las posiciones relativas deben estar entre 0 y 1.");

                if (perforacion.Ancho <= 0 || perforacion.Alto <= 0)
                    throw new ArgumentException(
                        "El ancho y alto de cada perforador deben ser mayores que cero.");

                if (perforacion.SeparacionMicro < 0)
                    throw new ArgumentException(
                        "La separación del microperforado no puede ser negativa.");
            }
        }
    }
}
