using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Dapper;

namespace api1.Data
{
    public class EmpleadoRepository : IEmpleadoRepository
    {
        private readonly IDbConnection _db;

        public EmpleadoRepository(IDbConnection db)
        {
            _db = db;
        }

        public async Task<IEnumerable<Empleado>> GetAllAsync()
        {
            var sql = "SELECT id_empleado AS IdEmpleado, nombre AS Nombre, salario AS Salario FROM empleados";
            return await _db.QueryAsync<Empleado>(sql);
        }

        public async Task<Empleado?> GetByIdAsync(int id)
        {
            var sql = "SELECT id_empleado AS IdEmpleado, nombre AS Nombre, salario AS Salario FROM empleados WHERE id_empleado = :Id";
            return await _db.QueryFirstOrDefaultAsync<Empleado>(sql, new { Id = id });
        }

        public async Task<int> CreateAsync(Empleado empleado)
        {
            var sql = "INSERT INTO empleados (nombre, salario) VALUES (:Nombre, :Salario) RETURNING id_empleado INTO :Id";
            var p = new DynamicParameters();
            p.Add("Nombre", empleado.Nombre);
            p.Add("Salario", empleado.Salario);
            p.Add("Id", dbType: DbType.Int32, direction: ParameterDirection.Output);
            await _db.ExecuteAsync(sql, p);
            empleado.IdEmpleado = p.Get<int>("Id");
            return empleado.IdEmpleado;
        }

        public async Task<int> UpdateAsync(Empleado empleado)
        {
            var sql = "UPDATE empleados SET nombre = :Nombre, salario = :Salario WHERE id_empleado = :IdEmpleado";
            return await _db.ExecuteAsync(sql, empleado);
        }

        public async Task<int> DeleteAsync(int id)
        {
            var sql = "DELETE FROM empleados WHERE id_empleado = :Id";
            return await _db.ExecuteAsync(sql, new { Id = id });
        }
    }
}
