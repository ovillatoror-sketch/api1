using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Dapper;

namespace api1.Data
{
    public class PlanillaRepository : IPlanillaRepository
    {
        private readonly IDbConnection _db;
        public PlanillaRepository(IDbConnection db) { _db = db; }

        public async Task<IEnumerable<Planilla>> GetAllAsync()
        {
            var sql = "SELECT id_planilla AS IdPlanilla, fecha AS Fecha FROM planilla";
            return await _db.QueryAsync<Planilla>(sql);
        }

        public async Task<Planilla?> GetByIdAsync(int id)
        {
            var sql = "SELECT id_planilla AS IdPlanilla, fecha AS Fecha FROM planilla WHERE id_planilla = :Id";
            return await _db.QueryFirstOrDefaultAsync<Planilla>(sql, new { Id = id });
        }

        public async Task<int> CreateAsync(Planilla item)
        {
            var sql = "INSERT INTO planilla (fecha) VALUES (:Fecha) RETURNING id_planilla INTO :Id";
            var p = new DynamicParameters();
            p.Add("Fecha", item.Fecha);
            p.Add("Id", dbType: DbType.Int32, direction: ParameterDirection.Output);
            await _db.ExecuteAsync(sql, p);
            item.IdPlanilla = p.Get<int>("Id");
            return item.IdPlanilla;
        }

        public async Task<int> CrearPlanillaSPAsync(System.DateTime fecha)
        {
            // Call stored procedure crear_planilla(p_fecha DATE)
            var param = new DynamicParameters();
            param.Add("p_fecha", fecha, DbType.Date);
            await _db.ExecuteAsync("BEGIN crear_planilla(:p_fecha); END;", param);

            // After execution, fetch the most recent planilla with that date
            var sql = "SELECT id_planilla FROM planilla WHERE fecha = :Fecha ORDER BY id_planilla DESC";
            var id = await _db.QueryFirstOrDefaultAsync<int?>(sql, new { Fecha = fecha });
            return id ?? 0;
        }

        public async Task<int> UpdateAsync(Planilla item)
        {
            var sql = "UPDATE planilla SET fecha = :Fecha WHERE id_planilla = :IdPlanilla";
            return await _db.ExecuteAsync(sql, item);
        }

        public async Task<int> DeleteAsync(int id)
        {
            var sql = "DELETE FROM planilla WHERE id_planilla = :Id";
            return await _db.ExecuteAsync(sql, new { Id = id });
        }
    }
}
