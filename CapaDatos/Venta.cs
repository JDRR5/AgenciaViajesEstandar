using System;

namespace CapaDatos
{
    /// <summary>
    /// Clase que representa una venta en el sistema.
    /// </summary>
    public class Venta
    {
        public int IdVenta { get; set; }
        public int IdCliente { get; set; }
        public DateTime FechaVenta { get; set; }
        public DateTime FechaViaje { get; set; }
        public string Origen { get; set; }
        public string Destino { get; set; }
        public int Cantidad { get; set; }
        public decimal ValorTiquete { get; set; }
        public decimal Total { get; set; }
        
        // Propiedad de navegación para el cliente
        public virtual Cliente Cliente { get; set; }
    }


    //<!------------- seguir aca abajo con lo demas ------------- !>//

    
}
