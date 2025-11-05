using Models;

namespace RestauranteAPI.Repositories
{
    public interface IBebidaRepository
    {
        Task<List<Bebida>> GetAllAsync();
        Task<Bebida?> GetByIdAsync(int id);

        Task AddAsync(Bebida bebida1);
        Task UpdateAsync(Bebida bebida1);
        Task DeleteAsync(int id);
    
    
    }
}
