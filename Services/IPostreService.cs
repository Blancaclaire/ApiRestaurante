using Models;

namespace RestauranteAPI.Services
{
    public interface IPostreService
    {
        Task<List<Postre>> GetAllAsync();
        Task<Postre?> GetByIdAsync(int id);
        Task AddAsync(Postre postre1);
        Task UpdateAsync(Postre postre1);
        Task DeleteAsync(int id);
    
    }
}
