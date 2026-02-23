using PlazaAPI.DTO;
using PlazaAPI.Model;
using PlazaAPI.Repository;

namespace PlazaAPI.Services
{
    public class ShopServices : IShopServices
    {
        private readonly IShopRepository _repo;
        public ShopServices(IShopRepository repo)
        {
            _repo = repo;
        }
        public async Task<ShopDto> CreateAsync(CreateShopDto model)
        {
            var shop = new Shop
            {
                Name = model.Name,
                Description = model.Description
            };
            var created = await _repo.CreateAsync(shop);
            return new ShopDto
            {
                Name = created.Name,
                Description = created.Description
            };
        }

        public async Task DeleteAsync(int id)
        {
           await _repo.DeleteAsync(id);
        }

        public async Task<IEnumerable<ShopDto>> GetAllAsync()
        {
            var shop = await _repo.GetAllAsync();
            return shop.Select(t => new ShopDto
            {
                Id = t.Id,
                Name = t.Name,
                Description = t.Description
            });

        }

        public async Task<ShopDto> GetByIdAsync(int id)
        {
            var shop = await _repo.GetByIdAsync(id);
            return new ShopDto
            { 
                Id = shop.Id,
                Name = shop.Name,
                Description = shop.Description
            };
        }

        public async Task<ShopDto> UpdateAsync(int id, UpdateShopDto model)
        {
            var shop = await _repo.GetByIdAsync(id);
            shop.Name = !string.IsNullOrEmpty(model.Name) && model.Name != shop.Name ? model.Name : shop.Name;
            shop.Description = !string.IsNullOrEmpty(model.Description) && model.Description != shop.Description ? model.Description : shop.Description;

            var updated = await _repo.UpdateAsync(shop);
            return new ShopDto
            {
                Name = updated.Name,
                Description = updated.Description
            };
        }

       
    }
}
