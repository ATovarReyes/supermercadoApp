namespace PersonasCRUD
{
    public class Empleado
    {
        public int Id_Empleado { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Documento { get; set; } = string.Empty;  
        public string Cargo { get; set; } = string.Empty;
        public string? Telefono { get; set; }
        public string? Correo { get; set; }
        public DateTime Fecha_Contratacion { get; set; }
        public decimal? Salario { get; set; }
        public int Estado { get; set; } = 1; 
    }
}
