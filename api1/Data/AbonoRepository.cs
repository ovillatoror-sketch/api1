using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Dapper;

namespace api1.Data
{
    public class AbonoRepository : IAbonoRepository
    {
        private readonly IDbConnection _db;
        public AbonoRepository(IDbConnection db) { _db = db; }

        public async Task<IEnumerable<Abono>> GetAllAsync()
        {
            var sql = "SELECT id_abono AS IdAbono, id_prestamo AS IdPrestamo, id_asociado AS IdAsociado, monto AS Monto, fecha AS Fecha, id_planilla AS IdPlanilla FROM abonos";
            return await _db.QueryAsync<Abono>(sql);
        }

        public async Task<Abono?> GetByIdAsync(int id)
        {
            var sql = "SELECT id_abono AS IdAbono, id_prestamo AS IdPrestamo, id_asociado AS IdAsociado, monto AS Monto, fecha AS Fecha, id_planilla AS IdPlanilla FROM abonos WHERE id_abono = :Id";
            return await _db.QueryFirstOrDefaultAsync<Abono>(sql, new { Id = id });
        }

        public async Task<int> CreateAsync(Abono item)
        {
            var sql = "INSERT INTO abonos (id_prestamo, id_asociado, monto, fecha, id_planilla) VALUES (:IdPrestamo, :IdAsociado, :Monto, :Fecha, :IdPlanilla) RETURNING id_abono INTO :Id";
            var p = new DynamicParameters();
            p.Add("IdPrestamo", item.IdPrestamo);
            p.Add("IdAsociado", item.IdAsociado);
            p.Add("Monto", item.Monto);
            p.Add("Fecha", item.Fecha);
            p.Add("IdPlanilla", item.IdPlanilla);
            p.Add("Id", dbType: DbType.Int32, direction: ParameterDirection.Output);
            await _db.ExecuteAsync(sql, p);
            item.IdAbono = p.Get<int>("Id");
            return item.IdAbono;
        }

        public async Task<int> UpdateAsync(Abono item)
        {
            var sql = "UPDATE abonos SET id_prestamo = :IdPrestamo, id_asociado = :IdAsociado, monto = :Monto, fecha = :Fecha, id_planilla = :IdPlanilla WHERE id_abono = :IdAbono";
            return await _db.ExecuteAsync(sql, item);
        }

        public async Task<int> DeleteAsync(int id)
        {
            var sql = "DELETE FROM abonos WHERE id_abono = :Id";
            return await _db.ExecuteAsync(sql, new { Id = id });
        }
    }
}
