using PlazaAPI.Model;

namespace PlazaAPI.Repository
{
    public interface IShopRepository
    {
        Task<IEnumerable<Shop>> GetAllAsync();
        Task<Shop> GetByIdAsync(int id);
        Task<Shop> CreateAsync(Shop model);
        Task<Shop> UpdateAsync(Shop model);
        Task DeleteAsync(int id);
    }
}
