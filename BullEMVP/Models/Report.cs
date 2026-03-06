namespace BulleMVP.Models
{
    public class Reporte
    {
        public int Id { get; set; }
        public string RobotId { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; }
        public double Latitud { get; set; }
        public double Longitud { get; set; }
        public int NivelComedero { get; set; }
        public string ImagenUrl { get; set; } = string.Empty;
        public double Temperatura { get; set; }
        public string ClimaDescripcion { get; set; } = string.Empty;
        public double Humedad { get; set; }
        public string Ciudad { get; set; } = string.Empty;
    }
}