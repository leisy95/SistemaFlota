using SistemaFlota.DTOs.Costos.Inventario.InventarioUnidades;

namespace SistemaFlota.Services.Costos.Inventario.InventarioUnidades
{
    public class InventarioUnidadService : IInventarioUnidadService
    {
        private readonly AppDbContext _context;

        public InventarioUnidadService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<ResultadoInventarioUnidadDto> ObtenerInventarioAsync(
            FiltroInventarioUnidadDto filtro)
        {
            // La consulta y los filtros se implementarán aquí.
            throw new NotImplementedException();
        }
    }
}
