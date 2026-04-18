using System.Collections.Generic;
using System.Threading.Tasks;

namespace api1.Data
{
    public interface IIngresoRepository
    {
        Task<IEnumerable<Ingreso>> GetAllAsync();
        Task<Ingreso?> GetByIdAsync(int id);
        Task<int> CreateAsync(Ingreso item);
        Task<int> UpdateAsync(Ingreso item);
        Task<int> DeleteAsync(int id);
    }
}
