using System.Collections.Generic;
using System.Threading.Tasks;

namespace api1.Data
{
    public interface IPrestamoRepository
    {
        Task<IEnumerable<Prestamo>> GetAllAsync();
        Task<Prestamo?> GetByIdAsync(int id);
        Task<int> CreateAsync(Prestamo item);
        Task<int> UpdateAsync(Prestamo item);
        Task<int> DeleteAsync(int id);
    }
}
