namespace api1.Data
{
    public class Ingreso
    {
        public int IdIngreso { get; set; }
        public int? IdEmpleado { get; set; }
        public decimal Salario { get; set; }
        public DateTime Fecha { get; set; }
    }
}
