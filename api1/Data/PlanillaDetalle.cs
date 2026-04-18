namespace api1.Data
{
    public class PlanillaDetalle
    {
        public int IdDetalle { get; set; }
        public int? IdPlanilla { get; set; }
        public int? IdEmpleado { get; set; }
        public decimal Salario { get; set; }
        public decimal Ahorro { get; set; }
        public decimal Descuento { get; set; }
    }
}
