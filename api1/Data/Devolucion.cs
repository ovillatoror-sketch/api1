namespace api1.Data
{
    public class Devolucion
    {
        public int IdDevolucion { get; set; }
        public int? IdAsociado { get; set; }
        public decimal Monto { get; set; }
        public DateTime Fecha { get; set; }
    }
}
