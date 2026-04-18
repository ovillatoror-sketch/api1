using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Dapper;

namespace api1.Data
{
    public class AhorroRepository : IAhorroRepository
    {
        private readonly IDbConnection _db;
        public AhorroRepository(IDbConnection db) { _db = db; }

        public async Task<IEnumerable<Ahorro>> GetAllAsync()
        {
            var sql = "SELECT id_ahorro AS IdAhorro, id_asociado AS IdAsociado, monto AS Monto, fecha AS Fecha FROM ahorro";
            return await _db.QueryAsync<Ahorro>(sql);
        }

        public async Task<Ahorro?> GetByIdAsync(int id)
        {
            var sql = "SELECT id_ahorro AS IdAhorro, id_asociado AS IdAsociado, monto AS Monto, fecha AS Fecha FROM ahorro WHERE id_ahorro = :Id";
            return await _db.QueryFirstOrDefaultAsync<Ahorro>(sql, new { Id = id });
        }

        public async Task<int> CreateAsync(Ahorro item)
        {
            var sql = "INSERT INTO ahorro (id_asociado, monto, fecha) VALUES (:IdAsociado, :Monto, :Fecha) RETURNING id_ahorro INTO :Id";
            var p = new DynamicParameters();
            p.Add("IdAsociado", item.IdAsociado);
            p.Add("Monto", item.Monto);
            p.Add("Fecha", item.Fecha);
            p.Add("Id", dbType: DbType.Int32, direction: ParameterDirection.Output);
            await _db.ExecuteAsync(sql, p);
            item.IdAhorro = p.Get<int>("Id");
            return item.IdAhorro;
        }

        public async Task<int> UpdateAsync(Ahorro item)
        {
            var sql = "UPDATE ahorro SET id_asociado = :IdAsociado, monto = :Monto, fecha = :Fecha WHERE id_ahorro = :IdAhorro";
            return await _db.ExecuteAsync(sql, item);
        }

        public async Task<int> DeleteAsync(int id)
        {
            var sql = "DELETE FROM ahorro WHERE id_ahorro = :Id";
            return await _db.ExecuteAsync(sql, new { Id = id });
        }
    }
}
