using System.Collections.Generic;
using System.Threading.Tasks;

namespace api1.Data
{
    public interface IEmpleadoRepository
    {
        Task<IEnumerable<Empleado>> GetAllAsync();
        Task<Empleado?> GetByIdAsync(int id);
        Task<int> CreateAsync(Empleado empleado);
        Task<int> UpdateAsync(Empleado empleado);
        Task<int> DeleteAsync(int id);
    }
}
