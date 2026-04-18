namespace api1.Data
{
    public class Ahorro
    {
        public int IdAhorro { get; set; }
        public int? IdAsociado { get; set; }
        public decimal Monto { get; set; }
        public DateTime Fecha { get; set; }
    }
}
