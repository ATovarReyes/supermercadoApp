using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PersonasCRUD
{
    public interface IVentaRepository : IGenericRepository<Venta>
    {
        // Crea una venta con sus detalles en una transacción:
        // - Valida cliente, empleado, productos, stock
        // - Usa el precio actual del producto
        // - Descuenta stock
        // - Calcula total
        Task<Venta> CreateSaleAsync(
            int idCliente,
            int idEmpleado,
            string metodoPago,
            IEnumerable<(int IdProducto, int Cantidad)> detalles);

        // Obtiene ventas por rango de fechas (inclusive)
        Task<IEnumerable<Venta>> GetByFechaAsync(DateTime desde, DateTime hasta);

        // Devuelve los detalles de una venta
        Task<IEnumerable<Detalle_Venta>> GetDetallesAsync(int idVenta);
    }
}
