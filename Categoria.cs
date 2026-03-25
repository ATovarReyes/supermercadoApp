namespace PersonasCRUD
{
    public class Categoria
    {
        public int Id_Categoria { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string? Descripcion { get; set; }
        public int Estado { get; set; } = 1; // 1=activo, 0=inactivo
    }
}
