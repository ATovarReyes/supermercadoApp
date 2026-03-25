using System.Collections.Generic;
using System.Threading.Tasks;

namespace PersonasCRUD
{
    public interface IDetalleVentaRepository : IGenericRepository<Detalle_Venta>
    {
        Task<IEnumerable<Detalle_Venta>> GetByVentaAsync(int idVenta);
    }
}
