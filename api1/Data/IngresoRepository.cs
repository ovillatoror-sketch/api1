using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Dapper;

namespace api1.Data
{
    public class IngresoRepository : IIngresoRepository
    {
        private readonly IDbConnection _db;
        public IngresoRepository(IDbConnection db) { _db = db; }

        public async Task<IEnumerable<Ingreso>> GetAllAsync()
        {
            var sql = "SELECT id_ingreso AS IdIngreso, id_empleado AS IdEmpleado, salario AS Salario, fecha AS Fecha FROM ingresos";
            return await _db.QueryAsync<Ingreso>(sql);
        }

        public async Task<Ingreso?> GetByIdAsync(int id)
        {
            var sql = "SELECT id_ingreso AS IdIngreso, id_empleado AS IdEmpleado, salario AS Salario, fecha AS Fecha FROM ingresos WHERE id_ingreso = :Id";
            return await _db.QueryFirstOrDefaultAsync<Ingreso>(sql, new { Id = id });
        }

        public async Task<int> CreateAsync(Ingreso item)
        {
            var sql = "INSERT INTO ingresos (id_ingreso, id_empleado, salario, fecha) VALUES (:IdIngreso, :IdEmpleado, :Salario, :Fecha)";
            return await _db.ExecuteAsync(sql, item);
        }

        public async Task<int> UpdateAsync(Ingreso item)
        {
            var sql = "UPDATE ingresos SET id_empleado = :IdEmpleado, salario = :Salario, fecha = :Fecha WHERE id_ingreso = :IdIngreso";
            return await _db.ExecuteAsync(sql, item);
        }

        public async Task<int> DeleteAsync(int id)
        {
            var sql = "DELETE FROM ingresos WHERE id_ingreso = :Id";
            return await _db.ExecuteAsync(sql, new { Id = id });
        }
    }
}
