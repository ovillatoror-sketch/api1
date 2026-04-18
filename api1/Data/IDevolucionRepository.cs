using System.Collections.Generic;
using System.Threading.Tasks;

namespace api1.Data
{
    public interface IDevolucionRepository
    {
        Task<IEnumerable<Devolucion>> GetAllAsync();
        Task<Devolucion?> GetByIdAsync(int id);
        Task<int> CreateAsync(Devolucion item);
        Task<int> UpdateAsync(Devolucion item);
        Task<int> DeleteAsync(int id);
    }
}
