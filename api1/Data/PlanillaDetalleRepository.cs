using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Dapper;

namespace api1.Data
{
    public class PlanillaDetalleRepository : IPlanillaDetalleRepository
    {
        private readonly IDbConnection _db;
        public PlanillaDetalleRepository(IDbConnection db) { _db = db; }

        public async Task<IEnumerable<PlanillaDetalle>> GetAllAsync()
        {
            var sql = "SELECT id_detalle AS IdDetalle, id_planilla AS IdPlanilla, id_empleado AS IdEmpleado, salario AS Salario, ahorro AS Ahorro, descuento AS Descuento FROM planilla_detalle";
            return await _db.QueryAsync<PlanillaDetalle>(sql);
        }

        public async Task<PlanillaDetalle?> GetByIdAsync(int id)
        {
            var sql = "SELECT id_detalle AS IdDetalle, id_planilla AS IdPlanilla, id_empleado AS IdEmpleado, salario AS Salario, ahorro AS Ahorro, descuento AS Descuento FROM planilla_detalle WHERE id_detalle = :Id";
            return await _db.QueryFirstOrDefaultAsync<PlanillaDetalle>(sql, new { Id = id });
        }

        public async Task<int> CreateAsync(PlanillaDetalle item)
        {
            var sql = "INSERT INTO planilla_detalle (id_planilla, id_empleado, salario, ahorro, descuento) VALUES (:IdPlanilla, :IdEmpleado, :Salario, :Ahorro, :Descuento) RETURNING id_detalle INTO :Id";
            var p = new DynamicParameters();
            p.Add("IdPlanilla", item.IdPlanilla);
            p.Add("IdEmpleado", item.IdEmpleado);
            p.Add("Salario", item.Salario);
            p.Add("Ahorro", item.Ahorro);
            p.Add("Descuento", item.Descuento);
            p.Add("Id", dbType: DbType.Int32, direction: ParameterDirection.Output);
            await _db.ExecuteAsync(sql, p);
            item.IdDetalle = p.Get<int>("Id");
            return item.IdDetalle;
        }

        public async Task<int> UpdateAsync(PlanillaDetalle item)
        {
            var sql = "UPDATE planilla_detalle SET id_planilla = :IdPlanilla, id_empleado = :IdEmpleado, salario = :Salario, ahorro = :Ahorro, descuento = :Descuento WHERE id_detalle = :IdDetalle";
            return await _db.ExecuteAsync(sql, item);
        }

        public async Task<int> DeleteAsync(int id)
        {
            var sql = "DELETE FROM planilla_detalle WHERE id_detalle = :Id";
            return await _db.ExecuteAsync(sql, new { Id = id });
        }
    }
}
