namespace PersonasCRUD
{
    public class Venta
    {
        public int Id_Venta { get; set; }
        public DateTime Fecha_Venta { get; set; }
        public int Id_Cliente { get; set; }
        public int Id_Empleado { get; set; }
        public decimal Total { get; set; }
        public string Metodo_Pago { get; set; } = string.Empty;
        public int Estado { get; set; } = 1; // 1=activo, 0=anulado
    }
}
