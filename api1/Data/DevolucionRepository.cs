using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Dapper;

namespace api1.Data
{
    public class DevolucionRepository : IDevolucionRepository
    {
        private readonly IDbConnection _db;
        public DevolucionRepository(IDbConnection db) { _db = db; }

        public async Task<IEnumerable<Devolucion>> GetAllAsync()
        {
            var sql = "SELECT id_devolucion AS IdDevolucion, id_asociado AS IdAsociado, monto AS Monto, fecha AS Fecha FROM devoluciones";
            return await _db.QueryAsync<Devolucion>(sql);
        }

        public async Task<Devolucion?> GetByIdAsync(int id)
        {
            var sql = "SELECT id_devolucion AS IdDevolucion, id_asociado AS IdAsociado, monto AS Monto, fecha AS Fecha FROM devoluciones WHERE id_devolucion = :Id";
            return await _db.QueryFirstOrDefaultAsync<Devolucion>(sql, new { Id = id });
        }

        public async Task<int> CreateAsync(Devolucion item)
        {
            var sql = "INSERT INTO devoluciones (id_asociado, monto, fecha) VALUES (:IdAsociado, :Monto, :Fecha) RETURNING id_devolucion INTO :Id";
            var p = new DynamicParameters();
            p.Add("IdAsociado", item.IdAsociado);
            p.Add("Monto", item.Monto);
            p.Add("Fecha", item.Fecha);
            p.Add("Id", dbType: DbType.Int32, direction: ParameterDirection.Output);
            await _db.ExecuteAsync(sql, p);
            item.IdDevolucion = p.Get<int>("Id");
            return item.IdDevolucion;
        }

        public async Task<int> UpdateAsync(Devolucion item)
        {
            var sql = "UPDATE devoluciones SET id_asociado = :IdAsociado, monto = :Monto, fecha = :Fecha WHERE id_devolucion = :IdDevolucion";
            return await _db.ExecuteAsync(sql, item);
        }

        public async Task<int> DeleteAsync(int id)
        {
            var sql = "DELETE FROM devoluciones WHERE id_devolucion = :Id";
            return await _db.ExecuteAsync(sql, new { Id = id });
        }
    }
}
