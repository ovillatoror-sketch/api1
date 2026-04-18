using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Dapper;

namespace api1.Data
{
    public class DescuentoRepository : IDescuentoRepository
    {
        private readonly IDbConnection _db;
        public DescuentoRepository(IDbConnection db) { _db = db; }

        public async Task<IEnumerable<Descuento>> GetAllAsync()
        {
            var sql = "SELECT id_descuento AS IdDescuento, id_empleado AS IdEmpleado, monto AS Monto, fecha AS Fecha FROM descuentos";
            return await _db.QueryAsync<Descuento>(sql);
        }

        public async Task<Descuento?> GetByIdAsync(int id)
        {
            var sql = "SELECT id_descuento AS IdDescuento, id_empleado AS IdEmpleado, monto AS Monto, fecha AS Fecha FROM descuentos WHERE id_descuento = :Id";
            return await _db.QueryFirstOrDefaultAsync<Descuento>(sql, new { Id = id });
        }

        public async Task<int> CreateAsync(Descuento item)
        {
            var sql = "INSERT INTO descuentos (id_descuento, id_empleado, monto, fecha) VALUES (:IdDescuento, :IdEmpleado, :Monto, :Fecha)";
            return await _db.ExecuteAsync(sql, item);
        }

        public async Task<int> UpdateAsync(Descuento item)
        {
            var sql = "UPDATE descuentos SET id_empleado = :IdEmpleado, monto = :Monto, fecha = :Fecha WHERE id_descuento = :IdDescuento";
            return await _db.ExecuteAsync(sql, item);
        }

        public async Task<int> DeleteAsync(int id)
        {
            var sql = "DELETE FROM descuentos WHERE id_descuento = :Id";
            return await _db.ExecuteAsync(sql, new { Id = id });
        }
    }
}
