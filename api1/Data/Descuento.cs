namespace api1.Data
{
    public class Descuento
    {
        public int IdDescuento { get; set; }
        public int? IdEmpleado { get; set; }
        public decimal Monto { get; set; }
        public DateTime Fecha { get; set; }
    }
}
