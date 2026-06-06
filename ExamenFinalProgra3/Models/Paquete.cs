using System.ComponentModel.DataAnnotations;

namespace ExamenFinalProgra3.Models
{
    public class Paquete
    {
        public int Id { get; set; }
        public string Descripcion { get; set; } = string.Empty;
        public double Peso { get; set; }

        public int ClienteId { get; set; }
        public Cliente Cliente { get; set; } = null!;

        public string Estado { get; set; } = "Pendiente";
        public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
    }
}
