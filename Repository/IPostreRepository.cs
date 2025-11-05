using Models;

namespace RestauranteAPI.Repositories
{
    public interface IPostreRepository
    {
        Task<List<Postre>> GetAllAsync();
        Task<Postre?> GetByIdAsync(int id);
        Task AddAsync(Postre postre1);
        Task UpdateAsync(Postre postre1);
        Task DeleteAsync(int id);
    
    }
}
