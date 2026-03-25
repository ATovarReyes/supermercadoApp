namespace PersonasCRUD
{
    public interface IClienteRepository : IGenericRepository<Cliente>
    {
        Task<Cliente?> GetByDocumentoAsync(string documento);
        
    }
}
