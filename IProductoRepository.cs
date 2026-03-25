namespace PersonasCRUD
{
    
    public interface IProductoRepository : IGenericRepository<Producto>
    {
        
        Task<IEnumerable<Producto>> SearchByNameAsync(string name);
        Task<IEnumerable<Producto>> GetByCategoriaAsync(int idCategoria);
        Task<IEnumerable<Producto>> GetByProveedorAsync(int idProveedor);
        Task<IEnumerable<Producto>> GetLowStockAsync(int threshold);
    }
}
