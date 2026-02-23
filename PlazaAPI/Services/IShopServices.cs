using PlazaAPI.DTO;

namespace PlazaAPI.Services
{
    public interface IShopServices
    {
        Task<IEnumerable<ShopDto>> GetAllAsync();
        Task<ShopDto> GetByIdAsync(int id);
        Task<ShopDto> CreateAsync(CreateShopDto model);
        Task<ShopDto> UpdateAsync(int id, UpdateShopDto model);
        Task DeleteAsync(int id);

    }
}
