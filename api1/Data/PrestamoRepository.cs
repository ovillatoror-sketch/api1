using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Dapper;

namespace api1.Data
{
    public class PrestamoRepository : IPrestamoRepository
    {
        private readonly IDbConnection _db;
        public PrestamoRepository(IDbConnection db) { _db = db; }

        public async Task<IEnumerable<Prestamo>> GetAllAsync()
        {
            var sql = "SELECT id_prestamo AS IdPrestamo, id_asociado AS IdAsociado, monto AS Monto, interes AS Interes, estado AS Estado, fecha AS Fecha FROM prestamos";
            return await _db.QueryAsync<Prestamo>(sql);
        }

        public async Task<Prestamo?> GetByIdAsync(int id)
        {
            var sql = "SELECT id_prestamo AS IdPrestamo, id_asociado AS IdAsociado, monto AS Monto, interes AS Interes, estado AS Estado, fecha AS Fecha FROM prestamos WHERE id_prestamo = :Id";
            return await _db.QueryFirstOrDefaultAsync<Prestamo>(sql, new { Id = id });
        }

        public async Task<int> CreateAsync(Prestamo item)
        {
            var sql = "INSERT INTO prestamos (id_asociado, monto, interes, estado, fecha) VALUES (:IdAsociado, :Monto, :Interes, :Estado, :Fecha) RETURNING id_prestamo INTO :Id";
            var p = new DynamicParameters();
            p.Add("IdAsociado", item.IdAsociado);
            p.Add("Monto", item.Monto);
            p.Add("Interes", item.Interes);
            p.Add("Estado", item.Estado);
            p.Add("Fecha", item.Fecha);
            p.Add("Id", dbType: DbType.Int32, direction: ParameterDirection.Output);
            await _db.ExecuteAsync(sql, p);
            item.IdPrestamo = p.Get<int>("Id");
            return item.IdPrestamo;
        }

        public async Task<int> UpdateAsync(Prestamo item)
        {
            var sql = "UPDATE prestamos SET id_asociado = :IdAsociado, monto = :Monto, interes = :Interes, estado = :Estado, fecha = :Fecha WHERE id_prestamo = :IdPrestamo";
            return await _db.ExecuteAsync(sql, item);
        }

        public async Task<int> DeleteAsync(int id)
        {
            var sql = "DELETE FROM prestamos WHERE id_prestamo = :Id";
            return await _db.ExecuteAsync(sql, new { Id = id });
        }
    }
}
