namespace PersonasCRUD
{
    public interface IEmpleadoRepository : IGenericRepository<Empleado>
    {
        Task<Empleado?> GetByDocumentoAsync(string documento);
        
    }
}
