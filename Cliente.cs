namespace PersonasCRUD
{
    public class Cliente
    {
        public int Id_Cliente { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Documento { get; set; } = string.Empty; // UNIQUE en la BD
        public string? Telefono { get; set; }
        public string? Direccion { get; set; }
        public string? Correo { get; set; }
        public DateTime Fecha_Registro { get; set; }
        public int Estado { get; set; } = 1; // 1=activo
    }
}
