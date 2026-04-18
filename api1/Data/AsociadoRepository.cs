using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Dapper;

namespace api1.Data
{
    public class AsociadoRepository : IAsociadoRepository
    {
        private readonly IDbConnection _db;
        public AsociadoRepository(IDbConnection db) { _db = db; }

        public async Task<IEnumerable<Asociado>> GetAllAsync()
        {
            var sql = "SELECT id_asociado AS IdAsociado, id_empleado AS IdEmpleado FROM asociados";
            return await _db.QueryAsync<Asociado>(sql);
        }

        public async Task<Asociado?> GetByIdAsync(int id)
        {
            var sql = "SELECT id_asociado AS IdAsociado, id_empleado AS IdEmpleado FROM asociados WHERE id_asociado = :Id";
            return await _db.QueryFirstOrDefaultAsync<Asociado>(sql, new { Id = id });
        }

        public async Task<int> CreateAsync(Asociado item)
        {
            var sql = "INSERT INTO asociados (id_empleado) VALUES (:IdEmpleado) RETURNING id_asociado INTO :Id";
            var p = new DynamicParameters();
            p.Add("IdEmpleado", item.IdEmpleado);
            p.Add("Id", dbType: DbType.Int32, direction: ParameterDirection.Output);
            await _db.ExecuteAsync(sql, p);
            item.IdAsociado = p.Get<int>("Id");
            return item.IdAsociado;
        }

        public async Task<int> UpdateAsync(Asociado item)
        {
            var sql = "UPDATE asociados SET id_empleado = :IdEmpleado WHERE id_asociado = :IdAsociado";
            return await _db.ExecuteAsync(sql, item);
        }

        public async Task<int> DeleteAsync(int id)
        {
            var sql = "DELETE FROM asociados WHERE id_asociado = :Id";
            return await _db.ExecuteAsync(sql, new { Id = id });
        }
    }
}
