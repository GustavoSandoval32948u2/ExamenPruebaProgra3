namespace ExamenFinalProgra3.DTOs;

public class PaqueteCreateDto
{
    public string Descripcion { get; set; } = string.Empty;
    public double Peso { get; set; }
    public int ClienteId { get; set; }
    public DateTime FechaCreacion { get; set; }
    public string Estado { get; set; } = string.Empty;
}