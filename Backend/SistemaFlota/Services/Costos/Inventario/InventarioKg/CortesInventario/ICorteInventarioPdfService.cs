namespace SistemaFlota.Services.Costos.Inventario.InventarioKg.CortesInventario
{
    public interface ICorteInventarioPdfService { Task<byte[]> GenerarPdfAsync(
        string? material, 
        string? proveedor
        ); 
    }
}