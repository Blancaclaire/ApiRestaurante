using Models;

namespace RestauranteAPI.Repositories
{
    public interface IComboRepository
    {
        Task<List<Combo>> GetAllAsync();
        
      

    }
}
