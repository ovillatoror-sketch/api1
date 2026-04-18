namespace api1.Data
{
    public class Abono
    {
        public int IdAbono { get; set; }
        public int? IdPrestamo { get; set; }
        public int? IdAsociado { get; set; }
        public decimal Monto { get; set; }
        public DateTime Fecha { get; set; }
        public int? IdPlanilla { get; set; }
    }
}
