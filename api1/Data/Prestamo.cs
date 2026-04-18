namespace api1.Data
{
    public class Prestamo
    {
        public int IdPrestamo { get; set; }
        public int? IdAsociado { get; set; }
        public decimal Monto { get; set; }
        public decimal Interes { get; set; }
        public string? Estado { get; set; }
        public DateTime Fecha { get; set; }
    }
}
