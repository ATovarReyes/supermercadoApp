using System;

namespace PersonasCRUD
{
    public class Producto
    {
        public int Id_Producto { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string? Descripcion { get; set; }
        public decimal Precio { get; set; }
        public int Stock { get; set; }
        public int Id_Categoria { get; set; }
        public int Id_Proveedor { get; set; }
        public DateTime Fecha_Ingreso { get; set; }
        public int Estado { get; set; } = 1; // 1=activo, 0=inactivo
    }
}
